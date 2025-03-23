using Rift.Loaders;
using Rift.RenderSystem.Utils;
using System;
using ImGuiNET;
using Vortice.Mathematics;
using Vortice.DXGI;
using Microsoft.Xna.Framework;
using ImDrawIdx = System.UInt16;
using Rift.Backend;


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

        public UIRenderSystem(DX11Params dX11Params, AssetLoader assetLoader)
        {
            _dx11Params = dX11Params;
            _assetLoader = assetLoader;
            _imGuiContext = ImGui.CreateContext();
            ImGui.SetCurrentContext(_imGuiContext);

            _imGuiRenderSystem = new ImGuiRenderSystem(_dx11Params, _assetLoader);


            ImGui.GetIO().DisplaySize = new System.Numerics.Vector2(_dx11Params.Width, _dx11Params.Height);
            manager = new ImGuiInputManager();
        }

        public void Update(GameTime gameTime)
        {

            ImGui.SetCurrentContext(_imGuiContext);
            var io = ImGui.GetIO();
            io.DeltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            manager.Update(gameTime);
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
        public void Draw()
        {

            ImGui.NewFrame();
            ImGui.ShowDemoWindow();
            ImGui.Render();

            _dx11Params.Context.OMSetRenderTargets(_dx11Params.BackBufferRTV);
            _dx11Params.Context.RSSetViewport(0, 0, _dx11Params.Width, _dx11Params.Height);

            _imGuiRenderSystem.Draw(ImGui.GetDrawData());
        }

    }
}
