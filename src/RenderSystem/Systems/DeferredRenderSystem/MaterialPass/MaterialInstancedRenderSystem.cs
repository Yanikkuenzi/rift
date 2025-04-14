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
    public class MaterialInstanceRenderSystem : EntityDrawSystem
    {


        private ComponentMapper<RenderInstanceComponent> _instanceMapper;
        private ComponentMapper<TransformComponent> _transformMapper;
        private CameraBuffer _camera;



        public MaterialInstanceRenderSystem(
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
            InitializeRenderComponentBuffer();
        }

        public override void Draw(GameTime gameTime)
        {

            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            AssetLoader assetLoader = AssetLoader.Singleton;

            try
            {

                // **Step 2: Render Scene into Albedo Buffer**
                var renderGroups = ActiveEntities.GroupBy(e => _instanceMapper.Get(e).RenderData);

                foreach (var renderGroup in renderGroups)
                {
                    RenderComponent renderData = renderGroup.Key;
                    
                    var offset =  Matrix4x4.Transpose(renderData.MeshOffset);
                    var instances = renderGroup.Select(e => _transformMapper.Get(e).WorldMatrix).ToArray();
                    var normals = renderGroup.Select(e => _transformMapper.Get(e).NormalMatrix).ToArray();

                    var materials = renderGroup.Select(e => _instanceMapper.Get(e).CurrentMaterialIndex).ToArray();
                    // reset the colors
                    renderGroup.Select(entity =>
                                {
                                    var instance = _instanceMapper.Get(entity);
                                    instance.reset(); // Custom method
                                    return true; // dummy return to satisfy Select
                                }).ToArray();


                    int instanceCount = instances.Length;

                    if (instanceCount == 0)
                        continue; // No instances, skip

                    BufferManager.Singleton.UpdateConstantBuffer(context, "meshOffset", offset);
                    BufferManager.Singleton.UpdateStructuredBuffer(context, "worldMatrices", instances);
                    BufferManager.Singleton.UpdateStructuredBuffer(context, "normalMatrices", normals);

                    BufferManager.Singleton.UpdateStructuredBuffer(context, "materialIndices", materials);
                    BufferManager.Singleton.VSSetStructuredBuffer(context, "worldMatrices", 0);
                    BufferManager.Singleton.VSSetStructuredBuffer(context, "normalMatrices", 1);
                    BufferManager.Singleton.PSSetStructuredBuffer(context, "materialIndices", 2);
                    BufferManager.Singleton.VSSetConstantBuffer(context, "meshOffset", 1);


                    assetLoader.SetInputLayout(context, renderData.InputLayout);
                    context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

                    context.IASetVertexBuffer(0, renderData.VertexBuffer,  (uint)Marshal.SizeOf<VertexData>());
                    context.IASetIndexBuffer(renderData.IndexBuffer, Format.R32_UInt, 0);

                    // **Set shaders**
                    assetLoader.SetVertexShader(context, renderData.VertexShader);
                    // assetLoader.SetPixelShader(context, renderData.PixelShader);
                    assetLoader.SetPixelShader(context, "MatBlinn");

                 

                    BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);

                    context.DrawIndexedInstanced(renderData.IndexCount, (uint)instanceCount, 0, 0, 0);
                }
            }
            catch (Exception ex)
            {
                Logger.Bruce("Render").Error($"Draw() failed: {ex.Message}");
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
                ByteWidth = (uint) Marshal.SizeOf<Matrix4x4>(), 
                StructureByteStride = 0
            };
            ID3D11Device device = DX11Params.Singleton.Device;
            BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "meshOffset", BufferDesc);
        }
    }
}
