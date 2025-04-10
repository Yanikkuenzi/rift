using System;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;

using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;

using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;

using MapFlags = Vortice.Direct3D11.MapFlags;
using Rift.Loaders;
using Rift.Components;
using Rift.Components.Render;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.MaterialPass
{
    public class DynamicInstancedRenderSystem : EntityDrawSystem
    {
        private ComponentMapper<RenderInstanceComponent> _instanceMapper;
        private ComponentMapper<TransformComponent> _transformMapper;
        private CameraBuffer _camera;

        private StructuredBuffer<Matrix4x4> _instanceBuffer;
        public DynamicInstancedRenderSystem(
            CameraBuffer cameraBuffer
        ) : base(Aspect.All(typeof(RenderInstanceComponent), typeof(TransformComponent)))
        {
            _camera = cameraBuffer;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _instanceMapper = mapperService.GetMapper<RenderInstanceComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            InitializeInstanceBuffer();
        }

        public override void Draw(GameTime gameTime)
        {

            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            AssetLoader assetLoader = AssetLoader.Singleton;

            try
            {

                // **Step 2: Render Scene into Albedo Buffer**
                var renderGroups = ActiveEntities.Where(e => _instanceMapper.Get(e).IsVisible).GroupBy(e => _instanceMapper.Get(e).RenderData);
                foreach (var renderGroup in renderGroups)
                {
                    RenderComponent renderData = renderGroup.Key;
                    var instances = renderGroup.Select(e => _transformMapper.Get(e).WorldMatrix).ToArray();
                    int instanceCount = instances.Length;

                    if (instanceCount == 0)
                        continue; // No instances, skip

                    // **Update instance buffer**
                    _instanceBuffer.Update(context, instances);

                    // **Bind instance buffer as Shader Resource**
                    _instanceBuffer.VSSetShaderResource(context, 0);
                    // **Set pipeline state**

                    assetLoader.SetInputLayout(context, renderData.InputLayout);
                    context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
                    context.IASetVertexBuffer(0, renderData.VertexBuffer,  (uint)Marshal.SizeOf<VertexData>());

                    context.IASetIndexBuffer(renderData.IndexBuffer, Format.R32_UInt, 0);

                    // **Set shaders**
                    assetLoader.SetVertexShader(context, renderData.VertexShader);
                    assetLoader.SetPixelShader(context, renderData.PixelShader);

                    BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);

                    // **Render all instances**
                    context.DrawIndexedInstanced(renderData.IndexCount, (uint)instanceCount, 0, 0, 0);
                }
            }
            catch (Exception ex)
            {
                Logger.Bruce("Render").Error($"Draw() Failed: {ex.Message}");
            }
        }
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

            _instanceBuffer = new StructuredBuffer<Matrix4x4>(DX11Params.Singleton.Device, instanceBufferDesc,
                srvDesc, maxInstances);
        }
    }
}
