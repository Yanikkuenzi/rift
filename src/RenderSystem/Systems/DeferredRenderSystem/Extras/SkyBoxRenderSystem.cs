using System;
using System.Drawing.Text;
using System.Numerics;
using System.Runtime.InteropServices;
using DefaultEcs.System;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;

namespace Rift.RenderSystem;

public class SkyBoxRenderSystem : ISystem<GameTime> {


    private ID3D11Buffer _vertexBuffer;
    private ID3D11Buffer _indexBuffer;

    private string _vertexShader = "CubeMap";
    private string _pixelShader = "CubeMap";
    private string _inputLayout = "CubeMap";

    private uint _indexCount;
    public SkyBoxRenderSystem(){
        AssetLoader assetLoader = AssetLoader.Singleton;


        _vertexBuffer = assetLoader.GetVertexBuffer("cube");
        _indexBuffer = assetLoader.GetIndexBuffer("cube");
        _indexCount = assetLoader.GetIndexCount("cube");

        IsEnabled = GameConfig.Graphics.skyBoxEnabled;

    }

    public bool IsEnabled { get; set; } = true;

    public void PreUpdate(GameTime state){
        ID3D11DeviceContext context = DX11Params.Singleton.Context;

        context.OMSetRenderTargets(DX11Params.Singleton.BackBufferRTV, RenderTargetManager.Singleton.gBuffer.GetDepthStencil());
        context.RSSetViewport(new Viewport(
                0,
                0,
                (int)DX11Params.Singleton.Width,
                (int)DX11Params.Singleton.Height,
                0.0f,
                1.0f
            ));
        context.OMSetBlendState(BlendStates.BlendDisabled);
        context.OMSetDepthStencilState(DepthStencilStates.DepthEnabled);
        context.RSSetState(RasterizerStates.NoCull);
        context.PSSetSampler(0, SamplerStates.LinearClamp);
    }
    public void Update(GameTime state)
    {      
         if (!IsEnabled)
                return;

        PreUpdate(state);
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        
        // **Set Pipeline States**
        assetLoader.SetInputLayout(context, _inputLayout);
         
        assetLoader.SetVertexBuffer(context, "FullScreenQuad", 0);
        assetLoader.SetIndexBuffer(context, "FullScreenQuad", 0);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
        assetLoader.SetVertexShader(context, _vertexShader);
        assetLoader.SetPixelShader(context, _pixelShader);
        
        BufferManager.Singleton.VSSetConstantBuffer(context, "cameraInversProjection", 0);
        BufferManager.Singleton.VSSetConstantBuffer(context, "SkyboxWorld", 1);

        AssetLoader.Singleton.PSSetCubeMap(context, GameConfig.Graphics.skyBoxName, 0);
        // AssetLoader.Singleton.PSSetPreFilteredEnv(context, "Sky", 0);
        // AssetLoader.Singleton.PSSetIrradianceMap(context, "Sky",0);

        context.DrawIndexed(assetLoader.GetIndexCount("FullScreenQuad"), 0, 0);
    
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }
}