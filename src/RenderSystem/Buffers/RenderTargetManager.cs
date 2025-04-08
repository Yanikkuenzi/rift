using System.Collections.Generic;
using Rift.RenderSystem.Utils;
using Vortice.Mathematics;
using Vortice.Direct3D11;
using System;
using Vortice.DXGI;
using System.Security.Cryptography;
using Rift.RenderSystem.Buffers;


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
        }
  
    public GBuffer gBuffer;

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