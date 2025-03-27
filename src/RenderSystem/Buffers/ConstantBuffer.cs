using Rift.RenderSystem.Utils;
using SharpGen.Runtime;
using System;
using System.Runtime.InteropServices;
using Vortice.Direct3D11;

namespace Rift.RenderSystem.Buffers
{
class ConstantBuffer<T> : IDisposable where T : unmanaged
    {

        private ID3D11Buffer _buffer;
        private uint _bufferSize;     // The size in bytes of each element (of type T) in the buffer

        
        public ConstantBuffer(
            ID3D11Device device,
            BufferDescription bufferDescription
            ){

            _bufferSize = (uint)Marshal.SizeOf<T>();

            bufferDescription.ByteWidth = _bufferSize;
            _buffer = device.CreateBuffer(bufferDescription);
        }

        public void UpdateBuffer(ID3D11DeviceContext context, T data){
            context.UpdateSubresource(data, _buffer);
        }


        public void VSSetConstantBuffer(ID3D11DeviceContext context, uint slot) => context.VSSetConstantBuffer(slot, _buffer);
        public void PSSetConstantBuffer(ID3D11DeviceContext context, uint slot) => context.VSSetConstantBuffer(slot, _buffer);
        public void CSSetConstantBuffer(ID3D11DeviceContext context, uint slot) => context.VSSetConstantBuffer(slot, _buffer);

        public void Dispose()
        {
            _buffer?.Dispose();
        }
    }
}
