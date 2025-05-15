using System.Collections.Generic;
using Rift.RenderSystem.Utils;
using Vortice.Mathematics;
using Vortice.Direct3D11;
using System;
using Vortice.DXGI;
using System.Security.Cryptography;
using Rift.RenderSystem.Buffers;
using Vortice.Direct3D;
using Rift.Config;


class RenderTargetManager{
        public static RenderTargetManager _instance; 

        public static RenderTargetManager Singleton{
            get{
                if (_instance == null){
                    throw new System.Exception("DebugScreen not Initialized");
                }
                return _instance;
            }
        }

        public static void Initialize(){
            if (_instance != null){
                throw new InvalidOperationException("AssetLoader Is already Initialized");
            }
            _instance = new RenderTargetManager();
            _instance.InitalizeInternal();
        }
        private void InitalizeInternal(){
            InitializeGBuffer();
            InializeLightPassRTV();
            InitializeShadowMap();
            CreateDepthShaderResource();
            //CreateNormalShaderResource();
        }
  
    public GBuffer gBuffer;


    public Dictionary<string, ID3D11RenderTargetView> renderTargets = new();
    public Dictionary<string, ID3D11ShaderResourceView> shaderResources = new();
    public Dictionary<string, ID3D11DepthStencilView> depthStencils = new();

    public void InitializeGBuffer(){
        uint size = 6;

        Texture2DDescription[] textureDescriptions = new Texture2DDescription[size];
        var baseDescription = new Texture2DDescription
        {

            MipLevels = 1,
            ArraySize = 1,
            Format = Format.R8G8B8A8_UNorm, // Albedo needs only 8-bit color
            SampleDescription = new SampleDescription(1, 0),
            Usage = ResourceUsage.Default,
            BindFlags = BindFlags.RenderTarget | BindFlags.ShaderResource,
            CPUAccessFlags = CpuAccessFlags.None,
        };

        for(int i = 0; i < size; i++){
            textureDescriptions[i] = baseDescription;
        }

        textureDescriptions[1].Format = Format.R16G16B16A16_Float;
        textureDescriptions[5].Format = Format.R24G8_Typeless;
        textureDescriptions[5].BindFlags = BindFlags.DepthStencil | BindFlags.ShaderResource;

        Dictionary<string, int> rtvNames = new Dictionary<string, int>{
            { "Albedo", 0 },
            { "NormalMetallic", 1 },
            { "Emissive", 2 },
            { "Position", 3 },
            { "Specular", 4 }
        };

        gBuffer = new GBuffer(textureDescriptions, rtvNames, 6);
    }

    private void InializeLightPassRTV(){

        ID3D11Device device = DX11Params.Singleton.Device;

        var lightPassTextureDesc = new Texture2DDescription
        {
            Width = DX11Params.Singleton.Width,
            Height = DX11Params.Singleton.Height,
            MipLevels = 1,
            ArraySize = 1,
            Format = Format.R16G16B16A16_Float,
            SampleDescription = new SampleDescription(1, 0),
            Usage = ResourceUsage.Default,
            BindFlags = BindFlags.RenderTarget | BindFlags.ShaderResource,
            CPUAccessFlags = CpuAccessFlags.None,
            MiscFlags = ResourceOptionFlags.None
        };



        var rtvDesc = new RenderTargetViewDescription
        {
            Format = Format.R16G16B16A16_Float,
            ViewDimension = RenderTargetViewDimension.Texture2D,
            Texture2D = new Texture2DRenderTargetView
            {
                MipSlice = 0
            }
        };

        var srvDesc = new ShaderResourceViewDescription
        {
            Format = Format.R16G16B16A16_Float,
            ViewDimension = ShaderResourceViewDimension.Texture2D,
            Texture2D = new Texture2DShaderResourceView
            {
                MipLevels = 1,
                MostDetailedMip = 0
            }
        };

        var lightIndirectTexture = device.CreateTexture2D(lightPassTextureDesc);
        var lightDirectTexture = device.CreateTexture2D(lightPassTextureDesc);

        var LightIndirectRTV = device.CreateRenderTargetView(lightIndirectTexture, rtvDesc);
        var LightDirectRTV = device.CreateRenderTargetView(lightDirectTexture, rtvDesc);

        var LightIndirectSRV = device.CreateShaderResourceView(lightIndirectTexture, srvDesc);
        var LightDirectSRV = device.CreateShaderResourceView(lightDirectTexture, srvDesc);


        shaderResources.Add("lightIndirect", LightIndirectSRV);
        shaderResources.Add("lightDirect", LightDirectSRV);
        renderTargets.Add("lightIndirect", LightIndirectRTV);
        renderTargets.Add("lightDirect", LightDirectRTV);

        lightIndirectTexture?.Release();
        lightDirectTexture?.Release();

    }

    private void InitializeShadowMap(){
        ID3D11Device device = DX11Params.Singleton.Device;

        Texture2DDescription depthTextureDesc = new()
        {
            // Width = GameConfig.Graphics.shadowMapResolution,
            // Height = GameConfig.Graphics.shadowMapResolution,
            Width = DX11Params.Singleton.Width,
            Height = DX11Params.Singleton.Height,
            MipLevels = 1,
            ArraySize = 1,
            Format = Format.R32_Typeless, 
            SampleDescription = new SampleDescription(1, 0),
            Usage = ResourceUsage.Default,
            BindFlags = BindFlags.DepthStencil | BindFlags.ShaderResource,
            CPUAccessFlags = CpuAccessFlags.None,
            MiscFlags = ResourceOptionFlags.None,
        };
        var depthTexture = device.CreateTexture2D(depthTextureDesc);

    var dummyRTDesc = new Texture2DDescription
    {
        // Width = GameConfig.Graphics.shadowMapResolution,
        // Height = GameConfig.Graphics.shadowMapResolution,
        Width = DX11Params.Singleton.Width,
        Height = DX11Params.Singleton.Height,
        MipLevels = 1,
        ArraySize = 1,
        Format = Format.R8G8B8A8_UNorm,
        SampleDescription = new SampleDescription(1, 0),
        Usage = ResourceUsage.Default,
        BindFlags = BindFlags.RenderTarget | BindFlags.ShaderResource,
        CPUAccessFlags = CpuAccessFlags.None,
        MiscFlags = ResourceOptionFlags.None,
    };

  
        var dsvDesc = new DepthStencilViewDescription
        {
            Format = Format.D32_Float, // Compatible with R24G8_Typeless
            ViewDimension = DepthStencilViewDimension.Texture2D,
            Texture2D = new Texture2DDepthStencilView { MipSlice = 0 }
        };


        var srvDesc = new ShaderResourceViewDescription
        {
            Format = Format.R32_Float, // Compatible SRV format
            ViewDimension = Vortice.Direct3D.ShaderResourceViewDimension.Texture2D,
            Texture2D = new Texture2DShaderResourceView
            {
                MipLevels = 1,
                MostDetailedMip = 0
            }
        };
        var dummyTexture = device.CreateTexture2D(dummyRTDesc);

        var ShadowMapDSV = device.CreateDepthStencilView(depthTexture, dsvDesc);
        var ShadowDebugRTV = device.CreateRenderTargetView(dummyTexture); 
        var ShadowMapSRV = device.CreateShaderResourceView(depthTexture, srvDesc);
        var ShadowDebugSRV = device.CreateShaderResourceView(dummyTexture);

        shaderResources.Add("shadowMap", ShadowMapSRV);
        shaderResources.Add("shadowMapDebug", ShadowDebugSRV);

        renderTargets.Add("shadowMapDebug", ShadowDebugRTV);
        depthStencils.Add("shadowMap", ShadowMapDSV);
        dummyTexture?.Release();
    }

    public void CreateDepthShaderResource()
    {
        ID3D11ShaderResourceView depthSRV = gBuffer.GetDepthStencilSRV();

        if (shaderResources.ContainsKey("gDepth"))
        {
            shaderResources["gDepth"].Dispose();
            shaderResources["gDepth"] = depthSRV;
        }
        else
        {
            shaderResources.Add("gDepth", depthSRV);
        }
    
    }

    public void CreateRenderTarget(string name, int width, int height, Format format)
    {
        ID3D11Device device = DX11Params.Singleton.Device;
    
        Texture2DDescription textureDesc = new Texture2DDescription
        {
            Width = (uint)width,
            Height = (uint)height,
            MipLevels = 1,
            ArraySize = 1,
            Format = format,
            SampleDescription = new SampleDescription(1, 0),
            Usage = ResourceUsage.Default,
            BindFlags = BindFlags.RenderTarget | BindFlags.ShaderResource,
            CPUAccessFlags = CpuAccessFlags.None,
            MiscFlags = ResourceOptionFlags.None
        };
    
        ID3D11Texture2D texture = device.CreateTexture2D(textureDesc);
    
        RenderTargetViewDescription rtvDesc = new RenderTargetViewDescription
        {
            Format = format,
            ViewDimension = RenderTargetViewDimension.Texture2D,
            Texture2D = new Texture2DRenderTargetView { MipSlice = 0 }
        };
    
        ID3D11RenderTargetView rtv = device.CreateRenderTargetView(texture, rtvDesc);
    
        ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
        {
            Format = format,
            ViewDimension = ShaderResourceViewDimension.Texture2D,
            Texture2D = new Texture2DShaderResourceView { MipLevels = 1, MostDetailedMip = 0 }
        };
    
        ID3D11ShaderResourceView srv = device.CreateShaderResourceView(texture, srvDesc);
    
        if (renderTargets.ContainsKey(name))
        {
            renderTargets[name].Release();
            renderTargets[name] = rtv;
        }
        else
        {
            renderTargets.Add(name, rtv);
        }
    
        if (shaderResources.ContainsKey(name))
        {
            shaderResources[name].Release();
            shaderResources[name] = srv;
        }
        else
        {
            shaderResources.Add(name, srv);
        }
    
        texture.Release();
    }

    public void SetRenderTarget(ID3D11DeviceContext context, string name)
    {
        if (name == null)
        {
            context.OMSetRenderTargets(DX11Params.Singleton.BackBufferRTV, gBuffer.GetDepthStencil());
            return;
        }
    
        if (!renderTargets.TryGetValue(name, out ID3D11RenderTargetView rtv))
        {
            throw new Exception($"RenderTarget with key '{name}' not found.");
        }
    
        context.OMSetRenderTargets(rtv, gBuffer.GetDepthStencil());
    }



    public void ClearRenderTargets(ID3D11DeviceContext context, string key, Color4 color, bool inGBuffer = false){

        if (!inGBuffer){
            if(!renderTargets.TryGetValue(key, out ID3D11RenderTargetView value)){
                throw new Exception($"RenderTarget with key '{key}' not found.");
            }
            context.ClearRenderTargetView(value, color);
        }else{
            gBuffer.ClearRenderTarget(context, key, color);
        }
    }

    public void ClearRenderTargets(ID3D11DeviceContext context, string [] keys, Color4 color, bool inGBuffer = false){
        foreach(var key in keys){
            ClearRenderTargets(context, key, color, inGBuffer);
        }
    }

    public void ClearDepthStencil(ID3D11DeviceContext context, string key, DepthStencilClearFlags flags = DepthStencilClearFlags.Depth, bool inGBuffer = false){
        if (!inGBuffer){
            if(!depthStencils.TryGetValue(key, out ID3D11DepthStencilView value)){
                throw new Exception($"Depth stencil with key '{key}' not found.");
            }
            context.ClearDepthStencilView(value, flags , 1.0f, 0);
        }else{
            gBuffer.ClearDepthStencil(context, flags);
        }
    }

    public void PSSetShaderResource(ID3D11DeviceContext context, string key, uint slot){
        if(!shaderResources.TryGetValue(key, out ID3D11ShaderResourceView value)){
            throw new Exception($"ShaderResource with key '{key}' not found.");
        }
        context.PSSetShaderResource(slot, value);
    }
    
    public ID3D11RenderTargetView GetRenderTargetView(string key){
        if(!renderTargets.TryGetValue(key, out ID3D11RenderTargetView value)){
                throw new Exception($"RenderTarget with key '{key}' not found.");
        }
        return value;
    }

    public ID3D11DepthStencilView GetDepthStencil(string key){
        if(!depthStencils.TryGetValue(key, out ID3D11DepthStencilView value)){
            throw new Exception($"Depth stencil with key '{key}' not found.");
        }
        return value;
    }

    public void RemoveRenderTarget(string key){
        if(!renderTargets.TryGetValue(key, out ID3D11RenderTargetView value)){
            Logger.Bruce("RenderTargets").Warning($"RenderTarget with key '{key}' not found.");
            return;
        }
        value.Release();
        renderTargets.Remove(key);
    }

    public void RemoveShaderResource(string key){
        if(!shaderResources.TryGetValue(key, out ID3D11ShaderResourceView value)){
            Logger.Bruce("RenderTargets").Warning($"Shader Resource with key '{key}' not found.");
            return;
        }
        value.Release();
        shaderResources.Remove(key);
    }

    public void RemoveDepthStencil(string key){
        if(!depthStencils.TryGetValue(key, out ID3D11DepthStencilView value)){
            Logger.Bruce("RenderTargets").Warning($"Depth Stencil  with key '{key}' not found.");
            return;
        }
        value.Release();
        depthStencils.Remove(key);
    }

    public void RemoveDepthStencil(string [] keys){
        foreach(string key in keys){
            RemoveDepthStencil(key);
        }
    }

    public void RemoveRenderTarget(string [] keys){
        foreach (string key in keys){
            RemoveRenderTarget(key);
        }
    }

    public void RemoveShaderResource(string[] keys){
        foreach (string key in keys){
            RemoveShaderResource(key);
        }
    }

    public void Reset(){
        string [] srvKeys = new [] { "lightIndirect", "lightDirect", "shadowMap", "shadowMapDebug", "baseEffects", "bloomEffectsPass", "postProcessing"};
        string [] rtvKeys = new [] { "lightIndirect", "lightDirect", "shadowMapDebug","baseEffects", "bloomEffectsPass", "postProcessing"};
        string [] dsvKeys = new [] { "shadowMap",};

        RemoveDepthStencil(dsvKeys);
        RemoveRenderTarget(rtvKeys);
        RemoveShaderResource(srvKeys);
        gBuffer.ResetBuffer();
        InializeLightPassRTV();
        InitializeShadowMap();

        int width = (int)DX11Params.Singleton.Width;
        int height = (int)DX11Params.Singleton.Height;

        RenderTargetManager.Singleton.CreateRenderTarget("baseEffects",
            width, height, Format.R16G16B16A16_Float);

        RenderTargetManager.Singleton.CreateRenderTarget("bloomEffectsPass",
            width / 4, height / 4, Format.R16G16B16A16_Float);

        RenderTargetManager.Singleton.CreateRenderTarget("postProcessing",
            width, height, Format.R16G16B16A16_Float);
    }

    /// Dictionaries 

    // gbuffer render targets

    // cascaded shadow map targets

    // light pass targets 


    /// Functions

    // function to update all rtvs when swap chain changes --> store all rendertarget descriptions too

    // functions to set rendertargets given a context

    // create a new render target
     
    // render target presets 
}