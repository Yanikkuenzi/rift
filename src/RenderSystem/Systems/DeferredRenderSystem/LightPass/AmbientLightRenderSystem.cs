using Rift.Loaders;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D11;
using Vortice.Mathematics;
using System.Numerics;
using System.Runtime.InteropServices;
using Vortice.Direct3D;

namespace Rift.RenderSystem.Systems;

public class AmbientLightRenderSystem{
    public Color4 ambientColor = new Color4(0.2f, 0.2f, 0.2f, 1.0f);

    private ID3D11Buffer _constantBuffer;
    
    private ID3D11Buffer _vertexBuffer;
    private ID3D11Buffer _indexBuffer;


    private ID3D11VertexShader _vertexShader;
    private ID3D11PixelShader _pixelShader;
    private ID3D11InputLayout _inputLayout;


    private ID3D11BlendState _blendState;
    private ID3D11RasterizerState _rasterizerState; 
    private ID3D11DepthStencilState _depthStencilState;
    private ID3D11SamplerState _samplerState;

    private uint _indexCount = 6; // 2 Triangles for a full-screen quad



    public AmbientLightRenderSystem(){


        _vertexShader = AssetLoader.Singleton.GetVertexShader("ambient");
        _inputLayout = AssetLoader.Singleton.GetInputLayout("ambient");
        _pixelShader = AssetLoader.Singleton.GetPixelShader("ambient");

        InitStates();
        CreateBuffers();
    }
    
    public void Draw(){

        ID3D11DeviceContext context = DX11Params.Singleton.Context;

        // BeginDraw();
        context.UpdateSubresource(ambientColor, _constantBuffer);

      
        context.IASetVertexBuffer(0, _vertexBuffer, (uint)Marshal.SizeOf<VertexData5>());
        context.IASetIndexBuffer(_indexBuffer, Vortice.DXGI.Format.R32_UInt, 0);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

        context.IASetInputLayout(_inputLayout);

        context.VSSetShader(_vertexShader);


        context.PSSetShader(_pixelShader);
        context.PSSetConstantBuffer(0, _constantBuffer);
        context.PSSetSampler(0, _samplerState);


        context.DrawIndexed(_indexCount, 0, 0);


    }

    private void BeginDraw(){
        ID3D11DeviceContext context = DX11Params.Singleton.Context;

        context.OMSetBlendState(_blendState);
        context.RSSetState(_rasterizerState);
        context.OMSetDepthStencilState(_depthStencilState, 0);
        context.PSSetSampler(0, _samplerState);

        context.UpdateSubresource(ambientColor, _constantBuffer);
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

      private void CreateBuffers()
    {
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

        var bufferDesc = new BufferDescription
        {
            ByteWidth = 16,  // 4x4 Matrix (16 floats) * 4 bytes per float = 64 bytes
            Usage = ResourceUsage.Default,
            BindFlags = BindFlags.ConstantBuffer,
            CPUAccessFlags = CpuAccessFlags.None,
            MiscFlags = ResourceOptionFlags.None
        };

        _constantBuffer = DX11Params.Singleton.Device.CreateBuffer(bufferDesc);


        
        
    }




}