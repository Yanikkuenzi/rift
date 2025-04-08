using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;

namespace Rift.RenderSystem.Systems;

public class DebugRenderSystem
{

    private ID3D11BlendState _blendState;
    private ID3D11RasterizerState _rasterState;
    private ID3D11DepthStencilState _depthStencilState;
    private ID3D11SamplerState _samplerState;


  
    public DebugRenderSystem()
    {
        
        InitRenderStates();



    }

    public void Draw(GameTime gameTime)
    {
        
        BeginDraw();
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;
        Viewport topLeft = new Viewport(0, 0, screenWidth / 2f, screenHeight / 2f);
        Viewport topRight = new Viewport(screenWidth / 2f, 0, screenWidth / 2f, screenHeight / 2f);
        Viewport bottomLeft = new Viewport(0, screenHeight / 2f, screenWidth / 2f, screenHeight / 2f);
        Viewport bottomRight = new Viewport(screenWidth / 2f, screenHeight / 2f, screenWidth / 2f, screenHeight / 2f); 
        


        DrawGBufferViewport(topLeft, "Albedo");
        DrawGBufferViewport(topRight, "NormalMetallic");
        DrawGBufferViewport(bottomLeft, "Emissive");
        DrawGBufferDepthStencil(bottomRight);



    }

    private void DrawGBufferDepthStencil(Viewport viewport){
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;
        context.RSSetViewport(viewport);

        context.PSSetShaderResource(0, RenderTargetManager.Singleton.gBuffer.GetDepthStencilSRV());
        assetLoader.SetVertexShader(context, "fullScreenTriangle");
        assetLoader.SetPixelShader(context, "LinearDepthStencil");
        context.Draw(3, 0);

    }

    private void DrawGBufferViewport(Viewport viewport, string key){
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        context.RSSetViewport(viewport);

        RenderTargetManager.Singleton.gBuffer.PSSetShaderResource(context, key, 0);
        // set shader resource
        assetLoader.SetVertexShader(context, "fullScreenTriangle");
        assetLoader.SetPixelShader(context, "SingleSRV");

        context.Draw(3, 0);
    }

        private void BeginDraw(){
        ID3D11DeviceContext context = DX11Params.Singleton.Context;

        context.ClearRenderTargetView(DX11Params.Singleton.BackBufferRTV, new Color4(0.0f, 0, 0, 0.0f));


     
        context.OMSetRenderTargets(DX11Params.Singleton.BackBufferRTV);


        context.OMSetBlendState(_blendState);
        context.OMSetDepthStencilState(_depthStencilState);
        context.RSSetState(_rasterState);
        context.PSSetSamplers(0, new[] { _samplerState });
        AssetLoader.Singleton.PSSetTextureArray(context, 0);
        context.PSSetShaderResource(1, AssetLoader.Singleton.GetMaterialBuffer());
    }

    private void InitRenderStates(){
        _blendState = BlendStates.BlendDisabled;
        _rasterState = RasterizerStates.NoCull;
        _depthStencilState = DepthStencilStates.DepthDisabled;
        _samplerState = SamplerStates.LinearClamp;
    }
}

