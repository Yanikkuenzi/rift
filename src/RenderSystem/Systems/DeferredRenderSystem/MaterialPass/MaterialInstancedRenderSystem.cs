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
        private DX11Params _dx11Params;
        private GBuffer _gBuffer;

        private ComponentMapper<RenderInstanceComponent> _instanceMapper;
        private ComponentMapper<TransformComponent> _transformMapper;
        private CameraBuffer _camera;

        private StructuredBuffer<Matrix4x4> _instanceBuffer;

        private StructuredBuffer<int> _instanceMaterialBuffer;

        private ID3D11Buffer _constantBuffer;

        public MaterialInstanceRenderSystem(
            DX11Params dx11Params,
            CameraBuffer cameraBuffer,
            GBuffer gBuffer
        ) : base(Aspect.All(typeof(RenderInstanceComponent), typeof(TransformComponent)))
        {
            _dx11Params = dx11Params;
            _camera = cameraBuffer;
            _gBuffer = gBuffer;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _instanceMapper = mapperService.GetMapper<RenderInstanceComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            InitializeInstanceBuffer();
            InitializeConstantBuffer();

            Console.WriteLine("INITIALIZING COMPONENTS");
        }

        public override void Draw(GameTime gameTime)
        {
            try
            {

                // **Step 2: Render Scene into Albedo Buffer**
                var renderGroups = ActiveEntities.GroupBy(e => _instanceMapper.Get(e).RenderData);

                foreach (var renderGroup in renderGroups)
                {
                    RenderComponent renderData = renderGroup.Key;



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
                    _instanceBuffer.UpdateBuffer(instances);
                    _instanceMaterialBuffer.UpdateBuffer(materials);

                    // **Bind instance buffer as Shader Resource**
                    _instanceBuffer.VSSetShaderResource(0);
                    _instanceMaterialBuffer.PSSetShaderResource(2);
                    // **Set pipeline state**
                    _dx11Params.Context.IASetInputLayout(renderData.InputLayout);
                    _dx11Params.Context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
                    _dx11Params.Context.IASetVertexBuffer(0, renderData.VertexBuffer,  (uint)Marshal.SizeOf<VertexData>());

                    _dx11Params.Context.IASetIndexBuffer(renderData.IndexBuffer, Format.R32_UInt, 0);

                    // **Set shaders**
                    _dx11Params.Context.VSSetShader(renderData.VertexShader);
                    _dx11Params.Context.PSSetShader(renderData.PixelShader);

                    _dx11Params.Context.VSSetConstantBuffer(0, _camera.ConstantBuffer);

                    // **Render all instances**
                    _dx11Params.Context.DrawIndexedInstanced(renderData.IndexCount, (uint)instanceCount, 0, 0, 0);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Draw() Failed: {ex.Message}");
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

            _instanceBuffer = new StructuredBuffer<Matrix4x4>(instanceBufferDesc,
                srvDesc, _dx11Params, maxInstances);

            _instanceMaterialBuffer = new StructuredBuffer<int>(instanceBufferDesc, srvDesc, _dx11Params, maxInstances);
        }


        
        private void UpdateMaterial(ref MaterialData materialData)
        {
            _dx11Params.Context.UpdateSubresource(materialData, _constantBuffer);
        }

        private void InitializeConstantBuffer()
        {
            var bufferDesc = new BufferDescription
            {
                ByteWidth = (uint)Marshal.SizeOf<MaterialData>(),  // 4x4 Matrix (16 floats) * 4 bytes per float = 64 bytes
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.ConstantBuffer,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = ResourceOptionFlags.None
            };

            _constantBuffer = _dx11Params.Device.CreateBuffer(bufferDesc);
        }
    }
}
