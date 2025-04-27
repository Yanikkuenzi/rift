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

        private List<ID3D11Buffer> VertexPositions;
        private List<ID3D11Buffer> VertexNormals;
        private List<ID3D11Buffer> VertexTexCoords;
        private List<ID3D11Buffer> VertexWeights;
        private Dictionary<string, myScene> Scenes;


    #endregion


    #region newtonsoft classes

    #endregion

    private void ProcessModel(AssimpContext importer, ModelEntry model){
        string modelPath = "";

        PostProcessSteps postProcessSteps = ParsePostProcessSteps(model.PostProcess);

        aiScene scene = importer.ImportFile(modelPath, postProcessSteps);

        ProcessScene(scene);
    }
    private void ProcessScene(aiScene scene){
        foreach(aiMesh mesh in scene.Meshes){
            ProcessMesh(scene, mesh);
        }

    }
    private void ProcessMesh(aiScene scene, aiMesh mesh){

        AlignedVector3[] Positions;
        AlignedVector3[] Normals;
        AlignedVector3[] TexCoords;


        AlignedVector3[] alignedPositions = [.. mesh.Vertices.Select(v => new AlignedVector3(v))];
        AlignedVector3[] alignedNormals = [.. mesh.Normals.Select(v => new AlignedVector3(v))];
        AlignedVector3[] alignedTexCoords = [.. mesh.TextureCoordinateChannels[0].Select(v => new AlignedVector3(v))];
    }

    

    private ID3D11Buffer CreateVertexBuffer<T>(ID3D11Device device, ref T[] vertices) where T : unmanaged
    {
        if (vertices == null || vertices.Length == 0)
            throw new ArgumentException("Vertex buffer cannot be null or empty.");

        return device.CreateBuffer(vertices, BindFlags.VertexBuffer, ResourceUsage.Immutable);
    }


    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private struct AlignedVector3
    {
        public Vector3 Value;
        private float Padding; // To align to 16 bytes

        public AlignedVector3(Vector3 value)
        {
            Value = value;
            Padding = 0f; // Not used, but required for alignment
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private struct AlignedVector6
    {
        public Vector3 Value1;
        private float Padding1; // To align to 16 bytes

        public Vector3 Value2;
        private float Padding2; // To align to 16 bytes

        public AlignedVector6(Vector3 value1, Vector3 value2)
        {
            Value1 = value1;
            Padding1 = 0f; // Not used, but required for alignment
            Value2 = value2;
            Padding2 = 0f;
        }
    }

private VertexBoneData[] GetVertexBoneData(aiMesh mesh, Dictionary<string, int> boneNameToIndex)
{
    var vertexCount = mesh.VertexCount;
    var boneData = new VertexBoneData[vertexCount];

    // Temp lists to build influence list per vertex
    var vertexInfluences = new List<(int boneIndex, float weight)>[vertexCount];
    for (int i = 0; i < vertexCount; i++)
        vertexInfluences[i] = new();

    // Build per-vertex influence list
    for (int boneIdx = 0; boneIdx < mesh.BoneCount; boneIdx++)
    {
        var bone = mesh.Bones[boneIdx];
        if (!boneNameToIndex.TryGetValue(bone.Name, out int index))
        {
            throw new Exception($"Bone '{bone.Name}' not found in global bone index map.");
        }

        foreach (var vw in bone.VertexWeights)
        {
            vertexInfluences[vw.VertexID].Add((index, vw.Weight));
        }
    }

    // Finalize and clamp to 4 influences
    for (int i = 0; i < vertexCount; i++)
    {
        var influences = vertexInfluences[i];

        // Sort by weight descending
        influences.Sort((a, b) => b.weight.CompareTo(a.weight));

        // Pad to 4 entries
        while (influences.Count < 4)
            influences.Add((0, 0f));

        // Truncate if more than 4 (optionally normalize)
        if (influences.Count > 4)
        {
            influences = influences.Take(4).ToList();
            float totalWeight = influences.Sum(x => x.weight);
            if (totalWeight > 0)
                influences = influences.Select(x => (x.boneIndex, x.weight / totalWeight)).ToList();
        }

        boneData[i] = new VertexBoneData
        {
            Indices = new Int4(influences[0].boneIndex, influences[1].boneIndex, influences[2].boneIndex, influences[3].boneIndex),
            Weights = new Vector4(influences[0].weight, influences[1].weight, influences[2].weight, influences[3].weight)
        };
    }

    return boneData;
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

