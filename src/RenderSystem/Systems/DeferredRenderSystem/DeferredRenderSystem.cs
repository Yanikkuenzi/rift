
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
using Rift.Config;
using System.Numerics;
using Vector3 = System.Numerics.Vector3;
using Vector4 = System.Numerics.Vector4;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem
{
    public class DeferredRenderSystem : IDisposable
    {

        private readonly CameraBuffer _camera;



        public MaterialPassRenderSystem MaterialPassRenderSystem;

        public LightPassRenderSystem LightPassRenderSystem;

        private SkyBoxRenderSystem _skyBoxRenderSystem;

        private ShadowMapComputeSystem _shadowMapComputeSystem;

        private Vector3 _lightPosition= new Vector3(-2, 4, -1); // Initial position
        private Vector3 _lightTarget = new Vector3(0, 0, 0);
        private Vector3 _lightUp = System.Numerics.Vector3.UnitY;
        private Matrix4x4 LightModelViewMatrix;
        private Matrix4x4 LightProjectionMatrix;
        private Matrix4x4 LightViewMatrix;

        private float orthoSize = 10f;
        private float nearPlane = 1.0f;
        private float farPlane = 7.5f;
        public DeferredRenderSystem(
                        CameraBuffer cameraBuffer,
                        WorldBuilder worldBuilder
                        )
        {
        
            _camera = cameraBuffer;

            MaterialPassRenderSystem = new MaterialPassRenderSystem( cameraBuffer, worldBuilder);
            LightPassRenderSystem = new LightPassRenderSystem(worldBuilder);
            _skyBoxRenderSystem = new SkyBoxRenderSystem(cameraBuffer);
            _shadowMapComputeSystem = new ShadowMapComputeSystem();
            worldBuilder.AddSystem(_shadowMapComputeSystem);
            CreateDirectionalLightMatrix();
            InitializeLightSourceBuffer();

            DebugScreen.Singleton.Register("LightPosition", () => _lightPosition, v => _lightPosition = v);
            DebugScreen.Singleton.Register("LightTarget", () => _lightTarget, v => _lightTarget = v);
            DebugScreen.Singleton.Register("LightUp", () => _lightUp, v => _lightUp = v);
            DebugScreen.Singleton.Register("orthoSize", () => orthoSize, v => orthoSize = v);
            DebugScreen.Singleton.Register("nearPlane", () => nearPlane, v => nearPlane = v);
            DebugScreen.Singleton.Register("farPlane", () => farPlane, v => farPlane = v);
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
            CreateDirectionalLightMatrix();
            BufferManager.Singleton.UpdateConstantBuffer(context, "LightModelViewMatrix",LightModelViewMatrix);

            _shadowMapComputeSystem.Draw(gameTime);

            if (GameConfig.Graphics.skyBoxEnabled){
                _skyBoxRenderSystem.Draw();
            }

            RenderTargetManager.Singleton.ClearRenderTargets(context, new [] {"lightIndirect", "lightDirect"},  new Color4(0,0,0,0));
            CreateDirectionalLightMatrix();

            BufferManager.Singleton.UpdateConstantBuffer(context, "ShadowLightPosition", new Vector4(_lightPosition, GameConfig.Graphics.shadowMapResolution));
            BufferManager.Singleton.UpdateConstantBuffer(context, "LightModelViewMatrix",LightModelViewMatrix);
            LightPassRenderSystem.Draw(gameTime);

        }

        public void CreateDirectionalLightMatrix()
        {
            // Setup the view matrix from light's perspective
            LightViewMatrix = Matrix4x4.CreateLookAt(
                _lightPosition,
                _lightTarget,
                _lightUp
            );

            // Setup orthographic projection (sunlight style)
       
        LightProjectionMatrix = Matrix4x4.CreateOrthographicOffCenter(
            -orthoSize, orthoSize,
            -orthoSize, orthoSize,
            nearPlane, farPlane
        );

            // var lightProj = Matrix4x4.CreatePerspectiveFieldOfView(
            //     (float)(Math.PI/ 180.0f * orthoSize),
            //     1,
                
            //     (float) Math.Max(nearPlane,0.001),
            //     (float) Math.Max(farPlane, Math.Max(nearPlane,0.001))


            // );

            // LightModelViewMatrix = Matrix4x4.Transpose(lightView * lightProj);
            LightModelViewMatrix = Matrix4x4.Transpose(LightViewMatrix * LightProjectionMatrix );

        }

        private void InitializeLightSourceBuffer(){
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
    }
}