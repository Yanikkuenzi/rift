using Microsoft.Xna.Framework.Input;
using System;
using System.Numerics;
using Vortice.Direct3D11;

namespace Rift.RenderSystem.Buffers
{
    public class CameraBuffer : IDisposable
    {
        private Matrix4x4 _worldMatrix;
        private Matrix4x4 _viewMatrix;
        private Matrix4x4 _projectionMatrix;
        private Vector3 _cameraPosition = new Vector3(5, 5, 5); // Initial position
        private Vector3 _cameraTarget = new Vector3(0, 0, 0);   // Looking at origin
        private Vector3 _cameraUp = Vector3.UnitY;              // Up direction
        private float _cameraSpeed = 10.0f;                      // Movement speed

        
        public ID3D11Buffer ConstantBuffer { get; private set; }

        public CameraBuffer(ID3D11Device device, float aspectRatio)
        {
            InitializeConstantBuffer(device);
            InitializeCameraMatrices(aspectRatio);
        }

        public Matrix4x4 WorldViewProjectionMatrix()
        {
            return Matrix4x4.Transpose(_worldMatrix * _viewMatrix * _projectionMatrix);
        }
        public void UpdateCameraBuffer(ID3D11DeviceContext context)
        {
            Matrix4x4 wvpMatrix = Matrix4x4.Transpose(_worldMatrix * _viewMatrix * _projectionMatrix);
            context.UpdateSubresource(wvpMatrix, ConstantBuffer);
        }

        private void InitializeConstantBuffer(ID3D11Device device)
        {
            var bufferDesc = new BufferDescription
            {
                ByteWidth = 64,  // 4x4 Matrix (16 floats) * 4 bytes per float = 64 bytes
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.ConstantBuffer,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = ResourceOptionFlags.None
            };

            ConstantBuffer = device.CreateBuffer(bufferDesc);
        }

        public void UpdateCamera(float deltaTime)
        {
            var keyboardState = Keyboard.GetState();

            // Compute movement direction in XZ plane
            //Vector3 forward = Vector3.Normalize(new Vector3(_cameraTarget.X - _cameraPosition.X, 0, _cameraTarget.Z - _cameraPosition.Z));
            //Vector3 right = Vector3.Normalize(Vector3.Cross(forward, _cameraUp)); // Perpendicular right vector
            Vector3 forward = new Vector3(1, 0, 0);
            Vector3 right = new Vector3(0, 0, 1);
            // WASD movement
            if (keyboardState.IsKeyDown(Keys.S))
                _cameraPosition += forward * _cameraSpeed * deltaTime;
                _cameraTarget += forward * _cameraSpeed * deltaTime;
            if (keyboardState.IsKeyDown(Keys.W))
                _cameraPosition -= forward * _cameraSpeed * deltaTime;
                _cameraTarget -= forward * _cameraSpeed * deltaTime;
            if (keyboardState.IsKeyDown(Keys.D))
                _cameraPosition -= right * _cameraSpeed * deltaTime;
                _cameraTarget -= right * _cameraSpeed * deltaTime;

            if (keyboardState.IsKeyDown(Keys.A))
                _cameraPosition += right * _cameraSpeed * deltaTime;
                _cameraTarget += right * _cameraSpeed * deltaTime;
            // Recalculate the view matrix
            _viewMatrix = Matrix4x4.CreateLookAt(_cameraPosition, _cameraTarget, _cameraUp);
        }

        //private void InitializeCameraMatrices(float aspectRatio)
        //{
        //    _worldMatrix = Matrix4x4.Identity;
        //    _viewMatrix = Matrix4x4.CreateLookAt(new Vector3(5, 5, 5), new Vector3(0, 0, 0), new Vector3(0, 1, 0));
        //    _projectionMatrix = Matrix4x4.CreatePerspectiveFieldOfView((float)Math.PI / 4.0f, aspectRatio, 0.1f, 100f);
        //}
        private void InitializeCameraMatrices(float aspectRatio)
        {
            _worldMatrix = Matrix4x4.Identity;

            // Define the camera position & target
            _viewMatrix = Matrix4x4.CreateLookAt(
                new Vector3(5, 5, 5), // Position (e.g., above looking down)
                new Vector3(0, 0, 0),  // Target (looking at origin)
                new Vector3(0, 1, 0)  // Up direction
            );

            // Define the orthographic projection parameters
            float orthoWidth = 10.0f;  // Width of the visible area
            float orthoHeight = orthoWidth / aspectRatio; // Maintain aspect ratio
            float nearClip = 0.1f;
            float farClip = 100f;

            _projectionMatrix = Matrix4x4.CreateOrthographic(orthoWidth, orthoHeight, nearClip, farClip);
        }

        public void Dispose()
        {
            ConstantBuffer?.Dispose();
        }
    }
}
