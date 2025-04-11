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

        private StructuredBuffer<PointLightData> _pointLightBuffer;
        private StructuredBuffer<SpotLightData> _spotLightBuffer;

        private ID3D11Buffer _ambientLightBuffer;
        private ID3D11Buffer _cameraPositionBuffer;
        private ID3D11Buffer _directionalLightBuffer;

        private ID3D11Buffer _vertexBuffer;
        private ID3D11Buffer _indexBuffer;



        private CameraBuffer _camera;

        private string _pixelShader = "pbrIBLSpecularLight";
        private string _vertexShader = "LightBlinn";

        private string _inputLayout = "LightBlinn";
    


        public TestLightRenderSystem()
            : base(Aspect.One(typeof(PointLightComponent), typeof(SpotLightComponent)))
        {
            DebugScreen.Singleton.Register("ambientColor", () => ambientColor, v => ambientColor = v);
            DebugScreen.Singleton.Register("LightDirection", () => LightDirection, v => LightDirection = v, Vector3Semantic.Direction);
            DebugScreen.Singleton.Register("LightColor", () => LightColor, v => LightColor = v, Vector3Semantic.Color);
            DebugScreen.Singleton.Register("LightIntensity", () => LightIntensity, v => LightIntensity = v);
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
        _pointLightMapper = mapperService.GetMapper<PointLightComponent>();
        _spotLightMapper = mapperService.GetMapper<SpotLightComponent>();

            // Load Compute Shader

            // Initialize Buffers
            InitializeLightBuffer();

            DirectionalLightData globalDirectionalLight = new DirectionalLightData(
                new Vector3(0.0f, -1.0f, -0.5f),  // Light pointing downward (like the sun)
                new Vector3(1.0f, 1.0f, 0.8f),   // Slightly yellowish sunlight
                0.3f                              // Intensity
            );

            DX11Params.Singleton.Context.UpdateSubresource(globalDirectionalLight, _directionalLightBuffer);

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

            
            _pointLightBuffer.Update(context, pointLights);
            _spotLightBuffer.Update(context, spotLights);
            updateConstantBuffers();

            _pointLightBuffer.PSSetShaderResource(context, 5);

            AssetLoader.Singleton.PSSetIrradianceMap(context, GameConfig.Graphics.skyBoxName, 6);
            AssetLoader.Singleton.PSSetPreFilteredEnvMap(context, GameConfig.Graphics.skyBoxName, 7);
            AssetLoader.Singleton.PSSetBRDFLUT(context, 8);
            context.IASetVertexBuffer(0, _vertexBuffer, (uint)Marshal.SizeOf<VertexData5>());
            context.IASetIndexBuffer(_indexBuffer, Vortice.DXGI.Format.R32_UInt, 0);
            context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

            assetLoader.SetInputLayout(context, _inputLayout);
            assetLoader.SetVertexShader(context, _vertexShader);
            assetLoader.SetPixelShader(context, _pixelShader);

            context.DrawIndexed(6, 0, 0);
        }

       


        public void updateConstantBuffers(){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            context.UpdateSubresource(ambientColor, _ambientLightBuffer);
            DirectionalLightData globalDirectionalLight = new DirectionalLightData(
                Vector3.Normalize(LightDirection),  // Light pointing downward (like the sun)
                LightColor,   // Slightly yellowish sunlight
                LightIntensity                              // Intensity
            );

            context.UpdateSubresource(globalDirectionalLight, _directionalLightBuffer);

            BufferManager.Singleton.PSSetConstantBuffer(context, "cameraPosition", 0);
            BufferManager.Singleton.PSSetConstantBuffer(context, "SkyboxIBLRot", 1);

            // context.PSSetConstantBuffer(0, _cameraPositionBuffer);
            // context.PSSetConstantBuffer(1, _ambientLightBuffer);
            // context.PSSetConstantBuffer(2, _directionalLightBuffer);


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

            _pointLightBuffer = new StructuredBuffer<PointLightData>(DX11Params.Singleton.Device, bufferDesc, srvDesc, maxLights);
            _spotLightBuffer = new StructuredBuffer<SpotLightData>(DX11Params.Singleton.Device, bufferDesc, srvDesc, maxLights);


            var constBufferDesc = new BufferDescription
            {
                ByteWidth = 16,  // 4x4 Matrix (16 floats) * 4 bytes per float = 64 bytes
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.ConstantBuffer,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = ResourceOptionFlags.None
            };

            _ambientLightBuffer = DX11Params.Singleton.Device.CreateBuffer(constBufferDesc);
            _cameraPositionBuffer = DX11Params.Singleton.Device.CreateBuffer(constBufferDesc);

             var directionalBufferDesc = new BufferDescription
            {
                ByteWidth = (uint) Marshal.SizeOf<DirectionalLightData>(),  // 4x4 Matrix (16 floats) * 4 bytes per float = 64 bytes
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.ConstantBuffer,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = ResourceOptionFlags.None
            };

            _directionalLightBuffer = DX11Params.Singleton.Device.CreateBuffer(directionalBufferDesc);

            VertexData5[] vertices =
        {
            new VertexData5(new Vector3( 1,  1, 0), new Vector2(1, 0)),  // Top-right
            new VertexData5(new Vector3(-1,  1, 0), new Vector2(0, 0)),  // Top-left
            new VertexData5(new Vector3(-1, -1, 0), new Vector2(0, 1)),  // Bottom-left
            new VertexData5(new Vector3( 1, -1, 0), new Vector2(1, 1)),  // Bottom-right
        };


        int[] indices = { 2, 1, 0, 3, 2, 0}; // Two triangles


        _vertexBuffer = DX11Params.Singleton.Device.CreateBuffer(vertices, BindFlags.VertexBuffer, ResourceUsage.Default);
        _indexBuffer = DX11Params.Singleton.Device.CreateBuffer(indices, BindFlags.IndexBuffer, ResourceUsage.Default);
        }



    }

}
