using Rift.Components;
using System.Numerics;
using Vortice.Direct3D11;
using System;

namespace Rift.Entities;

class Camera : IDisposable {
    private readonly ProjectionComponent _projectionComponent;
    private Matrix4x4 _worldMatrix => _projectionComponent.WorldMatrix;
    private Matrix4x4 _projectionMatrix => _projectionComponent.ProjectionMatrix;
    private Matrix4x4 _viewMatrix => _projectionComponent.ViewMatrix;
    public Vector3 Position => _projectionComponent.Position;

    public ID3D11Buffer ConstantBuffer { get; private set; }

    public Camera(ID3D11Device device, ProjectionComponent projectionComponent){
        _projectionComponent = projectionComponent;
        InitializeConstantBuffer(device);
    }

    public void UpdateCameraBuffer(ID3D11DeviceContext context)
    {
        _projectionComponent.Update();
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

    public void Dispose()
    {
        ConstantBuffer?.Dispose();
    }

}