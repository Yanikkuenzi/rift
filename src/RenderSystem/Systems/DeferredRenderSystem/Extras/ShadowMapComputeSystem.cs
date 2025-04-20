using System;
using System.Numerics;
using System.Runtime.InteropServices;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;
using Rift.Components;
using Rift.Components.Render;
using Rift.Loaders;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D;
using Vortice.DXGI;
using Vortice.Direct3D11;

public sealed class ShadowMapComputeSystem : AEntityMultiMapSystem< GameTime, RenderKeyComponent>
{
    public ShadowMapComputeSystem(World world)
        : base(world.GetEntities()
                    .With<RenderInstanceComponent>()
                    .With<TransformComponent>()
                    .AsMultiMap<RenderKeyComponent>())
    {
    }

    protected override void PreUpdate(GameTime state)
    {
        BeginDraw();
    }

    protected override void Update(GameTime gameTime, in RenderKeyComponent key,  ReadOnlySpan<Entity> entities){
        var renderData = key.renderComponent;
        
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        var offset = Matrix4x4.Transpose(renderData.MeshOffset);
        var instances = new Matrix4x4[entities.Length];

        for (int i = 0; i < entities.Length; i++)
        {
            ref readonly Entity entity = ref entities[i];
            instances[i] = entity.Get<TransformComponent>().WorldMatrix;
        }

        
        foreach (ref readonly var entity in entities)
        {
            var instance = entity.Get<RenderInstanceComponent>();
            instance.reset(); // Your custom per-frame reset logic
        }

        if (instances.Length == 0)
            return;

        BufferManager.Singleton.UpdateConstantBuffer(context, "meshOffset", offset);
        BufferManager.Singleton.UpdateStructuredBuffer(context, "worldMatrices", instances);
        BufferManager.Singleton.VSSetStructuredBuffer(context, "worldMatrices", 0);
        BufferManager.Singleton.VSSetConstantBuffer(context, "meshOffset", 1);

        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
        context.IASetVertexBuffer(0, renderData.VertexBuffer, (uint)Marshal.SizeOf<VertexData>());
        context.IASetIndexBuffer(renderData.IndexBuffer, Format.R32_UInt, 0);

        assetLoader.SetInputLayout(context, "ShadowMapBasic");
        assetLoader.SetVertexShader(context, "ShadowMapBasic");
        context.PSSetShader(null); // depth-only pass

        context.DrawIndexedInstanced(renderData.IndexCount, (uint)instances.Length, 0, 0, 0);
    }


    private void BeginDraw()
    {
        ID3D11DeviceContext context = DX11Params.Singleton.Context;

        var dsv = RenderTargetManager.Singleton.GetDepthStencil("shadowMap");
        var dummyRTV = RenderTargetManager.Singleton.GetRenderTargetView("shadowMapDebug");

        context.OMSetRenderTargets(renderTargetView: null, dsv);
        context.ClearRenderTargetView(dummyRTV, new Vortice.Mathematics.Color4(0, 0, 0, 0));
        RenderTargetManager.Singleton.ClearDepthStencil(context, "shadowMap");

        context.OMSetBlendState(BlendStates.BlendDisabled);
        context.OMSetDepthStencilState(DepthStencilStates.DepthWriteEnabled);
        context.RSSetState(RasterizerStates.BackFaceCull);
    }
}