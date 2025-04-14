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
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;
using Vector3 = System.Numerics.Vector3;

namespace Rift.RenderSystem
{
    class FullPassRenderer
    {



        private DeferredRenderSystem _deferredRenderSystem;
        private UIRenderSystem _uiRenderSystem;

        private TextureRenderSystem _textureRenderer;

        private StatusBarRenderSystem _statusBarRenderSystem;

        private DebugRenderSystem _debugRenderSystem;

        public FullPassRenderer( WorldBuilder worldBuilder, CameraBuffer cameraBuffer)
        {
            _deferredRenderSystem = new DeferredRenderSystem(cameraBuffer, worldBuilder);
            _uiRenderSystem = new UIRenderSystem(worldBuilder);
            _textureRenderer = new TextureRenderSystem(cameraBuffer);
            _statusBarRenderSystem = new StatusBarRenderSystem(cameraBuffer);
            _debugRenderSystem = new DebugRenderSystem();
            worldBuilder.AddSystem(_statusBarRenderSystem);
            CreateBuffers();
        }

        public void Update(GameTime gameTime)
        {
            _uiRenderSystem.Update(gameTime);
        }
        public void Draw(GameTime gameTime)
        {
            BeginDraw();


            _deferredRenderSystem.Draw(gameTime);
            // _textureRenderer.Draw();

            //_statusBarRenderSystem.Draw(gameTime);

        //    _debugRenderSystem.Draw(gameTime);
           _uiRenderSystem.Draw(gameTime); 

            DX11Params.Singleton.SwapChain.Present(1, PresentFlags.None);
        }

        private void BeginDraw(){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            context.ClearRenderTargetView(DX11Params.Singleton.BackBufferRTV, new Color4(0.0f, 0, 0, 0.0f));
            RenderTargetManager.Singleton.gBuffer.ClearRenderTargets(context, new Color4(0.0f, 0.0f, 0.0f, 0.0f));
            RenderTargetManager.Singleton.gBuffer.ClearDepthStencil(context);

            float width = DX11Params.Singleton.Width;
            float height = DX11Params.Singleton.Height;
            context.RSSetViewport(0, 0, width,height, 0.0f, 1.0f);


            // Matrix4x4 rotation = Matrix4x4.CreateRotationX(-3.14159f);
            Matrix4x4 rotation = Matrix4x4.Identity;
            Matrix4x4 rotationTransposed = rotation;
            Matrix4x4 rotPadded = new Matrix4x4(
                rotationTransposed.M11, rotationTransposed.M12, rotationTransposed.M13, 0.0f,
                rotationTransposed.M21, rotationTransposed.M22, rotationTransposed.M23, 0.0f,
                rotationTransposed.M31, rotationTransposed.M32, rotationTransposed.M33, 0.0f,
                0.0f,       0.0f,       0.0f,       0.0f
            );
            Matrix4x4 world = Matrix4x4.Transpose(Matrix4x4.CreateScale(30f) * rotation * Matrix4x4.CreateTranslation(Vector3.Zero));
            BufferManager.Singleton.UpdateConstantBuffer(context, "SkyboxWorld", world);
            BufferManager.Singleton.UpdateConstantBuffer(context, "SkyboxIBLRot",Matrix4x4.Transpose(rotPadded));
        }   


        private void CreateBuffers()
        {
        var bufferDesc = new BufferDescription
        {
            Usage = ResourceUsage.Dynamic,
            BindFlags = BindFlags.ConstantBuffer,
            CPUAccessFlags = CpuAccessFlags.Write,
            MiscFlags = ResourceOptionFlags.None
        };
        ID3D11Device device = DX11Params.Singleton.Device;
        BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "SkyboxWorld", bufferDesc);
        BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "SkyboxIBLRot", bufferDesc);

    }
    }
}
