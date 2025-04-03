using Microsoft.Xna.Framework.Input;
using System;
using System.Numerics;
using System.Runtime.InteropServices;
using Vortice.Direct3D11;

namespace Rift.RenderSystem.Buffers
{
    public class CameraBuffer : IDisposable
    {
        public Matrix4x4 _worldMatrix;
        public Matrix4x4 _viewMatrix;
        public Matrix4x4 _projectionMatrix;
        public Vector3 _cameraPosition = new Vector3(5, 5, 5); // Initial position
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
            UpdateCameraBuffer(context, wvpMatrix);
            // context.UpdateSubresource(wvpMatrix, ConstantBuffer);
        }

        private void InitializeConstantBuffer(ID3D11Device device)
        {
            BufferDescription bufferDesc = new BufferDescription
            {
                Usage = ResourceUsage.Dynamic,                
                BindFlags = BindFlags.ConstantBuffer,         
                CPUAccessFlags = CpuAccessFlags.Write,        
                MiscFlags = ResourceOptionFlags.None,
                ByteWidth = (uint) Marshal.SizeOf<Matrix4x4>(), 
                StructureByteStride = 0
            };

            ConstantBuffer = device.CreateBuffer(bufferDesc);
        }


        private void InitializeCameraMatrices(float aspectRatio)
        {
            _worldMatrix = Matrix4x4.Identity;
            _viewMatrix = Matrix4x4.CreateLookAt(new Vector3(10, 10, 10f), new Vector3(0, 0, 0), new Vector3(0, 1, 0));
            _projectionMatrix = Matrix4x4.CreatePerspectiveFieldOfView((float)Math.PI / 4.0f, aspectRatio, 0.1f, 100f);
        }

        public unsafe void UpdateCameraBuffer(ID3D11DeviceContext context, Matrix4x4 offset)
        {
            // Map the constant buffer for writing
            MappedSubresource mapped = context.Map(ConstantBuffer, 0, MapMode.WriteDiscard, MapFlags.None);

            // Copy data to the mapped memory
            Buffer.MemoryCopy(&offset, mapped.DataPointer.ToPointer(), sizeof(Matrix4x4), sizeof(Matrix4x4));

            // Unmap when done
            context.Unmap(ConstantBuffer, 0);
        }

        //         private void InitializeCameraMatrices(float aspectRatio)
        // {

        //         _worldMatrix = Matrix4x4.CreateScale(7f) * Matrix4x4.CreateRotationY(-1.5708f) * Matrix4x4.CreateTranslation(new Vector3(0, 0, 0));
        //         _worldMatrix = Matrix4x4.Identity;



        //     // Set up an orthographic projection to cover the full screen
        //     _projectionMatrix =  Matrix4x4.Identity;

        //     // No camera movement needed, just use an identity view matrix
        //     _viewMatrix = Matrix4x4.Identity;
        // }

        // private void InitializeCameraMatrices(float aspectRatio)
        // {
        //     _worldMatrix = Matrix4x4.Identity;

        //     // Define the camera position & target
        //     _viewMatrix = Matrix4x4.CreateLookAt(
        //         new Vector3(5, 5, 5), // Position (e.g., above looking down)
        //         new Vector3(0, 0, 0),  // Target (looking at origin)
        //         new Vector3(0, 1, 0)  // Up direction
        //     );

        //     // Define the orthographic projection parameters
        //     float orthoWidth = 10.0f;  // Width of the visible area
        //     float orthoHeight = orthoWidth / aspectRatio; // Maintain aspect ratio
        //     float nearClip = 0.1f;
        //     float farClip = 100f;

        //     _projectionMatrix = Matrix4x4.CreateOrthographic(orthoWidth, orthoHeight, nearClip, farClip);
        // }

        public void Dispose()
        {
            ConstantBuffer?.Dispose();
        }
    }
}
