using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Hexa.NET.DirectXTex;
using Newtonsoft.Json;
using Rift.Config;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using ID3D11ShaderResourceView = Vortice.Direct3D11.ID3D11ShaderResourceView;
using Vector4 = System.Numerics.Vector4;
namespace Rift.Loaders;

using ID3D11Device = Vortice.Direct3D11.ID3D11Device;
using ID3D11DeviceContext = Vortice.Direct3D11.ID3D11DeviceContext;

public class MaterialLoaderNew{

    // 1x1 Textures to sample scalar values 

    private Dictionary<string, ID3D11ShaderResourceView> _oneDimensionalTextures = new();

    private Dictionary<string, Dictionary<string, int>> _oneDimensionalTextureIndices = new();

    private Dictionary<string, ID3D11ShaderResourceView> _imageTextures = new();

    private Dictionary<string, Dictionary<string, int>> _imageTextureIndices = new();

    private Dictionary<string, List<ScratchImageEntry>> _imageTextureSource = new();

    private string _rootDirectory;

    private static MaterialLoaderNew _instance;
        public static MaterialLoaderNew Singleton{
            get{
                if (_instance == null){
                    throw new System.Exception("ModelLoader not Initialized");
                }
                return _instance;
            }
        }

        private MaterialLoaderNew(){
            _rootDirectory = GameConfig.AssetDirectory;
            string AlbedoConfigFile = Path.Combine(_rootDirectory, "Assets", "Configs", "Textures", "Materials", "Albedo.json");
            string NormalConfigFile = Path.Combine(_rootDirectory, "Assets", "Configs", "Textures", "Materials", "Normal.json");
            string MetallicConfigFile = Path.Combine(_rootDirectory, "Assets", "Configs", "Textures", "Materials", "Metallic.json");
            string RoughnessConfigFile = Path.Combine(_rootDirectory, "Assets", "Configs", "Textures", "Materials", "Roughness.json");
            string AOConfigFile = Path.Combine(_rootDirectory, "Assets", "Configs", "Textures", "Materials", "AO.json");
            string cacheConfigFile = Path.Combine(_rootDirectory, "Assets", "Configs", "Textures", "Materials", "Cache.json");
            LoadCachedTextureArrays(_rootDirectory, cacheConfigFile, AlbedoConfigFile, "Albedo",  _imageTextures, _imageTextureIndices);
            LoadCachedTextureArrays(_rootDirectory, cacheConfigFile, NormalConfigFile, "Normal",  _imageTextures, _imageTextureIndices);
            LoadCachedTextureArrays(_rootDirectory, cacheConfigFile, MetallicConfigFile, "Metallic",  _imageTextures, _imageTextureIndices);
            LoadCachedTextureArrays(_rootDirectory, cacheConfigFile, AOConfigFile, "AO",  _imageTextures, _imageTextureIndices);
            LoadCachedTextureArrays(_rootDirectory, cacheConfigFile, RoughnessConfigFile, "Roughness",  _imageTextures, _imageTextureIndices);

            // LoadImageTexture(_rootDirectory,AlbedoConfigFile, "Albedo", GameConfig.Graphics.materialTextureFormat,  _imageTextures, _imageTextureIndices);
        }

        public static void Initialize(){
            if (_instance != null){
                throw new InvalidOperationException("ModelLoader Is already Initialized");
            }
            _instance = new MaterialLoaderNew();
            _instance.InitalizeInternal();
        }

        private void InitalizeInternal(){
            string AlbedoTextureConfigFile = Path.Combine(_rootDirectory, "Assets", "Configs", "Materials", "Values","Albedo.json");
            LoadOneDimensionalTexture(AlbedoTextureConfigFile, "albedo");
        }

        private void LoadOneDimensionalTexture(string configFile, string key){
            if (!File.Exists(configFile))
                throw new FileNotFoundException($"Texture config file not found: {configFile}");
                
            string json = File.ReadAllText(configFile);

            var settings = new JsonSerializerSettings();
            settings.Converters.Add(new PaddedVector4Converter());

            var config = JsonConvert.DeserializeObject<OneDimensionalTextureConfig>(json, settings);

            if (config == null) return;

            List<Vector4> values = new();
            Dictionary<string, int> indices = new();
            foreach(var texture in config.Textures){
                indices.Add(texture.Key, values.Count);
                values.Insert(values.Count, texture.Value);
            }

            CreateOneDimensionalSRV(key, values.ToArray());
            _oneDimensionalTextureIndices.Add(key, indices);
        }

        private static unsafe void LoadImageTexture(
            string rootDirectory,
            string configFile, 
            string key,
            int targetFormat, 
            Dictionary<string, ID3D11ShaderResourceView> imgArrayDict,
            Dictionary<string, Dictionary<string, int>> globalIndices

            ){
            string json = File.ReadAllText(configFile);

            var settings = new JsonSerializerSettings();

            var config = JsonConvert.DeserializeObject<ImageTextureConfig>(json, settings);

            if (config == null) return;

            List<ScratchImage> scratchImages = new();
            Dictionary<string, int> localIndices = new();
            foreach (var texture in config.Textures){

                var imgType= texture.Type.ToLower();

                var texturePath = Path.Combine(rootDirectory, "Assets", "Textures", "Materials", texture.Path, Path.ChangeExtension(texture.FileName, $".{imgType}"));

                localIndices.Add(texture.Key, scratchImages.Count);

                ScratchImage image = DirectXTex.CreateScratchImage();
                TexMetadata metadata = default;

                 switch(imgType){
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
                        throw new ArgumentException($"{imgType} is not supported.");
                }

                ScratchImage normalzied = NormalizeScratchImage(ref image, ref metadata, targetFormat);
                scratchImages.Add(normalzied);
            }

            globalIndices.Add(key, localIndices);

            TexMetadata arrayMetadata = new()
            {
                Width =  GameConfig.Graphics.materialTextureWidth,
                Height = GameConfig.Graphics.materialTextureHeight,
                Format = targetFormat,
                MipLevels = GameConfig.Graphics.materialTextureMipLevels,
                ArraySize = (ulong)scratchImages.Count,
            };

            ScratchImage imgArray = CreateTexture2DArray(scratchImages, ref arrayMetadata);
            var textureCachePath = Path.Combine(rootDirectory, "Assets", "Textures",  "hello");
            TexMetadata meta = imgArray.GetMetadata();
            var result = DirectXTex.SaveToDDSFile2(
                imgArray.GetImages(), 
                arrayMetadata.MipLevels * arrayMetadata.ArraySize * arrayMetadata.Depth, 
                ref meta, 
                DDSFlags.None,
                textureCachePath
                );

            
            ID3D11ShaderResourceView srv = LoadTexture2D(DX11Params.Singleton.Device, imgArray, arrayMetadata);

            imgArrayDict.Add(key, srv);
        }

    private static void  LoadCachedTextureArrays( 
        string rootDirectory,
        string cacheConfigFile,
        string imageConfigFile,
        string key,
        Dictionary<string, ID3D11ShaderResourceView> imgArrayDict,
        Dictionary<string, Dictionary<string, int>> globalIndices
         ){
        string cacheJSON = File.ReadAllText(cacheConfigFile);
        string imageJSON = File.ReadAllText(imageConfigFile);

        var cacheSettings = new JsonSerializerSettings();        
        var cacheConfig = JsonConvert.DeserializeObject<ImageTextureCache>(cacheJSON, cacheSettings);
        if (cacheConfig == null) return;

        var imageSettings = new JsonSerializerSettings();
        var imageConfig = JsonConvert.DeserializeObject<ImageTextureConfig>(imageJSON, imageSettings);

        if (!cacheConfig.Caches.TryGetValue(key, out List<ImageTextureCacheEntry> ImageTextureCache)){
            throw new Exception("Key not found");
        }

        if (ImageTextureCache.Count == 0){
            return;
        }

        TexMetadata imgArrayMetadata = default;
        ScratchImage imgArray = DirectXTex.CreateScratchImage();
       

      

        foreach (var imageCache in ImageTextureCache){
            if (!imageCache.Use) continue;

            string FileName = $"{key.ToLower()}_{imageCache.Width}x{imageCache.Height}_{imageCache.MipLevels}_{((Format)imageCache.Format).ToString().ToUpper()}.dds";
            string FilePath = Path.Combine(rootDirectory, "Assets", "Textures", "Materials", "Cache", FileName);

            if (!File.Exists(FilePath)){
                continue;
            }

            DirectXTex.LoadFromDDSFile(FilePath, DDSFlags.None, ref imgArrayMetadata, ref imgArray);

            if (imgArrayMetadata.ArraySize != (ulong) imageConfig.Textures.Count){
                Logger.Bruce("Materials").Warning($"Image cache for key '{key}' doesn't corrispond and needs to be updated. Loading first {imgArrayMetadata.ArraySize} materials in image config.");
            }
            break;
        }

        Dictionary<string, int> localIndices = new();

        for (int i = 0; i < (int) imgArrayMetadata.ArraySize; i ++){
            localIndices.Add(imageConfig.Textures[i].Key, i);
        }
        globalIndices.Add(key, localIndices);
        ID3D11ShaderResourceView srv = LoadTexture2D(DX11Params.Singleton.Device, imgArray, imgArrayMetadata);
        imgArrayDict.Add(key, srv);
    }

    private static ID3D11ShaderResourceView LoadTexture2D(ID3D11Device device, ScratchImage image, TexMetadata metadata)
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
            ViewDimension = ShaderResourceViewDimension.Texture2DArray,
            Texture2DArray = new Texture2DArrayShaderResourceView
            {
                MipLevels = (uint)metadata.MipLevels,
                MostDetailedMip = 0,
                ArraySize = (uint)metadata.ArraySize,
                FirstArraySlice = 0
                
            }
        };

        return device.CreateShaderResourceView(texture, srvDesc);
    }
    private static unsafe void UploadTextureData(ID3D11Device device, ID3D11Texture2D texture, ScratchImage image, TexMetadata metadata)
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

    private unsafe SubresourceData[] CreateSubResources(Vector4[] inputData){
        uint arraySize = (uint) inputData.Length;

        var subResources = new SubresourceData[arraySize];
        for (int i = 0; i < arraySize; i++)
        {
            fixed (Vector4* ptr = &inputData[i])
            {
                subResources[i] = new SubresourceData((IntPtr)ptr, sizeof(float) * 4, 0);
            }
        }
        return subResources;
    }

    private void CreateOneDimensionalSRV(string key, Vector4[] inputData){

        ID3D11Device device = DX11Params.Singleton.Device;
        uint arraySize = (uint) inputData.Length;
        Format format = key ==  "normal" ?  Format.R16G16B16A16_Float : Format.R8G8B8A8_UNorm;

        var texDesc = new Texture2DDescription
        {
            Width = 1,
            Height = 1,
            MipLevels = 1,
            ArraySize = arraySize,
            Format =  format,
            SampleDescription = new SampleDescription(1, 0),
            Usage = ResourceUsage.Immutable, 
            BindFlags = BindFlags.ShaderResource,
            CPUAccessFlags = CpuAccessFlags.None,
            MiscFlags = ResourceOptionFlags.None
        };
        
        var srvDesc = new ShaderResourceViewDescription
        {
            Format = format,
            ViewDimension = ShaderResourceViewDimension.Texture2DArray,
            Texture2DArray = new Texture2DArrayShaderResourceView
            {
                ArraySize = arraySize,
                FirstArraySlice = 0,
                MipLevels = 1,
                MostDetailedMip = 0
            }
        };

        var subResources = CreateSubResources(inputData);
        ID3D11Texture2D textureArray = device.CreateTexture2D(texDesc, subResources);
        ID3D11ShaderResourceView srv = device.CreateShaderResourceView(textureArray, srvDesc);

        _oneDimensionalTextures.Add(key, srv);

        textureArray.Release();
    }


    public static unsafe ScratchImage NormalizeScratchImage(
        ref readonly ScratchImage source,
        ref readonly TexMetadata sourceMetadata,
        int targetFormat,
        TexFilterFlags filter = TexFilterFlags.Cubic)
    {
        uint targetWidth = GameConfig.Graphics.materialTextureWidth;
        uint targetHeight = GameConfig.Graphics.materialTextureHeight;
        uint targetMipLevels =  GameConfig.Graphics.materialTextureMipLevels;

        if (DxgiFormatUtils.IsCompressedFormat((Format) sourceMetadata.Format)){
            if (sourceMetadata.Format != targetFormat){
                throw new Exception($"Source image is of incorrect compression format. Expected {targetFormat}, but got {sourceMetadata.Format}");
            }
            if (sourceMetadata.Width != targetWidth){
                throw new Exception($"Source image is of incorrect Width. Expected {targetWidth}, but got {sourceMetadata.Width}");
            }
            if (sourceMetadata.Height != targetHeight){
                throw new Exception($"Source image is of incorrect Height. Expected {targetHeight}, but got {sourceMetadata.Height}");

            }
            if (sourceMetadata.MipLevels != targetMipLevels){
                throw new Exception($"Source image is of incorrect Mip Levels. Expected {targetMipLevels}, but got {sourceMetadata.MipLevels}");
            }

            return source;

        }

        Image* baseImage = source.GetImage(0, 0, 0);

        ScratchImage resized = DirectXTex.CreateScratchImage();
        ScratchImage final;
        ScratchImage compressed = DirectXTex.CreateScratchImage();
        DirectXTex.Resize(
            baseImage,
            (ulong) targetWidth,
            (ulong) targetHeight,
            filter,
            ref resized
        );


        if (targetMipLevels > 1){
        var metadataResized = resized.GetMetadata();
        var imagesResized = resized.GetImages();
        final = DirectXTex.CreateScratchImage();

        DirectXTex.GenerateMipMaps2(
            imagesResized,
            metadataResized.ArraySize,
            ref metadataResized,
            filter,
            targetMipLevels,
            ref final
                );
        }else{
            final = resized;
        }
      

        var metadataMip = final.GetMetadata();
        var imagesMip = final.GetImages();
        DirectXTex.Compress2(
            imagesMip,
            targetMipLevels * metadataMip.ArraySize * metadataMip.Depth,
            ref metadataMip,
            targetFormat, 
            TexCompressFlags.Bc7Use3Subsets | TexCompressFlags.Parallel,
            1.0f, 
            ref compressed
            );
        return compressed;
    }

    public static unsafe ScratchImage CreateTexture2DArray(List<ScratchImage> images, ref TexMetadata targetMetadata){
        if (images == null || images.Count == 0)
            throw new ArgumentException("Image list is empty.");

        if (targetMetadata.ArraySize != (ulong)images.Count)
            throw new ArgumentException("targetMeta.ArraySize must match number of images.");

        foreach (var image in images)
        {
            var meta = image.GetMetadata();
            if (meta.Format != targetMetadata.Format ||
                meta.Width != targetMetadata.Width ||
                meta.Height != targetMetadata.Height ||
                meta.MipLevels != targetMetadata.MipLevels)
            {
                throw new InvalidOperationException("All images must match the target format, size, and mip levels.");
            }
        }

        ScratchImage arrayImage = DirectXTex.CreateScratchImage();

        DirectXTex.Initialize2D(
            arrayImage,
            targetMetadata.Format,
            targetMetadata.Width,
            targetMetadata.Height,
            targetMetadata.ArraySize,
            targetMetadata.MipLevels,
            CPFlags.None
        );

        for (int arraySlice = 0; arraySlice < images.Count; arraySlice++)
        {
            var srcImage = images[arraySlice];
            for (int mip = 0; mip < (int)targetMetadata.MipLevels; mip++)
            {
                Image* src = srcImage.GetImage((ulong)mip, 0, 0);
                Image* dst = arrayImage.GetImage((ulong)mip, (ulong)arraySlice, 0);

                if (src == null || dst == null)
                    throw new NullReferenceException("Could not retrieve image mip.");

                if (src->SlicePitch != dst->SlicePitch)
                    throw new InvalidOperationException($"SlicePitch mismatch at mip {mip} for slice {arraySlice}");

                Buffer.MemoryCopy(src->Pixels, dst->Pixels, dst->SlicePitch, src->SlicePitch);
            }
        }

        return arrayImage;
    }

    public void setPixelShaderResources(ID3D11DeviceContext context){
        context.PSSetShaderResource(12, _imageTextures["Albedo"]);
        context.PSSetShaderResource(13, _imageTextures["Normal"]);
        context.PSSetShaderResource(14, _imageTextures["Metallic"]);
        context.PSSetShaderResource(15, _imageTextures["Roughness"]);
        context.PSSetShaderResource(16, _imageTextures["AO"]);
    }

    public int getMaterialIndex(string key){
        return _imageTextureIndices["Albedo"][key];
    }



    private class OneDimensionalTextureConfig
    {
        public List<OneDimensionalTextureEntry> Textures { get; set; }
    }
    private class OneDimensionalTextureEntry
    {
        public string Key { get; set; }
        public Vector4 Value { get; set; }
    }

    private class ImageTextureConfig{
        public List<ImageTextureEntry> Textures {get; set;}
    }

    private class ImageTextureEntry{
        public string Key {get; set;}
        public string Path {get; set;}
        public string FileName {get; set;}
        public string Type {get; set;}
    }

    private class ImageTextureCache{
        public Dictionary<string, List<ImageTextureCacheEntry>> Caches;
    }

    private class ImageTextureCacheEntry{
        public int Width {get; set;}
        public int Height {get; set;}
        public int MipLevels {get; set;}
        public int Format {get; set;}
        public bool Use {get; set;}
    }



    private struct ScratchImageEntry
    {
        public int Idx;
        public ScratchImage Image;
        public TexMetadata Metadata;

        public ScratchImageEntry(int idx, ScratchImage img, TexMetadata meta)
        {
            Idx = idx;
            Image = img;
            Metadata = meta;
        }
    }

        
        
}