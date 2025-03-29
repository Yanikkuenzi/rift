using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.MaterialPass
{
    public class MaterialPassRenderSystem
    {

        private CameraBuffer _cameraBuffer;
        private  DynamicInstancedRenderSystem _instancedRenderSystem;
        private MaterialInstanceRenderSystem _materialInstanceRenderSystem;
        private ID3D11BlendState _blendState;
        private ID3D11RasterizerState _rasterState;
        private ID3D11DepthStencilState _depthStencilState;
        private ID3D11SamplerState _samplerState;

        public MaterialPassRenderSystem( CameraBuffer cameraBuffer,  WorldBuilder worldBuilder)
        {
            _cameraBuffer = cameraBuffer;
            
            InitRenderStates();

            _instancedRenderSystem = new DynamicInstancedRenderSystem(_cameraBuffer);
            _materialInstanceRenderSystem = new MaterialInstanceRenderSystem(_cameraBuffer);

            worldBuilder.AddSystem(_instancedRenderSystem);
            worldBuilder.AddSystem(_materialInstanceRenderSystem);

        }

        public void Draw(GameTime gameTime)
        {
           
            BeginDraw();

            // _instancedRenderSystem.Draw(gameTime);
            _materialInstanceRenderSystem.Draw(gameTime);

        }

         private void BeginDraw(){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            GBuffer gBuffer = GBuffer.Singleton;

            context.ClearRenderTargetView(DX11Params.Singleton.BackBufferRTV, new Color4(0.0f, 0, 0, 0.0f));
            context.ClearRenderTargetView(gBuffer.AlbedoRTV, new Color4(0, 0, 0, 0));
            context.ClearRenderTargetView(gBuffer.NormalRoughnessMetallicRTV, new Color4(0, 0, 0, 0));
            context.ClearRenderTargetView(gBuffer.EmissiveAORTV, new Color4(0, 0, 0, 0));
            context.ClearRenderTargetView(gBuffer.SpecularRTV, new Color4(0, 0, 0, 0));
            context.ClearRenderTargetView(gBuffer.PositionRTV, new Color4(0, 0, 0, 0));
            context.ClearDepthStencilView(gBuffer.DepthStencil, DepthStencilClearFlags.Depth, 1.0f, 0);


            context.RSSetViewport(0, 0, DX11Params.Singleton.Width, DX11Params.Singleton.Height, 0.0f, 1.0f);

            context.OMSetRenderTargets(new ID3D11RenderTargetView[]
            {
                        gBuffer.AlbedoRTV,
                        gBuffer.NormalRoughnessMetallicRTV,
                        gBuffer.SpecularRTV,
                        gBuffer.EmissiveAORTV,
                        gBuffer.PositionRTV
            }, gBuffer.DepthStencil);


            context.OMSetBlendState(_blendState);
            context.OMSetDepthStencilState(_depthStencilState);
            context.RSSetState(_rasterState);
            context.PSSetSamplers(0, new[] { _samplerState });
            context.PSSetShaderResource(1, AssetLoader.Singleton.GetMaterialBuffer());
        }

        private void InitRenderStates(){
            _blendState = BlendStates.BlendDisabled;
            _rasterState = RasterizerStates.BackFaceCull;
            _depthStencilState = DepthStencilStates.DepthWriteEnabled;
            _samplerState = SamplerStates.LinearClamp;
        }
    }
}
