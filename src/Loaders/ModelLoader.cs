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
using BoundingBox = BepuUtilities.BoundingBox;
using System.Threading;
using Vortice.Mathematics;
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

            foreach (var m in scene.Meshes)
            {
                foreach (var b in m.Bones)
                {
                    Console.WriteLine($"{m.Name}: {b.Name}");
                    Console.WriteLine($"{b.HasVertexWeights}: {b.VertexWeightCount}");

                }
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
        public static ModelLoader Singleton
        {
            get
            {
                if (_instance == null)
                {
                    throw new System.Exception("ModelLoader not Initialized");
                }
                return _instance;
            }
        }

        private ModelLoader()
        {
            _device = DX11Params.Singleton.Device;
            _rootDirectory = GameConfig.AssetDirectory;
        }

        public static void Initialize()
        {
            if (_instance != null)
            {
                throw new InvalidOperationException("ModelLoader Is already Initialized");
            }
            _instance = new ModelLoader();
            _instance.InitalizeInternal();

        }

        private void InitalizeInternal()
        {
            LoadModelsFromConfig();
        }


        private readonly ID3D11Device _device;
        private readonly Dictionary<string, Mesh> _models = new Dictionary<string, Mesh>();

        private readonly Dictionary<string, ID3D11Buffer> _vertexBuffers = new Dictionary<string, ID3D11Buffer>();
        private readonly Dictionary<string, ID3D11Buffer> _indexBuffers = new Dictionary<string, ID3D11Buffer>();
        private readonly Dictionary<string, uint> _indexCounts = new Dictionary<string, uint>();

        private readonly Dictionary<string, uint> _vertexCounts = new Dictionary<string, uint>();
        private readonly Dictionary<string, Vector3[]> _meshVertices = new Dictionary<string, Vector3[]>();

        private readonly Dictionary<string, BoundingBox> _modelBoundingBoxes = new();

        private readonly Dictionary<string, int[]> _meshIndices = new Dictionary<string, int[]>();

        private readonly Dictionary<string, MyScene> _scenes = new();

        private readonly Dictionary<string, ID3D11Buffer> _vertexWeights = new Dictionary<string, ID3D11Buffer>();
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

                if (model.Key == "testFurnace")
                {

                    Logger.Bruce("Textures").Information("Henlo");

                    var scene = importer.ImportFile(modelPath,
                    PostProcessSteps.Triangulate | PostProcessSteps.JoinIdenticalVertices |
                    PostProcessSteps.GenerateNormals | PostProcessSteps.FlipWindingOrder | PostProcessSteps.CalculateTangentSpace);

                    Logger.Bruce("Textures").Information($"Meshes: {scene.MeshCount}");
                    Logger.Bruce("Textures").Information($"Texure: {scene.TextureCount}");
                    Logger.Bruce("Textures").Information($"Materials:{scene.MaterialCount}");

                    DumpMaterialsAndTextures(scene);
                    foreach (var material in scene.Materials)
                    {

                        Logger.Bruce($"PBR: {material.IsPBRMaterial}");
                    }

                    continue;
                }
                if (!File.Exists(modelPath))
                    throw new FileNotFoundException($"Model file not found: {modelPath}");

                if (!model.Animation)
                {
                    AddModel(importer, modelPath, model);
                }
                else
                {


                    ProcessAnimatedModel(importer, modelPath, model);


                }



            }
        }
        public static void DumpMaterialsAndTextures(Scene scene)
        {
            if (scene == null)
            {
                Console.WriteLine("Scene is null!");
                return;
            }

            Console.WriteLine($"Scene has {scene.MaterialCount} materials and {scene.TextureCount} embedded textures.\n");

            for (int matIndex = 0; matIndex < scene.MaterialCount; matIndex++)
            {
                var material = scene.Materials[matIndex];
                Console.WriteLine($"Material #{matIndex}: {material.Name}");

                // List all possible texture types
                foreach (TextureType textureType in Enum.GetValues(typeof(TextureType)))
                {
                    int textureCount = material.GetMaterialTextureCount(textureType);
                    if (textureCount == 0)
                        continue;

                    for (int texIndex = 0; texIndex < textureCount; texIndex++)
                    {
                        if (material.GetMaterialTexture(textureType, texIndex, out TextureSlot slot))
                        {
                            string path = slot.FilePath;
                            string info = path.StartsWith("*")
                                ? $"Embedded texture index {path.Substring(1)}"
                                : $"External file '{path}'";

                            Console.WriteLine($"  - {textureType} [{texIndex}]: {info}");
                        }
                    }
                }

                Console.WriteLine();
            }

            if (scene.TextureCount > 0)
            {
                Console.WriteLine("Embedded Textures:");
                for (int i = 0; i < scene.TextureCount; i++)
                {
                    var embeddedTex = scene.Textures[i];
                    Console.WriteLine($"  *{i}: Width={embeddedTex.Width}, Height={embeddedTex.Height}, FormatHint={embeddedTex.CompressedFormatHint}");
                }
            }
        }



        private void ProcessAnimatedModel(AssimpContext importer, string modelPath, ModelEntry model)
        {
            var scene = importer.ImportFile(modelPath,
            PostProcessSteps.Triangulate | PostProcessSteps.JoinIdenticalVertices |
            PostProcessSteps.GenerateNormals | PostProcessSteps.FlipWindingOrder | PostProcessSteps.CalculateTangentSpace);


            if (model.Skeletal)
            {
                Dictionary<string, int> boneNameToIndex = new();

                int nextBoneIndex = 0;

                foreach (var mesh in scene.Meshes)
                {
                    foreach (var bone in mesh.Bones)
                    {
                        if (!boneNameToIndex.ContainsKey(bone.Name))
                        {
                            boneNameToIndex[bone.Name] = nextBoneIndex++;
                        }
                    }
                }


            }

            AssimpInspector.DumpSceneInfo(scene);
            printChildren(scene, scene.RootNode);

            var myScene = new MyScene(scene, model.Key);
            _scenes.Add(model.Key, myScene);



            for (int i = 0; i < scene.MeshCount; i++)
            {
                string meshKey = GetSceneMeshKey(model.Key, i);

                Mesh mesh = scene.Meshes[i];

                VertexData[] vertices = GetVertexData(mesh);

                uint[] indices = mesh.GetUnsignedIndices().ToArray();
                uint indexCount = (uint)indices.Length;

                _vertexBuffers[meshKey] = _device.CreateBuffer(vertices, BindFlags.VertexBuffer, ResourceUsage.Default);
                _indexBuffers[meshKey] = _device.CreateBuffer(indices, BindFlags.IndexBuffer, ResourceUsage.Default);
                _indexCounts[meshKey] = indexCount;
                _vertexCounts[meshKey] = (uint)mesh.VertexCount;

                if (model.Skeletal)
                {
                    AssimpInspector.DumpSceneInfo(scene);
                    VertexBoneData[] boneData = GetVertexBoneData(mesh, myScene.BoneIdToIndex);
                    _vertexWeights[meshKey] = _device.CreateBuffer(boneData, BindFlags.VertexBuffer, ResourceUsage.Default);
                }
            }


        }

        private void ProcessAnimatedSkeletalModel(AssimpContext importer, string modelPath, ModelEntry model)
        {
            var scene = importer.ImportFile(modelPath,
            PostProcessSteps.Triangulate | PostProcessSteps.JoinIdenticalVertices |
            PostProcessSteps.GenerateNormals | PostProcessSteps.FlipWindingOrder | PostProcessSteps.CalculateTangentSpace);
            AssimpInspector.DumpSceneInfo(scene);


        }
        public static string GetSceneMeshKey(string sceneName, int meshIndex)
        {
            return $"{sceneName}_M{meshIndex}";
        }
        public static string GetSceneAnimationKey(string sceneName, int animationIndex)
        {
            return $"{sceneName}_A{animationIndex}";
        }


        private static void printChildren(Scene scene, Node node, int depth = 0)
        {
            string indent = new string('\t', depth);
            if (node.HasChildren)
            {
                foreach (var child in node.Children)
                {
                    Logger.Bruce("Animation").Information($"{indent}Parent: {node.Name} -- Child : {child.Name}");
                    foreach (var meshIdx in child.MeshIndices)
                    {
                        Logger.Bruce("Animation").Information($"{indent}\tMesh: {scene.Meshes[meshIdx].Name}");

                    }
                    foreach (var animation in scene.Animations)
                    {
                        foreach (var channel in animation.NodeAnimationChannels)
                        {
                            if (channel.NodeName == child.Name)
                            {
                                Logger.Bruce("Animation").Information($"{indent}\tNode Animation: {channel}");
                            }
                        }
                    }


                    printChildren(scene, child, depth + 1);
                }
            }
        }


        private void AddModel(AssimpContext importer, string modelPath, ModelEntry model)
        {
            try
            {
                PostProcessSteps ppostPostProcessFlags = ParsePostProcessSteps(model.PostProcess);
                var scene = importer.ImportFile(modelPath,
                      PostProcessSteps.Triangulate | PostProcessSteps.JoinIdenticalVertices |
                      PostProcessSteps.GenerateNormals | PostProcessSteps.FlipWindingOrder | PostProcessSteps.CalculateTangentSpace);

                Mesh mesh = scene.Meshes[0];

                VertexData[] vertices = GetVertexData(mesh);



                uint[] indices = mesh.GetUnsignedIndices().ToArray();
                uint indexCount = (uint)indices.Length;

                _vertexBuffers[model.Key] = _device.CreateBuffer(vertices, BindFlags.VertexBuffer, ResourceUsage.Default);
                _indexBuffers[model.Key] = _device.CreateBuffer(indices, BindFlags.IndexBuffer, ResourceUsage.Default);
                _indexCounts[model.Key] = indexCount;
                _vertexCounts[model.Key] = (uint)vertices.Length;


                List<int> indexList = new List<int>();

                foreach (var face in mesh.Faces)
                {
                    if (face.IndexCount != 3) continue;
                    indexList.Add(face.Indices[0]);
                    indexList.Add(face.Indices[1]);
                    indexList.Add(face.Indices[2]);
                }

                Vector3[] vertexArray = mesh.Vertices.ToArray();

                _meshVertices[model.Key] = vertexArray;
                _meshIndices[model.Key] = indexList.ToArray();

                BoundingBox bbox = MeshHitboxUtils.GetBoundingBox(vertexArray);
                _modelBoundingBoxes[model.Key] = bbox;

                _models[model.Key] = mesh;

                Logger.Bruce("AssetLoader").Information($"Model '{model.Key}' loaded successfully.");
            }
            catch (Exception ex)
            {
                Logger.Bruce("AssetLoader").Error($"Failed to load model '{model.Key}': {ex.Message}");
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
                    Logger.Bruce("AssetLoader").Warning($"Unknown PostProcessStep '{step}'");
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

        private VertexBoneData[] GetVertexBoneData(Mesh mesh, Dictionary<string, int> boneNameToIndex)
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

        public ID3D11Buffer GetVertexBuffer(string key)
        {

            if (!_vertexBuffers.TryGetValue(key, out ID3D11Buffer buffer))
            {
                Logger.Bruce("AssetLoader").Error($"Vertex buffer key '{key}' not found.");
                throw new KeyNotFoundException($"Vertex buffer key '{key}' not found.");
            }

            return buffer;
        }

        public ID3D11Buffer GetIndexBuffer(string key)
        {

            if (!_indexBuffers.TryGetValue(key, out ID3D11Buffer buffer))
            {
                Logger.Bruce("AssetLoader").Error($"Index buffer key '{key}' not found.");
                throw new KeyNotFoundException($"Index buffer key '{key}' not found.");
            }


            return buffer;
        }

        public ID3D11Buffer GetBoneWeightVertexBuffer(string key)
        {
            if (!_vertexWeights.TryGetValue(key, out ID3D11Buffer buffer))
            {
                Logger.Bruce("AssetLoader").Error($"Vertex Weight Buffer with key '{key}' not found.");
                throw new KeyNotFoundException($"Vertex Weight Buffer with key '{key}' not found.");
            }

            return buffer;
        }

        public uint GetIndexCount(string key)
        {

            if (!_indexCounts.TryGetValue(key, out uint count))
            {
                Logger.Bruce("AssetLoader").Error($"Model key '{key}' not found.");
                throw new KeyNotFoundException($"Model key '{key}' not found.");

            }
            return count;
        }

        public uint GetVertexCount(string key)
        {

            if (!_vertexCounts.TryGetValue(key, out uint count))
            {
                Logger.Bruce("AssetLoader").Error($"Model key '{key}' not found.");
                throw new KeyNotFoundException($"Model key '{key}' not found.");
            }
            return count;
        }


        public int[] GetFaceIndices(string key)
        {

            if (!_meshIndices.TryGetValue(key, out int[] indices))
            {
                Logger.Bruce("AssetLoader").Error($"Face index array '{key}' not found.");
                throw new KeyNotFoundException($"Face index array key '{key}' not found.");

            }

            return indices;
        }

        public Vector3[] GetVertices(string key)
        {
            if (!_meshVertices.TryGetValue(key, out Vector3[] vertices))
            {
                Logger.Bruce("AssetLoader").Error($"Vertex array '{key}' not found.");
                throw new KeyNotFoundException($"Vertex array key '{key}' not found.");
            }

            return vertices;
        }

        public void SetVertexBuffer(ID3D11DeviceContext context, string key, uint slot)
        {
            var buffer = GetVertexBuffer(key);
            context.IASetVertexBuffer(slot, buffer, (uint)Marshal.SizeOf<VertexData>());
        }

        public void SetIndexBuffer(ID3D11DeviceContext context, string key, uint offset = 0)
        {
            var buffer = GetIndexBuffer(key);
            context.IASetIndexBuffer(buffer, Vortice.DXGI.Format.R32_UInt, offset);
        }

        public void SetBoneWeightVertexBuffer(ID3D11DeviceContext context, string key, uint slot)
        {
            var buffer = GetBoneWeightVertexBuffer(key);
            context.IASetVertexBuffer(slot, buffer, (uint)Marshal.SizeOf<VertexBoneData>());
        }

        public AnimationInstance CreateAnimationInstance(string key, int animationIndex)
        {
            if (!_scenes.TryGetValue(key, out MyScene scene))
            {
                Logger.Bruce("AssetLoader").Error($"Scene with key '{key}' not found.");
                throw new KeyNotFoundException($"Scene with key '{key}' not found.");
            }

            return scene.CreateAnimationInstance(animationIndex);
        }

        public List<(string, double, double, AnimationInstance)> CreateAnimationInstances(string key)
        {
            if (!_scenes.TryGetValue(key, out MyScene scene))
            {
                Logger.Bruce("AssetLoader").Error($"Scene with key '{key}' not found.");
                throw new KeyNotFoundException($"Scene with key '{key}' not found.");
            }

            List<(string, double, double, AnimationInstance)> instances = [];

            foreach (var (animationName, animationIndex) in scene.OriginalAnimationNames)
            {
                var animationInstance = CreateAnimationInstance(key, animationIndex);
                (double DurationInTicks, double TicksPerSecond) = GetAnimationTickData(key, animationIndex);
                instances.Add((animationName, DurationInTicks, TicksPerSecond, animationInstance));
            }

            return instances;

        }


        public BoundingBox GetBoundingBox(string key)
        {
            if (!_modelBoundingBoxes.TryGetValue(key, out BoundingBox bbox))
            {
                Logger.Bruce("AssetLoader").Error($"Model bounding box '{key}' not found.");
                throw new KeyNotFoundException($"Model bounding box key '{key}' not found.");
            }

            return bbox;
        }

        /// Duration in ticks , Ticks per second
        public (double, double) GetAnimationTickData(string key, int animationIndex)
        {
            if (!_scenes.TryGetValue(key, out MyScene scene))
            {
                Logger.Bruce("AssetLoader").Error($"Scene with key '{key}' not found.");
                throw new KeyNotFoundException($"Scene with key '{key}' not found.");
            }

            return scene.GetAnimationTickData(animationIndex);
        }


        private class ModelConfig
        {
            public List<ModelEntry> Models { get; set; }
        }


        private class ModelEntry
        {
            public string Key { get; set; }
            public string Path { get; set; }

            public bool Animation { get; set; }

            public bool Skeletal { get; set; }
            public List<string> PostProcess { get; set; }

        }

    }
}
