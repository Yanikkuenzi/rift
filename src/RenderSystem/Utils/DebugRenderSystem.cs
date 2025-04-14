using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Config;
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
        float viewportSize = 512; // Size of square viewport

        Viewport topLeft = new Viewport(0, 0, screenWidth / 2f, screenHeight / 2f);
        Viewport topRight = new Viewport(screenWidth / 2f, 0, screenWidth / 2f, screenHeight / 2f);
        Viewport bottomLeft = new Viewport(0, screenHeight / 2f, screenWidth / 2f, screenHeight / 2f);
        Viewport bottomRight = new Viewport(screenWidth * 0.75f, screenHeight * 0.75f, screenWidth * 0.25f, screenHeight * 0.25f); 
        Viewport FullScreen = new Viewport(0, 0, screenWidth, screenHeight);
        Viewport bottomRightSquare = new Viewport
        {
            X = screenWidth - viewportSize, // Bottom-right corner X
            Y = screenHeight - viewportSize, // Bottom-right corner Y
            Width = viewportSize,
            Height = viewportSize,
            MinDepth = 0.0f,
            MaxDepth = 1.0f
        };

        // DrawGBufferViewport(topLeft, "Albedo");
        // DrawGBufferViewport(topRight, "NormalMetallic");
        // DrawGBufferViewport(bottomRight, "Position");
        // DrawGBufferDepthStencil(bottomRight);
        // DrawLightViewport(bottomRight);
        // DrawShadowMapDSV(FullScreen);
        DrawShadowMapDSV(bottomRightSquare);
        // DrawRenderTargetViewport(bottomRightSquare, "shadowMapDebug");

    }

    private void DrawShadowMapDSV(Viewport viewport){
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;
        context.RSSetViewport(viewport);
        // context.RSSetViewport(new Viewport(
        //     0,
        //     0,
        //     (int)GameConfig.Graphics.shadowMapResolution,
        //     (int)GameConfig.Graphics.shadowMapResolution,
        //     0.0f,
        //     1.0f
        // ));

        

        // context.PSSetSamplers(0, new[] { SamplerStates.ShadowMap });

        RenderTargetManager.Singleton.PSSetShaderResource(context, "shadowMap",  0);

         assetLoader.SetVertexBuffer(context, "FullScreenQuad", 0);
        assetLoader.SetIndexBuffer(context, "FullScreenQuad", 0);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);


        assetLoader.SetVertexShader(context, "FullScreenQuad");
        // assetLoader.SetPixelShader(context, "LinearDepthStencil");
        assetLoader.SetPixelShader(context, "ShadowMapOrthoDebug");

        context.DrawIndexed(assetLoader.GetIndexCount("FullScreenQuad"), 0, 0);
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

    private void DrawRenderTargetViewport(Viewport viewport, string key){
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        context.RSSetViewport(viewport);

        RenderTargetManager.Singleton.PSSetShaderResource(context,key, 0);
        // set shader resource
        assetLoader.SetVertexShader(context, "fullScreenTriangle");
        assetLoader.SetPixelShader(context, "SingleSRV");
        context.Draw(3, 0);
    }
        private void BeginDraw(){
        ID3D11DeviceContext context = DX11Params.Singleton.Context;

        // context.ClearRenderTargetView(DX11Params.Singleton.BackBufferRTV, new Color4(0.0f, 0, 0, 0.0f));


     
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

