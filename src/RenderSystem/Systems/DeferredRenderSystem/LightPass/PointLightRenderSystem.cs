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
        private DX11Params _dx11Params;
        private GBuffer _gBuffer;
        private ComponentMapper<PointLightComponent> _lightMapper;

        private ID3D11VertexShader _lightVertexShader;
        private ID3D11PixelShader _lightPixelShader;
        private ID3D11Buffer _lightBuffer;
        private ID3D11ShaderResourceView _lightResourceView;

        private ShaderLoader _shaderLoader;

        public PointLightRenderSystem(DX11Params dx11Params, GBuffer gBuffer, ShaderLoader shaderLoader)
            : base(Aspect.All(typeof(PointLightComponent)))
        {
            _dx11Params = dx11Params;
            _gBuffer = gBuffer;
            _shaderLoader = shaderLoader;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _lightMapper = mapperService.GetMapper<PointLightComponent>();

            _lightVertexShader = _shaderLoader.GetVertexShader("pointLight");
            _lightPixelShader = _shaderLoader.GetPixelShader("pointLight");
            InitializeLightBuffer();
        }

        public override void Draw(GameTime gameTime)
        {
            var pointLights = ActiveEntities.Select(e => _lightMapper.Get(e).LightData).ToArray();
            UpdateLightBuffer(pointLights);
            _dx11Params.Context.OMSetRenderTargets(_dx11Params.BackBufferRTV);
            //_dx11Params.Context.ClearRenderTargetView(_dx11Params.BackBufferRTV, new Vortice.Mathematics.Color4(0, 0, 0, 1));
            // **Bind GBuffer Textures**
            _dx11Params.Context.PSSetShaderResource(0, _gBuffer.AlbedoSRV);
            _dx11Params.Context.PSSetShaderResource(1, _gBuffer.NormalRoughnessMetallicSRV);
            _dx11Params.Context.PSSetShaderResource(2, _gBuffer.PositionSRV);


            // **Bind Light Buffer as Structured Buffer**
            _dx11Params.Context.PSSetShaderResource(3, _lightResourceView);

            // **Set Shaders**
            _dx11Params.Context.VSSetShader(_lightVertexShader);
            _dx11Params.Context.PSSetShader(_lightPixelShader);

            // **Draw Fullscreen Quad**
            _dx11Params.Context.Draw(3, 0);
        }

        private void UpdateLightBuffer(PointLightData[] pointLights)
        {
            if (pointLights.Length == 0) return;
            int dataSize = Marshal.SizeOf<PointLightData>();


            // **Map the buffer for writing**
            MappedSubresource mappedResource = _dx11Params.Context.Map(_lightBuffer, 0, MapMode.WriteDiscard, MapFlags.None);
            unsafe
            {
                fixed (PointLightData* pData = pointLights)
                {
                    System.Buffer.MemoryCopy(pData, mappedResource.DataPointer.ToPointer(),
                        pointLights.Length * dataSize, pointLights.Length * dataSize);
                }
            }
            _dx11Params.Context.Unmap(_lightBuffer, 0);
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

            _lightBuffer = _dx11Params.Device.CreateBuffer(bufferDesc);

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

            _lightResourceView = _dx11Params.Device.CreateShaderResourceView(_lightBuffer, srvDesc);
        }
    }
}
