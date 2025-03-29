using Rift.RenderSystem.Utils;
using SharpGen.Runtime;
using System;
using System.Runtime.InteropServices;
using Vortice.Direct3D11;

namespace Rift.RenderSystem.Buffers
{
    public interface IStructuredBuffer
    {
        void VSSetShaderResource(ID3D11DeviceContext context, uint slot);
        void PSSetShaderResource(ID3D11DeviceContext context, uint slot);
        void CSSetShaderResource(ID3D11DeviceContext context, uint slot);
    }

    public class StructuredBuffer<T> : IDisposable,  IStructuredBuffer
    {

        private ID3D11Buffer _buffer;
        private ID3D11ShaderResourceView _bufferShaderResourceView;
        private uint _elemSize;     // The size in bytes of each element (of type T) in the buffer
        private uint _elemCount;    // The number of elements of type T in the buffer
        private uint _bufferSize;   // The total size in bytes of the buffer

        
        public StructuredBuffer(
            ID3D11Device device,
            BufferDescription bufferDescription, 
            ShaderResourceViewDescription shaderResourceViewDescription,
            uint count
            ){

            _elemSize = (uint)Marshal.SizeOf<T>();
            _elemCount = count;
            _bufferSize = _elemSize * _elemCount;

            bufferDescription.ByteWidth = _bufferSize;
            bufferDescription.StructureByteStride = _elemSize;
            shaderResourceViewDescription.Buffer.NumElements = count;
            _buffer = device.CreateBuffer(bufferDescription);
            _bufferShaderResourceView = device.CreateShaderResourceView( _buffer, shaderResourceViewDescription);
        }


        public void Update(ID3D11DeviceContext context, T[] elements)
        {
            if (elements.Length == 0) return;

            // **Map the buffer for writing**
            MappedSubresource mappedResource = context.Map(_buffer, 0, MapMode.WriteDiscard, MapFlags.None);
            unsafe
            {
                fixed (T* pData = elements)
                {
                    System.Buffer.MemoryCopy(pData, mappedResource.DataPointer.ToPointer(),
                                    elements.Length * _elemSize, elements.Length * _elemSize);
                }
            }
            context.Unmap(_buffer, 0);
        }

        public void VSSetShaderResource(ID3D11DeviceContext context, uint slot) => context.VSSetShaderResource(slot, _bufferShaderResourceView);
        public void PSSetShaderResource(ID3D11DeviceContext context, uint slot) => context.PSSetShaderResource(slot, _bufferShaderResourceView);
        public void CSSetShaderResource(ID3D11DeviceContext context, uint slot) => context.CSSetShaderResource(slot, _bufferShaderResourceView);
        public ID3D11ShaderResourceView GetShaderResourceView() => _bufferShaderResourceView;

        public void Dispose()
        {
            _buffer?.Dispose();
            _bufferShaderResourceView?.Dispose();
        }

       
    }
}
