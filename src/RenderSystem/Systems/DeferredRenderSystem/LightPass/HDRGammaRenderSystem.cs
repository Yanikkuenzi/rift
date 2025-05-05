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
using Vector3 = System.Numerics.Vector3;

using Rift.Config;
using System.Numerics;
using DefaultEcs.System;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass;
public class HDRGammaRenderSystem : ISystem<GameTime> 
{


    private string _pixelShader = "AtmosphericEffect";
    private string _vertexShader = "FullScreenQuad";
    private string _inputLayout = "FullScreenQuad";


    public HDRGammaRenderSystem()
    {

    }

    public bool IsEnabled { get; set; } = true;



    public void Update(GameTime state)
    {
         if (!IsEnabled)
                return;

        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;
        RenderTargetManager.Singleton.PSSetShaderResource(context,"lightDirect", 9);
        RenderTargetManager.Singleton.PSSetShaderResource(context,"lightIndirect", 10);
        RenderTargetManager.Singleton.PSSetShaderResource(context,"shadowMap", 11);
        //RenderTargetManager.Singleton.PSSetShaderResource(context, "gNormals", 4);
        RenderTargetManager.Singleton.PSSetShaderResource(context, "gDepth", 5);

        BufferManager.Singleton.PSSetConstantBuffer(context, "cameraPosition", 0);
        BufferManager.Singleton.PSSetConstantBuffer(context, "LightModelViewMatrix", 1);
        BufferManager.Singleton.PSSetConstantBuffer(context, "ShadowLightPosition", 2);
        BufferManager.Singleton.PSSetConstantBuffer(context, "HaloBuffer", 6);
        BufferManager.Singleton.PSSetConstantBuffer(context, "cameraProjection", 7);


        assetLoader.SetVertexBuffer(context, "FullScreenQuad", 0);
        assetLoader.SetIndexBuffer(context, "FullScreenQuad", 0);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

        assetLoader.SetInputLayout(context, _inputLayout);
        assetLoader.SetVertexShader(context, _vertexShader);
        assetLoader.SetPixelShader(context, _pixelShader);

        context.DrawIndexed(assetLoader.GetIndexCount("FullScreenQuad"), 0, 0);

        DrawDebug();

    }
    public void DrawDebug(){
        
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;
        ID3D11RenderTargetView shadowDebug = RenderTargetManager.Singleton.GetRenderTargetView("shadowMapDebug");

        ID3D11DepthStencilView gbufferDepth = RenderTargetManager.Singleton.gBuffer.GetDepthStencil();
        context.ClearRenderTargetView(shadowDebug, new Vortice.Mathematics.Color4(0));
        context.OMSetRenderTargets(shadowDebug, gbufferDepth);

        assetLoader.SetInputLayout(context, "FullScreenQuad");
        assetLoader.SetVertexShader(context, "FullScreenQuad");
        assetLoader.SetPixelShader(context, "ShadowLightSpaceDebug");


        context.DrawIndexed(assetLoader.GetIndexCount("FullScreenQuad"), 0, 0);

    }



    public void Dispose()
    {
        throw new System.NotImplementedException();
    }
}

