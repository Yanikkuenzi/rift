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




namespace Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass
{
    public class TestLightRenderSystem : EntityDrawSystem
    {

        public Color4 ambientColor = new Color4(0.2f, 0.2f, 0.2f, 0.0f);



        private ComponentMapper<PointLightComponent> _pointLightMapper;
        private ComponentMapper<SpotLightComponent> _spotLightMapper;

        private StructuredBuffer<PointLightData> _pointLightBuffer;
        private StructuredBuffer<SpotLightData> _spotLightBuffer;

        private ID3D11Buffer _ambientLightBuffer;
        private ID3D11Buffer _cameraPositionBuffer;
        private ID3D11Buffer _directionalLightBuffer;

        private ID3D11Buffer _vertexBuffer;
        private ID3D11Buffer _indexBuffer;

        private ID3D11InputLayout _inputLayout;


        private ID3D11VertexShader _vertexShader;
        private ID3D11PixelShader _pixelShader;

        private ID3D11BlendState _blendState;
        private ID3D11RasterizerState _rasterizerState; 
        private ID3D11DepthStencilState _depthStencilState;
        private ID3D11SamplerState _samplerState;


        private CameraBuffer _camera;

      


        public TestLightRenderSystem()
            : base(Aspect.One(typeof(PointLightComponent), typeof(SpotLightComponent)))
        {

        }

        public override void Initialize(IComponentMapperService mapperService)
        {
        _pointLightMapper = mapperService.GetMapper<PointLightComponent>();
        _spotLightMapper = mapperService.GetMapper<SpotLightComponent>();



        _vertexShader = AssetLoader.Singleton.GetVertexShader("LightBlinn");
        _inputLayout = AssetLoader.Singleton.GetInputLayout("LightBlinn");
        _pixelShader = AssetLoader.Singleton.GetPixelShader("LightBlinn");
            // Load Compute Shader

            // Initialize Buffers
            InitializeLightBuffer();
            InitStates();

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

            // BeginDraw();
        var pointLights = ActiveEntities
        .Where(e => _pointLightMapper.Has(e)) // Ensure entity has a PointLightComponent
        .Select(e => _pointLightMapper.Get(e).LightData)
        .ToArray();

        var spotLights = ActiveEntities
        .Where(e => _spotLightMapper.Has(e)) // Ensure entity has a SpotLightComponent
        .Select(e => _spotLightMapper.Get(e).LightData)
        .ToArray();

            
            _pointLightBuffer.UpdateBuffer(pointLights);
            _spotLightBuffer.UpdateBuffer(spotLights);
            updateConstantBuffers();

            _pointLightBuffer.PSSetShaderResource(5);
            _spotLightBuffer.PSSetShaderResource(6);

            context.IASetVertexBuffer(0, _vertexBuffer, (uint)Marshal.SizeOf<VertexData5>());
            context.IASetIndexBuffer(_indexBuffer, Vortice.DXGI.Format.R32_UInt, 0);
            context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

            context.IASetInputLayout(_inputLayout);

            context.VSSetShader(_vertexShader);
            context.PSSetShader(_pixelShader);
            context.DrawIndexed(6, 0, 0);


        }

         private void BeginDraw(){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;

        context.OMSetBlendState(_blendState);
        context.RSSetState(_rasterizerState);
        context.OMSetDepthStencilState(_depthStencilState, 0);
        context.PSSetSampler(0, _samplerState);

    }


        public void updateConstantBuffers(){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;

            context.UpdateSubresource(ambientColor, _ambientLightBuffer);

            var v = new Vector4(5.0f, 5.0f, 5.0f, 0.0f);
            context.UpdateSubresource(v, _cameraPositionBuffer);

            context.PSSetConstantBuffer(0, _cameraPositionBuffer);
            context.PSSetConstantBuffer(1, _ambientLightBuffer);
            context.PSSetConstantBuffer(2, _directionalLightBuffer);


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

            _pointLightBuffer = new StructuredBuffer<PointLightData>(bufferDesc, srvDesc, DX11Params.Singleton, maxLights);
            _spotLightBuffer = new StructuredBuffer<SpotLightData>(bufferDesc, srvDesc, DX11Params.Singleton, maxLights);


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

        private void InitStates(){
        InitBlendState();
        InitRasterizationState();
        InitDepthStencilState();
        InitSamplerState();
    }


    private void InitBlendState(){
       BlendDescription blendDesc = new BlendDescription
        {
            AlphaToCoverageEnable = false,  // Enable for MSAA (set true if MSAA is used)
            IndependentBlendEnable = false  // One blend state for all render targets
        };

        blendDesc.RenderTarget[0] = new RenderTargetBlendDescription
        {
            BlendEnable = false,  // Disable blending for fullscreen effects
            SourceBlend = Blend.SourceAlpha,
            DestinationBlend = Blend.InverseSourceAlpha,
            BlendOperation = BlendOperation.Add,
            SourceBlendAlpha = Blend.One,
            DestinationBlendAlpha = Blend.Zero,
            BlendOperationAlpha = BlendOperation.Add,
            RenderTargetWriteMask = ColorWriteEnable.All
        };

        _blendState = DX11Params.Singleton.Device.CreateBlendState(blendDesc);

    }

    private void InitRasterizationState(){
        RasterizerDescription rasterDesc = new RasterizerDescription
        {
            FillMode = FillMode.Solid,
            CullMode = CullMode.Back,  //  No culling, since it's a fullscreen quad
            DepthClipEnable = true,   //  Prevents clipping at near/far plane
            ScissorEnable = false,
            MultisampleEnable =true,
            AntialiasedLineEnable = false
        };

        _rasterizerState= DX11Params.Singleton.Device.CreateRasterizerState(rasterDesc);
    }

     private void InitDepthStencilState(){

        DepthStencilDescription depthStencilDesc = new DepthStencilDescription
        {
            DepthEnable = true,  // Disable depth testing
            DepthWriteMask = DepthWriteMask.All,
            DepthFunc = ComparisonFunction.LessEqual,
        };

     _depthStencilState = DX11Params.Singleton.Device.CreateDepthStencilState(depthStencilDesc);
    }

     private void InitSamplerState()
    {
        var samplerDesc = new SamplerDescription
        {
            Filter = Filter.Anisotropic,  // Smooth filtering
            AddressU = TextureAddressMode.Wrap,
            AddressV = TextureAddressMode.Wrap,
            AddressW = TextureAddressMode.Wrap,
            MipLODBias = 0,
            MaxAnisotropy = 16,
            MinLOD = 0,
            MaxLOD = float.MaxValue,
            ComparisonFunc = ComparisonFunction.Never
        };
        _samplerState = DX11Params.Singleton.Device.CreateSamplerState(samplerDesc);
    }


    }

}
