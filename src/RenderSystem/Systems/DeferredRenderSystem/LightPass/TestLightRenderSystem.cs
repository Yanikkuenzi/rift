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
using Vortice.Mathematics;
using System.Numerics;

using Vector4 = System.Numerics.Vector4;
using Vector3 = System.Numerics.Vector3;
using Vector2 = System.Numerics.Vector2;
using Rift.Config;




namespace Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass
{
    public class TestLightRenderSystem : EntityDrawSystem
    {

        public Vector4 ambientColor = new Vector4(0.2f, 0.2f, 0.2f, 0.0f);
        public Vector3 LightDirection =  new Vector3(0.0f, -1.0f, -0.5f);
        public Vector3 LightColor =  new Vector3(1.0f, 1.0f, 0.8f);
        public float LightIntensity = 0.3f;

        private ComponentMapper<PointLightComponent> _pointLightMapper;
        private ComponentMapper<SpotLightComponent> _spotLightMapper;


        private string _pixelShader = "pbrIBLSpecularLight";
        private string _vertexShader = "LightBlinn";

        private string _inputLayout = "LightBlinn";
    


        public TestLightRenderSystem()
            : base(Aspect.One(typeof(PointLightComponent), typeof(SpotLightComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
        _pointLightMapper = mapperService.GetMapper<PointLightComponent>();
        _spotLightMapper = mapperService.GetMapper<SpotLightComponent>();

            // Load Compute Shader

            // Initialize Buffers
            InitializeLightBuffer();

        }

        public override void Draw(GameTime gameTime)
        {

            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            AssetLoader assetLoader = AssetLoader.Singleton;

            // BeginDraw();
            var pointLights = ActiveEntities
            .Where(e => _pointLightMapper.Has(e)) // Ensure entity has a PointLightComponent
            .Select(e => _pointLightMapper.Get(e).LightData)
            .ToArray();

            var spotLights = ActiveEntities
            .Where(e => _spotLightMapper.Has(e)) // Ensure entity has a SpotLightComponent
            .Select(e => _spotLightMapper.Get(e).LightData)
            .ToArray();


            BufferManager.Singleton.UpdateStructuredBuffer(context, "pointLightsTest", pointLights);
            BufferManager.Singleton.UpdateStructuredBuffer(context, "spotLightsTest", spotLights);

            BufferManager.Singleton.PSSetConstantBuffer(context, "cameraPosition", 0);
            BufferManager.Singleton.PSSetConstantBuffer(context, "SkyboxIBLRot", 1);

            BufferManager.Singleton.PSSetStructuredBuffer(context, "pointLightsTest", 5);


            assetLoader.PSSetIrradianceMap(context, GameConfig.Graphics.skyBoxName, 6);
            assetLoader.PSSetPreFilteredEnvMap(context, GameConfig.Graphics.skyBoxName, 7);
            assetLoader.PSSetBRDFLUT(context, 8);
            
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

            BufferManager.Singleton.createStructuredBuffer<PointLightData>(device, "pointLightsTest", bufferDesc, srvDesc, maxLights);
            BufferManager.Singleton.createStructuredBuffer<SpotLightData>(device, "spotLightsTest", bufferDesc, srvDesc, maxLights);


        }
    }

}
