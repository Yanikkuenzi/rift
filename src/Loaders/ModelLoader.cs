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

namespace Rift.Loaders
{
    
    public static class AssimpInspector
{
    public static void DumpSceneInfo(Scene scene)
    {
        if (scene == null)
        {
            Console.WriteLine("No scene loaded.");
            return;
        }

        Console.WriteLine("==== Scene Info ====");
        Console.WriteLine($"Meshes: {scene.MeshCount}");
        Console.WriteLine($"Animations: {scene.AnimationCount}");

        Console.WriteLine("\n== Animations ==");
        for (int i = 0; i < scene.Animations.Count; i++)
        {
            var anim = scene.Animations[i];
            Console.WriteLine($"Animation {i}: {anim.Name}, Duration: {anim.DurationInTicks}, TicksPerSecond: {anim.TicksPerSecond}");
            foreach (var channel in anim.NodeAnimationChannels)
            {
                Console.WriteLine($"  - Affects Node: {channel.NodeName} | PosKeys: {channel.PositionKeyCount}, RotKeys: {channel.RotationKeyCount}, ScaleKeys: {channel.ScalingKeyCount}");
            }
        }

        Console.WriteLine("\n== Node Tree ==");
        TraverseNode(scene.RootNode, scene, 0);
    }

    private static void TraverseNode(Node node, Scene scene, int depth)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine($"{indent}Node: {node.Name} - Meshes: {node.MeshCount}");

        foreach (int meshIndex in node.MeshIndices)
        {
            var mesh = scene.Meshes[meshIndex];
            Console.WriteLine($"{indent}  - Mesh[{meshIndex}]: {mesh.Name}, Vertices: {mesh.VertexCount}");
        }

        // Find matching animation channels
        foreach (var anim in scene.Animations)
        {
            foreach (var channel in anim.NodeAnimationChannels)
            {
                if (channel.NodeName == node.Name)
                {
                    Console.WriteLine($"{indent}  - Affected by Animation: {anim.Name}");
                }
            }
        }

        foreach (var child in node.Children)
        {
            TraverseNode(child, scene, depth + 1);
        }
    }
}
    public class ModelLoader
    {
        private static ModelLoader _instance;
        public static ModelLoader Singleton{
            get{
                if (_instance == null){
                    throw new System.Exception("ModelLoader not Initialized");
                }
                return _instance;
            }
        }

        private ModelLoader(){
            _device = DX11Params.Singleton.Device;
            _rootDirectory = GameConfig.AssetDirectory;
        }

        public static void Initialize(){
            if (_instance != null){
                throw new InvalidOperationException("ModelLoader Is already Initialized");
            }
            _instance = new ModelLoader();
            _instance.InitalizeInternal();

        }

         private void InitalizeInternal(){
            LoadModelsFromConfig();
        }


        private readonly ID3D11Device _device;
        private readonly Dictionary<string, Mesh> _models = new Dictionary<string, Mesh>();

        private readonly Dictionary<string, ID3D11Buffer> _vertexBuffers = new Dictionary<string, ID3D11Buffer>();
        private readonly Dictionary<string, ID3D11Buffer> _indexBuffers = new Dictionary<string, ID3D11Buffer>();
        private readonly Dictionary<string, uint> _indexCounts = new Dictionary<string, uint>();

        private readonly Dictionary<string, Vector3[]> _meshVertices = new Dictionary<string, Vector3[]>();
        private readonly Dictionary<string, int[]> _meshIndices = new Dictionary<string,int[]>();

        private string _rootDirectory;

        private void LoadModelsFromConfig()
        {
            string configFile = Path.Combine(_rootDirectory, "Assets", "Configs", "Models.json");
            if (!File.Exists(configFile))
                throw new FileNotFoundException($"Model config file not found: {configFile}");

            string json = File.ReadAllText(configFile);
            var config = JsonConvert.DeserializeObject<ModelConfig>(json);

            AssimpContext importer = new AssimpContext();

            foreach (var model in config.Models)
            {
                string modelPath = Path.Combine(_rootDirectory, "Assets", "Models", model.Path);
                if (!File.Exists(modelPath))
                    throw new FileNotFoundException($"Model file not found: {modelPath}");

                if (!model.Animation){
                    AddModel(importer, modelPath, model);
                }else{
                    ProcessAnimatedModel(importer, modelPath, model);
                }


               
            }
        }

        private void ProcessAnimatedModel(AssimpContext importer, string modelPath, ModelEntry model){
            try {
                  var scene = importer.ImportFile(modelPath,
                PostProcessSteps.Triangulate | PostProcessSteps.JoinIdenticalVertices |
                PostProcessSteps.GenerateNormals | PostProcessSteps.FlipWindingOrder | PostProcessSteps.CalculateTangentSpace);

                var mesh = scene.Meshes[0];
                AssimpInspector.DumpSceneInfo(scene);



                Logger.Yanik("Animation").Information($"loaded model {model.Key}");

            }  catch (Exception ex)
            {
                Logger.Yanik("AssetLoader").Error($"Failed to load model '{model.Key}': {ex.Message}");
            }
        }

       

        private void AddModel(AssimpContext importer, string modelPath, ModelEntry model ){
            try
                {
                    PostProcessSteps ppostPostProcessFlags = ParsePostProcessSteps(model.PostProcess);

                    Logger.Yanik("AssetLoader").Information($"Loading model '{model.Key}' from '{modelPath}'");
                    var scene = importer.ImportFile(modelPath,
                          PostProcessSteps.Triangulate | PostProcessSteps.JoinIdenticalVertices |
                          PostProcessSteps.GenerateNormals | PostProcessSteps.FlipWindingOrder | PostProcessSteps.CalculateTangentSpace);

                    Mesh mesh = scene.Meshes[0];

                    VertexData[] vertices = GetVertexData(mesh);
                    
                    uint [] indices = mesh.GetUnsignedIndices().ToArray();
                    uint indexCount = (uint) indices.Length;

                    _vertexBuffers[model.Key] = _device.CreateBuffer(vertices, BindFlags.VertexBuffer, ResourceUsage.Default);
                    _indexBuffers[model.Key] = _device.CreateBuffer(indices, BindFlags.IndexBuffer, ResourceUsage.Default);
                    _indexCounts[model.Key] = indexCount;


                    List<int> indexList = new List<int>();

                    foreach (var face in mesh.Faces){
                        indexList.Add(face.Indices[0]);
                        indexList.Add(face.Indices[1]);
                        indexList.Add(face.Indices[2]);
                    }

                    _meshVertices[model.Key] = mesh.Vertices.ToArray();
                    _meshIndices[model.Key] = indexList.ToArray();

                    _models[model.Key] = mesh;

                    Logger.Yanik("AssetLoader").Information($"Model '{model.Key}' loaded successfully.");
                }
                catch (Exception ex)
                {
                    Logger.Yanik("AssetLoader").Error($"Failed to load model '{model.Key}': {ex.Message}");
                }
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
                    Logger.Yanik("AssetLoader").Warning($"Unknown PostProcessStep '{step}'");
                }
            }

            return flags;
        }



        private static VertexData[] GetVertexData(Mesh mesh, int TexCoordIndex = 0)
        {
            int vertexCount = mesh.VertexCount;
            bool hasTangents = mesh.HasTangentBasis;
            bool hasNormals = mesh.HasNormals;
            bool hasTexCoords = mesh.HasTextureCoords(TexCoordIndex);

            var vertexData = new VertexData[vertexCount];

            // Get references to Assimp data only if they exist (avoids repeated indexing)
            var tangents = hasTangents ? mesh.Tangents.ToArray() : null;
            var bitangents = hasTangents ? mesh.BiTangents.ToArray() : null;
            var normals = hasNormals ? mesh.Normals.ToArray() : null;
            var texCoords = hasTexCoords ? mesh.TextureCoordinateChannels[TexCoordIndex].ToArray() : null;
            var vertices = mesh.Vertices.ToArray(); // Always required

            // Process in a single pass
            for (int i = 0; i < vertexCount; i++)
            {
                ref VertexData data = ref vertexData[i]; // Use ref to avoid extra copies

                data.Vertex = vertices[i];

                if (hasNormals) data.Normal = normals[i];
                if (hasTexCoords) data.TexCoords = texCoords[i];
                if (hasTangents)
                {
                    data.Tangent = tangents[i];
                    data.BiTangent = bitangents[i];
                }
            }

            return vertexData;
        }


       
        public ID3D11Buffer GetVertexBuffer(string key){
            
            if (!_vertexBuffers.TryGetValue(key, out ID3D11Buffer buffer)){
                Logger.Yanik("AssetLoader").Error($"Vertex buffer key '{key}' not found.");
                throw new KeyNotFoundException($"Vertex buffer key '{key}' not found.");
            }

            return buffer;
        }

        public ID3D11Buffer GetIndexBuffer(string key){
            
            if (!_indexBuffers.TryGetValue(key, out ID3D11Buffer buffer)){
                Logger.Yanik("AssetLoader").Error($"Index buffer key '{key}' not found.");
                throw new KeyNotFoundException($"Index buffer key '{key}' not found.");
            }
                

            return buffer;
        }

        public uint GetIndexCount(string key){
             
            if (!_indexCounts.TryGetValue(key, out uint count)){
                Logger.Yanik("AssetLoader").Error($"Model key '{key}' not found.");
                throw new KeyNotFoundException($"Model key '{key}' not found.");

            }
            

            return count;
        }

        public int[] GetFaceIndices(string key){
            
            if (!_meshIndices.TryGetValue(key, out int[] indices)){
                Logger.Yanik("AssetLoader").Error($"Face index array '{key}' not found.");
                throw new KeyNotFoundException($"Face index array key '{key}' not found.");

            }

            return indices;
        }

        public Vector3[] GetVertices(string key){
            if (!_meshVertices.TryGetValue(key, out Vector3[] vertices)){
                Logger.Yanik("AssetLoader").Error($"Vertex array '{key}' not found.");
                throw new KeyNotFoundException($"Vertex array key '{key}' not found.");
            }

            return vertices;
        }


        private class ModelConfig
        {
            public List<ModelEntry> Models { get; set; }
        }


        private class ModelEntry
        {
            public string Key { get; set; }
            public string Path { get; set; }

            public bool Animation {get; set;}
            public List<string> PostProcess { get; set; }

        }

    }
}
