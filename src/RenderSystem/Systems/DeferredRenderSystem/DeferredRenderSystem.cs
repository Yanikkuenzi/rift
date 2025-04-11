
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



        public MaterialPassRenderSystem MaterialPassRenderSystem;

        public LightPassRenderSystem LightPassRenderSystem;

        private SkyBoxRenderSystem _skyBoxRenderSystem;

        public DeferredRenderSystem(
                        CameraBuffer cameraBuffer,
                        WorldBuilder worldBuilder
                        )
        {
        
            _camera = cameraBuffer;

            MaterialPassRenderSystem = new MaterialPassRenderSystem( cameraBuffer, worldBuilder);
            LightPassRenderSystem = new LightPassRenderSystem(worldBuilder);
            _skyBoxRenderSystem = new SkyBoxRenderSystem(cameraBuffer);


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
            _skyBoxRenderSystem.Draw();

            


            LightPassRenderSystem.Draw(gameTime);

        }
    }
}