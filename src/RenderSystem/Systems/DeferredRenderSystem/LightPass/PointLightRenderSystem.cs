using System;
using System.Numerics;
using System.Runtime.InteropServices;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;
using Rift.Components.Render;
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vector4 = System.Numerics.Vector4;

public sealed class PointLightRenderSystem : AEntitySetSystem<GameTime>
{
    private readonly string _pixelShader = "PointLightPBR";
    private readonly string _vertexShader = "FullScreenQuad";
    private readonly string _inputLayout = "FullScreenQuad";

    public PointLightRenderSystem(World world)
        : base(world.GetEntities().With<PointLightComponent>().AsSet(), false)
    {
        InitializeLightBuffer();
    }

    protected override void Update(GameTime state, ReadOnlySpan<Entity> entities)
    {
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        // Gather light data
        var lightCount = entities.Length;
        var lightDataArray = new PointLightData[lightCount];

        for (int i = 0; i < lightCount; i++)
        {
            lightDataArray[i] = entities[i].Get<PointLightComponent>().LightData;
        }

        // Upload to GPU
        BufferManager.Singleton.UpdateStructuredBuffer(context, "pointLightBuffer", lightDataArray);
        BufferManager.Singleton.UpdateConstantBuffer(context, "lightCount", new Vector4(lightCount, 0, 0, 0));

        // Set light buffers
        BufferManager.Singleton.PSSetConstantBuffer(context, "cameraPosition", 0);
        BufferManager.Singleton.PSSetConstantBuffer(context, "lightCount", 1);
        BufferManager.Singleton.PSSetStructuredBuffer(context, "pointLightBuffer", 5);

        // Set quad and shaders
        assetLoader.SetVertexBuffer(context, "FullScreenQuad", 0);
        assetLoader.SetIndexBuffer(context, "FullScreenQuad", 0);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

        assetLoader.SetInputLayout(context, _inputLayout);
        assetLoader.SetVertexShader(context, _vertexShader);
        assetLoader.SetPixelShader(context, _pixelShader);

        context.DrawIndexed(assetLoader.GetIndexCount("FullScreenQuad"), 0, 0);
    }

    private void InitializeLightBuffer()
    {
        ID3D11Device device = DX11Params.Singleton.Device;

        uint maxLights = 100;
        uint dataSize = (uint)Marshal.SizeOf<PointLightData>();

        BufferDescription bufferDesc = new BufferDescription
        {
            Usage = ResourceUsage.Dynamic,
            BindFlags = BindFlags.ShaderResource,
            CPUAccessFlags = CpuAccessFlags.Write,
            MiscFlags = ResourceOptionFlags.BufferStructured,
        };

        ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
        {
            Format = Format.Unknown,
            ViewDimension = ShaderResourceViewDimension.Buffer,
            Buffer = new BufferShaderResourceView
            {
                FirstElement = 0,
                NumElements = maxLights
            }
        };

        var constBufferDesc = new BufferDescription
        {
            Usage = ResourceUsage.Dynamic,
            BindFlags = BindFlags.ConstantBuffer,
            CPUAccessFlags = CpuAccessFlags.Write,
            MiscFlags = ResourceOptionFlags.None
        };

        BufferManager.Singleton.createStructuredBuffer<PointLightData>(device, "pointLightBuffer", bufferDesc, srvDesc, maxLights);
        BufferManager.Singleton.createConstantBuffer<Vector4>(device, "lightCount", constBufferDesc);
    }
}
