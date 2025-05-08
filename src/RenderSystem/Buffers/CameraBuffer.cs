using Microsoft.Xna.Framework.Input;
using Rift.RenderSystem.Utils;
using System;
using System.Numerics;
using System.Runtime.InteropServices;
using Vortice.Direct3D11;

namespace Rift.RenderSystem.Buffers
{
    public class CameraBuffer
    {

        public static CameraBuffer Singleton { get; private set; } = new CameraBuffer(null, 1.0f);
        public static void Initialize(ID3D11Device device, float aspectRatio)
        {
            if (Singleton == null)
            {
                Singleton = new CameraBuffer(device, aspectRatio);
            }
            else
            {
                Singleton._aspectRatio = aspectRatio;
                Singleton.InitializeCameraMatrices(aspectRatio);
            }
        }

        public Matrix4x4 WorldMatrix { get; private set; } = Matrix4x4.Identity;
        public Matrix4x4 ViewMatrix { get; private set; }
        public Matrix4x4 ProjectionMatrix { get; private set; }
        public Matrix4x4 ViewProjectionMatrix => ViewMatrix * ProjectionMatrix;
        public Matrix4x4 CameraWorldMatrix { get; private set; }

        public Vector3 CameraPosition { get; private set; } = new Vector3(30, 50, 0); // Initial position
        private Vector3 _cameraTarget = new Vector3(0, 0, 0);
        private Vector3 _cameraUp = Vector3.UnitY;
        private float _cameraSpeed = 10.0f;

        private float _aspectRatio;
        public CameraBuffer(ID3D11Device device, float aspectRatio)
        {
            _aspectRatio = aspectRatio;
            InitializeConstantBuffer(device);
            InitializeCameraMatrices(aspectRatio);

            // DebugScreen.Singleton.Register("Camera Position", () => CameraPosition, v => CameraPosition = v);
            // DebugScreen.Singleton.Register("Camera Target", () => _cameraTarget, v => _cameraTarget = v);
            // DebugScreen.Singleton.Register("Camera Up", () => _cameraUp, v => _cameraUp = v);
        }

        private void InitializeCameraMatrices(float aspectRatio)
        {
            ViewMatrix = Matrix4x4.CreateLookAt(CameraPosition, _cameraTarget, _cameraUp);
            Matrix4x4.Invert(ViewMatrix, out var camWorld);
            CameraWorldMatrix = camWorld;

            ProjectionMatrix = Matrix4x4.CreatePerspectiveFieldOfView(
                (float)Math.PI / 4.0f,
                DX11Params.Singleton.AspectRatio,
                               0.1f,
                100f
            );

            WorldMatrix = Matrix4x4.Identity;

            UpdateCameraBuffer(DX11Params.Singleton.Context);
        }

        public void UpdateCameraBuffer(ID3D11DeviceContext context)
        {

            ViewMatrix = Matrix4x4.CreateLookAt(CameraPosition, _cameraTarget, _cameraUp);
            Matrix4x4.Invert(ViewMatrix, out var camWorld);
            CameraWorldMatrix = camWorld;

            ProjectionMatrix = Matrix4x4.CreatePerspectiveFieldOfView(
                (float)Math.PI / 4.0f,
                DX11Params.Singleton.AspectRatio,
                0.1f,
                100f
            );


            Matrix4x4 viewProjection = Matrix4x4.Transpose(ViewMatrix * ProjectionMatrix);
            Matrix4x4 cameraWorld = Matrix4x4.Transpose(CameraWorldMatrix);

            BufferManager.Singleton.UpdateConstantBuffer(context, "cameraProjection", viewProjection);
            BufferManager.Singleton.UpdateConstantBuffer(context, "cameraWorld", cameraWorld);
            BufferManager.Singleton.UpdateConstantBuffer(context, "cameraPosition", new Vector4(CameraPosition, 0));
        }

        private void InitializeConstantBuffer(ID3D11Device device)
        {
            var bufferDesc = new BufferDescription
            {
                Usage = ResourceUsage.Dynamic,
                BindFlags = BindFlags.ConstantBuffer,
                CPUAccessFlags = CpuAccessFlags.Write,
                MiscFlags = ResourceOptionFlags.None,
                StructureByteStride = 0
            };

            BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "cameraProjection", bufferDesc);
            BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "cameraWorld", bufferDesc);
            BufferManager.Singleton.createConstantBuffer<Vector4>(device, "cameraPosition", bufferDesc); // bytewidth must be aligned
        }
    }
}
