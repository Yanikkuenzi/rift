using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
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

        private TestLightRenderSystem _testLightRenderSystem;
        
        private PointLightRenderSystem _pointLightRenderSystem;
        private HDRGammaRenderSystem _hdrGammaRenderSystem;
        private IBLEnvMapRenderSystem _iblEnvMapRenderSystem;

        public LightPassRenderSystem( WorldBuilder worldBuilder)
        {


   



            _testLightRenderSystem = new TestLightRenderSystem();
            _pointLightRenderSystem = new PointLightRenderSystem();
            _hdrGammaRenderSystem = new HDRGammaRenderSystem();
            _iblEnvMapRenderSystem = new IBLEnvMapRenderSystem();


            worldBuilder.AddSystem(_testLightRenderSystem);
            worldBuilder.AddSystem(_pointLightRenderSystem);


        }

        public void Draw(GameTime gameTime)
        {
            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            // BeginCompute();

            // _pointLightComputeRenderSystem.Draw(gameTime);
            // _spotLightComputeRenderSystem.Draw(gameTime);

            // EndCompute();




            BeginDrawDirect();

            _pointLightRenderSystem.Draw(gameTime);
            

            BeginDrawIndirect();

            if (GameConfig.Graphics.skyBoxEnabled){
                _iblEnvMapRenderSystem.Draw(gameTime);
            }

            BeginAccumulate();
            _hdrGammaRenderSystem.Draw(gameTime);



        }

        private void BeginDrawDirect(){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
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

        private void BeginDrawIndirect(){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            ID3D11DepthStencilView depthStencilView = RenderTargetManager.Singleton.gBuffer.GetDepthStencil();
            ID3D11RenderTargetView indirectLightRTV = RenderTargetManager.Singleton.GetRenderTargetView("lightIndirect");
            context.ClearRenderTargetView(indirectLightRTV, new Color4(0,0,0,0));
            context.OMSetRenderTargets(new ID3D11RenderTargetView[]
            {
                indirectLightRTV
            }, depthStencilView);


        }

        private void BeginAccumulate(){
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


        private void BeginCompute()
        {
            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            ///// IMPORTANTT FOR COMPUTE SHADERS TO UNSET THE RENDER TARGETS
            context.UnsetRenderTargets();

            // context.CSSetShaderResource(0, GBuffer.Singleton.AlbedoSRV);
            // context.CSSetShaderResource(1, GBuffer.Singleton.NormalRoughnessMetallicSRV);
            // context.CSSetShaderResource(2, GBuffer.Singleton.PositionSRV);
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

    }
}
