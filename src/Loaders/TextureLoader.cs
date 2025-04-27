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
using Vortice.Mathematics;
using System.Numerics;
using Microsoft.Xna.Framework.Graphics;
using Rift.Loaders;

using Viewport = Vortice.Mathematics.Viewport;
using SharpDX.Win32;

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
        string SpriteSheetConfigFile = Path.Combine(_projectDirectory, "Assets", "Configs", "Textures", "SpriteSheets.json");
        string CubeMapConfigFile = Path.Combine(_projectDirectory, "Assets", "Configs", "Textures", "CubeMaps.json");


        LoadTexturesFromConfig(TextureConfigFile);
        _textureArraySRV = CreateTextureArray(_textureArraySources);
        LoadSpriteSheetsFromConfig(SpriteSheetConfigFile);
        //_spriteSheetArraySRV = CreateTextureArray( _spriteSheetArraySources);
        CreateSpriteSheetDataBuffer();

        LoadImGuiFontsTexture();   
    }


    private string _projectDirectory;

    private readonly ID3D11Device _device;

    private ID3D11ShaderResourceView _textureArraySRV;
    private ID3D11ShaderResourceView _spriteSheetArraySRV;

    private readonly Dictionary<string, ID3D11ShaderResourceView> _textures = new Dictionary<string, ID3D11ShaderResourceView>();
    private  Dictionary<IntPtr, ID3D11ShaderResourceView> _imGuiTextureResources = new Dictionary<IntPtr, ID3D11ShaderResourceView>();


    private readonly Dictionary<string, int> _textureArrayIndex = new();
    private readonly Dictionary<string, int> _spriteSheetArrayIndex = new();
    private  Dictionary<string, IntPtr> _imGuiTexturePointers = new Dictionary<string, IntPtr>();

    private List<(int slot, ScratchImage image, TexMetadata metadata)> _textureArraySources = new();
    //private List<(int slot, ScratchImage image, TexMetadata metadata)> _spriteSheetArraySources = new();

    private List<SpriteSheetData> _spriteSheetData = new();

    private readonly Dictionary<string, ID3D11ShaderResourceView> _spriteSheetSRVs = new();
    private readonly Dictionary<string, Vector2> _spriteSheetUVScales = new();
    private readonly Dictionary<string, Vector2> _spriteSheetPixelSizes = new();


    private void LoadTexturesFromConfig(
        string configFile
        
        ){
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
                int slot = _textureArraySources.Count;
                _textureArraySources.Add((slot, image, metadata));
                _textureArrayIndex.Add(texture.Key, slot);
                continue; 
            }
            ID3D11ShaderResourceView srv;

            if (metadata.IsCubemap())
                srv = LoadCubeMap(_device, image, metadata);
            else
                srv = LoadTexture2D(_device, image, metadata);

            if (texture.UI){
                var ptr = RegisterImGuiTexture(srv);
                _imGuiTexturePointers.Add(texture.Key, ptr);
            }else{
                _textures.Add(texture.Key, srv);
            }      
            
        }
    }

    // private void LoadSpriteSheetsFromConfig(
    //      string configFile
    // ){
    //      if (!File.Exists(configFile))
    //             throw new FileNotFoundException($"Texture config file not found: {configFile}");
                
    //     string json = File.ReadAllText(configFile);
    //     var config = JsonConvert.DeserializeObject<SpriteSheetConfig>(json);

    //     if (config == null) return;

    //     foreach (var sprite in config.SpriteSheets){
    //         var spriteSheetImgType= sprite.ImgType.ToLower();
    //         // string spriteSheetPath = Path.Combine(_projectDirectory, "Assets", "Textures", sprite.Path,  Path.ChangeExtension(sprite.FileName, $".{spriteSheetImgType}"));
    //         string spriteSheetPath = Path.Combine(_projectDirectory, "Assets", "Textures",  Path.ChangeExtension(sprite.FileName, $".{spriteSheetImgType}"));

    //         ScratchImage image = DirectXTex.CreateScratchImage();
    //         TexMetadata metadata = default;

    //         try
    //         {
    //             switch(spriteSheetImgType){
    //                 case "dds":
    //                     DirectXTex.LoadFromDDSFile(spriteSheetPath, DDSFlags.None, ref metadata, ref image);
    //                     break;
    //                 case "png":
    //                     DirectXTex.LoadFromPNGFile(spriteSheetPath, ref metadata, ref image);
    //                     break;
    //                 case "jpeg":
    //                     DirectXTex.LoadFromJPEGFile(spriteSheetPath, ref metadata, ref image);
    //                     break;
    //                 default:
    //                     throw new ArgumentException($"{spriteSheetPath} is not supported.");

    //             }
                
    //         }
    //         catch (Exception ex)
    //         {
    //             Logger.Bruce("AssetLoader").Error($"failed to load texture {spriteSheetPath}: {ex.Message}");
    //             throw;
    //         }

    //         int slot = _spriteSheetArraySources.Count;
    //         _spriteSheetArraySources.Add((slot, image, metadata));
    //         _spriteSheetArrayIndex.Add(sprite.Key, slot);
    //         Vector2 scale = new Vector2(sprite.SpriteSize.X / sprite.ImgSize.X, sprite.SpriteSize.Y / sprite.ImgSize.Y);
    //         SpriteSheetData data = new SpriteSheetData{
    //             UVScale = scale
    //         };
    //         _spriteSheetData.Insert(slot, data);
    //     }
    // }



    private void LoadSpriteSheetsFromConfig(string configFile)
    {
        if (!File.Exists(configFile))
            throw new FileNotFoundException($"SpriteSheet config file not found: {configFile}");
        var json   = File.ReadAllText(configFile);
        var config = JsonConvert.DeserializeObject<SpriteSheetConfig>(json);
        if (config?.SpriteSheets == null) return;

        foreach (var sprite in config.SpriteSheets)
        {
            // build file path
            string path = Path.Combine(
                _projectDirectory,
                "Assets", "Textures",
                Path.ChangeExtension(sprite.FileName, $".{sprite.ImgType.ToLower()}")
            );

            // load the image
            //var image    = ScratchImage.Create();
            ScratchImage image = DirectXTex.CreateScratchImage();
            TexMetadata meta = default;
            switch (sprite.ImgType.ToLower())
            {
                case "dds":  DirectXTex.LoadFromDDSFile(path,  DDSFlags.None, ref meta, ref image); break;
                case "png":  DirectXTex.LoadFromPNGFile(path,                   ref meta, ref image); break;
                case "jpeg": DirectXTex.LoadFromJPEGFile(path,                  ref meta, ref image); break;
                default: throw new ArgumentException($"{path} has unsupported ImgType");
            }

            // // create a standalone Texture2D SRV
            var srv = LoadTexture2D(_device, image, meta);
             _spriteSheetSRVs.Add(sprite.Key, srv);

            // // store raw UV scale = SpriteSize / ImgSize
            // var uv = new Vector2(
            //     sprite.SpriteSize.X / sprite.ImgSize.X,
            //     sprite.SpriteSize.Y / sprite.ImgSize.Y
            // );
            // _spriteSheetUVScales.Add(sprite.Key, uv);

            // stash UV scale (for texture coords)
            var uv = new Vector2(sprite.SpriteSize.X / sprite.ImgSize.X,
                                sprite.SpriteSize.Y / sprite.ImgSize.Y);
            _spriteSheetUVScales.Add(sprite.Key, uv);

            // stash actual sprite-pixel size (for world quad aspect)
            _spriteSheetPixelSizes.Add(
                sprite.Key,
                new Vector2(sprite.SpriteSize.X, sprite.SpriteSize.Y)
            );
        }
    }

    public ID3D11ShaderResourceView GetSpriteSheetSRV(string key)
        => _spriteSheetSRVs.TryGetValue(key, out var srv)
        ? srv
        : throw new KeyNotFoundException($"No SRV for SpriteSheet '{key}'");

    public Vector2 GetSpriteSheetUVScale(string key)
        => _spriteSheetUVScales.TryGetValue(key, out var uv)
        ? uv
        : throw new KeyNotFoundException($"No UV scale for SpriteSheet '{key}'");

    public Vector2 GetSpriteSheetPixelSize(string key) => _spriteSheetPixelSizes[key];


    private unsafe ID3D11ShaderResourceView CreateTextureArray(
        List<(int slot, ScratchImage image, TexMetadata metadata)> textureArraySources
    )
    {
        if (textureArraySources.Count == 0)
            return null;

        // Assume all images have same size/format
        var referenceMeta = textureArraySources[0].metadata;

        var texDesc = new Texture2DDescription
        {
            Width = (uint)referenceMeta.Width,
            Height = (uint)referenceMeta.Height,
            MipLevels = (uint)referenceMeta.MipLevels,
            ArraySize = (uint)textureArraySources.Count,
            Format = (Format)referenceMeta.Format,
            SampleDescription = new SampleDescription(1, 0),
            Usage = ResourceUsage.Default,
            BindFlags = BindFlags.ShaderResource,
            CPUAccessFlags = CpuAccessFlags.None,
            MiscFlags = ResourceOptionFlags.None
        };

        var arrayTexture = _device.CreateTexture2D(texDesc);

        for (int i = 0; i < textureArraySources.Count; i++)
        {
            var (slot, image, metadata) = textureArraySources[i];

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
                ArraySize = (uint)textureArraySources.Count,
                FirstArraySlice = 0,
                MipLevels = texDesc.MipLevels,
                MostDetailedMip = 0
            }
        };

        return _device.CreateShaderResourceView(arrayTexture, srvDesc);
    }
    private ID3D11ShaderResourceView LoadTexture2D(ID3D11Device device, ScratchImage image, TexMetadata metadata)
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

    private ID3D11ShaderResourceView LoadCubeMap(ID3D11Device device, ScratchImage image, TexMetadata metadata)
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
        
    public unsafe void ReloadImGuiFontsTexture(){
        _imGuiTexturePointers.TryGetValue("ImGuiFont", out var pointer);
        _imGuiTextureResources.TryGetValue(pointer, out var srv);
        srv.Release();

        _imGuiTexturePointers.Remove("ImGuiFont");
        _imGuiTextureResources.Remove(pointer);
        LoadImGuiFontsTexture();
    }
    public unsafe void LoadImGuiFontsTexture(){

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
        context.VSSetShaderResource(slot, _textureArraySRV);
    }
    public void PSSetTextureArray(ID3D11DeviceContext context, uint slot){
        context.PSSetShaderResource(slot, _textureArraySRV);
    }

    public int GetSpriteSheetArrayIndex(string key){
        if (!_spriteSheetArrayIndex.TryGetValue(key, out int value))
            throw new KeyNotFoundException($"Texture Array Index not found.");
        return value;
    }

    public Vector2 GetSpriteSheetArrayUVScale(string key){
        int index = GetSpriteSheetArrayIndex(key);
        SpriteSheetData data = _spriteSheetData[index];
        return data.UVScale;
    }


    public void VSSetSpriteSheetArray(ID3D11DeviceContext context, uint slot){
        context.VSSetShaderResource(slot, _spriteSheetArraySRV);
    }
    public void PSSetSpriteSheetArray(ID3D11DeviceContext context, uint slot){
        context.PSSetShaderResource(slot, _spriteSheetArraySRV);
    }

    public void VSSetSpriteSheetDataBuffer(ID3D11DeviceContext context, uint slot){
        BufferManager.Singleton.VSSetStructuredBuffer(context, "spriteSheetData", slot);
    }

    public void PSSetSpriteSheetDataBuffer(ID3D11DeviceContext context, uint slot){
        BufferManager.Singleton.PSSetStructuredBuffer(context, "spriteSheetData", slot);

    }

    private void CreateSpriteSheetDataBuffer(){
            uint maxInstances = 100;

            BufferDescription instanceBufferDesc = new BufferDescription
            {
                Usage = ResourceUsage.Dynamic,  // Allows CPU writes
                BindFlags = BindFlags.ShaderResource,  // Use it in shaders
                CPUAccessFlags = CpuAccessFlags.Write, // Allows CPU modification
                MiscFlags = ResourceOptionFlags.BufferStructured
            };

            ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
            {
                Format = Format.Unknown, // For structured buffers, use "Unknown"
                ViewDimension = ShaderResourceViewDimension.Buffer,
                Buffer = new BufferShaderResourceView
                {
                    FirstElement = 0
                }
            };

            ID3D11Device device = DX11Params.Singleton.Device;

            BufferManager.Singleton.createStructuredBuffer<SpriteSheetData>(device, "spriteSheetData", instanceBufferDesc, srvDesc, maxInstances);
            BufferManager.Singleton.UpdateStructuredBuffer(DX11Params.Singleton.Context, "spriteSheetData", _spriteSheetData.ToArray());
    }

    private struct SpriteSheetData{
        public Vector2 UVScale;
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

    private class SpriteSheetConfig{
        public List<SpriteSheetEntry> SpriteSheets { get; set; }
    }

    private class SpriteSheetEntry{
        public string Key{ get; set; }
        public string Path{ get; set; }
        public string FileName { get; set; }
        public string ImgType { get; set; }

        public Vector2 ImgSize {get; set;}
        public Vector2 SpriteSize {get; set;}
    }

    private class CubeMapConfig {
        public List<CubeMapEntry> CubeMaps {get; set;}
    }

    private class CubeMapEntry{
        public string Key{ get; set;}
        public string Path{ get; set; }
        public string FileName { get; set; }
        public string ImgType { get; set; }
    }
}
    
