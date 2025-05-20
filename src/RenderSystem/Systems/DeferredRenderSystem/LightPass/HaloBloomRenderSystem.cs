
using Microsoft.Xna.Framework;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using DefaultEcs.System;

//maddie
// render system for light bloom effects and halos

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass {
public class HaloBloomRenderSystem : ISystem<GameTime>
{
    private string _pixelShader = "bloomEffectsPass";
    private string _vertexShader = "FullScreenQuad";
    private string _inputLayout = "FullScreenQuad";
    
    public bool IsEnabled { get; set; } = false;
    
    public void Update(GameTime state)
    {
        if (!IsEnabled)
            return;
            
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;
        
        // Set half-resolution render target
        context.OMSetRenderTargets(RenderTargetManager.Singleton.GetRenderTargetView("bloomEffectsPass"), 
        RenderTargetManager.Singleton.gBuffer.GetDepthStencil());
        context.ClearRenderTargetView(RenderTargetManager.Singleton.GetRenderTargetView("bloomEffectsPass"), 
        new Vortice.Mathematics.Color4(0, 0, 0, 0));
        
        // Set resources
        //RenderTargetManager.Singleton.PSSetShaderResource(context, "gPosition", 3);
        RenderTargetManager.Singleton.PSSetShaderResource(context, "gDepth", 5);
        BufferManager.Singleton.PSSetConstantBuffer(context, "HaloBuffer", 6);
        BufferManager.Singleton.PSSetConstantBuffer(context, "cameraProjection", 7);
        
        // Draw
        assetLoader.SetVertexBuffer(context, "FullScreenQuad", 0);
        assetLoader.SetIndexBuffer(context, "FullScreenQuad", 0);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
        assetLoader.SetInputLayout(context, _inputLayout);
        assetLoader.SetVertexShader(context, _vertexShader);
        assetLoader.SetPixelShader(context, _pixelShader);
        context.DrawIndexed(assetLoader.GetIndexCount("FullScreenQuad"), 0, 0);

        ID3D11ShaderResourceView[] nullViews = new ID3D11ShaderResourceView[12];
        context.PSSetShaderResources(0, nullViews);
    }
    
    public void Dispose() { }
}
}