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
using Rift.RenderSystem.Utils;
using System.Runtime.InteropServices;
using Vortice.Mathematics;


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

    [DllImport("user32.dll")]
    static extern IntPtr GetThreadDpiAwarenessContext();

    [DllImport("user32.dll")]
    static extern bool AreDpiAwarenessContextsEqual(IntPtr a, IntPtr b);

static readonly IntPtr PER_MONITOR_AWARE_V2 = new IntPtr(-4);



    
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

        if (ImGui.Button("Shadow Shader")){
            AssetLoader.Singleton.CompileAndReloadPixelShader("HDRGammaShadow");
        }


        var texId = AssetLoader.Singleton.GetImGuiPointer("UITextureDebug");
        if (ImGui.ImageButton("hello", texId, new Vector2(64, 64)))
        {
            Logger.Bruce("AssetLoader").Information("Texture Button");
        }

        if (ImGui.Button("change Resolution")){
            DX11Params.Singleton.ResetResolution(3840, 2160);
        }
          if (ImGui.Button("change Viewpport")){
            DX11Params.Singleton.Context.RSSetViewport(new Viewport(200, 10 , DX11Params.Singleton.Width, (int) DX11Params.Singleton.Height, 0.0f, 1.0f));

        }
var io = ImGui.GetIO();

        ImGui.Text($"Mouse: {ImGui.GetMousePos()}");
        ImGui.Text($"DisplaySize: {io.DisplaySize}");
        ImGui.Text($"FramebufferScale: {io.DisplayFramebufferScale}");
        ImGui.Text($"DPI: {DX11Params.Singleton.GetCurrentDpiScale()}");

        bool isDpiAware = AreDpiAwarenessContextsEqual(GetThreadDpiAwarenessContext(), PER_MONITOR_AWARE_V2);
        ImGui.Text($"DPI Awareness: {(isDpiAware ? "PerMonitorV2 ✅" : "Something’s wrong ❌")}");
        string[] resolutions = new[] { "1280x720", "1920x1080", "2560x1440", "3440x1440" };
        int currentResolutionIndex = 1;
        if (ImGui.BeginCombo("Resolution", resolutions[currentResolutionIndex]))
        {
        for (int i = 0; i < resolutions.Length; i++)
        {
            bool isSelected = (i == currentResolutionIndex);
            if (ImGui.Selectable(resolutions[i], isSelected))
            {
                currentResolutionIndex = i;
            }

            if (isSelected)
                ImGui.SetItemDefaultFocus();
        }
        ImGui.EndCombo();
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