// using System;
// using ImGuiNET;
// using Microsoft.Xna.Framework;
// using Rift.Backend;
// using Rift.RenderSystem.Systems.UI;
// using Rift.RenderSystem.Utils;
// using ImDrawIdx = System.UInt16;

// class ImGuiManager {
//         private static ImGuiManager _instance;


//         public static ImGuiManager Singleton{
//             get{
//                 if (_instance == null){
//                     throw new System.Exception("TextureLoader not Initialized");
//                 }
//                 return _instance;
//             }
//         }

//         private ImGuiManager(){
//             _imGuiContext = ImGui.CreateContext();
//             ImGui.SetCurrentContext(_imGuiContext);

//             _imGuiInputManager = new ImGuiInputManager();
//             ImGui.GetIO().DisplaySize = new System.Numerics.Vector2(DX11Params.Singleton.Width, DX11Params.Singleton.Height);
//             _imGuiRenderSystem = new ImGuiRenderSystem();

           
//         }

//         public static void Initialize(){
//             if (_instance != null){
//                 throw new InvalidOperationException("TextureLoader Is already Initialized");
//             }
//             _instance = new ImGuiManager();
//             _instance.InitalizeInternal();
//         }

//         private IntPtr _imGuiContext;
//         public ImGuiInputManager _imGuiInputManager;
//         private ImGuiRenderSystem _imGuiRenderSystem;
//         private int _lastFrameHash = 0;

//         public void InitalizeInternal(){
          

//         }

//         public void BeforeUpdate(GameTime gameTime){
//             ImGui.SetCurrentContext(_imGuiContext);
//             var io = ImGui.GetIO();
//             io.DeltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
//             _imGuiInputManager.Update(gameTime);
//         }

//         public void AfterUpdate(GameTime gameTime){
//             // Nothing Yet
//         }

//         public void BeforeDraw(GameTime gameTime){
//             ImGui.NewFrame();
//         }

//         public void AfterDraw(GameTime gameTime){
//             ImGui.Render();

//             DX11Params.Singleton.Context.OMSetRenderTargets(DX11Params.Singleton.BackBufferRTV);
//             DX11Params.Singleton.Context.RSSetViewport(0, 0, DX11Params.Singleton.Width, DX11Params.Singleton.Height);

//             _imGuiRenderSystem.Draw(ImGui.GetDrawData());
//         }



//         bool HasImGuiChanged(ImDrawDataPtr drawData)
//         {
//             if (!drawData.Valid|| drawData.TotalVtxCount == 0) return false;

//             int currentHash = 17;
//             for (int n = 0; n < drawData.CmdListsCount; n++)
//             {
//                 var cmdList = drawData.CmdLists[n];

//                 // Hash vertex buffer
//                 unsafe
//                 {
//                     var vertexPtr = (byte*)cmdList.VtxBuffer.Data;
//                     for (int i = 0; i < cmdList.VtxBuffer.Size * sizeof(ImDrawVert); i++)
//                         currentHash = currentHash * 31 + vertexPtr[i];
//                 }

//                 // Hash index buffer
//                 unsafe
//                 {
//                     var indexPtr = (byte*)cmdList.IdxBuffer.Data;
//                     for (int i = 0; i < cmdList.IdxBuffer.Size * sizeof(ImDrawIdx); i++)
//                         currentHash = currentHash * 31 + indexPtr[i];
//                 }
//             }

//             if (currentHash == _lastFrameHash) return false;

//             _lastFrameHash = currentHash;
//             return true;
//         }


// }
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

    bool HasImGuiChanged(ImDrawDataPtr drawData) {
        if (!drawData.Valid || drawData.TotalVtxCount == 0)
            return false;

        int currentHash = 17;

        for (int n = 0; n < drawData.CmdListsCount; n++) {
            var cmdList = drawData.CmdLists[n];

            unsafe {
                var vertexPtr = (byte*)cmdList.VtxBuffer.Data;
                for (int i = 0; i < cmdList.VtxBuffer.Size * sizeof(ImDrawVert); i++)
                    currentHash = currentHash * 31 + vertexPtr[i];

                var indexPtr = (byte*)cmdList.IdxBuffer.Data;
                for (int i = 0; i < cmdList.IdxBuffer.Size * sizeof(ImDrawIdx); i++)
                    currentHash = currentHash * 31 + indexPtr[i];
            }
        }

        if (currentHash == _lastFrameHash)
            return false;

        _lastFrameHash = currentHash;
        return true;
    }
}
