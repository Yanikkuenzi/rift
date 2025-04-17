using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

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

        private MaterialInstanceRenderSystem _materialInstanceRenderSystem;
        private ID3D11BlendState _blendState;
        private ID3D11RasterizerState _rasterState;
        private ID3D11DepthStencilState _depthStencilState;
        private ID3D11SamplerState _samplerState;

        private ISystem<GameTime> _beginDrawSystem;

        public ISystem<GameTime> MaterialPassDrawSystem;

        public MaterialPassRenderSystem(World world)
        {
            
            InitRenderStates();

            _beginDrawSystem = new ActionSystem<GameTime>(BeginDraw);
            MaterialPassDrawSystem = new SequentialSystem<GameTime>(
                _beginDrawSystem,
                new AnimationRenderSystem(world),
                new MaterialInstanceRenderSystem(world)
            );
        }


         private void BeginDraw(GameTime gameTime){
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
