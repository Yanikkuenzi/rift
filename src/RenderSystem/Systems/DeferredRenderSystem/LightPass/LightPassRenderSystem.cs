using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass
{
    public class LightPassRenderSystem
    {


        private ID3D11Texture2D _accumulationTexture;

        private SpotLightComputeRenderSystem _spotLightComputeRenderSystem;
        private PointLightComputeRenderSystem _pointLightComputeRenderSystem;

        private ID3D11VertexShader _fullscreenQuadVertexShader;
        private ID3D11PixelShader _combinePixelShader;

        private AmbientLightRenderSystem _ambientLightRenderSystem;
        private TestLightRenderSystem _testLightRenderSystem;

        private ID3D11BlendState _blendState;
        private ID3D11RasterizerState _rasterState;
        private ID3D11DepthStencilState _depthStencilState;
        private ID3D11SamplerState _samplerState;

        public LightPassRenderSystem( WorldBuilder worldBuilder)
        {



            _combinePixelShader = AssetLoader.Singleton.GetPixelShader("combine");
            _fullscreenQuadVertexShader = AssetLoader.Singleton.GetVertexShader("debug");

            InitializeAccumulationBuffer();
            InitRenderStates();

            _pointLightComputeRenderSystem = new PointLightComputeRenderSystem();
            _spotLightComputeRenderSystem = new SpotLightComputeRenderSystem();
            _ambientLightRenderSystem = new AmbientLightRenderSystem();
            _testLightRenderSystem = new TestLightRenderSystem();

            worldBuilder.AddSystem(_pointLightComputeRenderSystem);
            worldBuilder.AddSystem(_spotLightComputeRenderSystem);
            worldBuilder.AddSystem(_testLightRenderSystem);


        }

        public void Draw(GameTime gameTime)
        {
            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            BeginCompute();

            _pointLightComputeRenderSystem.Draw(gameTime);
            _spotLightComputeRenderSystem.Draw(gameTime);

            EndCompute();

           
            context.OMSetRenderTargets(new ID3D11RenderTargetView[]
            {
                DX11Params.Singleton.BackBufferRTV
            }, GBuffer.Singleton.DepthStencil);

            BeginDraw();
            // context.PSSetShaderResource(0, _gBuffer.AlbedoSRV);
            // context.PSSetShaderResource(1, _pointLightComputeRenderSystem._outputSRV);
            // context.PSSetShaderResource(2, _spotLightComputeRenderSystem._outputSRV);


            // _ambientLightRenderSystem.Draw();


            context.PSSetShaderResource(0, GBuffer.Singleton.AlbedoSRV);
            context.PSSetShaderResource(1, GBuffer.Singleton.NormalRoughnessMetallicSRV);
            context.PSSetShaderResource(2, GBuffer.Singleton.SpecularSRV);
            context.PSSetShaderResource(3, GBuffer.Singleton.EmissiveAOSRV);
            context.PSSetShaderResource(4, GBuffer.Singleton.PositionSRV);

            _testLightRenderSystem.Draw(gameTime);

            // BeginDraw();

            // context.VSSetShader(_fullscreenQuadVertexShader);
            // context.PSSetShader(_combinePixelShader);

            // context.Draw(3, 0);

        }

          private void BeginDraw(){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            context.OMSetBlendState(_blendState);
            context.OMSetDepthStencilState(_depthStencilState);
            context.RSSetState(_rasterState);
            context.PSSetSamplers(0, new[] { _samplerState });

        }


        private void BeginCompute()
        {
            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            ///// IMPORTANTT FOR COMPUTE SHADERS TO UNSET THE RENDER TARGETS
            context.UnsetRenderTargets();

            context.CSSetShaderResource(0, GBuffer.Singleton.AlbedoSRV);
            context.CSSetShaderResource(1, GBuffer.Singleton.NormalRoughnessMetallicSRV);
            context.CSSetShaderResource(2, GBuffer.Singleton.PositionSRV);
        }

        private void EndCompute()
        {

            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            /// IMPORTANTT FOR COMPUTE SHADERS TO UNSET SHADER RESOURCES
            context.CSUnsetShaderResource(0);
            context.CSUnsetShaderResource(1);
            context.CSUnsetShaderResource(2);
            context.CSUnsetUnorderedAccessView(0);
        }

        private void InitializeAccumulationBuffer()
        {
            var texDesc = new Texture2DDescription
            {
                Width = DX11Params.Singleton.Width,
                Height = DX11Params.Singleton.Height,
                MipLevels = 1,
                ArraySize = 1,
                Format = Format.R16G16B16A16_Float,  // High precision for lighting accumulation
                SampleDescription = new SampleDescription(1, 0),
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.UnorderedAccess | BindFlags.ShaderResource,
                CPUAccessFlags = CpuAccessFlags.None
            };

            _accumulationTexture = DX11Params.Singleton.Device.CreateTexture2D(texDesc);
        }


        private void InitRenderStates(){
            InitBlendState();
            InitRasterizerState();
            InitDepthStencilState();
            InitSamplerState();
        }


        private void InitBlendState(){
            
            BlendDescription blendDesc = new BlendDescription
            {
                AlphaToCoverageEnable = false,  // No need for MSAA alpha coverage
                IndependentBlendEnable = false  // Use the same blend settings for all render targets
            };

            // Additive blending: Used to accumulate lighting contributions
            blendDesc.RenderTarget[0] = new RenderTargetBlendDescription
            {
                BlendEnable = true,
                SourceBlend = Blend.One,              // Add source color directly
                DestinationBlend = Blend.One,         // Add destination color directly
                BlendOperation = BlendOperation.Add,  // Sum both
                SourceBlendAlpha = Blend.Zero,        // Ignore alpha blending
                DestinationBlendAlpha = Blend.One,    // Keep existing alpha
                BlendOperationAlpha = BlendOperation.Add,
                RenderTargetWriteMask = ColorWriteEnable.All
            };

            // Create the blend state
            _blendState = DX11Params.Singleton.Device.CreateBlendState(blendDesc);

        }

        private void InitRasterizerState(){

            RasterizerDescription rasterDesc = new RasterizerDescription
            {
                FillMode = FillMode.Solid,  // Standard rendering
                CullMode = CullMode.None,   // No backface culling (fullscreen pass)
                ScissorEnable = false,      // No scissor testing needed
                DepthClipEnable = false     // Depth clipping not needed for a fullscreen pass
            };

            _rasterState = DX11Params.Singleton.Device.CreateRasterizerState(rasterDesc);

        }

        private void InitDepthStencilState(){
       
        DepthStencilDescription depthDesc = new DepthStencilDescription
        {
            DepthEnable = false,               // No depth writes needed
            DepthWriteMask = DepthWriteMask.Zero,  // Prevent modification of depth buffer
            DepthFunc = ComparisonFunction.Always, // Always apply lighting regardless of depth

            StencilEnable = false // Stencil testing is not needed in basic lighting pass
        };

        // Create the depth stencil state
        _depthStencilState = DX11Params.Singleton.Device.CreateDepthStencilState(depthDesc);


        }

        private void InitSamplerState() {
            


            SamplerDescription samplerDesc = new SamplerDescription
            {
                Filter = Filter.MinMagMipLinear,  // Bilinear filtering for smooth lighting
                AddressU = TextureAddressMode.Clamp,
                AddressV = TextureAddressMode.Clamp,
                AddressW = TextureAddressMode.Clamp,
                MipLODBias = 0f,
                ComparisonFunc = ComparisonFunction.Never,
                MinLOD = 0f,
                MaxLOD = float.MaxValue
            };

            // Create the sampler state
            _samplerState = DX11Params.Singleton.Device.CreateSamplerState(samplerDesc);

        }
    }
}
