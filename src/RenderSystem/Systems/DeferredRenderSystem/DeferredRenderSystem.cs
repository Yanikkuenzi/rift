
using System;
using System.IO;
using Microsoft.Xna.Framework;

using Vortice.Direct3D11;
using Color4 = Vortice.Mathematics.Color4;

using PrimitiveTopology = Vortice.Direct3D.PrimitiveTopology;

using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Rift.Loaders;

using Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass;
using Rift.RenderSystem.Systems.DeferredRenderSystem.MaterialPass;
using Rift.Config;
using System.Numerics;
using Vector3 = System.Numerics.Vector3;
using Vector4 = System.Numerics.Vector4;
using DefaultEcs.System;
using DefaultEcs;
using Vortice.DXGI;
namespace Rift.RenderSystem.Systems.DeferredRenderSystem
{
    public class DeferredRenderSystem : ISystem<GameTime>
    {

        private readonly CameraBuffer _camera;

        public MaterialPassRenderSystem MaterialPassRenderSystem;

        public LightPassRenderSystem LightPassRenderSystem;

        private SkyBoxRenderSystem _skyBoxRenderSystem;

        private ShadowMapComputeSystem _shadowMapComputeSystem;

        private Vector3 _lightPosition = new Vector3(-2, 4, -1); // Initial position
        private Vector3 _lightTarget = new Vector3(0, 0, 0);
        private Vector3 _lightUp = System.Numerics.Vector3.UnitY;
        private Matrix4x4 LightModelViewMatrix;
        private Matrix4x4 LightProjectionMatrix;
        private Matrix4x4 LightViewMatrix;

        private float orthoSize = 10f;
        private float nearPlane = 1.0f;
        private float farPlane = 7.5f;

        ISystem<GameTime> _cameraUpdateSystem;

        ISystem<GameTime> _lightUpdateSystem;

        ISystem<GameTime> _deferredRenderSystem;

        public bool IsEnabled { get; set; } = true;

        public DeferredRenderSystem(
                        CameraBuffer cameraBuffer,
                        World world
                        )
        {

            _camera = cameraBuffer;

            MaterialPassRenderSystem = new MaterialPassRenderSystem(world);
            LightPassRenderSystem = new LightPassRenderSystem(world);
            _skyBoxRenderSystem = new SkyBoxRenderSystem();
            _shadowMapComputeSystem = new ShadowMapComputeSystem(world);

            CreateDirectionalLightMatrix();
            InitializeLightSourceBuffer();
            CreateMultiPassRenderTargets();

            _lightUpdateSystem = new ActionSystem<GameTime>(UpdateLightBuffer);
            _cameraUpdateSystem = new ActionSystem<GameTime>(UpdateCameraBuffer);

            _deferredRenderSystem = new SequentialSystem<GameTime>(
                _cameraUpdateSystem,
                MaterialPassRenderSystem.MaterialPassDrawSystem,
                _lightUpdateSystem,
                _skyBoxRenderSystem,

                LightPassRenderSystem.LightPassSystem
            //_atmosphericEffectRenderSystem

            );

            // DebugScreen.Singleton.Register("LightPosition", () => _lightPosition, v => _lightPosition = v);
            // DebugScreen.Singleton.Register("LightTarget", () => _lightTarget, v => _lightTarget = v);
            // DebugScreen.Singleton.Register("LightUp", () => _lightUp, v => _lightUp = v);
            // DebugScreen.Singleton.Register("orthoSize", () => orthoSize, v => orthoSize = v);
            // DebugScreen.Singleton.Register("nearPlane", () => nearPlane, v => nearPlane = v);
            // DebugScreen.Singleton.Register("farPlane", () => farPlane, v => farPlane = v);
        }
        public void UpdateCameraBuffer(GameTime gameTime)
        {
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            _camera.UpdateCameraBuffer(gameTime, context);
        }

        public void UpdateLightBuffer(GameTime gameTime)
        {
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            CreateDirectionalLightMatrix();
            BufferManager.Singleton.UpdateConstantBuffer(context, "ShadowLightPosition", new Vector4(_lightPosition, GameConfig.Graphics.shadowMapResolution));
            BufferManager.Singleton.UpdateConstantBuffer(context, "LightModelViewMatrix", LightModelViewMatrix);
        }

        public void CreateDirectionalLightMatrix()
        {
            // Setup the view matrix from light's perspective
            LightViewMatrix = Matrix4x4.CreateLookAt(
                _lightPosition,
                _lightTarget,
                _lightUp
            );


            LightProjectionMatrix = Matrix4x4.CreateOrthographicOffCenter(
                -orthoSize, orthoSize,
                -orthoSize, orthoSize,
                nearPlane, farPlane
            );

            LightModelViewMatrix = Matrix4x4.Transpose(LightViewMatrix * LightProjectionMatrix);

        }

        private void InitializeLightSourceBuffer()
        {
            BufferDescription BufferDesc = new BufferDescription
            {
                Usage = ResourceUsage.Dynamic,
                BindFlags = BindFlags.ConstantBuffer,
                CPUAccessFlags = CpuAccessFlags.Write,
                MiscFlags = ResourceOptionFlags.None,
                StructureByteStride = 0
            };
            ID3D11Device device = DX11Params.Singleton.Device;
            BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "LightModelViewMatrix", BufferDesc);
            BufferManager.Singleton.createConstantBuffer<Vector4>(device, "ShadowLightPosition", BufferDesc);

        }

        private void CreateMultiPassRenderTargets()
        {
            int width = (int)DX11Params.Singleton.Width;
            int height = (int)DX11Params.Singleton.Height;

            RenderTargetManager.Singleton.CreateRenderTarget("baseEffects",
                width, height, Format.R16G16B16A16_Float);

            RenderTargetManager.Singleton.CreateRenderTarget("bloomEffectsPass",
                width / 4, height / 4, Format.R16G16B16A16_Float);

            RenderTargetManager.Singleton.CreateRenderTarget("postProcessing",
                width, height, Format.R16G16B16A16_Float);
        }

        public void Dispose()
        {
            return;
        }

        public void Update(GameTime state)
        {
            if (!IsEnabled)
                return;


            _deferredRenderSystem.Update(state);
        }
    }
}