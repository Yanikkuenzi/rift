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

namespace Rift.RenderSystem.Utils;
public class CubeMapLoader
{

    private static CubeMapLoader _instance;
    public static CubeMapLoader Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("TextureLoader not Initialized");
            }
            return _instance;
        }
    }

    private CubeMapLoader(){
        _device = DX11Params.Singleton.Device;
        _projectDirectory = GameConfig.AssetDirectory;
    }

    public static void Initialize(){
        if (_instance != null){
            throw new InvalidOperationException("TextureLoader Is already Initialized");
        }
        _instance = new CubeMapLoader();
        _instance.InitalizeInternal();
    }

    private void InitalizeInternal(){
        CreateConstantBuffers();
        string CubeMapConfigFile = Path.Combine(_projectDirectory, "Assets", "Configs", "Textures", "CubeMaps.json");
        LoadCubeMapsFromConfig(CubeMapConfigFile);
    }


    private string _projectDirectory;

    private readonly ID3D11Device _device;

   

    public Dictionary<string, ID3D11ShaderResourceView> EquiRectuanglarMaps = new();

    private Dictionary<string, ID3D11ShaderResourceView> CubeMaps = new();
    private Dictionary<string, ID3D11ShaderResourceView> IrradianceMaps = new();

    private Dictionary<string, ID3D11ShaderResourceView> PrefilteredEnvMaps = new();

    public ID3D11ShaderResourceView BRDFLUTSRV;
    Matrix4x4[] targets = new[]
        {
            Matrix4x4.CreateLookAt(Vector3.Zero, Vector3.UnitX, -Vector3.UnitY),
            Matrix4x4.CreateLookAt(Vector3.Zero, -Vector3.UnitX, -Vector3.UnitY),
            Matrix4x4.CreateLookAt(Vector3.Zero, Vector3.UnitY, Vector3.UnitZ),
            Matrix4x4.CreateLookAt(Vector3.Zero, -Vector3.UnitY, -Vector3.UnitZ),
            Matrix4x4.CreateLookAt(Vector3.Zero, Vector3.UnitZ, -Vector3.UnitY),
            Matrix4x4.CreateLookAt(Vector3.Zero, -Vector3.UnitZ, -Vector3.UnitY),
        };
    Matrix4x4 projection = Matrix4x4.CreatePerspectiveFieldOfView(MathF.PI / 2.0f, 1.0f, 0.1f, 10.0f);


    private void LoadCubeMapsFromConfig(string configFile){
        if (!File.Exists(configFile))
                throw new FileNotFoundException($"Texture config file not found: {configFile}");
                
        string json = File.ReadAllText(configFile);
        var config = JsonConvert.DeserializeObject<CubeMapConfig>(json);
        
        foreach (var cubeMap in config.CubeMaps){
            var spriteSheetImgType= cubeMap.ImgType.ToLower();
            string cubeMapPath = Path.Combine(_projectDirectory, "Assets", "Textures", cubeMap.Path ,Path.ChangeExtension(cubeMap.FileName, $".{spriteSheetImgType}"));
            ScratchImage image = DirectXTex.CreateScratchImage();
            TexMetadata metadata = default;
            ID3D11ShaderResourceView srv;

            try
            {
                switch(spriteSheetImgType){
                    case "dds":
                        DirectXTex.LoadFromDDSFile(cubeMapPath, DDSFlags.None, ref metadata, ref image);
                        break;
                    case "exr":
                        DirectXTex.LoadFromEXRFile(cubeMapPath, ref metadata, ref image);
                        break;
                    case "hdr":
                        DirectXTex.LoadFromHDRFile(cubeMapPath, ref metadata, ref image);
                        break;
                    case "jpeg":
                        DirectXTex.LoadFromJPEGFile(cubeMapPath, ref metadata, ref image);
                        break;
                    default:
                        throw new ArgumentException($"{cubeMapPath} is not supported.");

                }
                
            }
            catch (Exception ex)
            {
                Logger.Bruce("AssetLoader").Error($"failed to load texture {cubeMapPath}: {ex.Message}");
                throw;
            }

            if (metadata.IsCubemap()){
                srv = LoadCubeMap(_device, image, metadata);
                CubeMaps.Add(cubeMap.Key, srv);
            }
            else{
                srv = LoadTexture2D(_device, image, metadata);
                EquiRectuanglarMaps.Add(cubeMap.Key, srv);
            }
        }
        CreateCubeMapsFromHDR();
        CreateIrradianceMapsFromCubeMaps();
        CreatePreFilteredEnvMapFromCubeMaps();
        CreateBRDFLUT();
        Logger.Bruce("CubeMaps").Information("loaded successfully");
    }

    private void CreateCubeMapsFromHDR(){
        ID3D11Device device = DX11Params.Singleton.Device;

        var cubeDesc = new Texture2DDescription
        {
            Width = GameConfig.Graphics.cubeMapResolution,
            Height = GameConfig.Graphics.cubeMapResolution,
            MipLevels = 1,
            ArraySize = 6,
            Format = Format.R16G16B16A16_Float, 
            SampleDescription = new SampleDescription(1, 0),
            BindFlags = BindFlags.RenderTarget | BindFlags.ShaderResource,
            MiscFlags = ResourceOptionFlags.TextureCube,
            Usage = ResourceUsage.Default,
        };


        var depthDesc = new Texture2DDescription
        {
            Width = cubeDesc.Width,
            Height = cubeDesc.Height,
            MipLevels = 1,
            ArraySize = 1,
            Format = Format.D24_UNorm_S8_UInt,
            SampleDescription = new SampleDescription(1, 0),
            BindFlags = BindFlags.DepthStencil,
            Usage = ResourceUsage.Default,
        };

        var depthTexture = device.CreateTexture2D(depthDesc);
        var depthView = device.CreateDepthStencilView(depthTexture);


        ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
        {
            Format = cubeDesc.Format,
            ViewDimension = ShaderResourceViewDimension.TextureCube,
            TextureCube = new TextureCubeShaderResourceView
            {
                MipLevels = cubeDesc.MipLevels,
                MostDetailedMip = 0
            }
        };

        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        context.OMSetBlendState(BlendStates.BlendDisabled);
        context.OMSetDepthStencilState(DepthStencilStates.DepthWriteEnabled);
        context.RSSetState(RasterizerStates.NoCull);
        context.PSSetSamplers(0, new[] { SamplerStates.LinearClamp });
        context.RSSetViewport(new Viewport(0, 0, cubeDesc.Width, cubeDesc.Height));

        BufferManager.Singleton.UpdateConstantBuffer(context, "cubeMapProjection", Matrix4x4.Transpose(projection));
        Logger.Bruce("CubeMaps").Information("CreatingCubeMaps");

        foreach (var (EquiRectName, EquiRect) in EquiRectuanglarMaps){
            var cubeTexture = device.CreateTexture2D(cubeDesc);
            ID3D11ShaderResourceView srv = device.CreateShaderResourceView(cubeTexture, srvDesc);
            ID3D11RenderTargetView[] faceRTVs = new ID3D11RenderTargetView[6];

            for (uint i = 0; i < 6; i++)
            {
                var rtvDesc = new RenderTargetViewDescription
                {
                    Format = cubeDesc.Format,
                    ViewDimension = RenderTargetViewDimension.Texture2DArray,
                    Texture2DArray = new Texture2DArrayRenderTargetView
                    {
                        ArraySize = 1,
                        FirstArraySlice = i,
                        MipSlice = 0
                    }
                };

                faceRTVs[i] = device.CreateRenderTargetView(cubeTexture, rtvDesc);
            }
        
            context.ClearDepthStencilView(depthView, DepthStencilClearFlags.Depth, 1.0f, 0);
            context.PSSetShaderResource(0, EquiRect);
            // _textures.TryGetValue("TextureDebug", out ID3D11ShaderResourceView temp);
            // context.PSSetShaderResource(0, temp);
            BufferManager.Singleton.VSSetConstantBuffer(context, "cubeMapProjection", 0);
            ModelLoader.Singleton.SetVertexBuffer(context, "cube", 0);
            ModelLoader.Singleton.SetIndexBuffer(context, "cube", 0);

            for (uint i = 0; i < 6; i++){
                BufferManager.Singleton.UpdateConstantBuffer(context, "cubeMapTarget", targets[i]);
                BufferManager.Singleton.VSSetConstantBuffer(context, "cubeMapTarget", 1);

                context.ClearRenderTargetView(faceRTVs[i], new Color4(1, 0, 0, 0));
                context.OMSetRenderTargets(faceRTVs[i], depthView);


                ShaderLoader.Singleton.SetInputLayout(context, "equiRectToCube");
                ShaderLoader.Singleton.SetVertexShader(context, "equiRectToCube");
                ShaderLoader.Singleton.SetPixelShader(context, "equiRectToCube");

                context.DrawIndexed(ModelLoader.Singleton.GetIndexCount("cube"),0, 0);

                faceRTVs[i].Release();
                faceRTVs[i] = null;
            }

            CubeMaps.Add(EquiRectName, srv);
        }
    }

    private void CreateIrradianceMapsFromCubeMaps(){
        ID3D11Device device = DX11Params.Singleton.Device;

        var cubeDesc = new Texture2DDescription
        {
            Width = GameConfig.Graphics.irradianceMapResolution,
            Height = GameConfig.Graphics.irradianceMapResolution,
            MipLevels = 1,
            ArraySize = 6,
            Format = Format.R16G16B16A16_Float, 
            SampleDescription = new SampleDescription(1, 0),
            BindFlags = BindFlags.RenderTarget | BindFlags.ShaderResource,
            MiscFlags = ResourceOptionFlags.TextureCube,
            Usage = ResourceUsage.Default,
        };


        var depthDesc = new Texture2DDescription
        {
            Width = cubeDesc.Width,
            Height = cubeDesc.Height,
            MipLevels = 1,
            ArraySize = 1,
            Format = Format.D24_UNorm_S8_UInt,
            SampleDescription = new SampleDescription(1, 0),
            BindFlags = BindFlags.DepthStencil,
            Usage = ResourceUsage.Default,
        };

        var depthTexture = device.CreateTexture2D(depthDesc);
        var depthView = device.CreateDepthStencilView(depthTexture);


        ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
        {
            Format = cubeDesc.Format,
            ViewDimension = ShaderResourceViewDimension.TextureCube,
            TextureCube = new TextureCubeShaderResourceView
            {
                MipLevels = cubeDesc.MipLevels,
                MostDetailedMip = 0
            }
        };

        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        context.OMSetBlendState(BlendStates.BlendDisabled);
        context.OMSetDepthStencilState(DepthStencilStates.DepthWriteEnabled);
        context.RSSetState(RasterizerStates.NoCull);
        context.PSSetSamplers(0, new[] { SamplerStates.LinearClamp });
        context.RSSetViewport(new Viewport(0, 0, cubeDesc.Width, cubeDesc.Height));

        BufferManager.Singleton.UpdateConstantBuffer(context, "cubeMapProjection", Matrix4x4.Transpose(projection));

        foreach (var (cubeMapName, cubeMap) in CubeMaps){
            var cubeTexture = device.CreateTexture2D(cubeDesc);
            ID3D11ShaderResourceView srv = device.CreateShaderResourceView(cubeTexture, srvDesc);
            ID3D11RenderTargetView[] faceRTVs = new ID3D11RenderTargetView[6];

            for (uint i = 0; i < 6; i++)
            {
                var rtvDesc = new RenderTargetViewDescription
                {
                    Format = cubeDesc.Format,
                    ViewDimension = RenderTargetViewDimension.Texture2DArray,
                    Texture2DArray = new Texture2DArrayRenderTargetView
                    {
                        ArraySize = 1,
                        FirstArraySlice = i,
                        MipSlice = 0
                    }
                };

                faceRTVs[i] = device.CreateRenderTargetView(cubeTexture, rtvDesc);
            }
        
            context.ClearDepthStencilView(depthView, DepthStencilClearFlags.Depth, 1.0f, 0);
            context.PSSetShaderResource(0, cubeMap);

            BufferManager.Singleton.VSSetConstantBuffer(context, "cubeMapProjection", 0);
            ModelLoader.Singleton.SetVertexBuffer(context, "cube", 0);
            ModelLoader.Singleton.SetIndexBuffer(context, "cube", 0);

            for (uint i = 0; i < 6; i++){
                BufferManager.Singleton.UpdateConstantBuffer(context, "cubeMapTarget", targets[i]);
                BufferManager.Singleton.VSSetConstantBuffer(context, "cubeMapTarget", 1);

                context.ClearRenderTargetView(faceRTVs[i], new Color4(1, 0, 0, 0));
                context.OMSetRenderTargets(faceRTVs[i], depthView);


                ShaderLoader.Singleton.SetInputLayout(context, "equiRectToCube");
                ShaderLoader.Singleton.SetVertexShader(context, "equiRectToCube");
                ShaderLoader.Singleton.SetPixelShader(context, "cubeToIrradiance");

                context.DrawIndexed(ModelLoader.Singleton.GetIndexCount("cube"),0, 0);

                faceRTVs[i].Release();
                faceRTVs[i] = null;
            }

            IrradianceMaps.Add(cubeMapName, srv);
        }
    }

    private void CreatePreFilteredEnvMapFromCubeMaps(){
        ID3D11Device device = DX11Params.Singleton.Device;
        ID3D11DeviceContext context = DX11Params.Singleton.Context;

        int resolution = (int) GameConfig.Graphics.prefilteredEnvMapResolution;
        int mipLevels = (int)Math.Floor(Math.Log2(resolution)) + 1;
        int numSamples = (int) GameConfig.Graphics.prefiltedEnvMapSamples;


        var cubeDesc = new Texture2DDescription
        {
            Width = (uint)resolution,
            Height = (uint)resolution,
            MipLevels = (uint)mipLevels,
            ArraySize = 6,
            Format = Format.R16G16B16A16_Float,
            SampleDescription = new SampleDescription(1, 0),
            BindFlags = BindFlags.RenderTarget | BindFlags.ShaderResource,
            MiscFlags = ResourceOptionFlags.TextureCube,
            Usage = ResourceUsage.Default,
        };

        var depthDesc = new Texture2DDescription
        {
            Width = cubeDesc.Width,
            Height = cubeDesc.Height,
            MipLevels = 1,
            ArraySize = 1,
            Format = Format.D24_UNorm_S8_UInt,
            SampleDescription = new SampleDescription(1, 0),
            BindFlags = BindFlags.DepthStencil,
            Usage = ResourceUsage.Default,
        };

        var depthTexture = device.CreateTexture2D(depthDesc);
        var depthView = device.CreateDepthStencilView(depthTexture);

        var srvDesc = new ShaderResourceViewDescription
        {
            Format = cubeDesc.Format,
            ViewDimension = ShaderResourceViewDimension.TextureCube,
            TextureCube = new TextureCubeShaderResourceView
            {
                MostDetailedMip = 0,
                MipLevels = cubeDesc.MipLevels
            }
        };

        context.OMSetBlendState(BlendStates.BlendDisabled);
        context.OMSetDepthStencilState(DepthStencilStates.DepthWriteEnabled);
        context.RSSetState(RasterizerStates.NoCull);
        context.PSSetSamplers(0, new[] { SamplerStates.LinearClamp });

        foreach (var (cubeMapName, cubeMap) in CubeMaps)
        {
            var cubeTexture = device.CreateTexture2D(cubeDesc);
            var srv = device.CreateShaderResourceView(cubeTexture, srvDesc);

            BufferManager.Singleton.VSSetConstantBuffer(context, "cubeMapProjection", 0);
            ModelLoader.Singleton.SetVertexBuffer(context, "cube", 0);
            ModelLoader.Singleton.SetIndexBuffer(context, "cube", 0);
            context.PSSetShaderResource(0, cubeMap);

            for (uint mip = 0; mip < cubeDesc.MipLevels; mip++)
            {
                float roughness = mip / (float)(cubeDesc.MipLevels - 1);
                BufferManager.Singleton.UpdateConstantBuffer(context, "roughness", new Vector4(roughness, resolution, numSamples, 0));

                uint mipSize = (uint)(cubeDesc.Width >> (int)mip);
                context.RSSetViewport(new Viewport(0, 0, mipSize, mipSize));

                for (uint face = 0; face < 6; face++)
                {
                    var rtvDesc = new RenderTargetViewDescription
                    {
                        Format = cubeDesc.Format,
                        ViewDimension = RenderTargetViewDimension.Texture2DArray,
                        Texture2DArray = new Texture2DArrayRenderTargetView
                        {
                            MipSlice = mip,
                            FirstArraySlice = face,
                            ArraySize = 1
                        }
                    };

                    using var rtv = device.CreateRenderTargetView(cubeTexture, rtvDesc);

                    BufferManager.Singleton.UpdateConstantBuffer(context, "cubeMapTarget", targets[face]);
                    BufferManager.Singleton.VSSetConstantBuffer(context, "cubeMapTarget", 1);
                    BufferManager.Singleton.PSSetConstantBuffer(context, "roughness", 0);

                    context.ClearRenderTargetView(rtv, new Color4(0, 0, 0, 1));
                    context.ClearDepthStencilView(depthView, DepthStencilClearFlags.Depth, 1.0f, 0);
                    context.OMSetRenderTargets(rtv, depthView);

                    ShaderLoader.Singleton.SetInputLayout(context, "equiRectToCube");
                    ShaderLoader.Singleton.SetVertexShader(context, "equiRectToCube");
                    ShaderLoader.Singleton.SetPixelShader(context, "prefilterSpecular");

                    context.DrawIndexed(ModelLoader.Singleton.GetIndexCount("cube"), 0, 0);
                }
            }

            PrefilteredEnvMaps.Add(cubeMapName, srv);
        }
    }

    private void CreateBRDFLUT()
    {
        ID3D11Device device = DX11Params.Singleton.Device;
        ID3D11DeviceContext context = DX11Params.Singleton.Context;

        const int lutSize = 512;

        // Create 2D texture for the LUT
        var lutDesc = new Texture2DDescription
        {
            Width = lutSize,
            Height = lutSize,
            MipLevels = 1,
            ArraySize = 1,
            Format = Format.R16G16_Float, // Only need 2 channels for the BRDF LUT
            SampleDescription = new SampleDescription(1, 0),
            BindFlags = BindFlags.RenderTarget | BindFlags.ShaderResource,
            Usage = ResourceUsage.Default,
            MiscFlags = ResourceOptionFlags.None
        };

        var lutTexture = device.CreateTexture2D(lutDesc);
        var rtv = device.CreateRenderTargetView(lutTexture);
        var srvDesc = new ShaderResourceViewDescription
        {
            Format = lutDesc.Format,
            ViewDimension = ShaderResourceViewDimension.Texture2D,
            Texture2D = new Texture2DShaderResourceView
            {
                MostDetailedMip = 0,
                MipLevels = 1
            }
        };
        var lutSRV = device.CreateShaderResourceView(lutTexture, srvDesc);

        // Setup render state
        context.OMSetRenderTargets(rtv, null);
        context.RSSetViewport(new Viewport(0, 0, lutSize, lutSize));
        context.OMSetBlendState(BlendStates.BlendDisabled);
        context.OMSetDepthStencilState(DepthStencilStates.DepthDisabled);
        context.RSSetState(RasterizerStates.NoCull);
        context.PSSetSamplers(0, new[] { SamplerStates.LinearClamp });

        // Fullscreen quad (usually a triangle covering full screen)
        ModelLoader.Singleton.SetVertexBuffer(context, "FullScreenQuad", 0); // Make sure this exists
        ModelLoader.Singleton.SetIndexBuffer(context, "FullScreenQuad", 0);

        // Bind shader
        ShaderLoader.Singleton.SetInputLayout(context, "brdfLUT"); // POSITION, TEXCOORD
        ShaderLoader.Singleton.SetVertexShader(context, "brdfLUT");
        ShaderLoader.Singleton.SetPixelShader(context, "brdfLUT");

        // Draw full screen
        context.ClearRenderTargetView(rtv, new Color4(0, 0, 0, 1));
        context.DrawIndexed(ModelLoader.Singleton.GetIndexCount("FullScreenQuad"), 0, 0);
        // Cleanup
        rtv.Dispose();
        BRDFLUTSRV = lutSRV;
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

    private void CreateConstantBuffers(){
        ID3D11Device device = DX11Params.Singleton.Device;
        var constantBufferDescription = new BufferDescription
            {
                Usage = ResourceUsage.Dynamic,
                BindFlags = BindFlags.ConstantBuffer,
                CPUAccessFlags = CpuAccessFlags.Write,
                MiscFlags = ResourceOptionFlags.None,
                StructureByteStride = 0
            };


        BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "cubeMapProjection", constantBufferDescription);
        BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "cubeMapTarget", constantBufferDescription);
        BufferManager.Singleton.createConstantBuffer<Vector4>(device, "roughness", constantBufferDescription);
    }
        

    public void VSSetCubeMap(ID3D11DeviceContext context, string key,  uint slot){
            if (!CubeMaps.TryGetValue(key, out ID3D11ShaderResourceView value))
                throw new KeyNotFoundException($"CubeMap '{key}' not found.");
            context.VSSetShaderResource(slot, value);
    }

    public void PSSetCubeMap(ID3D11DeviceContext context, string key,  uint slot){
        if (!CubeMaps.TryGetValue(key, out ID3D11ShaderResourceView value))
            throw new KeyNotFoundException($"CubeMap '{key}' not found.");
        context.PSSetShaderResource(slot, value);
    }

    public void CSSetCubeMap(ID3D11DeviceContext context, string key,  uint slot){
        if (!CubeMaps.TryGetValue(key, out ID3D11ShaderResourceView value))
            throw new KeyNotFoundException($"CubeMap '{key}' not found.");
        context.CSSetShaderResource(slot, value);
    }

    public void VSSetIrradianceMap(ID3D11DeviceContext context, string key,  uint slot){
        if (!IrradianceMaps.TryGetValue(key, out ID3D11ShaderResourceView value))
            throw new KeyNotFoundException($"IrradianceMap '{key}' not found.");
          context.VSSetShaderResource(slot, value);
    }

    public void PSSetIrradianceMap(ID3D11DeviceContext context, string key,  uint slot){
        if (!IrradianceMaps.TryGetValue(key, out ID3D11ShaderResourceView value))
            throw new KeyNotFoundException($"IrradianceMap'{key}' not found.");
          context.PSSetShaderResource(slot, value);
    }


    public void CSSetIrradianceMap(ID3D11DeviceContext context, string key,  uint slot){
        if (!IrradianceMaps.TryGetValue(key, out ID3D11ShaderResourceView value))
            throw new KeyNotFoundException($"IrradianceMap '{key}' not found.");
          context.CSSetShaderResource(slot, value);
    }

    public void VSSetPreFilteredEnvMap(ID3D11DeviceContext context, string key,  uint slot){
        if (!PrefilteredEnvMaps.TryGetValue(key, out ID3D11ShaderResourceView value))
            throw new KeyNotFoundException($"IrradianceMap '{key}' not found.");
          context.VSSetShaderResource(slot, value);
    }

    public void PSSetPreFilteredEnvMap(ID3D11DeviceContext context, string key,  uint slot){
        if (!PrefilteredEnvMaps.TryGetValue(key, out ID3D11ShaderResourceView value))
            throw new KeyNotFoundException($"IrradianceMap'{key}' not found.");
          context.PSSetShaderResource(slot, value);
    }


    public void CSSetPreFilteredEnvMap(ID3D11DeviceContext context, string key,  uint slot){
        if (!PrefilteredEnvMaps.TryGetValue(key, out ID3D11ShaderResourceView value))
            throw new KeyNotFoundException($"IrradianceMap '{key}' not found.");
          context.CSSetShaderResource(slot, value);
    }

    public void VSSetBRDFLUT(ID3D11DeviceContext context, uint slot){
        context.VSSetShaderResource(slot, BRDFLUTSRV);
    }
    public void PSSetBRDFLUT(ID3D11DeviceContext context, uint slot){
        context.PSSetShaderResource(slot, BRDFLUTSRV);
    }
    public void CSSetBRDFLUT(ID3D11DeviceContext context, uint slot){
        context.CSSetShaderResource(slot, BRDFLUTSRV);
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
    
