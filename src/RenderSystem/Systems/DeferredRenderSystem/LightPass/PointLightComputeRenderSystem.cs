using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS.Systems;
using MonoGame.Extended.ECS;
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using System;
using System.Linq;
using System.Runtime.InteropServices;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Direct3D;
using MapFlags = Vortice.Direct3D11.MapFlags;
using Rift.Components.Render;


namespace Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass
{
    public class PointLightComputeRenderSystem : EntityDrawSystem
    {
        private DX11Params _dx11Params;
        private GBuffer _gBuffer;
        private ComponentMapper<PointLightComponent> _lightMapper;
        private ID3D11ComputeShader _computeShader;

        private StructuredBuffer<PointLightData> _lightBuffer;

        private ID3D11UnorderedAccessView _outputUAV;
        private ID3D11Texture2D _outputTexture;
        public ID3D11ShaderResourceView _outputSRV;


        private ShaderLoader _shaderLoader;

        public PointLightComputeRenderSystem(DX11Params dx11Params, GBuffer gBuffer, ShaderLoader shaderLoader)
            : base(Aspect.All(typeof(PointLightComponent)))
        {
            _dx11Params = dx11Params;
            _gBuffer = gBuffer;
            _shaderLoader = shaderLoader;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _lightMapper = mapperService.GetMapper<PointLightComponent>();

            // Load Compute Shader
            _computeShader = _shaderLoader.GetComputeShader("pointLightCompute");

            // Initialize Buffers
            InitializeLightBuffer();
            InitializeOutputTexture();
        }

        public override void Draw(GameTime gameTime)
        {
            var pointLights = ActiveEntities.Select(e => _lightMapper.Get(e).LightData).ToArray();
            
            _lightBuffer.UpdateBuffer(pointLights);
            _lightBuffer.CSSetShaderResource(3);


            _dx11Params.Context.CSSetShader(_computeShader);
            _dx11Params.Context.CSSetUnorderedAccessView(0, _outputUAV);

            // **Dispatch Compute Shader**
            uint threadGroupX = (uint)Math.Ceiling(_dx11Params.Width / 16.0f);
            uint threadGroupY = (uint)Math.Ceiling(_dx11Params.Height / 16.0f);
            _dx11Params.Context.Dispatch(threadGroupX, threadGroupY, 1);

            _dx11Params.Context.CSUnsetShaderResource(3);

        }
        private void InitializeLightBuffer()
        {
            uint maxLights = 50;

            BufferDescription bufferDesc = new BufferDescription
            {
                Usage = ResourceUsage.Dynamic,
                BindFlags = BindFlags.ShaderResource,
                CPUAccessFlags = CpuAccessFlags.Write,
                MiscFlags = ResourceOptionFlags.BufferStructured
            };

            ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
            {
                Format = Format.Unknown,
                ViewDimension = ShaderResourceViewDimension.Buffer,
                Buffer = new BufferShaderResourceView
                {
                    FirstElement = 0
                }
            };

            _lightBuffer = new StructuredBuffer<PointLightData>(bufferDesc, srvDesc, _dx11Params, maxLights);
        }

        private void InitializeOutputTexture()
        {
            var outputDesc = new Texture2DDescription
            {
                Width = _dx11Params.Width,
                Height = _dx11Params.Height,
                MipLevels = 1,
                ArraySize = 1,
                Format = Format.R8G8B8A8_UNorm,
                SampleDescription = new SampleDescription(1, 0),
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.UnorderedAccess | BindFlags.ShaderResource,
                CPUAccessFlags = CpuAccessFlags.None
            };

            _outputTexture = _dx11Params.Device.CreateTexture2D(outputDesc);
            _outputUAV = _dx11Params.Device.CreateUnorderedAccessView(_outputTexture);
            _outputSRV = _dx11Params.Device.CreateShaderResourceView(_outputTexture);

        }
    }

}
