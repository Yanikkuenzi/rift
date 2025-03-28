using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Systems.DeferredRenderSystem;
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

        public FullPassRenderer( WorldBuilder worldBuilder, CameraBuffer cameraBuffer)
        {
            _deferredRenderSystem = new DeferredRenderSystem(cameraBuffer, worldBuilder);
            _uiRenderSystem = new UIRenderSystem(worldBuilder);
            _textureRenderer = new TextureRenderSystem(cameraBuffer);
            _skyBoxRenderSystem = new SkyBoxRenderSystem(cameraBuffer);
        }

        public void Update(GameTime gameTime)
        {
            _uiRenderSystem.Update(gameTime);
        }
        public void Draw(GameTime gameTime)
        {
        
            _deferredRenderSystem.Draw(gameTime);
            _uiRenderSystem.Draw(gameTime); 
            // _textureRenderer.Draw();
            // _skyBoxRenderSystem.Draw();
            DX11Params.Singleton.SwapChain.Present(1, PresentFlags.None);
        }
    }
}
