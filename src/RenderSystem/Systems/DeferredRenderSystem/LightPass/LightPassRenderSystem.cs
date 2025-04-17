using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

using Rift.Config;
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

        
        private PointLightRenderSystem _pointLightRenderSystem;
        private HDRGammaRenderSystem _hdrGammaRenderSystem;
        private IBLEnvMapRenderSystem _iblEnvMapRenderSystem;

        public ISystem<GameTime> LightPassSystem;

        private ISystem<GameTime> _beginComputeDrawSystem;
        private ISystem<GameTime> _endComputeDrawSystem;
        private ISystem<GameTime> _beginDrawIndirectLight;
        private ISystem<GameTime> _beginDrawDirectLight;
        private ISystem<GameTime> _beginDrawAccumulateLight;

        public bool IsEnabled { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

        public LightPassRenderSystem(World world)
        {

            _beginDrawDirectLight = new ActionSystem<GameTime>(BeginDrawDirectLight);
            _beginDrawIndirectLight = new ActionSystem<GameTime>(BeginDrawIndirectLight);
            _beginDrawAccumulateLight = new ActionSystem<GameTime>(BeginDrawAccumulate);
            _beginComputeDrawSystem = new ActionSystem<GameTime> (BeginCompute);
            _endComputeDrawSystem = new ActionSystem<GameTime> (EndCompute);

            LightPassSystem = new SequentialSystem<GameTime>(
                _beginComputeDrawSystem,
                _endComputeDrawSystem,
                _beginDrawDirectLight,
                new PointLightRenderSystem(world),
                _beginDrawIndirectLight,
                new IBLEnvMapRenderSystem(),
                _beginDrawAccumulateLight,
                new HDRGammaRenderSystem()
            );

        }


        private void BeginDrawDirectLight(GameTime gameTime){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            RenderTargetManager.Singleton.ClearRenderTargets(context, new [] {"lightIndirect", "lightDirect"},  new Color4(0,0,0,0));
            ID3D11DepthStencilView depthStencilView = RenderTargetManager.Singleton.gBuffer.GetDepthStencil();
            ID3D11RenderTargetView directLightRTV = RenderTargetManager.Singleton.GetRenderTargetView("lightDirect");
            context.ClearRenderTargetView(directLightRTV, new Color4(0,0,0,0));
            context.OMSetRenderTargets(new ID3D11RenderTargetView[]
            {
                directLightRTV
            }, depthStencilView);
            context.RSSetViewport(new Viewport(
                0,
                0,
                (int)DX11Params.Singleton.Width,
                (int)DX11Params.Singleton.Height,
                0,
                1
            ));


            context.OMSetBlendState(BlendStates.AdditiveBlend);
            context.OMSetDepthStencilState(DepthStencilStates.DepthDisabled);
            context.RSSetState(RasterizerStates.NoCullNoMS);
            context.PSSetSamplers(0, new[] { SamplerStates.LinearClamp });

            RenderTargetManager.Singleton.gBuffer.PSSetShaderResources(context, 0);


        }

        private void BeginDrawIndirectLight(GameTime gameTime){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            ID3D11DepthStencilView depthStencilView = RenderTargetManager.Singleton.gBuffer.GetDepthStencil();
            ID3D11RenderTargetView indirectLightRTV = RenderTargetManager.Singleton.GetRenderTargetView("lightIndirect");
            context.ClearRenderTargetView(indirectLightRTV, new Color4(0,0,0,0));
            context.OMSetRenderTargets(new ID3D11RenderTargetView[]
            {
                indirectLightRTV
            }, depthStencilView);


        }

        private void BeginDrawAccumulate(GameTime gameTime){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            ID3D11DepthStencilView depthStencilView = RenderTargetManager.Singleton.gBuffer.GetDepthStencil();
            ID3D11RenderTargetView backBuffer = DX11Params.Singleton.BackBufferRTV;
            context.OMSetRenderTargets(new ID3D11RenderTargetView[]
            {
                backBuffer
            }, depthStencilView);


            context.OMSetBlendState(BlendStates.OpacityBlend);
            context.OMSetDepthStencilState(DepthStencilStates.DepthDisabled);
            context.RSSetState(RasterizerStates.NoCullNoMS);
            context.PSSetSampler(0, SamplerStates.LinearClamp);
            context.PSSetSampler(1, SamplerStates.ShadowMap);

        }


        private void BeginCompute(GameTime gameTime)
        {
            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            ///// IMPORTANTT FOR COMPUTE SHADERS TO UNSET THE RENDER TARGETS
            context.UnsetRenderTargets();

            // context.CSSetShaderResource(0, GBuffer.Singleton.AlbedoSRV);
            // context.CSSetShaderResource(1, GBuffer.Singleton.NormalRoughnessMetallicSRV);
            // context.CSSetShaderResource(2, GBuffer.Singleton.PositionSRV);
        }

        private void EndCompute(GameTime gameTime)
        {

            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            /// IMPORTANTT FOR COMPUTE SHADERS TO UNSET SHADER RESOURCES
            context.CSUnsetShaderResource(0);
            context.CSUnsetShaderResource(1);
            context.CSUnsetShaderResource(2);
            context.CSUnsetUnorderedAccessView(0);
        }



    }
}
