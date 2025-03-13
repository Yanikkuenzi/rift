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

        public FullPassRenderer(DX11Params dX11Params, ShaderLoader shaderLoader, WorldBuilder worldBuilder, GBuffer gBuffer, CameraBuffer cameraBuffer)
        {
            _dx11Params = dX11Params;
            _deferredRenderSystem = new DeferredRenderSystem(dX11Params, cameraBuffer, gBuffer, shaderLoader, worldBuilder);
            _uiRenderSystem = new UIRenderSystem(dX11Params, shaderLoader);
        }

        public void Update(GameTime gameTime)
        {
            _uiRenderSystem.Update(gameTime);
        }
        public void Draw(GameTime gameTime)
        {
            _deferredRenderSystem.Draw(gameTime);
            _uiRenderSystem.Draw();
            _dx11Params.SwapChain.Present(1, PresentFlags.None);
        }
    }
}
