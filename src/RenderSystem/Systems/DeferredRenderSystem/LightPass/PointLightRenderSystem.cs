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

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass
{
    public class PointLightRenderSystem : EntityDrawSystem
    {
        private ComponentMapper<PointLightComponent> _lightMapper;

        private ID3D11Buffer _lightBuffer;
        private ID3D11ShaderResourceView _lightResourceView;

        private string _pixelShader = "pointLight";
        private string _vertexShader = "pointLight";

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
            UpdateLightBuffer(pointLights);
            context.OMSetRenderTargets(DX11Params.Singleton.BackBufferRTV);
            //context.ClearRenderTargetView(_dx11Params.BackBufferRTV, new Vortice.Mathematics.Color4(0, 0, 0, 1));
            // **Bind GBuffer Textures**
            // context.PSSetShaderResource(0, GBuffer.Singleton.AlbedoSRV);
            // context.PSSetShaderResource(1, GBuffer.Singleton.NormalRoughnessMetallicSRV);
            // context.PSSetShaderResource(2, GBuffer.Singleton.PositionSRV);


            // **Bind Light Buffer as Structured Buffer**
            context.PSSetShaderResource(3, _lightResourceView);

            assetLoader.SetVertexShader(context, _vertexShader);
            // **Set Shaders**

            assetLoader.SetVertexShader(context, _vertexShader);
            assetLoader.SetPixelShader(context, _pixelShader);
       
            // **Draw Fullscreen Quad**
            context.Draw(3, 0);
        }

        private void UpdateLightBuffer(PointLightData[] pointLights)
        {
                        ID3D11DeviceContext context = DX11Params.Singleton.Context;

            if (pointLights.Length == 0) return;
            int dataSize = Marshal.SizeOf<PointLightData>();


            // **Map the buffer for writing**
            MappedSubresource mappedResource = context.Map(_lightBuffer, 0, MapMode.WriteDiscard, MapFlags.None);
            unsafe
            {
                fixed (PointLightData* pData = pointLights)
                {
                    System.Buffer.MemoryCopy(pData, mappedResource.DataPointer.ToPointer(),
                        pointLights.Length * dataSize, pointLights.Length * dataSize);
                }
            }
            context.Unmap(_lightBuffer, 0);
        }

        private void InitializeLightBuffer()
        {
            uint maxLights = 100;
            uint dataSize = (uint)Marshal.SizeOf<PointLightData>();

            BufferDescription bufferDesc = new BufferDescription
            {
                ByteWidth = maxLights * dataSize,
                Usage = ResourceUsage.Dynamic,  // Allows CPU writes
                BindFlags = BindFlags.ShaderResource,  // Use it in shaders
                CPUAccessFlags = CpuAccessFlags.Write, // Allows CPU modification
                StructureByteStride = dataSize,
                MiscFlags = ResourceOptionFlags.BufferStructured
            };

            _lightBuffer = DX11Params.Singleton.Device.CreateBuffer(bufferDesc);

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

            _lightResourceView = DX11Params.Singleton.Device.CreateShaderResourceView(_lightBuffer, srvDesc);
        }
    }
}
