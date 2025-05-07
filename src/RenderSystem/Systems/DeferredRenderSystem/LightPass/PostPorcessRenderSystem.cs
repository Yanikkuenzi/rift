
using Microsoft.Xna.Framework;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using DefaultEcs.System;

//maddie
// render system for post processing effects like vignette ans saturation
namespace Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass {

public class PostProcessRenderSystem : ISystem<GameTime>
{
    private string _compositionPostProcessShader = "postProcessing";
    private string _vertexShader = "FullScreenQuad";
    private string _inputLayout = "FullScreenQuad";
   
    public bool IsEnabled { get; set; } = true;
   
    public void Update(GameTime state)
    {
        if (!IsEnabled)
            return;
           
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        ID3D11DepthStencilView depthStencilView = RenderTargetManager.Singleton.gBuffer.GetDepthStencil();
        ID3D11RenderTargetView backBuffer = DX11Params.Singleton.BackBufferRTV;
        context.OMSetRenderTargets(new ID3D11RenderTargetView[] { backBuffer }, depthStencilView);
        context.ClearRenderTargetView(backBuffer, new Vortice.Mathematics.Color4(0, 0, 0, 0));
        
        RenderTargetManager.Singleton.PSSetShaderResource(context, "baseEffects", 0);
        RenderTargetManager.Singleton.PSSetShaderResource(context, "bloomEffectsPass", 1); 
        
        assetLoader.SetVertexBuffer(context, "FullScreenQuad", 0);
        assetLoader.SetIndexBuffer(context, "FullScreenQuad", 0);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
        assetLoader.SetInputLayout(context, _inputLayout);
        assetLoader.SetVertexShader(context, _vertexShader);
        assetLoader.SetPixelShader(context, _compositionPostProcessShader);
        context.DrawIndexed(assetLoader.GetIndexCount("FullScreenQuad"), 0, 0);
        
        RenderTargetManager.Singleton.SetRenderTarget(context, null); // Back buffer
        
        RenderTargetManager.Singleton.PSSetShaderResource(context, "postProcessing", 0);
        
        context.DrawIndexed(assetLoader.GetIndexCount("FullScreenQuad"), 0, 0);
        ID3D11ShaderResourceView[] nullViews = new ID3D11ShaderResourceView[12];
        context.PSSetShaderResources(0, nullViews);

        context.PSSetShaderResources(0, nullViews);

    }
   
    public void Dispose() { }
}
}
