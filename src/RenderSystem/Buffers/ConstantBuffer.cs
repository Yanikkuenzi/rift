using System;
using System.Runtime.InteropServices;
using Vortice.Direct3D11;
using Vortice.Mathematics;


public interface IConstantBuffer
{
    void VSSetConstantBuffer(ID3D11DeviceContext context, uint slot);
    void PSSetConstantBuffer(ID3D11DeviceContext context, uint slot);
    void CSSetConstantBuffer(ID3D11DeviceContext context, uint slot);
}

public class ConstantBuffer<T> : IDisposable, IConstantBuffer where T : unmanaged
{
    private readonly ResourceUsage _usage;

    private ID3D11Buffer _buffer;


    public ConstantBuffer(ID3D11Device device, BufferDescription bufferDescription){
        _usage = bufferDescription.Usage;
        bufferDescription.ByteWidth = (uint) Marshal.SizeOf<T>();

        int size = Marshal.SizeOf<T>();
        int alignedSize = ((size + 15) / 16) * 16;
        bufferDescription.ByteWidth = (uint)alignedSize;

        _buffer = device.CreateBuffer(bufferDescription);
    }
    
    public unsafe void Update(ID3D11DeviceContext context, in T data)
    {
        if (_usage == ResourceUsage.Dynamic)
        {
            var mapped = context.Map(_buffer, 0, MapMode.WriteDiscard, MapFlags.None);
            Marshal.StructureToPtr(data, mapped.DataPointer, false);
            context.Unmap(_buffer, 0);
        }
        else if (_usage == ResourceUsage.Default )
        {
            context.UpdateSubresource(data, _buffer);
        }
        else
        {
            throw new InvalidOperationException("Unsupported buffer usage for constant buffer updates.");
        }
    }

    public void VSSetConstantBuffer(ID3D11DeviceContext context, uint slot) => context.VSSetConstantBuffer(slot, _buffer);
    public void PSSetConstantBuffer(ID3D11DeviceContext context, uint slot) => context.PSSetConstantBuffer(slot, _buffer);
    public void CSSetConstantBuffer(ID3D11DeviceContext context, uint slot) => context.CSSetConstantBuffer(slot, _buffer);

    public void Dispose()
    {
        _buffer?.Dispose();
    }
}
