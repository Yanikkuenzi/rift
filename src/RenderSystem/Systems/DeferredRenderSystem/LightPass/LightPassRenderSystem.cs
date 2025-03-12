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

        private ID3D11UnorderedAccessView _accumulationUAV;
        private ID3D11Texture2D _accumulationTexture;
        private ShaderLoader _shaderLoader;

        private SpotLightComputeRenderSystem _spotLightComputeRenderSystem;
        private PointLightComputeRenderSystem _pointLightComputeRenderSystem;

        private ID3D11VertexShader _fullscreenQuadVertexShader;
        private ID3D11PixelShader _combinePixelShader;
        public LightPassRenderSystem(
            GBuffer gBuffer, DX11Params dx11Params, ShaderLoader shaderLoader, WorldBuilder worldBuilder)
        {
            _gBuffer = gBuffer;
            _dx11Params = dx11Params;
            _shaderLoader = shaderLoader;

            _combinePixelShader = _shaderLoader.GetPixelShader("combine");
            _fullscreenQuadVertexShader = _shaderLoader.GetVertexShader("debug");

            InitializeAccumulationBuffer();


            _pointLightComputeRenderSystem = new PointLightComputeRenderSystem(dx11Params, gBuffer, shaderLoader);
            _spotLightComputeRenderSystem = new SpotLightComputeRenderSystem(dx11Params, gBuffer, shaderLoader );

            worldBuilder.AddSystem(_pointLightComputeRenderSystem);
            worldBuilder.AddSystem(_spotLightComputeRenderSystem);


        }

        public void Draw(GameTime gameTime)
        {
            InitComputeShader();

            _pointLightComputeRenderSystem.Draw(gameTime);
            _spotLightComputeRenderSystem.Draw(gameTime);

            DeInitComputeShader();

            _dx11Params.Context.OMSetRenderTargets(new ID3D11RenderTargetView[]
            {
                _dx11Params.BackBufferRTV
            }, _gBuffer.DepthStencil);


            _dx11Params.Context.PSSetShaderResource(0, _gBuffer.AlbedoSRV);
            _dx11Params.Context.PSSetShaderResource(1, _pointLightComputeRenderSystem._outputSRV);
            _dx11Params.Context.PSSetShaderResource(2, _spotLightComputeRenderSystem._outputSRV);

            _dx11Params.Context.VSSetShader(_fullscreenQuadVertexShader);
            _dx11Params.Context.PSSetShader(_combinePixelShader);

            _dx11Params.Context.Draw(3, 0);

        }

        private void InitComputeShader()
        {
            ///// IMPORTANTT FOR COMPUTE SHADERS TO UNSET THE RENDER TARGETS
            _dx11Params.Context.UnsetRenderTargets();

            _dx11Params.Context.CSSetShaderResource(0, _gBuffer.AlbedoSRV);
            _dx11Params.Context.CSSetShaderResource(1, _gBuffer.NormalRoughnessMetallicSRV);
            _dx11Params.Context.CSSetShaderResource(2, _gBuffer.PositionSRV);
        }

        private void DeInitComputeShader()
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
            _accumulationUAV = _dx11Params.Device.CreateUnorderedAccessView(_accumulationTexture);
        }
    }
}
