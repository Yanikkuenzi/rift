using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Windows.Forms;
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

public class MaterialLoaderNew{

    // 1x1 Textures to sample scalar values 

    private Dictionary<string, ID3D11ShaderResourceView> _oneDimensionalTextures = new();

    private Dictionary<string, Dictionary<string, int>> _oneDimensionalTextureIndices = new();

    private Dictionary<string, ID3D11ShaderResourceView> _imageTextures = new();

    private Dictionary<string, List<int>> _imageTextureIndices = new();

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
            ScratchImage image = DirectXTex.CreateScratchImage();
            TexMetadata metadata = default;
            string imagePath = Path.Combine(_rootDirectory, "Assets", "Textures",  Path.ChangeExtension("StatusBar", $".png"));
            DirectXTex.LoadFromPNGFile(imagePath, ref metadata, ref image);
            NormalizeTexture(ref image);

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

            createOneDimensionalSRV(key, values.ToArray());
            _oneDimensionalTextureIndices.Add(key, indices);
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

        private void createOneDimensionalSRV(string key, Vector4[] inputData){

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


    public unsafe ScratchImage NormalizeTexture(
        ref readonly ScratchImage source,
        TexFilterFlags filter = TexFilterFlags.Cubic)
    {
        uint targetWidth = GameConfig.Graphics.materialTextureWidth;
        uint targetHeight = GameConfig.Graphics.materialTextureHeight;
        uint desiredMipLevels =  GameConfig.Graphics.materialTextureMipLevels;
        // 1. Get base image (mip 0, slice 0)
        Image* baseImage = source.GetImage(0, 0, 0);

        ScratchImage resized = DirectXTex.CreateScratchImage();
        ScratchImage final = DirectXTex.CreateScratchImage();
        ScratchImage compressed = DirectXTex.CreateScratchImage();
        DirectXTex.Resize(
            baseImage,
            (ulong) targetWidth,
            (ulong) targetHeight,
            filter,
            ref resized
        );

        var metadataResized = resized.GetMetadata();
        var imagesResized = resized.GetImages();

        DirectXTex.GenerateMipMaps2(
            imagesResized,
            metadataResized.ArraySize,
            ref metadataResized,
            filter,
            desiredMipLevels,
            ref final
                );

        var metadataMip = final.GetMetadata();
        var imagesMip = final.GetImages();
        DirectXTex.Compress2(
            imagesMip,
            desiredMipLevels * metadataMip.ArraySize * metadataMip.Depth,
            ref metadataMip,
            (int) Format.BC7_UNorm_SRgb, 
            TexCompressFlags.Bc7Use3Subsets | TexCompressFlags.Parallel,
            1.0f, 
            ref compressed
            );



        string savePath = Path.Combine(_rootDirectory, "Assets", "Textures", "Hello.dds");
        var metadata = compressed.GetMetadata();
        var images = compressed.GetImages();

        DirectXTex.SaveToDDSFile2(
            images,
            metadata.ArraySize * metadata.MipLevels * metadata.Depth,
            ref metadata,
            DDSFlags.None,
            savePath
        );
        // var result =  DirectXTex.SaveToDDSFile(final.GetImages(), DDSFlags.None, savePath );

        return compressed;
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