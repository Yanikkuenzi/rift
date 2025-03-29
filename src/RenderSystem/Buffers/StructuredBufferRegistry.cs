using System;
using System.Collections.Generic;
using Vortice.Direct3D11;

namespace Rift.RenderSystem.Buffers
{
    public  class StructuredBufferRegistry
    {
        private  readonly Dictionary<string, IStructuredBuffer> _buffers = new();

        public  void Add<T>(string key, StructuredBuffer<T> buffer)
        {
            if (_buffers.ContainsKey(key))
                throw new InvalidOperationException($"A buffer is already registered with key '{key}'.");

            _buffers[key] = buffer;
        }

        public  StructuredBuffer<T> Get<T>(string key)
        {
            if (_buffers.TryGetValue(key, out var buffer))
            {
                if (buffer is StructuredBuffer<T> typedBuffer)
                    return typedBuffer;
                else
                    throw new InvalidCastException($"Buffer with key '{key}' is not of type '{typeof(T).Name}'.");
            }

            throw new KeyNotFoundException($"No buffer registered with key '{key}'.");
        }
        public bool Contains(string key) => _buffers.ContainsKey(key);

        public  void Remove(string key)
        {
            if (_buffers.TryGetValue(key, out var buffer) && buffer is IDisposable disposable)
            {
                disposable.Dispose();
            }

            _buffers.Remove(key);
        }

        public  void Clear()
        {
            foreach (var buffer in _buffers.Values)
            {
                if (buffer is IDisposable disposable)
                    disposable.Dispose();
            }

            _buffers.Clear();
        }

        public void VSSetShaderResource( ID3D11DeviceContext context, string key, uint slot)
        {
            if (_buffers.TryGetValue(key, out var buffer))
                buffer.VSSetShaderResource(context, slot);
            else
                throw new Exception($"Buffer not found: {key}");
        }

        public void PSSetShaderResource( ID3D11DeviceContext context, string key, uint slot)
        {
            if (_buffers.TryGetValue(key, out var buffer))
                buffer.PSSetShaderResource(context, slot);
            else
                throw new Exception($"Buffer not found: {key}");
        }

        public void CSSetShaderResource( ID3D11DeviceContext context, string key, uint slot)
        {
            if (_buffers.TryGetValue(key, out var buffer))
                buffer.CSSetShaderResource(context, slot);
            else
                throw new Exception($"Buffer not found: {key}");
        }
    }
}
