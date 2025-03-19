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
        private DX11Params _dx11Params;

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

      

        private AssetLoader _assetLoader;

        public TestLightRenderSystem(DX11Params dx11Params, AssetLoader assetLoader)
            : base(Aspect.One(typeof(PointLightComponent), typeof(SpotLightComponent)))
        {
            _dx11Params = dx11Params;
            _assetLoader = assetLoader;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
        _pointLightMapper = mapperService.GetMapper<PointLightComponent>();
        _spotLightMapper = mapperService.GetMapper<SpotLightComponent>();



        _vertexShader = _assetLoader.GetVertexShader("LightBlinn");
        _inputLayout = _assetLoader.GetInputLayout("LightBlinn");
        _pixelShader = _assetLoader.GetPixelShader("LightBlinn");
            // Load Compute Shader

            // Initialize Buffers
            InitializeLightBuffer();
            InitStates();

            DirectionalLightData globalDirectionalLight = new DirectionalLightData(
                new Vector3(0.0f, -1.0f, -0.5f),  // Light pointing downward (like the sun)
                new Vector3(1.0f, 1.0f, 0.8f),   // Slightly yellowish sunlight
                0.3f                              // Intensity
            );

            _dx11Params.Context.UpdateSubresource(globalDirectionalLight, _directionalLightBuffer);

        }

        public override void Draw(GameTime gameTime)
        {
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

            _dx11Params.Context.IASetVertexBuffer(0, _vertexBuffer, (uint)Marshal.SizeOf<VertexData5>());
            _dx11Params.Context.IASetIndexBuffer(_indexBuffer, Vortice.DXGI.Format.R32_UInt, 0);
            _dx11Params.Context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

            _dx11Params.Context.IASetInputLayout(_inputLayout);

            _dx11Params.Context.VSSetShader(_vertexShader);
            _dx11Params.Context.PSSetShader(_pixelShader);
            _dx11Params.Context.DrawIndexed(6, 0, 0);


        }

         private void BeginDraw(){

        _dx11Params.Context.OMSetBlendState(_blendState);
        _dx11Params.Context.RSSetState(_rasterizerState);
        _dx11Params.Context.OMSetDepthStencilState(_depthStencilState, 0);
        _dx11Params.Context.PSSetSampler(0, _samplerState);

    }


        public void updateConstantBuffers(){
            _dx11Params.Context.UpdateSubresource(ambientColor, _ambientLightBuffer);

            var v = new Vector4(5.0f, 5.0f, 5.0f, 0.0f);
            _dx11Params.Context.UpdateSubresource(v, _cameraPositionBuffer);

            _dx11Params.Context.PSSetConstantBuffer(0, _cameraPositionBuffer);
            _dx11Params.Context.PSSetConstantBuffer(1, _ambientLightBuffer);
            _dx11Params.Context.PSSetConstantBuffer(2, _directionalLightBuffer);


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

            _pointLightBuffer = new StructuredBuffer<PointLightData>(bufferDesc, srvDesc, _dx11Params, maxLights);
            _spotLightBuffer = new StructuredBuffer<SpotLightData>(bufferDesc, srvDesc, _dx11Params, maxLights);


            var constBufferDesc = new BufferDescription
            {
                ByteWidth = 16,  // 4x4 Matrix (16 floats) * 4 bytes per float = 64 bytes
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.ConstantBuffer,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = ResourceOptionFlags.None
            };

            _ambientLightBuffer = _dx11Params.Device.CreateBuffer(constBufferDesc);
            _cameraPositionBuffer = _dx11Params.Device.CreateBuffer(constBufferDesc);

             var directionalBufferDesc = new BufferDescription
            {
                ByteWidth = (uint) Marshal.SizeOf<DirectionalLightData>(),  // 4x4 Matrix (16 floats) * 4 bytes per float = 64 bytes
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.ConstantBuffer,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = ResourceOptionFlags.None
            };

            _directionalLightBuffer = _dx11Params.Device.CreateBuffer(directionalBufferDesc);

            VertexData5[] vertices =
        {
            new VertexData5(new Vector3( 1,  1, 0), new Vector2(1, 0)),  // Top-right
            new VertexData5(new Vector3(-1,  1, 0), new Vector2(0, 0)),  // Top-left
            new VertexData5(new Vector3(-1, -1, 0), new Vector2(0, 1)),  // Bottom-left
            new VertexData5(new Vector3( 1, -1, 0), new Vector2(1, 1)),  // Bottom-right
        };


        int[] indices = { 2, 1, 0, 3, 2, 0}; // Two triangles


        _vertexBuffer = _dx11Params.Device.CreateBuffer(vertices, BindFlags.VertexBuffer, ResourceUsage.Default);
        _indexBuffer = _dx11Params.Device.CreateBuffer(indices, BindFlags.IndexBuffer, ResourceUsage.Default);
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

        _blendState = _dx11Params.Device.CreateBlendState(blendDesc);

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

        _rasterizerState= _dx11Params.Device.CreateRasterizerState(rasterDesc);
    }

     private void InitDepthStencilState(){

        DepthStencilDescription depthStencilDesc = new DepthStencilDescription
        {
            DepthEnable = true,  // Disable depth testing
            DepthWriteMask = DepthWriteMask.All,
            DepthFunc = ComparisonFunction.LessEqual,
        };

     _depthStencilState = _dx11Params.Device.CreateDepthStencilState(depthStencilDesc);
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
        _samplerState = _dx11Params.Device.CreateSamplerState(samplerDesc);
    }


    }

}
