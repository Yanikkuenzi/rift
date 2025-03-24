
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

        private readonly CameraBuffer _camera;

        private ID3D11VertexShader _fullscreenQuadVertexShader;
        private ID3D11PixelShader _fullscreenQuadPixelShader;

        public MaterialPassRenderSystem MaterialPassRenderSystem;


        public LightPassRenderSystem LightPassRenderSystem;
        public DeferredRenderSystem(
                        CameraBuffer cameraBuffer,
                        WorldBuilder worldBuilder
                        )
        {
        
            _camera = cameraBuffer;
           

            _fullscreenQuadVertexShader = AssetLoader.Singleton.GetVertexShader("debug");
            _fullscreenQuadPixelShader = AssetLoader.Singleton.GetPixelShader("debug");

            MaterialPassRenderSystem = new MaterialPassRenderSystem( cameraBuffer, worldBuilder);
            LightPassRenderSystem = new LightPassRenderSystem(worldBuilder);

        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }


        public void Draw(GameTime gameTime)
        {
            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            _camera.UpdateCameraBuffer(context);

            MaterialPassRenderSystem.Draw(gameTime);

            LightPassRenderSystem.Draw(gameTime);

        }


        private void DrawDebug()
        {
            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            context.OMSetRenderTargets(DX11Params.Singleton.BackBufferRTV);
            context.ClearRenderTargetView(DX11Params.Singleton.BackBufferRTV, new Color4(0, 0, 0, 0));  // Transparent
            context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
            context.PSSetShaderResource(2, GBuffer.Singleton.AlbedoSRV);
            context.PSSetShaderResource(1, GBuffer.Singleton.NormalRoughnessMetallicSRV);
            context.PSSetShaderResource(0, GBuffer.Singleton.EmissiveAOSRV);
            context.VSSetShader(_fullscreenQuadVertexShader);
            context.PSSetShader(_fullscreenQuadPixelShader);
            context.Draw(3, 0);
        }
    }
}