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


        private AnimationRenderSystem _animationRenderSystem;
        public MaterialPassRenderSystem( CameraBuffer cameraBuffer,  WorldBuilder worldBuilder)
        {
            _cameraBuffer = cameraBuffer;
            
            InitRenderStates();

            _instancedRenderSystem = new DynamicInstancedRenderSystem(_cameraBuffer);
            _materialInstanceRenderSystem = new MaterialInstanceRenderSystem(_cameraBuffer);
            _animationRenderSystem = new AnimationRenderSystem(_cameraBuffer);

            worldBuilder.AddSystem(_instancedRenderSystem);
            worldBuilder.AddSystem(_materialInstanceRenderSystem);
            worldBuilder.AddSystem(_animationRenderSystem);

        }

        public void Draw(GameTime gameTime)
        {
           
            BeginDraw();

            _materialInstanceRenderSystem.Draw(gameTime);
            //_animationRenderSystem.Draw(gameTime);

        }

         private void BeginDraw(){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            
            RenderTargetManager.Singleton.gBuffer.SetRenderTargets(context, true);
            context.OMSetBlendState(_blendState);
            context.OMSetDepthStencilState(_depthStencilState);
            context.RSSetState(_rasterState);
            context.PSSetSamplers(0, new[] { _samplerState });
            AssetLoader.Singleton.PSSetTextureArray(context, 0);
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
