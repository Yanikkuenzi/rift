using System;
using System.Collections.Generic;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework.Graphics;
using Rift.Components.Render;
using Rift.Config;
using Rift.Loaders;
using Rift.RenderSystem.Utils;
using SharpDX.MediaFoundation;
using SharpDX.XAudio2;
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

    public void PSSetTextureArray(ID3D11DeviceContext context, uint slot) => TextureLoader.Singleton.PSSetTextureArray(context, slot);
    public void VSSetTextureArray(ID3D11DeviceContext context, uint slot) => TextureLoader.Singleton.VSSetTextureArray(context, slot);
    public int GetTextureArrayIndex(string key) => TextureLoader.Singleton.GetTextureArrayIndex(key);
    public int GetSpriteSheetArrayIndex(string key) => TextureLoader.Singleton.GetSpriteSheetArrayIndex(key);
    public Vector2 GetSpriteSheetUVScale(string key) => TextureLoader.Singleton.GetSpriteSheetUVScale(key);
    public ID3D11ShaderResourceView GetSpriteSheetSRV(string key) => TextureLoader.Singleton.GetSpriteSheetSRV(key);
    public Vector2 GetSpriteSheetPixelSize(string key) => TextureLoader.Singleton.GetSpriteSheetPixelSize(key);
    public void VSSetSpriteSheetArray(ID3D11DeviceContext context, uint slot) => TextureLoader.Singleton.VSSetSpriteSheetArray(context, slot);
    public void PSSetSpriteSheetArray(ID3D11DeviceContext context, uint slot) => TextureLoader.Singleton.PSSetSpriteSheetArray(context,slot);
    public void VSSetSpriteSheetDataBuffer(ID3D11DeviceContext context, uint slot) => TextureLoader.Singleton.VSSetSpriteSheetDataBuffer(context, slot);
    public void PSSetSpriteSheetDataBuffer(ID3D11DeviceContext context, uint slot) => TextureLoader.Singleton.PSSetSpriteSheetDataBuffer(context, slot);
    public Vector2 GetSpriteSheetArrayUVScale(string key) => TextureLoader.Singleton.GetSpriteSheetArrayUVScale(key);
    public IntPtr GetImGuiPointer(string key) => TextureLoader.Singleton.GetImGuiPointer(key);

    public ID3D11Buffer GetVertexBuffer(string key) => ModelLoader.Singleton.GetVertexBuffer(key);
    public ID3D11Buffer GetIndexBuffer(string key) => ModelLoader.Singleton.GetIndexBuffer(key);
    public uint GetIndexCount(string key) => ModelLoader.Singleton.GetIndexCount(key);
    public uint GetVertexCount(string key) => ModelLoader.Singleton.GetVertexCount(key);

    public int[] GetFaceIndices(string key) => ModelLoader.Singleton.GetFaceIndices(key);
    public Vector3[] GetVertices(string key) => ModelLoader.Singleton.GetVertices(key);

    public static string GetSceneAnimationKey(string sceneKey, int animationIndex) => ModelLoader.GetSceneAnimationKey(sceneKey, animationIndex);
    public static string GetSceneMeshKey(string sceneKey, int meshIndex) => ModelLoader.GetSceneMeshKey(sceneKey, meshIndex);
    public AnimationInstance CreateAnimationInstance(string sceneKey, int animationIndex) => ModelLoader.Singleton.CreateAnimationInstance(sceneKey, animationIndex);
    
    public (double, double) GetAnimationTickData(string sceneKey, int animationIndex) => ModelLoader.Singleton.GetAnimationTickData(sceneKey, animationIndex);
    
    public void SetVertexBuffer(ID3D11DeviceContext context, string key, uint slot) => ModelLoader.Singleton.SetVertexBuffer(context, key, slot);
    public void SetIndexBuffer(ID3D11DeviceContext context, string key, uint offset = 0) => ModelLoader.Singleton.SetIndexBuffer(context, key, offset);
    public void SetBoneWeightVertexBuffer(ID3D11DeviceContext context, string key, uint slot) => ModelLoader.Singleton.SetBoneWeightVertexBuffer(context, key, slot);
    public List<(string, double, double, AnimationInstance)> CreateAnimationInstances (string key) => ModelLoader.Singleton.CreateAnimationInstances(key);

    public ID3D11ShaderResourceView GetMaterialBuffer() => MaterialLoader.Singleton.GetMaterialBuffer();
    public int GetMaterialIndex(string key) => MaterialLoader.Singleton.GetMaterialIndex(key);
    public void AddMaterial(string key, MaterialData data) => MaterialLoader.Singleton.AddMaterial(key,data);


    public void VSSetCubeMap(ID3D11DeviceContext context, string key, uint slot) => CubeMapLoader.Singleton.VSSetCubeMap(context, key, slot);
    public void PSSetCubeMap(ID3D11DeviceContext context, string key, uint slot) => CubeMapLoader.Singleton.PSSetCubeMap(context, key, slot);
    public void CSSetCubeMap(ID3D11DeviceContext context, string key, uint slot) => CubeMapLoader.Singleton.CSSetCubeMap(context, key, slot);

    public void VSSetIrradianceMap(ID3D11DeviceContext context, string key, uint slot) => CubeMapLoader.Singleton.VSSetIrradianceMap(context, key, slot);
    public void PSSetIrradianceMap(ID3D11DeviceContext context, string key, uint slot) => CubeMapLoader.Singleton.PSSetIrradianceMap(context, key, slot);
    public void CSSetIrradianceMap(ID3D11DeviceContext context, string key, uint slot) => CubeMapLoader.Singleton.CSSetIrradianceMap(context, key, slot);

    public void VSSetPreFilteredEnvMap(ID3D11DeviceContext context, string key,  uint slot) => CubeMapLoader.Singleton.VSSetPreFilteredEnvMap(context, key, slot);
    public void PSSetPreFilteredEnvMap(ID3D11DeviceContext context, string key,  uint slot) => CubeMapLoader.Singleton.PSSetPreFilteredEnvMap(context, key, slot);
    public void CSSetPreFilteredEnvMap(ID3D11DeviceContext context, string key,  uint slot) => CubeMapLoader.Singleton.CSSetPreFilteredEnvMap(context, key, slot);

    public void VSSetBRDFLUT(ID3D11DeviceContext context, uint slot) => CubeMapLoader.Singleton.VSSetBRDFLUT(context, slot);
    public void PSSetBRDFLUT(ID3D11DeviceContext context, uint slot) => CubeMapLoader.Singleton.PSSetBRDFLUT(context, slot);
    public void CSSetBRDFLUT(ID3D11DeviceContext context, uint slot) => CubeMapLoader.Singleton.CSSetBRDFLUT(context, slot);

}