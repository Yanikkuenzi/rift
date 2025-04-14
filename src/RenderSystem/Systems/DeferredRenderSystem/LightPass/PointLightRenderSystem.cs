using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;

using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using MapFlags = Vortice.Direct3D11.MapFlags;

using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using Rift.Components.Render;

using Vector4 = System.Numerics.Vector4;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass
{
    public class PointLightRenderSystem : EntityDrawSystem
    {
        private ComponentMapper<PointLightComponent> _lightMapper;


        private string _pixelShader = "PointLightPBR";
        private string _vertexShader = "FullScreenQuad";
        private string _inputLayout = "FullScreenQuad";
        public PointLightRenderSystem()
            : base(Aspect.All(typeof(PointLightComponent)))
        {

        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _lightMapper = mapperService.GetMapper<PointLightComponent>();
         
            InitializeLightBuffer();
        }

        public override void Draw(GameTime gameTime)
        {
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            AssetLoader assetLoader = AssetLoader.Singleton;

            var pointLights = ActiveEntities.Select(e => _lightMapper.Get(e).LightData).ToArray();

            BufferManager.Singleton.UpdateStructuredBuffer(context, "pointLightBuffer", pointLights);
            BufferManager.Singleton.UpdateConstantBuffer(context, "lightCount", new Vector4(pointLights.Length, 0, 0, 0));

            BufferManager.Singleton.PSSetConstantBuffer(context, "cameraPosition", 0);
            BufferManager.Singleton.PSSetConstantBuffer(context, "lightCount", 1);
            BufferManager.Singleton.PSSetStructuredBuffer(context, "pointLightBuffer", 5);
            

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
            uint maxLights = 100;
            uint dataSize = (uint)Marshal.SizeOf<PointLightData>();

            ID3D11Device device = DX11Params.Singleton.Device;

            BufferDescription bufferDesc = new BufferDescription
            {
                Usage = ResourceUsage.Dynamic,  // Allows CPU writes
                BindFlags = BindFlags.ShaderResource,  // Use it in shaders
                CPUAccessFlags = CpuAccessFlags.Write, // Allows CPU modification
                MiscFlags = ResourceOptionFlags.BufferStructured
            };


            // **Create Shader Resource View (SRV)**
            ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
            {
                Format = Format.Unknown, // For structured buffers, use "Unknown"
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
}
