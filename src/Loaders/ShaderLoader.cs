using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Vortice.Direct3D11;
using Vortice.D3DCompiler;
using Vortice.Direct3D;
using Vortice.DXGI;
using System.CodeDom;
using Rift.RenderSystem.Utils;
using Rift.Config;
using Vortice.Direct3D11.Shader;
using System.Security.Policy;
using SharpDX.Win32;
using SharpDX.Direct2D1;
using System.Linq;

namespace Rift.Loaders
{

    public class ShaderLoader
    {

        private static ShaderLoader _instance;

        public static ShaderLoader Singleton{
            get{
                if (_instance == null){
                    throw new System.Exception("DX11 Params not Initialized");
                }
                return _instance;
            }
        }
        private ShaderLoader(){
            _rootDirectory = GameConfig.AssetDirectory;
            _device = DX11Params.Singleton.Device;
            // _projectDirectory = GameConfig.AssetDirectory;
            _projectDirectory = FindProjectSrcRoot();
        }
        public static void Initialize(){
              if (_instance != null){
                throw new InvalidOperationException("ShaderLoader Is already Initialized");
            }
            _instance = new ShaderLoader();
            _instance.InitalizeInternal();
        }

        private void InitalizeInternal(){
            Logger.Bruce("Shaders").Information("Start Shader loading");

            string pixelConfigFile = Path.Combine(_rootDirectory, "Assets", "Configs", "Shaders", "PixelShaders.json");
            string vertexConfigFile = Path.Combine(_rootDirectory, "Assets", "Configs", "Shaders", "VertexShaders.json");
            string computeConfigFile = Path.Combine(_rootDirectory, "Assets", "Configs", "Shaders", "ComputeShaders.json");
            string inputLayoutConfigFile = Path.Combine(_rootDirectory, "Assets", "Configs", "Shaders", "InputLayouts.json");
            LoadVertexShadersFromConfig(vertexConfigFile);
            LoadPixelShadersFromConfig(pixelConfigFile);
            LoadComputeShadersFromConfig(computeConfigFile);

            LoadInputLayoutsFromConfig(inputLayoutConfigFile);
        }
        private readonly Dictionary<string, byte[]> _vertexShaderByteCode = new Dictionary<string, byte[]>();

        private readonly Dictionary<string, ID3D11VertexShader> _vertexShaders = new Dictionary<string, ID3D11VertexShader>(); 
        private readonly Dictionary<string, ID3D11PixelShader> _pixelShaders = new Dictionary<string, ID3D11PixelShader>(); 
        private readonly Dictionary<string, ID3D11ComputeShader> _computeShaders = new Dictionary<string, ID3D11ComputeShader>(); 
        private readonly Dictionary<string, ID3D11InputLayout> _inputLayouts = new Dictionary<string, ID3D11InputLayout>(); 

        private  Dictionary<string, ShaderCompileData> _vertexShaderSourceData = new Dictionary<string, ShaderCompileData>();
        private  Dictionary<string, ShaderCompileData> _computeShaderSourceData = new Dictionary<string, ShaderCompileData>();
        private  Dictionary<string, ShaderCompileData> _pixelShaderSourceData = new Dictionary<string, ShaderCompileData>();
        private readonly Dictionary<string, InputElementDescription[]> _inputLayoutDescriptions = new Dictionary<string, InputElementDescription[]>();
        private readonly ID3D11Device _device;
        private string _rootDirectory;

        private string _projectDirectory; 



        private byte[] CompileShader(string filename, string entryPoint, string profile)
        {
            if (!File.Exists(filename))
                throw new FileNotFoundException($"Shader file not found: {filename}");

            var result = Compiler.CompileFromFile(filename, entryPoint, profile, out Blob bytecode, out Blob errorBlob);

            if (result.Failure)
            {
                string errorMessage = errorBlob != null ? errorBlob.AsString() : "Unknown error.";
                throw new Exception($"Shader compilation failed: {errorMessage}");
            }

            return bytecode.AsBytes();
        }


        private byte[] CompileShader(ShaderCompileData compileData){
            return CompileShader(compileData.FullPath, compileData.Entry, compileData.Type);
        }
    

        private void LoadVertexShadersFromConfig(string configFile){
            if (!File.Exists(configFile))
                throw new FileNotFoundException($"Shader config file not found: {configFile}");

            string json = File.ReadAllText(configFile);
            var config = JsonConvert.DeserializeObject<ShaderConfig>(json);

            if (config == null) return;

            foreach (var shader in config.Shaders){
                string baseShaderSourcePath = Path.Combine("Assets", "Shaders", shader.Path, Path.ChangeExtension(shader.FileName, ".hlsl"));

                string shaderSourcePath = Path.Combine(_rootDirectory, baseShaderSourcePath);
                string shaderPath = Path.Combine(_rootDirectory, "Assets", "Shaders", shader.Path, Path.ChangeExtension(shader.FileName, ".cso"));
                byte[] bytecode;
                var compileData = new ShaderCompileData( baseShaderSourcePath, shader.Entry, shader.Type);
                _vertexShaderSourceData[shader.Key] = compileData;
                //{
                    if (!shader.Compiled)
                    {
                        if (!File.Exists(shaderSourcePath))
                            throw new FileNotFoundException($"Vertex shader source file not found: {shaderSourcePath}");

                      

                        bytecode = CompileShader(shaderSourcePath, shader.Entry, shader.Type);
                       
                        Logger.Bruce("AssetLoader").Information($"Compilation of Vertex Shader {shader.Key} Successful");
                    }  else
                    {
                        if (!File.Exists(shaderPath))
                            throw new FileNotFoundException($"Vertex shader Shader file not found: {shaderPath}");
                        
                        bytecode = File.ReadAllBytes(shaderPath);
                    }

                    if (bytecode == null){
                        throw new Exception("For some reason the shader bytecode is null");
                    }

                    _vertexShaderByteCode[shader.Key] = bytecode;
                    _vertexShaders[shader.Key] = _device.CreateVertexShader(bytecode);
                    Logger.Bruce("AssetLoader").Information($"Vertex Shader '{shader.Key}' loaded successfully.");
            }
        }

        private void LoadComputeShadersFromConfig(string configFile){
            if (!File.Exists(configFile))
                throw new FileNotFoundException($"Shader config file not found: {configFile}");

            string json = File.ReadAllText(configFile);
            var config = JsonConvert.DeserializeObject<ShaderConfig>(json);

            if (config == null) return;

            foreach (var shader in config.Shaders){
                string baseShaderSourcePath = Path.Combine("Assets", "Shaders", shader.Path, Path.ChangeExtension(shader.FileName, ".hlsl"));

                string shaderSourcePath = Path.Combine(_rootDirectory, baseShaderSourcePath);
                string shaderPath = Path.Combine(_rootDirectory, "Assets", "Shaders", shader.Path, Path.ChangeExtension(shader.FileName, ".cso"));
                byte[] bytecode;
                var compileData = new ShaderCompileData( baseShaderSourcePath, shader.Entry, shader.Type);
                _computeShaderSourceData[shader.Key] = compileData;
                //{
                    if (!shader.Compiled)
                    {
                        if (!File.Exists(shaderSourcePath))
                            throw new FileNotFoundException($"Compute shader source file not found: {shaderSourcePath}");
                      
                        bytecode = CompileShader(shaderSourcePath, shader.Entry, shader.Type);
                       
                        Logger.Bruce("AssetLoader").Information($"Compilation of Compute Shader {shader.Key} Successful");
                    }  else
                    {
                        if (!File.Exists(shaderPath))
                            throw new FileNotFoundException($"Compute shader Shader file not found: {shaderPath}");
                        
                        bytecode = File.ReadAllBytes(shaderPath);
                    }

                    if (bytecode == null){
                        throw new Exception("For some reason the shader bytecode is null");
                    }

                    _computeShaders[shader.Key] = _device.CreateComputeShader(bytecode);
                    Logger.Bruce("AssetLoader").Information($"Compute Shader '{shader.Key}' loaded successfully.");
            }
        }

        private void LoadPixelShadersFromConfig(string configFile){
            if (!File.Exists(configFile))
                throw new FileNotFoundException($"Shader config file not found: {configFile}");

            string json = File.ReadAllText(configFile);
            var config = JsonConvert.DeserializeObject<ShaderConfig>(json);

            if (config == null) return;

            foreach (var shader in config.Shaders){
                string baseShaderSourcePath = Path.Combine("Assets", "Shaders", shader.Path, Path.ChangeExtension(shader.FileName, ".hlsl"));

                string shaderSourcePath = Path.Combine(_rootDirectory, baseShaderSourcePath);
                string shaderPath = Path.Combine(_rootDirectory, "Assets", "Shaders", shader.Path, Path.ChangeExtension(shader.FileName, ".cso"));
                byte[] bytecode;
                var compileData = new ShaderCompileData( baseShaderSourcePath, shader.Entry, shader.Type);
                _pixelShaderSourceData[shader.Key] = compileData;
                //{
                    if (!shader.Compiled)
                    {
                        if (!File.Exists(shaderSourcePath))
                            throw new FileNotFoundException($"Pixel shader source file not found: {shaderSourcePath}");
                      
                        bytecode = CompileShader(shaderSourcePath, shader.Entry, shader.Type);
                       
                        Logger.Bruce("AssetLoader").Information($"Compilation of Pixel Shader {shader.Key} Successful");
                    }  else
                    {
                        if (!File.Exists(shaderPath))
                            throw new FileNotFoundException($"Pixel shader Shader file not found: {shaderPath}");
                        
                        bytecode = File.ReadAllBytes(shaderPath);
                    }

                    if (bytecode == null){
                        throw new Exception("For some reason the shader bytecode is null");
                    }

                    _pixelShaders[shader.Key] = _device.CreatePixelShader(bytecode);
                    Logger.Bruce("AssetLoader").Information($"Pixel Shader '{shader.Key}' loaded successfully.");
            }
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
                _inputLayouts[entry.Key] = _device.CreateInputLayout(descriptions.ToArray(), _vertexShaderByteCode[entry.Key]);
                Logger.Bruce("AssetLoader").Information($"Input layout '{entry.Key}' loaded successfully.");
            }

        }

        public void CompileAndReloadPixelShader(string key, bool fromProject = true){

            if (!_pixelShaderSourceData.TryGetValue(key, out ShaderCompileData data))
            {
                Logger.Bruce("AssetLoader").Error($"Pixel Shader key '{key}' not found in source data.");
                return;
            }

            if (!_pixelShaders.TryGetValue(key, out ID3D11PixelShader oldShader))
            {
                Logger.Bruce("AssetLoader").Error($"Pixel Shader key '{key}' not found in shader dictionary.");
                return;
            }

            try
            {
                string filePath = fromProject 
                    ? Path.Combine(_projectDirectory, data.FullPath) 
                    : Path.Combine(_rootDirectory, data.FullPath);

                byte[] newCompiledShader = CompileShader(filePath, data.Entry, data.Type);
                ID3D11PixelShader newShader = DX11Params.Singleton.Device.CreatePixelShader(newCompiledShader);

                // Only replace after successful compilation
                _pixelShaders[key]?.Dispose();
                _pixelShaders[key] = newShader;

                Logger.Bruce("AssetLoader").Information($"Pixel shader '{key}' reloaded successfully.");
            }
            catch (Exception ex)
            {
                Logger.Bruce("AssetLoader").Error($"Pixel shader reload for '{key}' failed:\n{ex.Message}");
                // Keep the old shader – nothing needs to be added, we never removed it
            }
           
        }

        public void CompileAndReloadVertexShader(string key, bool fromProject = true){

            if (!_vertexShaderSourceData.TryGetValue(key, out ShaderCompileData data))
            {
                Logger.Bruce("AssetLoader").Error($"Pixel Shader key '{key}' not found in source data.");
                return;
            }

            if (!_vertexShaders.TryGetValue(key, out ID3D11VertexShader oldShader))
            {
                Logger.Bruce("AssetLoader").Error($"Pixel Shader key '{key}' not found in shader dictionary.");
                return;
            }

            try
            {
                string filePath = fromProject 
                    ? Path.Combine(_projectDirectory, data.FullPath) 
                    : Path.Combine(_rootDirectory, data.FullPath);

                byte[] newCompiledShader = CompileShader(filePath, data.Entry, data.Type);
                ID3D11VertexShader newShader = DX11Params.Singleton.Device.CreateVertexShader(newCompiledShader);

                // Only replace after successful compilation
                _vertexShaders[key]?.Dispose();
                _vertexShaders[key] = newShader;

                Logger.Bruce("AssetLoader").Information($"Vertex shader '{key}' reloaded successfully.");
            }
            catch (Exception ex)
            {
                Logger.Bruce("AssetLoader").Error($"Vertex shader reload for '{key}' failed:\n{ex.Message}");
                // Keep the old shader – nothing needs to be added, we never removed it
            }
           
        }

        public void CompileAndReloadComputeShader(string key){
            if (!_computeShaderSourceData.TryGetValue(key, out ShaderCompileData data)){
                throw new KeyNotFoundException($"Pixel shader '{key}' not found.");
            }

            if (!_computeShaders.TryGetValue(key, out ID3D11ComputeShader oldShader)){
                throw new KeyNotFoundException($"Pixel shader '{key}' not found.");
            }

            try {
                byte [] newCompiledShader = CompileShader(data);
                ID3D11ComputeShader newShader = DX11Params.Singleton.Device.CreateComputeShader(newCompiledShader);

                _computeShaders[key] = newShader;
            }catch(Exception ex){
                Logger.Bruce("AssetLoader").Error($"Vertex shader reload {key} failed with exception {ex}");
            }
        }

        public void SetVertexShader(ID3D11DeviceContext context, string key){
            if (!_vertexShaders.TryGetValue(key, out ID3D11VertexShader value)){
                throw new KeyNotFoundException($"Vertex shader '{key}' not found.");
            }
            context.VSSetShader(value);
        }

        public void SetComputeShader(ID3D11DeviceContext context, string key){
            if (!_computeShaders.TryGetValue(key, out ID3D11ComputeShader value)){
                throw new KeyNotFoundException($"Compute shader '{key}' not found.");
            }
            context.CSSetShader(value);
        }

        public void SetPixelShader(ID3D11DeviceContext context, string key){
            if (!_pixelShaders.TryGetValue(key, out ID3D11PixelShader value)){
                throw new KeyNotFoundException($"Pixel shader '{key}' not found.");
            }
            context.PSSetShader(value);
        }

        public void SetInputLayout(ID3D11DeviceContext context, string key){
            if (!_inputLayouts.TryGetValue(key, out ID3D11InputLayout value)){
                throw new KeyNotFoundException($"InputLayout shader '{key}' not found.");
            }
            context.IASetInputLayout(value);
        }        
        
        
        private byte[] GetVertexShaderBytecode(string key)
        {
            if (!_vertexShaderByteCode.TryGetValue(key, out byte[] value))
                throw new KeyNotFoundException($"Vertex Shader key '{key}' not found.");
            return value;
        }



        public ID3D11InputLayout GetInputLayout(string key)
        {
            var vsBytecode = GetVertexShaderBytecode(key);

            if (!_inputLayoutDescriptions.TryGetValue(key, out InputElementDescription[] inputElements))
                throw new KeyNotFoundException($"Input Layout key '{key}' not found.");

            return _device.CreateInputLayout(inputElements, vsBytecode);
        }

        public InputElementDescription[] GetInputLayoutDescription(string key)
        {
            if (!_inputLayoutDescriptions.TryGetValue(key, out InputElementDescription[] value))
                throw new KeyNotFoundException($"Input Layout key '{key}' not found.");
            return value;
        }

        public static string FindProjectSrcRoot()
        {
            string? dir = AppContext.BaseDirectory;

            while (dir != null && Path.GetFileName(dir) != "src")
            {
                dir = Directory.GetParent(dir)?.FullName;
            }

            if (dir == null)
                return GameConfig.AssetDirectory;

            return dir;
        }

        private class ShaderCompileData{
            public string FullPath {get; private set;}

            public string Entry {get; private set;}

            public string Type {get; private set;}

            public ShaderCompileData(string fullPath, string entry, string type){
                FullPath = fullPath;
                Entry = entry;
                Type = type;
            }
        }

        private class ShaderConfig
        {
            public List<ShaderEntry> Shaders { get; set; }
        }

        private class ShaderEntry
        {
            public string Key { get; set; }
            public string Path { get; set; }
            public string FileName {get; set;}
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
