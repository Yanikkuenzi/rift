using Assimp;
using Newtonsoft.Json;
using Rift.RenderSystem.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using Vortice.Direct3D11;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Rift.Config;
using System.Linq;
using Assimp.Configs;
using Rift.Components.Render;
using System.Runtime.InteropServices;
using System.Threading;
using Vortice.Mathematics;

using aiMesh = Assimp.Mesh;
using aiScene = Assimp.Scene;
namespace Rift.Loaders;
  
  
public class ModelLoaderNew
{
    private static ModelLoaderNew _instance;
    public static ModelLoaderNew Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("ModelLoaderNew not Initialized");
            }
            return _instance;
        }
    }

    private ModelLoaderNew(){
        _rootDirectory = GameConfig.AssetDirectory;
    }

    public static void Initialize(){
        if (_instance != null){
            throw new InvalidOperationException("ModelLoaderNew Is already Initialized");
        }
        _instance = new ModelLoaderNew();
        _instance.InitalizeInternal();

    }

    private void InitalizeInternal(){
    }

    #region fileds
        private string _rootDirectory;
        private Dictionary<string, SceneNode> Scenes;


    #endregion


    #region newtonsoft classes

    #endregion




    

    private ID3D11Buffer CreateVertexBuffer<T>(ID3D11Device device, ref T[] vertices) where T : unmanaged
    {
        if (vertices == null || vertices.Length == 0)
            throw new ArgumentException("Vertex buffer cannot be null or empty.");

        return device.CreateBuffer(vertices, BindFlags.VertexBuffer, ResourceUsage.Immutable);
    }




    private ID3D11Buffer CreateIndexBuffer(ID3D11Device device, ref uint[] indices){
        return null;
    }

    private static PostProcessSteps ParsePostProcessSteps(List<string> steps)
    {
        if (steps == null) return PostProcessSteps.None;

        PostProcessSteps flags = PostProcessSteps.None;

        foreach (string step in steps)
        {
            if (Enum.TryParse(step, out PostProcessSteps parsedStep))
            {
                flags |= parsedStep; // Bitwise OR to combine flags
            }
            else
            {
                Logger.Bruce("AssetLoader").Warning($"Unknown PostProcessStep '{step}'");
            }
        }

        return flags;
    }




    private struct myScene{
        List<myMesh> meshes;
    }

    private struct myMesh{
        int vertexIndex; 
        int indexCount;
        int boneIndex;
        int animationIndex;
        int materialIndex;

    }

    private class ModelEntry{
        public string Key { get; set; }
        public string Path { get; set; }
        public string FileName { get; set; }
        public List<string> PostProcess { get; set; }
    }

}

