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

        private DX11Params _dx11Params;

        private DeferredRenderSystem _deferredRenderSystem;
        private UIRenderSystem _uiRenderSystem;

        private TextureRenderSystem _textureRenderer;
        private SkyBoxRenderSystem _skyBoxRenderSystem;

        public FullPassRenderer(DX11Params dX11Params, WorldBuilder worldBuilder, GBuffer gBuffer, CameraBuffer cameraBuffer, AssetLoader assetLoader)
        {
            _dx11Params = dX11Params;
            _deferredRenderSystem = new DeferredRenderSystem(dX11Params, cameraBuffer, gBuffer, worldBuilder, assetLoader);
            _uiRenderSystem = new UIRenderSystem(dX11Params, worldBuilder, assetLoader);
            _textureRenderer = new TextureRenderSystem(dX11Params, cameraBuffer, assetLoader);
            _skyBoxRenderSystem = new SkyBoxRenderSystem(dX11Params, cameraBuffer, assetLoader);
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
            _dx11Params.SwapChain.Present(1, PresentFlags.None);
        }
    }
}
