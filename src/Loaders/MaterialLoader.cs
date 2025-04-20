using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Windows.Forms;
using Assimp;
using Newtonsoft.Json;
using Rift.Config;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
namespace Rift.Loaders;

public class MaterialLoader{


    private static MaterialLoader _instance;
        public static MaterialLoader Singleton{
            get{
                if (_instance == null){
                    throw new System.Exception("ModelLoader not Initialized");
                }
                return _instance;
            }
        }

        private MaterialLoader(){
            _dx11Params = DX11Params.Singleton;
            _projectDirectory = GameConfig.AssetDirectory;
        }

        public static void Initialize(){
            if (_instance != null){
                throw new InvalidOperationException("ModelLoader Is already Initialized");
            }
            _instance = new MaterialLoader();
            _instance.InitalizeInternal();

        }

         private void InitalizeInternal(){
            string MaterialConfigFile = Path.Combine(_projectDirectory, "Assets", "Configs", "Materials", "Materials.json");
            InitBuffer();
            LoadMaterialsFromConfig(MaterialConfigFile);
        }

    private StructuredBuffer<MaterialData> _materialBuffer;
    private Dictionary<string, int> keyValuePairs= new Dictionary<string, int>();
    private readonly DX11Params _dx11Params;
    private readonly string _projectDirectory;
    List<MaterialData> _materialData;
    int counter = 0;


    private void InitBuffer()
    {

        uint maxInstances = 100;

        BufferDescription instanceBufferDesc = new BufferDescription
        {
            Usage = ResourceUsage.Dynamic,  // Allows CPU writes
            BindFlags = BindFlags.ShaderResource,  // Use it in shaders
            CPUAccessFlags = CpuAccessFlags.Write, // Allows CPU modification
            MiscFlags = ResourceOptionFlags.BufferStructured
        };

        ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
        {
            Format = Format.Unknown, // For structured buffers, use "Unknown"
            ViewDimension = ShaderResourceViewDimension.Buffer,
            Buffer = new BufferShaderResourceView
            {
                FirstElement = 0
            }
        };

        _materialBuffer = new StructuredBuffer<MaterialData>(_dx11Params.Device, instanceBufferDesc,
            srvDesc, maxInstances);
    }

    public void AddMaterial(string key, MaterialData material){
        _materialData.Add(material);
        keyValuePairs.Add(key, counter);
        counter ++;
        _materialBuffer.Update(_dx11Params.Context, _materialData.ToArray());

    }

    private void LoadMaterialsFromConfig(string configFile){
        if (!File.Exists(configFile))
                throw new FileNotFoundException($"Material config file not found: {configFile}");

        JsonSerializerSettings settings = new JsonSerializerSettings();
        settings.Converters.Add(new MaterialDataConverter());

        string json = File.ReadAllText(configFile);
        var config = JsonConvert.DeserializeObject<MaterialConfig>(json);

        if (config == null) return;
        foreach (var material in config.Materials){
            keyValuePairs[material.Key] = counter;
            counter ++;
        }
        _materialData = [.. config.Materials.Select(e => e.Data)];
        _materialBuffer.Update(_dx11Params.Context, _materialData.ToArray());
    }

    private class MaterialConfig{
        public List<MaterialEntry> Materials { get; set; }
    }

    private class MaterialEntry{
        public string Key {get; set;}
        public MaterialData Data {get; set;}
    }

    public ID3D11ShaderResourceView GetMaterialBuffer(){
        if (_materialBuffer == null)
            throw new Exception($"Shader Resource View is null");
        return _materialBuffer.GetShaderResourceView();
    }

    public int GetMaterialIndex(string key){
        if (!keyValuePairs.TryGetValue(key, out int value))
            throw new KeyNotFoundException($"Material '{key}' not found.");
        return value;
    }
}