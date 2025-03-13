using Rift.RenderSystem.Utils;
using SharpGen.Runtime;
using System;
using System.Runtime.InteropServices;
using Vortice.Direct3D11;

namespace Rift.RenderSystem.Buffers
{
    class StructuredBuffer<T> : IDisposable
    {

        private ID3D11Buffer _buffer;
        private ID3D11ShaderResourceView _bufferShaderResourceView;
        private DX11Params _dx11Params;
        private uint _elemSize;     // The size in bytes of each element (of type T) in the buffer
        private uint _elemCount;    // The number of elements of type T in the buffer
        private uint _bufferSize;   // The total size in bytes of the buffer

        
        public StructuredBuffer(
            BufferDescription bufferDescription, 
            ShaderResourceViewDescription shaderResourceViewDescription,
            DX11Params dX11Params, 
            uint count
            ){

            _dx11Params = dX11Params;
            _elemSize = (uint)Marshal.SizeOf<T>();
            _elemCount = count;
            _bufferSize = _elemSize * _elemCount;

            bufferDescription.ByteWidth = _bufferSize;
            bufferDescription.StructureByteStride = _elemSize;
            shaderResourceViewDescription.Buffer.NumElements = count;
            _buffer = _dx11Params.Device.CreateBuffer(bufferDescription);
            _bufferShaderResourceView = _dx11Params.Device.CreateShaderResourceView( _buffer, shaderResourceViewDescription);
        }

        public void UpdateBuffer(T[] elements)
        {
            if (elements.Length == 0) return;

            // **Map the buffer for writing**
            MappedSubresource mappedResource = _dx11Params.Context.Map(_buffer, 0, MapMode.WriteDiscard, MapFlags.None);
            unsafe
            {
                fixed (T* pData = elements)
                {
                    System.Buffer.MemoryCopy(pData, mappedResource.DataPointer.ToPointer(),
                                    elements.Length * _elemSize, elements.Length * _elemSize);
                }
            }
            _dx11Params.Context.Unmap(_buffer, 0);
        }

        public void VSSetShaderResource(uint slot) => _dx11Params.Context.VSSetShaderResource(slot, _bufferShaderResourceView);
        public void PSSetShaderResource(uint slot) => _dx11Params.Context.PSSetShaderResource(slot, _bufferShaderResourceView);
        public void CSSetShaderResource(uint slot) => _dx11Params.Context.CSSetShaderResource(slot, _bufferShaderResourceView);
        public ID3D11ShaderResourceView GetShaderResourceView() => _bufferShaderResourceView;

        public void Dispose()
        {
            _buffer?.Dispose();
            _bufferShaderResourceView?.Dispose();
        }
    }
}
