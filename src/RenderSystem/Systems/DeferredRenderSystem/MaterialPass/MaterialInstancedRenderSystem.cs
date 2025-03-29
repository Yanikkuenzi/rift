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

        private StructuredBuffer<Matrix4x4> _instanceBuffer;

        private StructuredBuffer<int> _instanceMaterialBuffer;

        private ID3D11Buffer _renderComponentBuffer;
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
                    
                    Matrix4x4 temp =  Matrix4x4.Transpose(renderData.MeshOffset);
                    UpdateRenderComponentBuffer(context, temp);
                    // context.UpdateSubresource(temp, _renderComponentBuffer);
                    var instances = renderGroup.Select(e => _transformMapper.Get(e).WorldMatrix).ToArray();
                    var materials = renderGroup.Select(e => _instanceMapper.Get(e).CurrentMaterialIndex).ToArray();
                    renderGroup.Select(entity =>
                                {
                                    var instance = _instanceMapper.Get(entity);
                                    instance.reset(); // Custom method
                                    return true; // dummy return to satisfy Select
                                }).ToArray();


                    int instanceCount = instances.Length;

                    if (instanceCount == 0)
                        continue; // No instances, skip

                    // **Update instance buffer**
                    _instanceBuffer.UpdateBuffer(context, instances);
                    _instanceMaterialBuffer.UpdateBuffer(context, materials);

                    // **Bind instance buffer as Shader Resource**
                    _instanceBuffer.VSSetShaderResource(context, 0);
                    _instanceMaterialBuffer.PSSetShaderResource(context, 2);
                    // **Set pipeline state**

                    assetLoader.SetInputLayout(context, renderData.InputLayout);
                    context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
                    context.IASetVertexBuffer(0, renderData.VertexBuffer,  (uint)Marshal.SizeOf<VertexData>());

                    context.IASetIndexBuffer(renderData.IndexBuffer, Format.R32_UInt, 0);

                    // **Set shaders**
                    assetLoader.SetVertexShader(context, renderData.VertexShader);
                    assetLoader.SetPixelShader(context, renderData.PixelShader);
                 

                    context.VSSetConstantBuffer(0, _camera.ConstantBuffer);
                    context.VSSetConstantBuffer(1, _renderComponentBuffer);
                    // **Render all instances**
                    context.DrawIndexedInstanced(renderData.IndexCount, (uint)instanceCount, 0, 0, 0);
                }
            }
            catch (Exception ex)
            {
                Logger.Bruce("Render").Error($"Draw() failed: {ex.Message}");
            }
        }


        public unsafe void UpdateRenderComponentBuffer(ID3D11DeviceContext context, Matrix4x4 offset)
        {
            // Map the constant buffer for writing
            MappedSubresource mapped = context.Map(_renderComponentBuffer, 0, MapMode.WriteDiscard, MapFlags.None);

            // Copy data to the mapped memory
            Buffer.MemoryCopy(&offset, mapped.DataPointer.ToPointer(), sizeof(Matrix4x4), sizeof(Matrix4x4));

            // Unmap when done
            context.Unmap(_renderComponentBuffer, 0);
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

            _instanceMaterialBuffer = new StructuredBuffer<int>(DX11Params.Singleton.Device, instanceBufferDesc, srvDesc, maxInstances);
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

            _renderComponentBuffer = DX11Params.Singleton.Device.CreateBuffer(BufferDesc);
        }
    }
}
