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
public class SSAORenderSystem  : ISystem<GameTime> 
{

    private string _pixelShader = "IBL";
    private string _vertexShader = "FullScreenQuad";
    private string _inputLayout = "FullScreenQuad";
    public SSAORenderSystem()
    {

    }

    public bool IsEnabled { get; set; } = false;

    public void Update(GameTime state)
    {
         if (!IsEnabled)
                return;

        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;
    }

    public void Dispose()
    {
        throw new System.NotImplementedException();
    }
}

