using System;
using System.CodeDom;
using System.Collections.Generic;
using ImGuiNET;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.Render;
using Rift.Loaders;
using Vector3 = System.Numerics.Vector3;
using Vector2 = System.Numerics.Vector2;


public class DebugScreen : EntityDrawSystem
{
    List<IDebugEntry> _entries = new();

    private static DebugScreen _instance;

    public static DebugScreen Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("DebugScreen not Initialized");
            }
            return _instance;
        }
    }

    public static void Initialize(WorldBuilder worldBuilder){
        if (_instance != null){
            throw new InvalidOperationException("AssetLoader Is already Initialized");
        }
        _instance = new DebugScreen();
        worldBuilder.AddSystem(_instance);
        _instance.InitalizeInternal();
    }
    private void InitalizeInternal(){
    }


    private DebugScreen() 
    : base(Aspect.All(typeof(RenderInstanceComponent))){

    }
    public override void Initialize(IComponentMapperService mapperService)
    {
    }
    
    public override void Draw(GameTime gameTime)
    {
        ImGui.Begin("Debug Variables");

        foreach (var entry in _entries)
            entry.Draw();

        if (ImGui.Button("Vertex Mat")){
            AssetLoader.Singleton.CompileAndReloadPixelShader("MatBlinn");
        }

        if (ImGui.Button("Pixel Mat")){
            AssetLoader.Singleton.CompileAndReloadVertexShader("MatBlinn");
        }

        if (ImGui.Button("Pixel Light")){
            AssetLoader.Singleton.CompileAndReloadPixelShader("LightBlinn");
        }

        if (ImGui.Button("Vertex Light")){
            AssetLoader.Singleton.CompileAndReloadVertexShader("LightBlinn");
        }


        var texId = AssetLoader.Singleton.GetImGuiPointer("UITextureDebug");
        if (ImGui.ImageButton("hello", texId, new Vector2(64, 64)))
        {
            Logger.Bruce("AssetLoader").Information("Texture Button");
        }

        ImGui.End();

    }
    public void Register<T>(string label, Func<T> getter, Action<T> setter)
    {
        _entries.Add(new DebugEntry<T>(label, getter, setter));
    }

    public void Register(string label, Func<Vector3> getter, Action<Vector3> setter, Vector3Semantic semantic = Vector3Semantic.Generic)
    {
        _entries.Add(new DebugVector3Entry(label, getter, setter, semantic));
    }


}