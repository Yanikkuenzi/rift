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
    
        private ComponentMapper<PointLightComponent> _lightMapper;

        private StructuredBuffer<PointLightData> _lightBuffer;

        private ID3D11UnorderedAccessView _outputUAV;
        private ID3D11Texture2D _outputTexture;
        public ID3D11ShaderResourceView _outputSRV;

        private string _computeShader = "pointLightCompute";

        public PointLightComputeRenderSystem()
            : base(Aspect.All(typeof(PointLightComponent)))
        {
           
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _lightMapper = mapperService.GetMapper<PointLightComponent>();

            // Load Compute Shader

            // Initialize Buffers
            InitializeLightBuffer();
            InitializeOutputTexture();
        }

        public override void Draw(GameTime gameTime)
        {
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            AssetLoader assetLoader = AssetLoader.Singleton;


            var pointLights = ActiveEntities.Select(e => _lightMapper.Get(e).LightData).ToArray();
            
            _lightBuffer.UpdateBuffer(context, pointLights);
            _lightBuffer.CSSetShaderResource(context, 3);

            assetLoader.SetComputeShader(context, _computeShader);

            context.CSSetUnorderedAccessView(0, _outputUAV);

            // **Dispatch Compute Shader**
            uint threadGroupX = (uint)Math.Ceiling(DX11Params.Singleton.Width / 16.0f);
            uint threadGroupY = (uint)Math.Ceiling(DX11Params.Singleton.Height / 16.0f);
            context.Dispatch(threadGroupX, threadGroupY, 1);

            context.CSUnsetShaderResource(3);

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

            _lightBuffer = new StructuredBuffer<PointLightData>(DX11Params.Singleton.Device, bufferDesc, srvDesc, maxLights);
        }

        private void InitializeOutputTexture()
        {
            var outputDesc = new Texture2DDescription
            {
                Width = DX11Params.Singleton.Width,
                Height = DX11Params.Singleton.Height,
                MipLevels = 1,
                ArraySize = 1,
                Format = Format.R8G8B8A8_UNorm,
                SampleDescription = new SampleDescription(1, 0),
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.UnorderedAccess | BindFlags.ShaderResource,
                CPUAccessFlags = CpuAccessFlags.None
            };

            _outputTexture = DX11Params.Singleton.Device.CreateTexture2D(outputDesc);
            _outputUAV = DX11Params.Singleton.Device.CreateUnorderedAccessView(_outputTexture);
            _outputSRV = DX11Params.Singleton.Device.CreateShaderResourceView(_outputTexture);

        }
    }

}
