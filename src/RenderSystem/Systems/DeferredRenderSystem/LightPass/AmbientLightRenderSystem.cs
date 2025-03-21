using Rift.Loaders;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D11;
using Vortice.Mathematics;
using System.Numerics;
using System.Runtime.InteropServices;
using Vortice.Direct3D;

namespace Rift.RenderSystem.Systems;

public class AmbientLightRenderSystem{
    private DX11Params	_dx11Params;

    private AssetLoader _assetLoader;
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



    public AmbientLightRenderSystem(DX11Params dX11Params, AssetLoader assetLoader){
        _dx11Params = dX11Params;
        _assetLoader = assetLoader;

        _vertexShader = _assetLoader.GetVertexShader("ambient");
        _inputLayout = _assetLoader.GetInputLayout("ambient");
        _pixelShader = _assetLoader.GetPixelShader("ambient");

        InitStates();
        CreateBuffers();
    }
    
    public void Draw(){
        // BeginDraw();
        _dx11Params.Context.UpdateSubresource(ambientColor, _constantBuffer);

      
        _dx11Params.Context.IASetVertexBuffer(0, _vertexBuffer, (uint)Marshal.SizeOf<VertexData5>());
        _dx11Params.Context.IASetIndexBuffer(_indexBuffer, Vortice.DXGI.Format.R32_UInt, 0);
        _dx11Params.Context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

        _dx11Params.Context.IASetInputLayout(_inputLayout);

        _dx11Params.Context.VSSetShader(_vertexShader);


        _dx11Params.Context.PSSetShader(_pixelShader);
        _dx11Params.Context.PSSetConstantBuffer(0, _constantBuffer);
        _dx11Params.Context.PSSetSampler(0, _samplerState);


        _dx11Params.Context.DrawIndexed(_indexCount, 0, 0);


    }

    private void BeginDraw(){

        _dx11Params.Context.OMSetBlendState(_blendState);
        _dx11Params.Context.RSSetState(_rasterizerState);
        _dx11Params.Context.OMSetDepthStencilState(_depthStencilState, 0);
        _dx11Params.Context.PSSetSampler(0, _samplerState);

        _dx11Params.Context.UpdateSubresource(ambientColor, _constantBuffer);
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


        _vertexBuffer = _dx11Params.Device.CreateBuffer(vertices, BindFlags.VertexBuffer, ResourceUsage.Default);
        _indexBuffer = _dx11Params.Device.CreateBuffer(indices, BindFlags.IndexBuffer, ResourceUsage.Default);

        var bufferDesc = new BufferDescription
        {
            ByteWidth = 16,  // 4x4 Matrix (16 floats) * 4 bytes per float = 64 bytes
            Usage = ResourceUsage.Default,
            BindFlags = BindFlags.ConstantBuffer,
            CPUAccessFlags = CpuAccessFlags.None,
            MiscFlags = ResourceOptionFlags.None
        };

        _constantBuffer = _dx11Params.Device.CreateBuffer(bufferDesc);


        
        
    }




}