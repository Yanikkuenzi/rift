using System;
using System.Collections.Generic;
using Vortice.Direct3D11;

public class ConstantBufferRegistry
{
    private readonly Dictionary<string, IConstantBuffer> _buffers = new();

    public void Add<T>(string key, ConstantBuffer<T> buffer) where T : unmanaged
    {
        if (_buffers.ContainsKey(key))
                throw new InvalidOperationException($"A buffer is already registered with key '{key}'.");

        _buffers[key] = buffer;
    }

    public ConstantBuffer<T> Get<T>(string key) where T : unmanaged
    {
        if (_buffers.TryGetValue(key, out var buffer))
            {
                if (buffer is ConstantBuffer<T> typedBuffer)
                    return typedBuffer;
                else
                    throw new InvalidCastException($"Buffer with key '{key}' is not of type '{typeof(T).Name}'.");
            }

        throw new KeyNotFoundException($"No buffer registered with key '{key}'.");
    }
    public bool Contains(string key) => _buffers.ContainsKey(key);

    public void Remove(string key)
    {
        if (_buffers.TryGetValue(key, out var buffer))
        {
            if (buffer is IDisposable disposable)
                disposable.Dispose();
        }

        _buffers.Remove(key);
    }

    public void Clear()
    {
        foreach (var buffer in _buffers.Values)
        {
            if (buffer is IDisposable disposable)
                disposable.Dispose();
        }
        _buffers.Clear();
    }


     public void VSSetConstantBuffer( ID3D11DeviceContext context, string key, uint slot)
        {
            if (_buffers.TryGetValue(key, out var buffer))
                buffer.VSSetConstantBuffer(context, slot);
            else
                throw new Exception($"Buffer not found: {key}");
        }

        public void PSSetConstantBuffer( ID3D11DeviceContext context, string key, uint slot)
        {
            if (_buffers.TryGetValue(key, out var buffer))
                buffer.PSSetConstantBuffer(context, slot);
            else
                throw new Exception($"Buffer not found: {key}");
        }

        public void CSSetConstantBuffer( ID3D11DeviceContext context, string key, uint slot)
        {
            if (_buffers.TryGetValue(key, out var buffer))
                buffer.CSSetConstantBuffer(context, slot);
            else
                throw new Exception($"Buffer not found: {key}");
        }
}
