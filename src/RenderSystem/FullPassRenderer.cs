using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Systems;
using Rift.RenderSystem.Systems.DeferredRenderSystem;
using Rift.RenderSystem.Systems.DeferredRenderSystem.MaterialPass;
using Rift.RenderSystem.Systems.UI;
using Rift.RenderSystem.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vortice.DXGI;

namespace Rift.RenderSystem
{
    class FullPassRenderer
    {



        private DeferredRenderSystem _deferredRenderSystem;
        private UIRenderSystem _uiRenderSystem;

        private TextureRenderSystem _textureRenderer;
        private SkyBoxRenderSystem _skyBoxRenderSystem;

        private StatusBarRenderSystem _statusBarRenderSystem;

        private DebugRenderSystem _debugRenderSystem;

        public FullPassRenderer( WorldBuilder worldBuilder, CameraBuffer cameraBuffer)
        {
            _deferredRenderSystem = new DeferredRenderSystem(cameraBuffer, worldBuilder);
            _uiRenderSystem = new UIRenderSystem(worldBuilder);
            _textureRenderer = new TextureRenderSystem(cameraBuffer);
            _skyBoxRenderSystem = new SkyBoxRenderSystem(cameraBuffer);
            _statusBarRenderSystem = new StatusBarRenderSystem(cameraBuffer);
            _debugRenderSystem = new DebugRenderSystem();
            worldBuilder.AddSystem(_statusBarRenderSystem);
        }

        public void Update(GameTime gameTime)
        {
            _uiRenderSystem.Update(gameTime);
        }
        public void Draw(GameTime gameTime)
        {
        
            _deferredRenderSystem.Draw(gameTime);
            // _textureRenderer.Draw();
            // _skyBoxRenderSystem.Draw();

            _statusBarRenderSystem.Draw(gameTime);

            // _debugRenderSystem.Draw(gameTime);
            _uiRenderSystem.Draw(gameTime); 

            DX11Params.Singleton.SwapChain.Present(1, PresentFlags.None);
        }
    }
}
