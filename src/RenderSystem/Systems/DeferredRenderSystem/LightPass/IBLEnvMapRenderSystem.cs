using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;

using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using MapFlags = Vortice.Direct3D11.MapFlags;

using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using Rift.Components.Render;

using Vector4 = System.Numerics.Vector4;
using Rift.Config;
using DefaultEcs.System;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass;
public sealed class IBLEnvMapRenderSystem  : ISystem<GameTime>
{

    private string _pixelShader = "IBL";
    private string _vertexShader = "FullScreenQuad";
    private string _inputLayout = "FullScreenQuad";
    public IBLEnvMapRenderSystem()
    {
        IsEnabled = GameConfig.Graphics.skyBoxEnabled;
    }

    public bool IsEnabled { get; set; } = false;

    

    public void Update(GameTime state)
    {
        if (!IsEnabled)
            return;
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;


        BufferManager.Singleton.PSSetConstantBuffer(context, "cameraPosition", 0);
        BufferManager.Singleton.PSSetConstantBuffer(context, "SkyboxIBLRot", 1);

        assetLoader.PSSetIrradianceMap(context, GameConfig.Graphics.skyBoxName, 6);
        assetLoader.PSSetPreFilteredEnvMap(context, GameConfig.Graphics.skyBoxName, 7);
        assetLoader.PSSetBRDFLUT(context, 8);
        

        assetLoader.SetVertexBuffer(context, "FullScreenQuad", 0);
        assetLoader.SetIndexBuffer(context, "FullScreenQuad", 0);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

        assetLoader.SetInputLayout(context, _inputLayout);
        assetLoader.SetVertexShader(context, _vertexShader);
        assetLoader.SetPixelShader(context, _pixelShader);

        context.DrawIndexed(assetLoader.GetIndexCount("FullScreenQuad"), 0, 0);
    }

    public void Dispose()
    {
        return;
    }
}

