
using System;
using System.IO;
using Microsoft.Xna.Framework;

using Vortice.Direct3D11;
using Color4 = Vortice.Mathematics.Color4;

using PrimitiveTopology = Vortice.Direct3D.PrimitiveTopology;

using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using MonoGame.Extended.ECS;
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

        private ShaderLoader _shaderLoader;

        public MaterialPassRenderSystem MaterialPassRenderSystem;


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
            MaterialPassRenderSystem = new MaterialPassRenderSystem(gBuffer, cameraBuffer, dx11Params, shaderLoader, worldBuilder);

        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }


        public void Draw(GameTime gameTime)
        {
           
            _camera.UpdateCameraBuffer(_dx11Params.Context);

            MaterialPassRenderSystem.Draw(gameTime);
            // DrawDebug();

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