using Rift.Loaders;
using Rift.RenderSystem.Utils;
using System;
using ImGuiNET;
using Vortice.Mathematics;
using Vortice.DXGI;
using Microsoft.Xna.Framework;
using ImDrawIdx = System.UInt16;
using Rift.Backend;
using MonoGame.Extended.ECS;


namespace Rift.RenderSystem.Systems.UI
{
    class UIRenderSystem
    {
        private DX11Params _dx11Params;
        private AssetLoader _assetLoader;

        private ImGuiRenderSystem _imGuiRenderSystem;
        // private ImGuiInputHandler _imGuiInputHandler;
        private IntPtr _imGuiContext;
        public ImGuiInputManager manager;

        private StartMenu _startMenu;
        private LoadingScreen _loadingScreen;

        private GameHUD _gameHUD;

        private PauseScreen _pauseScreen;

        private VictoryScreen _victoryScreen;

        private ToggleItemTimerProcessingSystem _toggleItems;

        public UIRenderSystem(DX11Params dX11Params, WorldBuilder worldBuilder, AssetLoader assetLoader)
        {
            _dx11Params = dX11Params;
            _assetLoader = assetLoader;
            _imGuiContext = ImGui.CreateContext();
            ImGui.SetCurrentContext(_imGuiContext);

            _imGuiRenderSystem = new ImGuiRenderSystem(_dx11Params, _assetLoader);


            ImGui.GetIO().DisplaySize = new System.Numerics.Vector2(_dx11Params.Width, _dx11Params.Height);
            manager = new ImGuiInputManager();

            _toggleItems = new ToggleItemTimerProcessingSystem();


            _startMenu = new StartMenu();
            _loadingScreen = new LoadingScreen(_toggleItems);
            _gameHUD = new GameHUD(_toggleItems);
            _pauseScreen = new PauseScreen(_toggleItems);
            _victoryScreen = new VictoryScreen();

            
            worldBuilder.AddSystem(_toggleItems);
        }

        public void Update(GameTime gameTime)
        {

            ImGui.SetCurrentContext(_imGuiContext);
            var io = ImGui.GetIO();
            io.DeltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            manager.Update(gameTime);

            _startMenu.Update(gameTime);
            _loadingScreen.Update(gameTime);
            _gameHUD.Update(gameTime);
            _pauseScreen.Update(gameTime);
            _victoryScreen.Update(gameTime);
            // do update of screens here
        }


        private int _lastFrameHash = 0;


        bool HasImGuiChanged(ImDrawDataPtr drawData)
        {
            if (!drawData.Valid|| drawData.TotalVtxCount == 0) return false;

            int currentHash = 17;
            for (int n = 0; n < drawData.CmdListsCount; n++)
            {
                var cmdList = drawData.CmdLists[n];

                // Hash vertex buffer
                unsafe
                {
                    var vertexPtr = (byte*)cmdList.VtxBuffer.Data;
                    for (int i = 0; i < cmdList.VtxBuffer.Size * sizeof(ImDrawVert); i++)
                        currentHash = currentHash * 31 + vertexPtr[i];
                }

                // Hash index buffer
                unsafe
                {
                    var indexPtr = (byte*)cmdList.IdxBuffer.Data;
                    for (int i = 0; i < cmdList.IdxBuffer.Size * sizeof(ImDrawIdx); i++)
                        currentHash = currentHash * 31 + indexPtr[i];
                }
            }

            if (currentHash == _lastFrameHash) return false;

            _lastFrameHash = currentHash;
            return true;
        }
        public void Draw(GameTime gameTime)
        {

            ImGui.NewFrame();

            if(_startMenu.IsActive){
                _startMenu.Draw(gameTime);
            }

            if (_loadingScreen.IsActive){
                _loadingScreen.Draw(gameTime);
            }

            if (_gameHUD.IsActive){
                _gameHUD.Draw(gameTime);
            }

            if (_pauseScreen.IsActive){
                _pauseScreen.Draw(gameTime);
            }

            if (_victoryScreen.IsActive){
                _victoryScreen.Draw(gameTime);
            }

            ImGui.Render();

            _dx11Params.Context.OMSetRenderTargets(_dx11Params.BackBufferRTV);
            _dx11Params.Context.RSSetViewport(0, 0, _dx11Params.Width, _dx11Params.Height);

            _imGuiRenderSystem.Draw(ImGui.GetDrawData());
        }

    }
}
