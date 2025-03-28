using System;
using System.IO;
using Vortice.DXGI;
using Vortice.Direct3D11;
using Vortice.Direct3D;
using Hexa.NET.DirectXTex;
using ID3D11ShaderResourceView = Vortice.Direct3D11.ID3D11ShaderResourceView;
using ID3D11Device = Vortice.Direct3D11.ID3D11Device;
using System.Runtime.InteropServices;
using Vortice;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Collections;
using Rift.Config;


namespace Rift.RenderSystem.Utils;
public class TextureLoader
{

    private static TextureLoader _instance;
    public static TextureLoader Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("TextureLoader not Initialized");
            }
            return _instance;
        }
    }

    private TextureLoader(){
        _device = DX11Params.Singleton.Device;
        _projectDirectory = GameConfig.AssetDirectory;
    }

    public static void Initialize(){
        if (_instance != null){
            throw new InvalidOperationException("TextureLoader Is already Initialized");
        }
        _instance = new TextureLoader();
        _instance.InitalizeInternal();
    }

    private void InitalizeInternal(){
        string TextureConfigFile = Path.Combine(_projectDirectory, "Assets", "Configs", "Textures", "Textures.json");
        LoadTexturesFromConfig(TextureConfigFile, _textures);    
    }

    Dictionary<string, ID3D11ShaderResourceView> _textures = new Dictionary<string, ID3D11ShaderResourceView>();

    private readonly ID3D11Device _device;
    private string _projectDirectory;


    private void LoadTexturesFromConfig(string configFile, Dictionary<string, ID3D11ShaderResourceView> dictionary){
        
            if (!File.Exists(configFile))
                throw new FileNotFoundException($"Texture config file not found: {configFile}");
                
            string json = File.ReadAllText(configFile);
            var config = JsonConvert.DeserializeObject<TextureConfig>(json);

            if (config == null) return;


            foreach (var texture in config.Textures){
                var textureType = texture.type.ToLower();
                string texturePath = Path.Combine(_projectDirectory, "Assets", "Textures", texture.Path);


                try{

                switch (textureType){
                    case "dds":
                        dictionary[texture.Key] = LoadDDSFile(_device, texturePath);
                        break;
                    default: 
                        throw new ArgumentException($"{textureType} is not unknown.");
                }
                }catch(Exception ex){

                    Logger.Bruce("AssetLoader").Error($"failed to load texture {texturePath}: {ex.Message}");
                }

            }
    }
    private ID3D11ShaderResourceView LoadDDSFile(ID3D11Device device, string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"DDS file not found: {filePath}");

        ScratchImage image = DirectXTex.CreateScratchImage();
        TexMetadata metadata = default;

        try
        {
            DirectXTex.LoadFromDDSFile(filePath, DDSFlags.None, ref metadata, ref image);
        }
        catch (Exception ex)
        {
            Logger.Bruce("AssetLoader").Error($"failed to load texture {filePath}: {ex.Message}");
            throw;
        }

        // Route to appropriate loader
        if (metadata.IsCubemap())
            return LoadDDSCubeMap(device, image, metadata);
        else
            return LoadDDSTexture2D(device, image, metadata);
    }

    private ID3D11ShaderResourceView LoadDDSTexture2D(ID3D11Device device, ScratchImage image, TexMetadata metadata)
    {
        var texDesc = new Texture2DDescription
        {
            Width = (uint)metadata.Width,
            Height = (uint)metadata.Height,
            MipLevels = (uint)metadata.MipLevels,
            ArraySize = (uint)metadata.ArraySize,
            Format = (Format)metadata.Format,
            SampleDescription = new SampleDescription(1, 0),
            Usage = ResourceUsage.Default,
            BindFlags = BindFlags.ShaderResource,
            CPUAccessFlags = CpuAccessFlags.None,
            MiscFlags = ResourceOptionFlags.None
        };

        ID3D11Texture2D texture = device.CreateTexture2D(texDesc);

        UploadTextureData(device, texture, image, metadata);

        ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
        {
            Format = (Format)metadata.Format,
            ViewDimension = ShaderResourceViewDimension.Texture2D,
            Texture2D = new Texture2DShaderResourceView
            {
                MipLevels = (uint)metadata.MipLevels,
                MostDetailedMip = 0
            }
        };

        return device.CreateShaderResourceView(texture, srvDesc);
    }

    private ID3D11ShaderResourceView LoadDDSCubeMap(ID3D11Device device, ScratchImage image, TexMetadata metadata)
    {
        var texDesc = new Texture2DDescription
        {
            Width = (uint)metadata.Width,
            Height = (uint)metadata.Height,
            MipLevels = (uint)metadata.MipLevels,
            ArraySize = (uint)metadata.ArraySize,
            Format = (Format)metadata.Format,
            SampleDescription = new SampleDescription(1, 0),
            Usage = ResourceUsage.Default,
            BindFlags = BindFlags.ShaderResource,
            CPUAccessFlags = CpuAccessFlags.None,
            MiscFlags = ResourceOptionFlags.TextureCube
        };

        ID3D11Texture2D texture = device.CreateTexture2D(texDesc);

        UploadTextureData(device, texture, image, metadata);

        ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
        {
            Format = (Format)metadata.Format,
            ViewDimension = ShaderResourceViewDimension.TextureCube,
            TextureCube = new TextureCubeShaderResourceView
            {
                MipLevels = (uint)metadata.MipLevels,
                MostDetailedMip = 0
            }
        };

        return device.CreateShaderResourceView(texture, srvDesc);
    }


   private unsafe void UploadTextureData(ID3D11Device device, ID3D11Texture2D texture, ScratchImage image, TexMetadata metadata)
    {
        for (ulong arraySlice = 0; arraySlice < metadata.ArraySize; arraySlice++)
        {
            for (ulong mip = 0; mip < metadata.MipLevels; mip++)
            {
                var img = image.GetImage(mip, arraySlice, 0);
                if (img == null)
                    throw new Exception($"Failed to retrieve image data for mip {mip}, arraySlice {arraySlice}.");

                ReadOnlySpan<byte> dataSpan = new ReadOnlySpan<byte>(img->Pixels, (int)img->SlicePitch);
                var subresourceIndex = D3D11.CalculateSubResourceIndex((uint)mip, (uint)arraySlice, (uint)metadata.MipLevels);
                device.ImmediateContext.UpdateSubresource(dataSpan, texture, subresourceIndex, (uint)img->RowPitch, (uint)img->SlicePitch);
            }
        }

        image.Release();
    }

        public ID3D11ShaderResourceView GetTextureShaderResourceView(string key){
              if (!_textures.TryGetValue(key, out ID3D11ShaderResourceView value))
                throw new KeyNotFoundException($"Texture shader resource '{key}' not found.");
            return value;
    }




    private class TextureConfig{
        public List<TextureEntry> Textures { get; set; }
    }

    private class TextureEntry{
        public string Key{ get; set; }
        public string Path{ get; set; }
        public string type { get; set; }
    }
}
    
