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

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.MaterialPass;
public class MaterialInstanceRenderSystem : AEntityMultiMapSystem< GameTime, RenderKeyComponent>
{

public MaterialInstanceRenderSystem(World world)
    : base(world.GetEntities()
                .With<RenderInstanceComponent>()
                .With<TransformComponent>()
                .AsMultiMap<RenderKeyComponent>())
{
    InitializeInstanceBuffer();
    InitializeRenderComponentBuffer();
}

protected override void Update(GameTime gameTime, in RenderKeyComponent key,  ReadOnlySpan<Entity> entities){
    {

        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        var renderData = key.renderComponent;
        
        int num_visible_entities = entities.Length;
        for (int i = 0; i < entities.Length; i++) {
            if (!entities[i].Get<RenderInstanceComponent>().IsVisible) num_visible_entities--;
        }
        
        var offset = Matrix4x4.Transpose(renderData.MeshOffset);
        var instances = new Matrix4x4[num_visible_entities];
        var normals = new Matrix4x4[num_visible_entities];
        var materials = new int[num_visible_entities];
        for (int i = 0, j = 0; i < entities.Length; i++)
        {
            ref readonly Entity entity = ref entities[i];
            if (!entity.Get<RenderInstanceComponent>().IsVisible) continue;
            instances[j] = entity.Get<TransformComponent>().WorldMatrix;
            normals[j] = entity.Get<TransformComponent>().NormalMatrix;
            materials[j] = entity.Get<RenderInstanceComponent>().CurrentMaterialIndex;
            j++;
        }


        int instanceCount = instances.Length;

        if (instanceCount == 0)
            return;

        BufferManager.Singleton.UpdateConstantBuffer(context, "meshOffset", offset);
        BufferManager.Singleton.UpdateStructuredBuffer(context, "worldMatrices", instances);
        BufferManager.Singleton.UpdateStructuredBuffer(context, "normalMatrices", normals);

        BufferManager.Singleton.UpdateStructuredBuffer(context, "materialIndices", materials);
        BufferManager.Singleton.VSSetStructuredBuffer(context, "worldMatrices", 0);
        BufferManager.Singleton.VSSetStructuredBuffer(context, "normalMatrices", 1);
        BufferManager.Singleton.PSSetStructuredBuffer(context, "materialIndices", 2);
        BufferManager.Singleton.VSSetConstantBuffer(context, "meshOffset", 1);
        MaterialLoaderNew.Singleton.setPixelShaderResources(context);

        assetLoader.SetInputLayout(context, renderData.InputLayout);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

        context.IASetVertexBuffer(0, renderData.VertexBuffer,  (uint)Marshal.SizeOf<VertexData>());
        context.IASetIndexBuffer(renderData.IndexBuffer, Format.R32_UInt, 0);

        // **Set shaders**
        assetLoader.SetVertexShader(context, renderData.VertexShader);
        assetLoader.SetPixelShader(context, renderData.PixelShader);

        

        BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);

        context.DrawIndexedInstanced(renderData.IndexCount, (uint)instanceCount, 0, 0, 0);
    
        
    }}


    private void InitializeInstanceBuffer()
    {

        uint maxInstances = 100;

        BufferDescription instanceBufferDesc = new BufferDescription
        {
            Usage = ResourceUsage.Dynamic,  // Allows CPU writes
            BindFlags = BindFlags.ShaderResource,  // Use it in shaders
            CPUAccessFlags = CpuAccessFlags.Write, // Allows CPU modification
            MiscFlags = ResourceOptionFlags.BufferStructured
        };

        ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
        {
            Format = Format.Unknown, // For structured buffers, use "Unknown"
            ViewDimension = ShaderResourceViewDimension.Buffer,
            Buffer = new BufferShaderResourceView
            {
                FirstElement = 0
            }
        };

        ID3D11Device device = DX11Params.Singleton.Device;
        BufferManager.Singleton.createStructuredBuffer<Matrix4x4>(device, "worldMatrices", instanceBufferDesc, srvDesc, maxInstances);
        BufferManager.Singleton.createStructuredBuffer<int>(device, "materialIndices", instanceBufferDesc, srvDesc, maxInstances);
        BufferManager.Singleton.createStructuredBuffer<Matrix4x4>(device, "normalMatrices", instanceBufferDesc, srvDesc, maxInstances);

    }

    private void InitializeRenderComponentBuffer(){
        BufferDescription BufferDesc = new BufferDescription
        {
            Usage = ResourceUsage.Dynamic,                
            BindFlags = BindFlags.ConstantBuffer,         
            CPUAccessFlags = CpuAccessFlags.Write,        
            MiscFlags = ResourceOptionFlags.None,
            StructureByteStride = 0
        };
        ID3D11Device device = DX11Params.Singleton.Device;
        BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "meshOffset", BufferDesc);
    }
}

