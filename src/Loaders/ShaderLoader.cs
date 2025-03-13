using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Vortice.Direct3D11;
using Vortice.D3DCompiler;
using Vortice.Direct3D;
using Vortice.DXGI;
using System.CodeDom;

namespace Rift.Loaders
{


    public class ShaderLoader
    {
        private readonly Dictionary<string, byte[]> _vertexShaderByteCode = new Dictionary<string, byte[]>();
        private readonly Dictionary<string, byte[]> _pixelShaderByteCode = new Dictionary<string, byte[]>();
        private readonly Dictionary<string, byte[]> _computeShaderByteCode = new Dictionary<string, byte[]>();

        private readonly Dictionary<string, InputElementDescription[]> _inputLayoutDescriptions = new Dictionary<string, InputElementDescription[]>();

        private readonly ID3D11Device _device;
        private string _projectDirectory;
        public ShaderLoader(ID3D11Device device, string projectDirectory)
        {
            _device = device;
            _projectDirectory = projectDirectory;


            string pixelConfigFile = Path.Combine(_projectDirectory, "Assets", "Configs", "Shaders", "PixelShaders.json");
            string vertexConfigFile = Path.Combine(_projectDirectory, "Assets", "Configs", "Shaders", "VertexShaders.json");
            string computeConfigFile = Path.Combine(_projectDirectory, "Assets", "Configs", "Shaders", "ComputeShaders.json");
            string inputLayoutConfigFile = Path.Combine(_projectDirectory, "Assets", "Configs", "Shaders", "InputLayouts.json");

            LoadShadersFromConfig(pixelConfigFile, _pixelShaderByteCode);
            LoadShadersFromConfig(vertexConfigFile, _vertexShaderByteCode);
            LoadShadersFromConfig(computeConfigFile, _computeShaderByteCode);

            LoadInputLayoutsFromConfig(inputLayoutConfigFile);
        }

        private void LoadShadersFromConfig(string configFile, Dictionary<string, byte[]> dictionary)
        {
            if (!File.Exists(configFile))
                throw new FileNotFoundException($"Shader config file not found: {configFile}");

            string json = File.ReadAllText(configFile);
            var config = JsonConvert.DeserializeObject<ShaderConfig>(json);

            if (config == null) return;

            foreach (var shader in config.Shaders)
            {
                string shaderPath = Path.Combine(_projectDirectory, "Assets", "Shaders", shader.Path);

                if (!File.Exists(shaderPath))
                    throw new FileNotFoundException($"Shader file not found: {shaderPath}");
                //try
                //{
                    if (!shader.Compiled)
                    {
                        byte[] compiledShader = CompileShader(shaderPath, shader.Entry, shader.Type);
                        dictionary[shader.Key] = compiledShader;
                        Console.WriteLine($"Shader '{shader.Key}' loaded successfully.");

                    }
                    else
                    {
                        byte[] bytecode = File.ReadAllBytes(shaderPath);
                        dictionary[shader.Key] = bytecode;
                        Console.WriteLine($"Shader '{shader.Key}' loaded successfully.");

                    }
                //}
                //catch (Exception ex)
                //{
                //    Console.WriteLine($"Failed to load shader '{shader.Key}': {ex.Message}");
                //}
            }
        }

        private byte[] CompileShader(string filename, string entryPoint, string profile)
        {
            if (!File.Exists(filename))
                throw new FileNotFoundException($"Shader file not found: {filename}");

            string shaderSource = File.ReadAllText(filename);
            var result = Compiler.CompileFromFile(shaderSource, entryPoint, profile, out Blob bytecode, out Blob errorBlob);
   
            if (result.Failure)
            {
                throw new Exception($"Shader compilation failed ({filename}):");
            }

            return bytecode.AsBytes();
        }

        private void LoadInputLayoutsFromConfig(string configFile)
        {
            if (!File.Exists(configFile))
                throw new FileNotFoundException($"Shader config file not found: {configFile}");

            string json = File.ReadAllText(configFile);
            var config =  JsonConvert.DeserializeObject<InputLayoutConfig>(json);
            
            if (config == null) return;

            foreach (var entry in config.InputLayouts)
            {

                if (!_vertexShaderByteCode.ContainsKey(entry.Key))
                    throw new Exception($"No vertex shader found with '{entry.Key}'.");
                
                List<InputElementDescription> descriptions = new();

                foreach (var element in entry.Elements)
                {

                    if (element.SlotClass == null)
                    {
                       descriptions.Add(new InputElementDescription(
                       element.SemanticName,
                       element.SemanticIndex,
                       Enum.Parse<Format>(element.Format),
                       element.Offset,
                       element.Slot
                        ));
                    }
                    else
                    {
                        descriptions.Add(
                            new InputElementDescription(
                                element.SemanticName,
                                element.SemanticIndex,
                                Enum.Parse<Format>(element.Format),
                                element.Offset,
                                element.Slot,
                                Enum.Parse<InputClassification>(element.SlotClass),
                                element.StepRate
                            )
                        );
                    }
                  
                }

                _inputLayoutDescriptions[entry.Key] = descriptions.ToArray();
                Console.WriteLine($"Input layout '{entry.Key}' loaded successfully.");

            }

        }

        public ID3D11VertexShader GetVertexShader(string key)
        {
            if (!_vertexShaderByteCode.TryGetValue(key, out byte[] value))
                throw new KeyNotFoundException($"Vertex shader key '{key}' not found.");

            return _device.CreateVertexShader(value);
        }

        public ID3D11PixelShader GetPixelShader(string key)
        {
            if (!_pixelShaderByteCode.TryGetValue(key, out byte[] value))
                throw new KeyNotFoundException($"Pixel Shader key '{key}' not found.");

            return _device.CreatePixelShader(value);
        }
            
        public ID3D11ComputeShader GetComputeShader(string key)
        {
            if (!_computeShaderByteCode.TryGetValue(key, out byte[] value))
                throw new KeyNotFoundException($"Compute Shader key '{key}' not found.");

            return _device.CreateComputeShader(value);
        }

        public ID3D11InputLayout GetInputLayout(string key)
        {
            if (!_vertexShaderByteCode.TryGetValue(key, out byte[] vsBytecode))
                throw new KeyNotFoundException($"Vertex Shader key '{key}' not found.");

            if (!_inputLayoutDescriptions.TryGetValue(key, out InputElementDescription[] inputElements))
                throw new KeyNotFoundException($"Input Layout key '{key}' not found.");

            return _device.CreateInputLayout(inputElements, vsBytecode);
        }

        public byte[] GetPixelShaderBytecode(string key)
        {

            if (!_pixelShaderByteCode.TryGetValue(key, out byte[] value))
                throw new KeyNotFoundException($"Pixel shader key '{key}' not found.");
            return value;
        }

        public byte[] GetVertexShaderBytecode(string key)
        {
            if (!_vertexShaderByteCode.TryGetValue(key, out byte[] value))
                throw new KeyNotFoundException($"Vertex Shader key '{key}' not found.");
            return value;
        }

        public byte[] GetComputeShaderByteCode(string key)
        {
            if (!_computeShaderByteCode.TryGetValue(key, out byte[] value))
                throw new KeyNotFoundException($"Compute Shader key '{key}' not found.");
            return value;
        }

        public InputElementDescription[] GetInputLayoutDescription(string key)
        {
            if (!_inputLayoutDescriptions.TryGetValue(key, out InputElementDescription[] value))
                throw new KeyNotFoundException($"Input Layout key '{key}' not found.");
            return value;
        }

        private class ShaderConfig
        {
            public List<ShaderEntry> Shaders { get; set; }
        }

        private class ShaderEntry
        {
            public string Key { get; set; }
            public string Path { get; set; }
            public string Entry { get; set; }
            public string Type { get; set; }
            public bool Compiled { get; set; }
        }

        private class InputLayoutConfig
        {
            public List<InputLayoutEntry> InputLayouts { get; set; }
        }
        private class InputLayoutEntry
        {
            public string Key { get; set; }
            public List<InputLayoutElementDescription> Elements { get; set; }
        }

        private class InputLayoutElementDescription
        {
            public string SemanticName { get; set; }
            public uint SemanticIndex { get; set; }
            public string Format { get; set; }
            public uint Offset { get; set; }
            public uint Slot { get; set; }
            public string SlotClass { get; set; }
            public uint StepRate { get; set; }

        }
    }

}
