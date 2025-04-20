using System;
using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Backend;
using Rift.RenderSystem.Systems.UI;
using Rift.RenderSystem.Utils;
using ImDrawIdx = System.UInt16;
class ImGuiManager {
    private static ImGuiManager _instance;
    public static ImGuiManager Singleton {
        get {
            if (_instance == null)
                throw new Exception("ImGuiManager not initialized");
            return _instance;
        }
    }

    public static void Initialize() {
        if (_instance != null)
            throw new InvalidOperationException("ImGuiManager is already initialized");
        _instance = new ImGuiManager();
        _instance.InitializeInternal();
    }

    private ImGuiManager() {
                _imGuiContext = ImGui.CreateContext();
        ImGui.SetCurrentContext(_imGuiContext);

        ImGui.StyleColorsDark(); // or Light / Classic

        var io = ImGui.GetIO();
        io.DisplaySize = new System.Numerics.Vector2(DX11Params.Singleton.Width, DX11Params.Singleton.Height);
        io.DisplayFramebufferScale = new System.Numerics.Vector2(1f, 1f); // You can customize this if needed

        _imGuiInputManager ??= new ImGuiInputManager();
        _imGuiRenderSystem = new ImGuiRenderSystem();
    }

    private IntPtr _imGuiContext;
    private ImGuiInputManager _imGuiInputManager;
    private ImGuiRenderSystem _imGuiRenderSystem;
    private bool _resetRequested = false;
    private int _lastFrameHash = 0;

    private void InitializeInternal() {
        // Setup that doesn't rely on device yet
    }

    private void CreateContext() {


        _imGuiContext = ImGui.CreateContext();
        ImGui.SetCurrentContext(_imGuiContext);

        ImGui.StyleColorsDark(); // or Light / Classic

        var io = ImGui.GetIO();
        io.DisplaySize = new System.Numerics.Vector2(DX11Params.Singleton.Width, DX11Params.Singleton.Height);
        io.DisplayFramebufferScale = new System.Numerics.Vector2(1.5f, 1.5f); // You can customize this if needed

        _imGuiInputManager ??= new ImGuiInputManager();
        _imGuiRenderSystem = new ImGuiRenderSystem();
        TextureLoader.Singleton.ReloadImGuiFontsTexture();
    }

    public void RequestReset() {
        _resetRequested = true;
    }

    private void PerformResetIfNeeded() {
        if (_resetRequested) {
            CreateContext();
            _resetRequested = false;
            Logger.Bruce("UI").Information("ImGui context reset.");
        }
    }

    public void BeforeUpdate(GameTime gameTime) {
        PerformResetIfNeeded();

        ImGui.SetCurrentContext(_imGuiContext);
        var io = ImGui.GetIO();
        io.DeltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        _imGuiInputManager.Update(gameTime);
    }

    public void AfterUpdate(GameTime gameTime) {
        // nothing yet
    }

    public void BeforeDraw(GameTime gameTime) {
        ImGui.SetCurrentContext(_imGuiContext);
        ImGui.NewFrame();
    }

    public void AfterDraw(GameTime gameTime) {
        ImGui.Render();

        DX11Params.Singleton.Context.OMSetRenderTargets(DX11Params.Singleton.BackBufferRTV);
        DX11Params.Singleton.Context.RSSetViewport(0, 0, DX11Params.Singleton.Width, DX11Params.Singleton.Height);

        _imGuiRenderSystem.Draw(ImGui.GetDrawData());
    }
}
