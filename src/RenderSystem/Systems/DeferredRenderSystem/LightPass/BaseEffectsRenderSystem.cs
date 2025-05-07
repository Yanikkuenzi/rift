
using Microsoft.Xna.Framework;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using DefaultEcs.System;

//maddie
// render system for base effects (lighting, edge detection, SSAO, fog)
namespace Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass {
public class BaseEffectsRenderSystem : ISystem<GameTime>
{
    private string _pixelShader = "baseEffects";
    private string _vertexShader = "FullScreenQuad";
    private string _inputLayout = "FullScreenQuad";
    
    public bool IsEnabled { get; set; } = true;
    
    public void Update(GameTime state)
    {
        if (!IsEnabled)
            return;
            
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;


        context.OMSetRenderTargets(RenderTargetManager.Singleton.GetRenderTargetView("baseEffects"), 
            RenderTargetManager.Singleton.gBuffer.GetDepthStencil());
        context.ClearRenderTargetView(RenderTargetManager.Singleton.GetRenderTargetView("baseEffects"), 
            new Vortice.Mathematics.Color4(0, 0, 0, 0));
                
        // resources
        RenderTargetManager.Singleton.PSSetShaderResource(context, "lightDirect", 9);
        RenderTargetManager.Singleton.PSSetShaderResource(context, "lightIndirect", 10);
        //RenderTargetManager.Singleton.PSSetShaderResource(context, "gPosition", 3);
        RenderTargetManager.Singleton.PSSetShaderResource(context, "gDepth", 5);
        BufferManager.Singleton.PSSetConstantBuffer(context, "cameraPosition", 0);
        
        // draw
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