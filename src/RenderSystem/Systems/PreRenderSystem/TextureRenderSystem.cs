using System;
using System.Numerics;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Rift.RenderSystem.Utils;
using System.Runtime.InteropServices; // Your DDSLoader class
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

namespace Rift.RenderSystem;
public class TextureRenderSystem : ISystem<GameTime>
{

    private ID3D11ShaderResourceView _textureSRV;

    private ID3D11SamplerState _samplerState;
    private string _vertexShader = "TextureDebug";
    private string _pixelShader = "TextureDebug";
    private string _inputLayout = "TextureDebug";
    public TextureRenderSystem()
    {
        AssetLoader assetLoader = AssetLoader.Singleton;
        // _textureSRV = assetLoader.GetTextureShaderResourceView("TextureDebug");
        // CubeMapLoader.Singleton.EquiRectuanglarMaps.TryGetValue("Sky", out _textureSRV);
        _textureSRV = AssetLoader.Singleton.GetTextureShaderResourceView("TextureDebug");
        // _textureSRV = CubeMapLoader.Singleton.BRDFLUTSRV;



    }

    public bool IsEnabled { get; set; } = false;

    public void Update(GameTime state)
    {
        if (!IsEnabled)
            return;
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        BeginDraw();

        
        BufferManager.Singleton.UpdateConstantBuffer(context, "cameraProjection", Matrix4x4.Identity);

        assetLoader.SetInputLayout(context, _inputLayout);


        assetLoader.SetIndexBuffer(context, "FullScreenQuad", 0);
        assetLoader.SetVertexBuffer(context, "FullScreenQuad", 0);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

        assetLoader.SetVertexShader(context, _vertexShader);
        assetLoader.SetPixelShader(context, _pixelShader);
        BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);

        context.PSSetShaderResource(0, _textureSRV);
        context.PSSetSampler(0, _samplerState);


        context.DrawIndexed(assetLoader.GetIndexCount("FullScreenQuad"), 0, 0);
    }

    private void BeginDraw(){
        ID3D11DeviceContext context = DX11Params.Singleton.Context;

        context.ClearRenderTargetView( DX11Params.Singleton.BackBufferRTV, new Vortice.Mathematics.Color4(0));
        context.OMSetRenderTargets(DX11Params.Singleton.BackBufferRTV, RenderTargetManager.Singleton.gBuffer.GetDepthStencil());
        context.ClearRenderTargetView(DX11Params.Singleton.BackBufferRTV, new Vortice.Mathematics.Color4(0, 0, 0, 1));
        context.RSSetViewport(0, 0, DX11Params.Singleton.Width, DX11Params.Singleton.Height, 0.0f, 1.0f);

        context.OMSetBlendState(BlendStates.BlendDisabled);
        context.RSSetState(RasterizerStates.NoCull);
        context.OMSetDepthStencilState(DepthStencilStates.DepthDisabled);
        context.PSSetSampler(0, SamplerStates.LinearClamp);

    }


    public void Dispose()
    {
        return;
    }

   
}
