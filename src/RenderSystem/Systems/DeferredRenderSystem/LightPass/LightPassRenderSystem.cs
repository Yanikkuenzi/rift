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

        private AmbientLightRenderSystem _ambientLightRenderSystem;
        private TestLightRenderSystem _testLightRenderSystem;

        private ID3D11BlendState _blendState;
        private ID3D11RasterizerState _rasterState;
        private ID3D11DepthStencilState _depthStencilState;
        private ID3D11SamplerState _samplerState;

        public LightPassRenderSystem( WorldBuilder worldBuilder)
        {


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
            _blendState = BlendStates.AdditiveBlend;
            _rasterState = RasterizerStates.NoCullNoMS;
            _depthStencilState = DepthStencilStates.DepthDisabled;
            _samplerState = SamplerStates.LinearClamp;
        }
    }
}
