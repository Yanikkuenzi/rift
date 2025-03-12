
using System;
using System.IO;
using Microsoft.Xna.Framework;

using Vortice.Direct3D11;
using Color4 = Vortice.Mathematics.Color4;
using DepthStencilClearFlags = Vortice.Direct3D11.DepthStencilClearFlags;
using PresentFlags = Vortice.DXGI.PresentFlags;
using PrimitiveTopology = Vortice.Direct3D.PrimitiveTopology;

using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using MonoGame.Extended.ECS;
using System.Runtime.CompilerServices;
using Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass;
using Rift.RenderSystem.Systems.DeferredRenderSystem.MaterialPass;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem
{
    public class DeferredRenderSystem : IDisposable
    {

        private readonly DX11Params _dx11Params;
        private readonly GBuffer _gBuffer;
        private readonly CameraBuffer _camera;

        private ID3D11VertexShader _fullscreenQuadVertexShader;
        private ID3D11PixelShader _fullscreenQuadPixelShader;
        private ID3D11BlendState _blendState;

        private ShaderLoader _shaderLoader;

        public DynamicInstancedRenderSystem DynamicInstancedRenderSystem;


        public LightPassRenderSystem LightPassRenderSystem;
        public DeferredRenderSystem(
                        DX11Params dx11Params,
                        CameraBuffer cameraBuffer,
                        GBuffer gBuffer,
                        ShaderLoader shaderLoader,
                        WorldBuilder worldBuilder
                        )
        {
            _dx11Params = dx11Params;
            _camera = cameraBuffer;
            _gBuffer = gBuffer;
            _shaderLoader = shaderLoader;

            _fullscreenQuadVertexShader = shaderLoader.GetVertexShader("debug");
            _fullscreenQuadPixelShader = shaderLoader.GetPixelShader("debug");

            LightPassRenderSystem = new LightPassRenderSystem(gBuffer, dx11Params, shaderLoader, worldBuilder);

            DynamicInstancedRenderSystem = new DynamicInstancedRenderSystem(dx11Params, cameraBuffer, gBuffer);
            worldBuilder.AddSystem(DynamicInstancedRenderSystem);

        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }


        public void Draw(GameTime gameTime)
        {
            _dx11Params.Context.ClearRenderTargetView(_dx11Params.BackBufferRTV, new Color4(0, 0, 0, 0));
            _dx11Params.Context.ClearRenderTargetView(_gBuffer.AlbedoRTV, new Color4(0, 0, 0, 0));
            _dx11Params.Context.ClearRenderTargetView(_gBuffer.NormalRoughnessMetallicRTV, new Color4(0, 0, 0, 0));
            _dx11Params.Context.ClearRenderTargetView(_gBuffer.EmissiveAORTV, new Color4(0, 0, 0, 0));
            _dx11Params.Context.ClearRenderTargetView(_gBuffer.PositionRTV, new Color4(0, 0, 0, 0));
            _dx11Params.Context.ClearDepthStencilView(_gBuffer.DepthStencil, DepthStencilClearFlags.Depth, 1.0f, 0);

            // **Step 2: Bind GBuffer for Writing**
            _dx11Params.Context.OMSetRenderTargets(new ID3D11RenderTargetView[]
            {
                        _gBuffer.AlbedoRTV,
                        _gBuffer.NormalRoughnessMetallicRTV,
                        // _gBuffer.EmissiveAORTV,
                        _gBuffer.PositionRTV
            }, _gBuffer.DepthStencil);

            _camera.UpdateCameraBuffer(_dx11Params.Context);

            DynamicInstancedRenderSystem.Draw(gameTime);
            //DrawDebug();

            LightPassRenderSystem.Draw(gameTime);

        }


        private void DrawDebug()
        {

          

            _dx11Params.Context.OMSetRenderTargets(_dx11Params.BackBufferRTV);
            _dx11Params.Context.ClearRenderTargetView(_dx11Params.BackBufferRTV, new Color4(0, 0, 0, 0));  // Transparent
            _dx11Params.Context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
            _dx11Params.Context.PSSetShaderResource(1, _gBuffer.AlbedoSRV);
            _dx11Params.Context.PSSetShaderResource(0, _gBuffer.NormalRoughnessMetallicSRV);
            _dx11Params.Context.PSSetShaderResource(2, _gBuffer.PositionSRV);
            _dx11Params.Context.VSSetShader(_fullscreenQuadVertexShader);
            _dx11Params.Context.PSSetShader(_fullscreenQuadPixelShader);
            _dx11Params.Context.Draw(3, 0);
        }
    }
}