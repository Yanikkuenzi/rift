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





    public void SetInputLayout(ID3D11DeviceContext context, string key) => ShaderLoader.Singleton.SetInputLayout(context, key);

    public void SetComputeShader(ID3D11DeviceContext context, string key) => ShaderLoader.Singleton.SetComputeShader(context, key);

    public void SetVertexShader(ID3D11DeviceContext context, string key) => ShaderLoader.Singleton.SetVertexShader(context, key);

    public void SetPixelShader(ID3D11DeviceContext context, string key) => ShaderLoader.Singleton.SetPixelShader(context, key);

    public void CompileAndReloadPixelShader(string key) => ShaderLoader.Singleton.CompileAndReloadPixelShader(key);

    public void CompileAndReloadVertexShader(string key) => ShaderLoader.Singleton.CompileAndReloadVertexShader(key);
    public ID3D11ShaderResourceView GetTextureShaderResourceView(string key) => TextureLoader.Singleton.GetTextureShaderResourceView(key);

    public bool GetImGuiTextureFromPointer(IntPtr ptr, out ID3D11ShaderResourceView value) => TextureLoader.Singleton.GetImGuiTextureFromPointer(ptr, out value);
    public IntPtr GetImGuiPointer(string key) => TextureLoader.Singleton.GetImGuiPointer(key);

    public ID3D11Buffer GetVertexBuffer(string key) => ModelLoader.Singleton.GetVertexBuffer(key);
    public ID3D11Buffer GetIndexBuffer(string key) => ModelLoader.Singleton.GetIndexBuffer(key);
    public uint GetIndexCount(string key) => ModelLoader.Singleton.GetIndexCount(key);
    public int[] GetFaceIndices(string key) => ModelLoader.Singleton.GetFaceIndices(key);
    public Vector3[] GetVertices(string key) => ModelLoader.Singleton.GetVertices(key);

    public ID3D11ShaderResourceView GetMaterialBuffer() => MaterialLoader.Singleton.GetMaterialBuffer();
    public int GetMaterialIndex(string key) => MaterialLoader.Singleton.GetMaterialIndex(key);


}