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
        public Matrix4x4 WorldMatrix { get; private set; } = Matrix4x4.Identity;
        public Matrix4x4 ViewMatrix { get; private set; }
        public Matrix4x4 ProjectionMatrix { get; private set; }
        public Matrix4x4 ViewProjectionMatrix => ViewMatrix * ProjectionMatrix;
        public Matrix4x4 CameraWorldMatrix { get; private set; }

        public Vector3 CameraPosition { get; private set; } = new Vector3(10, 10, 0.001f); // Initial position
        private Vector3 _cameraTarget = new Vector3(0, 0, 0);
        private Vector3 _cameraUp = Vector3.UnitY;
        private float _cameraSpeed = 10.0f;

        public CameraBuffer(ID3D11Device device, float aspectRatio)
        {
            InitializeConstantBuffer(device);
            InitializeCameraMatrices(aspectRatio);
        }

        private void InitializeCameraMatrices(float aspectRatio)
        {
            ViewMatrix = Matrix4x4.CreateLookAt(CameraPosition, _cameraTarget, _cameraUp);
            Matrix4x4.Invert(ViewMatrix, out var camWorld);
            CameraWorldMatrix = camWorld;

            ProjectionMatrix = Matrix4x4.CreatePerspectiveFieldOfView(
                (float)Math.PI / 4.0f,
                aspectRatio,
                0.1f,
                100f
            );

            WorldMatrix = Matrix4x4.Identity;

            UpdateCameraBuffer(DX11Params.Singleton.Context);
        }

        public void UpdateCameraBuffer(ID3D11DeviceContext context)
        {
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
