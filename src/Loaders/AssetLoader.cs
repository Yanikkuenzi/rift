using System;
using System.Numerics;
using Rift.Config;
using Rift.Loaders;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D11;

namespace Rift.Loaders;

public class AssetLoader{

    private static AssetLoader _instance;

    public static AssetLoader Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("AssetLoader not Initialized");
            }
            return _instance;
        }
    }

    private AssetLoader(){

    }

    public static void Initialize(){
        if (_instance != null){
            throw new InvalidOperationException("AssetLoader Is already Initialized");
        }
        _instance = new AssetLoader();
        _instance.InitalizeInternal();
    }

    private void InitalizeInternal(){
    }




    public ID3D11VertexShader GetVertexShader(string key) => ShaderLoader.Singleton.GetVertexShader(key);
    public ID3D11InputLayout GetInputLayout(string key) => ShaderLoader.Singleton.GetInputLayout(key);
    public ID3D11PixelShader GetPixelShader(string key) => ShaderLoader.Singleton.GetPixelShader(key);
    public ID3D11ComputeShader GetComputeShader(string key) => ShaderLoader.Singleton.GetComputeShader(key);
    public InputElementDescription[] GetInputLayoutDescription(string key) => ShaderLoader.Singleton.GetInputLayoutDescription(key);
    public byte[] GetVertexShaderBytecode(string key) => ShaderLoader.Singleton.GetVertexShaderBytecode(key);
    public byte[] GetPixelShaderBytecode(string key) => ShaderLoader.Singleton.GetPixelShaderBytecode(key);
    public byte[] GetComputeShaderByteCode(string key) => ShaderLoader.Singleton.GetComputeShaderByteCode(key);

    public ID3D11ShaderResourceView GetTextureShaderResourceView(string key) => TextureLoader.Singleton.GetTextureShaderResourceView(key);

    public ID3D11Buffer GetVertexBuffer(string key) => ModelLoader.Singleton.GetVertexBuffer(key);
    public ID3D11Buffer GetIndexBuffer(string key) => ModelLoader.Singleton.GetIndexBuffer(key);
    public uint GetIndexCount(string key) => ModelLoader.Singleton.GetIndexCount(key);
    public int[] GetFaceIndices(string key) => ModelLoader.Singleton.GetFaceIndices(key);
    public Vector3[] GetVertices(string key) => ModelLoader.Singleton.GetVertices(key);

    public ID3D11ShaderResourceView GetMaterialBuffer() => MaterialLoader.Singleton.GetMaterialBuffer();
    public int GetMaterialIndex(string key) => MaterialLoader.Singleton.GetMaterialIndex(key);
}