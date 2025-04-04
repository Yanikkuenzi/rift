using System;
using System.IO;
using Vortice.DXGI;
using Vortice.Direct3D11;
using Vortice.Direct3D;
using Hexa.NET.DirectXTex;
using ID3D11ShaderResourceView = Vortice.Direct3D11.ID3D11ShaderResourceView;
using ID3D11Device = Vortice.Direct3D11.ID3D11Device;
using ID3D11DeviceContext = Vortice.Direct3D11.ID3D11DeviceContext;
using System.Runtime.InteropServices;
using Vortice;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Collections;
using Rift.Config;
using ImGuiNET;
using System.Drawing.Printing;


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
        LoadTexturesFromConfig2(TextureConfigFile);
        CreateTextureArray(); 
        InitImGuiFontsTexture();   
    }

    Dictionary<string, ID3D11ShaderResourceView> _textures = new Dictionary<string, ID3D11ShaderResourceView>();

    private readonly Dictionary<IntPtr, ID3D11ShaderResourceView> _imGuiTextureResources = new Dictionary<IntPtr, ID3D11ShaderResourceView>();
    private readonly Dictionary<string, IntPtr> _imGuiTexturePointers = new Dictionary<string, IntPtr>();

    private readonly ID3D11Device _device;
    private string _projectDirectory;

    private ID3D11ShaderResourceView _arraySRV;
    private readonly Dictionary<string, int> _textureArrayIndex = new();
    private List<(int slot, ScratchImage image, TexMetadata metadata)> _arraySources = new();
    private const int MaxArraySize = 64; // or however many you're supporting

    private void LoadTexturesFromConfig2(string configFile){
          if (!File.Exists(configFile))
                throw new FileNotFoundException($"Texture config file not found: {configFile}");
                
        string json = File.ReadAllText(configFile);
        var config = JsonConvert.DeserializeObject<TextureConfig>(json);

        if (config == null) return;

        foreach (var texture in config.Textures){
            var textureType = texture.type.ToLower();
            string texturePath = Path.Combine(_projectDirectory, "Assets", "Textures", texture.Path);


                

            ScratchImage image = DirectXTex.CreateScratchImage();
            TexMetadata metadata = default;

            try
            {
                switch(textureType){
                    case "dds":
                        DirectXTex.LoadFromDDSFile(texturePath, DDSFlags.None, ref metadata, ref image);
                        break;
                    case "png":
                        DirectXTex.LoadFromPNGFile(texturePath, ref metadata, ref image);
                        break;
                    case "jpeg":
                        DirectXTex.LoadFromJPEGFile(texturePath, ref metadata, ref image);
                        break;
                    default:
                        throw new ArgumentException($"{textureType} is not supported.");
                }
                
            }
            catch (Exception ex)
            {
                Logger.Bruce("AssetLoader").Error($"failed to load texture {texturePath}: {ex.Message}");
                throw;
            }

            if (texture.AddToArray)
            {
                int slot = _arraySources.Count;
                _arraySources.Add((slot, image, metadata));
                _textureArrayIndex.Add(texture.Key, slot);
                continue; 
            }
            ID3D11ShaderResourceView srv;

            if (metadata.IsCubemap())
                srv = LoadDDSCubeMap(_device, image, metadata);
            else
                srv = LoadDDSTexture2D(_device, image, metadata);

            if (texture.UI){
                var ptr = RegisterImGuiTexture(srv);
                _imGuiTexturePointers.Add(texture.Key, ptr);
            }else{
                _textures.Add(texture.Key, srv);
            }      
            
        }
    }

    private unsafe void CreateTextureArray()
    {
        if (_arraySources.Count == 0)
            return;

        // Assume all images have same size/format
        var referenceMeta = _arraySources[0].metadata;

        var texDesc = new Texture2DDescription
        {
            Width = (uint)referenceMeta.Width,
            Height = (uint)referenceMeta.Height,
            MipLevels = (uint)referenceMeta.MipLevels,
            ArraySize = (uint)_arraySources.Count,
            Format = (Format)referenceMeta.Format,
            SampleDescription = new SampleDescription(1, 0),
            Usage = ResourceUsage.Default,
            BindFlags = BindFlags.ShaderResource,
            CPUAccessFlags = CpuAccessFlags.None,
            MiscFlags = ResourceOptionFlags.None
        };

        var arrayTexture = _device.CreateTexture2D(texDesc);

        for (int i = 0; i < _arraySources.Count; i++)
        {
            var (slot, image, metadata) = _arraySources[i];

            for (ulong mip = 0; mip < metadata.MipLevels; mip++)
            {
                var img = image.GetImage(mip, 0, 0);
                var dataSpan = new ReadOnlySpan<byte>(img->Pixels, (int)img->SlicePitch);

                var subresource = D3D11.CalculateSubResourceIndex((uint)mip, (uint)slot, (uint)metadata.MipLevels);
                _device.ImmediateContext.UpdateSubresource(dataSpan, arrayTexture, subresource, (uint)img->RowPitch);
            }

            image.Release();
        }

        var srvDesc = new ShaderResourceViewDescription
        {
            Format = texDesc.Format,
            ViewDimension = ShaderResourceViewDimension.Texture2DArray,
            Texture2DArray = new Texture2DArrayShaderResourceView
            {
                ArraySize = (uint)_arraySources.Count,
                FirstArraySlice = 0,
                MipLevels = texDesc.MipLevels,
                MostDetailedMip = 0
            }
        };

        _arraySRV = _device.CreateShaderResourceView(arrayTexture, srvDesc);
    }


    private void LoadTexturesFromConfig(string configFile, Dictionary<string, ID3D11ShaderResourceView> dictionary){
        
            if (!File.Exists(configFile))
                throw new FileNotFoundException($"Texture config file not found: {configFile}");
                
            string json = File.ReadAllText(configFile);
            var config = JsonConvert.DeserializeObject<TextureConfig>(json);

            if (config == null) return;


            foreach (var texture in config.Textures){
                var textureType = texture.type.ToLower();
                string texturePath = Path.Combine(_projectDirectory, "Assets", "Textures", texture.Path);

                ID3D11ShaderResourceView srv;
                try{

                switch (textureType){
                    case "dds":
                        srv = LoadDDSFile(_device, texturePath);
                        break;
                    default: 
                        throw new ArgumentException($"{textureType} is not unknown.");


                }
                if (texture.UI){
                    var ptr = RegisterImGuiTexture(srv);
                    _imGuiTexturePointers.Add(texture.Key, ptr);
                }else{
                    _textures.Add(texture.Key, srv);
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

        

    unsafe void InitImGuiFontsTexture(){

            string key = "ImGuiFont";
            var io = ImGui.GetIO();
            io.Fonts.GetTexDataAsRGBA32(out byte* pixels, out var width, out var height);
            var texDesc = new Texture2DDescription(Format.R8G8B8A8_UNorm, (uint)width, (uint)height, 1, 1);
            var subResource = new SubresourceData(pixels, texDesc.Width * 4);
            var texture = DX11Params.Singleton.Device.CreateTexture2D(texDesc, new[] { subResource });
            var resViewDesc = new ShaderResourceViewDescription(
                texture,
                ShaderResourceViewDimension.Texture2D,
                Format.R8G8B8A8_UNorm,
                0,
                texDesc.MipLevels);
            var srv = DX11Params.Singleton.Device.CreateShaderResourceView(texture, resViewDesc);
            var pointer = RegisterImGuiTexture(srv);
            io.Fonts.TexID = pointer;
            _imGuiTexturePointers.Add(key, pointer);

            texture.Release();
    }

    private IntPtr RegisterImGuiTexture(ID3D11ShaderResourceView texture)
    {
        var imguiID = texture.NativePointer;
        _imGuiTextureResources.Add(imguiID, texture);

        return imguiID;
    }

    public ID3D11ShaderResourceView GetTextureShaderResourceView(string key){
        if (!_textures.TryGetValue(key, out ID3D11ShaderResourceView value))
            throw new KeyNotFoundException($"Texture shader resource '{key}' not found.");
        return value;
    }

    public bool GetImGuiTextureFromPointer(IntPtr ptr, out ID3D11ShaderResourceView value){
        return _imGuiTextureResources.TryGetValue(ptr, out  value);
    }

    public IntPtr GetImGuiPointer(string key){
        if (!_imGuiTexturePointers.TryGetValue(key, out IntPtr value))
            throw new KeyNotFoundException($"ImGui Texture shader resource  not found.");
        return value;
    }

    public int GetTextureArrayIndex(string key){
        if (!_textureArrayIndex.TryGetValue(key, out int value))
            throw new KeyNotFoundException($"Texture Array Index not found.");
        return value;
    }


    public void VSSetTextureArray(ID3D11DeviceContext context, uint slot){
        context.VSSetShaderResource(slot, _arraySRV);
    }
    public void PSSetTextureArray(ID3D11DeviceContext context, uint slot){
        context.PSSetShaderResource(slot, _arraySRV);
    }


    private class TextureConfig{
        public List<TextureEntry> Textures { get; set; }
    }

    private class TextureEntry{
        public string Key{ get; set; }
        public string Path{ get; set; }
        public string type { get; set; }
        public bool UI {get; set;}

        public bool AddToArray {get; set;}
    }
}
    
