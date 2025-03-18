using Assimp;
using Newtonsoft.Json;
using Rift.RenderSystem.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;

namespace Rift.Loaders
{
    public class ModelLoader
    {

        private readonly Dictionary<string, Mesh> _models = new Dictionary<string, Mesh>();

        private string _projectDirectory;
        public ModelLoader(string projectDirectory)
        {
            _projectDirectory = projectDirectory;
            LoadModelsFromConfig();
        }

        private void LoadModelsFromConfig()
        {
            string configFile = Path.Combine(_projectDirectory, "Assets", "Configs", "Models.json");
            if (!File.Exists(configFile))
                throw new FileNotFoundException($"Model config file not found: {configFile}");

            string json = File.ReadAllText(configFile);
            var config = JsonConvert.DeserializeObject<ModelConfig>(json);

            AssimpContext importer = new AssimpContext();

            foreach (var model in config.Models)
            {
                string modelPath = Path.Combine(_projectDirectory, "Assets", "Models", model.Path);
                if (!File.Exists(modelPath))
                    throw new FileNotFoundException($"Model file not found: {modelPath}");

                try
                {
                    var scene = importer.ImportFile(modelPath,
                          PostProcessSteps.Triangulate | PostProcessSteps.JoinIdenticalVertices |
                          PostProcessSteps.GenerateSmoothNormals | PostProcessSteps.FlipWindingOrder);

                    Mesh mesh = scene.Meshes[0];
                    _models[model.Key] = mesh;
                    Console.WriteLine($"Model '{model.Key}' loaded successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to load model '{model.Key}': {ex.Message}");
                }
            }
        }

        public Vector3[] GetVertices(string key){
            if (!_models.TryGetValue(key, out Mesh mesh))
                throw new KeyNotFoundException($"Model key '{key}' not found.");
            Vector3[] vertices = new Vector3[mesh.VertexCount];

            for (int i = 0; i < mesh.VertexCount; i++){
                vertices[i] = new Vector3(mesh.Vertices[i].X, mesh.Vertices[i].Y, mesh.Vertices[i].Z );
            }
            return vertices;
        }

        public VertexData6[] GetVertexData(string key)
        {

            if (!_models.TryGetValue(key, out Mesh mesh))
                throw new KeyNotFoundException($"Model key '{key}' not found.");

            var vertices = new VertexData6[mesh.VertexCount];
            for (int i = 0; i < mesh.VertexCount; i++)
            {
                vertices[i] = new VertexData6
                {
                    Position = new Vector3(mesh.Vertices[i].X, mesh.Vertices[i].Y, mesh.Vertices[i].Z),
                    Normal = new Vector3(-mesh.Normals[i].X, -mesh.Normals[i].Y, -mesh.Normals[i].Z)
                };
            }

            return vertices;
        }

        public VertexData5[] GetVertexData2(string key)
        {

            if (!_models.TryGetValue(key, out Mesh mesh))
                throw new KeyNotFoundException($"Model key '{key}' not found.");
            var texturcoodinates = mesh.TextureCoordinateChannels[0].ToArray();
            var vertices = new VertexData5[mesh.VertexCount];
            for (int i = 0; i < mesh.VertexCount; i++)
            {   
                vertices[i] = new VertexData5
                {
                    Position = new Vector3(mesh.Vertices[i].X, mesh.Vertices[i].Y, mesh.Vertices[i].Z),
                    TexCoord = new Vector2(texturcoodinates[i].X, texturcoodinates[i].Y)
                };
            }

            return vertices;
        }


        public uint[] GetIndices(string key)
        {
            if (!_models.TryGetValue(key, out Mesh mesh))
                throw new KeyNotFoundException($"Model key '{key}' not found.");
            return mesh.GetUnsignedIndices();

        }


        private class ModelConfig
        {
            public List<ModelEntry> Models { get; set; }
        }


        private class ModelEntry
        {
            public string Key { get; set; }
            public string Path { get; set; }

        }

        private struct VertexDataDescription{
            uint Vertices;
            uint Normals;
            uint TexCoords;
            uint Tangents;
            uint BitTangents;

        }

    }
}
