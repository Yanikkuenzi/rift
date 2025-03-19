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

        private GBuffer _gBuffer;
        private DX11Params _dx11Params;
        private ID3D11Texture2D _accumulationTexture;
        private AssetLoader _assetLoader;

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

        public LightPassRenderSystem(
            GBuffer gBuffer, DX11Params dx11Params, WorldBuilder worldBuilder, AssetLoader assetLoader)
        {
            _gBuffer = gBuffer;
            _dx11Params = dx11Params;
            _assetLoader = assetLoader;

            _combinePixelShader = _assetLoader.GetPixelShader("combine");
            _fullscreenQuadVertexShader = _assetLoader.GetVertexShader("debug");

            InitializeAccumulationBuffer();
            InitRenderStates();

            _pointLightComputeRenderSystem = new PointLightComputeRenderSystem(dx11Params, _assetLoader);
            _spotLightComputeRenderSystem = new SpotLightComputeRenderSystem(dx11Params, _assetLoader );
            _ambientLightRenderSystem = new AmbientLightRenderSystem(dx11Params, _assetLoader);
            _testLightRenderSystem = new TestLightRenderSystem(dx11Params, _assetLoader);

            worldBuilder.AddSystem(_pointLightComputeRenderSystem);
            worldBuilder.AddSystem(_spotLightComputeRenderSystem);
            worldBuilder.AddSystem(_testLightRenderSystem);


        }

        public void Draw(GameTime gameTime)
        {
            BeginCompute();

            _pointLightComputeRenderSystem.Draw(gameTime);
            _spotLightComputeRenderSystem.Draw(gameTime);

            EndCompute();

           
            _dx11Params.Context.OMSetRenderTargets(new ID3D11RenderTargetView[]
            {
                _dx11Params.BackBufferRTV
            }, _gBuffer.DepthStencil);

            BeginDraw();
            // _dx11Params.Context.PSSetShaderResource(0, _gBuffer.AlbedoSRV);
            // _dx11Params.Context.PSSetShaderResource(1, _pointLightComputeRenderSystem._outputSRV);
            // _dx11Params.Context.PSSetShaderResource(2, _spotLightComputeRenderSystem._outputSRV);


            // _ambientLightRenderSystem.Draw();


            _dx11Params.Context.PSSetShaderResource(0, _gBuffer.AlbedoSRV);
            _dx11Params.Context.PSSetShaderResource(1, _gBuffer.NormalRoughnessMetallicSRV);
            _dx11Params.Context.PSSetShaderResource(2, _gBuffer.SpecularSRV);
            _dx11Params.Context.PSSetShaderResource(3, _gBuffer.EmissiveAOSRV);
            _dx11Params.Context.PSSetShaderResource(4, _gBuffer.PositionSRV);

            _testLightRenderSystem.Draw(gameTime);

            // BeginDraw();

            // _dx11Params.Context.VSSetShader(_fullscreenQuadVertexShader);
            // _dx11Params.Context.PSSetShader(_combinePixelShader);

            // _dx11Params.Context.Draw(3, 0);

        }

          private void BeginDraw(){
            _dx11Params.Context.OMSetBlendState(_blendState);
            _dx11Params.Context.OMSetDepthStencilState(_depthStencilState);
            _dx11Params.Context.RSSetState(_rasterState);
            _dx11Params.Context.PSSetSamplers(0, new[] { _samplerState });

        }


        private void BeginCompute()
        {
            ///// IMPORTANTT FOR COMPUTE SHADERS TO UNSET THE RENDER TARGETS
            _dx11Params.Context.UnsetRenderTargets();

            _dx11Params.Context.CSSetShaderResource(0, _gBuffer.AlbedoSRV);
            _dx11Params.Context.CSSetShaderResource(1, _gBuffer.NormalRoughnessMetallicSRV);
            _dx11Params.Context.CSSetShaderResource(2, _gBuffer.PositionSRV);
        }

        private void EndCompute()
        {
            /// IMPORTANTT FOR COMPUTE SHADERS TO UNSET SHADER RESOURCES
            _dx11Params.Context.CSUnsetShaderResource(0);
            _dx11Params.Context.CSUnsetShaderResource(1);
            _dx11Params.Context.CSUnsetShaderResource(2);
            _dx11Params.Context.CSUnsetUnorderedAccessView(0);
        }

        private void InitializeAccumulationBuffer()
        {
            var texDesc = new Texture2DDescription
            {
                Width = _dx11Params.Width,
                Height = _dx11Params.Height,
                MipLevels = 1,
                ArraySize = 1,
                Format = Format.R16G16B16A16_Float,  // High precision for lighting accumulation
                SampleDescription = new SampleDescription(1, 0),
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.UnorderedAccess | BindFlags.ShaderResource,
                CPUAccessFlags = CpuAccessFlags.None
            };

            _accumulationTexture = _dx11Params.Device.CreateTexture2D(texDesc);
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
            _blendState = _dx11Params.Device.CreateBlendState(blendDesc);

        }

        private void InitRasterizerState(){

            RasterizerDescription rasterDesc = new RasterizerDescription
            {
                FillMode = FillMode.Solid,  // Standard rendering
                CullMode = CullMode.None,   // No backface culling (fullscreen pass)
                ScissorEnable = false,      // No scissor testing needed
                DepthClipEnable = false     // Depth clipping not needed for a fullscreen pass
            };

            _rasterState = _dx11Params.Device.CreateRasterizerState(rasterDesc);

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
        _depthStencilState = _dx11Params.Device.CreateDepthStencilState(depthDesc);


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
            _samplerState = _dx11Params.Device.CreateSamplerState(samplerDesc);

        }
    }
}
