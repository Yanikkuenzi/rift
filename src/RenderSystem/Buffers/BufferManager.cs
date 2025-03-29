using System;
using System.DirectoryServices;
using Rift.RenderSystem.Buffers;
using Vortice.Direct3D11;

public class BufferManager {

    public static BufferManager _instance; 

    public static BufferManager Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("DebugScreen not Initialized");
            }
            return _instance;
        }
    }

    public static void Initialize(){
        if (_instance != null){
            throw new InvalidOperationException("AssetLoader Is already Initialized");
        }
        _instance = new BufferManager();
        _instance.InitalizeInternal();
    }
    private void InitalizeInternal(){
    }

    private BufferManager(){
        _constantBuffers = new ConstantBufferRegistry();
        _structuredBuffers = new StructuredBufferRegistry();
    }

    private ConstantBufferRegistry _constantBuffers;

    private StructuredBufferRegistry _structuredBuffers;

    public void createConstantBuffer<T>(ID3D11Device device, string key, BufferDescription bufferDescrption)  where T : unmanaged{
        if (!bufferDescrption.BindFlags.HasFlag(BindFlags.ConstantBuffer)){
            throw new System.Exception("Must be a Constant Buffer");
        }
        var temp = new ConstantBuffer<T>(device, bufferDescrption);

        _constantBuffers.Add(key, temp);
        
    }

    public void createStructuredBuffer<T>(ID3D11Device device, string key, BufferDescription bufferDescrption, ShaderResourceViewDescription shaderResourceViewDescription, uint count) where T : unmanaged {
        bool isStructuredBuffer = bufferDescrption.MiscFlags.HasFlag(ResourceOptionFlags.BufferStructured) && bufferDescrption.BindFlags.HasFlag(BindFlags.ShaderResource);
        
        if (!isStructuredBuffer){
            throw new System.Exception("Must be a Structured Buffer");
        }
        var temp = new StructuredBuffer<T>(device, bufferDescrption, shaderResourceViewDescription, count);

        _structuredBuffers.Add(key, temp);
    }

    public void removeConstantBuffer(string key){
        _constantBuffers.Remove(key);
    }

    public void removeStructuredBuffer(string key){
        _structuredBuffers.Remove(key);
    }

    public void UpdateConstantBuffer<T>(ID3D11DeviceContext context, string key, in T value) where T : unmanaged {
        ConstantBuffer<T> constantBuffer = _constantBuffers.Get<T>(key);
        constantBuffer.Update(context, value);
    }

    public void UpdateStructuredBuffer<T>(ID3D11DeviceContext context, string key, in T[] value) where T : unmanaged {
        StructuredBuffer<T> structuredBuffer = _structuredBuffers.Get<T>(key);
        structuredBuffer.Update(context, value);
    }

    public void VSSetStructuredBuffer(ID3D11DeviceContext context, string key, uint slot) => _structuredBuffers.VSSetShaderResource(context, key, slot);
    public void PSSetStructuredBuffer(ID3D11DeviceContext context, string key, uint slot) => _structuredBuffers.PSSetShaderResource(context, key, slot);
    public void CSSetStructuredBuffer(ID3D11DeviceContext context, string key, uint slot) => _structuredBuffers.CSSetShaderResource(context, key, slot);

    public void VSSetConstantBuffer(ID3D11DeviceContext context, string key, uint slot) => _constantBuffers.VSSetConstantBuffer(context, key, slot);
    public void PSSetConstantBuffer(ID3D11DeviceContext context, string key, uint slot) => _constantBuffers.PSSetConstantBuffer(context, key, slot);
    public void CSSetConstantBuffer(ID3D11DeviceContext context, string key, uint slot) => _constantBuffers.CSSetConstantBuffer(context, key, slot);


    // Vertex and Index Buffers

    // vertex buffer input layouts

    // animation data buffers (structured + vertex)

    /// Functions

    // to set buffers

    // to update buffers

    // to create buffers

    // to delete buffers

    // presets 
    
}