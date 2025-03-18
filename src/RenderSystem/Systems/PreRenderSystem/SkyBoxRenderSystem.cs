using System.Drawing.Text;
using System.Numerics;
using System.Runtime.InteropServices;
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;

namespace Rift.RenderSystem;

public class SkyBoxRenderSystem{

    private DX11Params _dx11Params;
    private AssetLoader _assetLoader;
    private ID3D11Buffer _vertexBuffer;
    private ID3D11Buffer _indexBuffer;
    private ID3D11Buffer _constantBuffer;


    private ID3D11PixelShader _pixelShader;
    private ID3D11VertexShader _vertexShader;

    private ID3D11InputLayout _inputLayout;

    private ID3D11SamplerState _samplerState;

    private ID3D11RasterizerState _rasterizerState;

    
    private ID3D11BlendState _blendState;
    private ID3D11DepthStencilState _depthStencilState;
    private ID3D11ShaderResourceView _cubemapSRV;
    private CameraBuffer _cameraBuffer;

    private uint _indexCount;
    public SkyBoxRenderSystem(DX11Params dX11Params, CameraBuffer camera, AssetLoader assetLoader){

        _dx11Params = dX11Params;
        _assetLoader = assetLoader;
        _cameraBuffer = camera;
        InitStates();
        CreateBuffers();
        _cubemapSRV = assetLoader.GetTextureShaderResourceView("CubeMap");
        _vertexShader = assetLoader.GetVertexShader("CubeMap");
        _pixelShader = assetLoader.GetPixelShader("CubeMap");
        _inputLayout = assetLoader.GetInputLayout("CubeMap");

    }

     public void Draw()
    {   
        BeginDraw();
        
        _cameraBuffer.UpdateCameraBuffer(_dx11Params.Context);
        // 🔥 **Set Pipeline States**
         _dx11Params.Context.IASetInputLayout(_inputLayout);
         _dx11Params.Context.IASetVertexBuffer(0, _vertexBuffer, (uint)Marshal.SizeOf<Vector3>());
         _dx11Params.Context.IASetIndexBuffer(_indexBuffer, Format.R32_UInt, 0);
         _dx11Params.Context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
         _dx11Params.Context.VSSetShader(_vertexShader);
         _dx11Params.Context.PSSetShader(_pixelShader);

        Matrix4x4 world = Matrix4x4.Transpose(Matrix4x4.CreateScale(0.5f) * Matrix4x4.CreateRotationX(-1.5708f) * Matrix4x4.CreateTranslation(Vector3.Zero));
        _dx11Params.Context.UpdateSubresource(world, _constantBuffer);


         _dx11Params.Context.VSSetConstantBuffer(0,_cameraBuffer.ConstantBuffer);
          _dx11Params.Context.VSSetConstantBuffer(1, _constantBuffer);

        // 🔥 **Bind Texture**
         _dx11Params.Context.PSSetShaderResource(0, _cubemapSRV);
         _dx11Params.Context.PSSetSampler(0, _samplerState);

        // 🔥 **Draw**
         _dx11Params.Context.DrawIndexed(_indexCount, 0, 0);
    }


    private void BeginDraw(){

        _dx11Params.Context.OMSetRenderTargets(_dx11Params.BackBufferRTV);
        _dx11Params.Context.ClearRenderTargetView(_dx11Params.BackBufferRTV, new Vortice.Mathematics.Color4(0, 0, 0, 0));
        _dx11Params.Context.RSSetViewport(0, 0, _dx11Params.Width, _dx11Params.Height, 0.0f, 1.0f);

        // _dx11Params.Context.OMSetBlendState(_blendState);
        // _dx11Params.Context.RSSetState(_rasterizerState);
        _dx11Params.Context.OMSetDepthStencilState(_depthStencilState, 0);
        _dx11Params.Context.PSSetSampler(0, _samplerState);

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
            SourceBlend = Blend.One,
            DestinationBlend = Blend.Zero,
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
            CullMode = CullMode.None,  //  No culling, since it's a fullscreen quad
            DepthClipEnable = true,   //  Prevents clipping at near/far plane
        };

        _rasterizerState= _dx11Params.Device.CreateRasterizerState(rasterDesc);
    }

    private void InitDepthStencilState(){

        DepthStencilDescription depthStencilDesc = new DepthStencilDescription
        {
            DepthEnable = true,  // Disable depth testing
            DepthWriteMask = DepthWriteMask.Zero,
            DepthFunc = ComparisonFunction.LessEqual,
        };

     _depthStencilState = _dx11Params.Device.CreateDepthStencilState(depthStencilDesc);
    }

     private void InitSamplerState()
    {
        var samplerDesc = new SamplerDescription
        {
            Filter = Filter.MinMagMipLinear,  // Smooth filtering
            AddressU = TextureAddressMode.Wrap,
            AddressV = TextureAddressMode.Wrap,
            AddressW = TextureAddressMode.Wrap,
            MinLOD = 0,
            MaxLOD = float.MaxValue,
            ComparisonFunc = ComparisonFunction.Never
        };
        _samplerState = _dx11Params.Device.CreateSamplerState(samplerDesc);
    }

     private void CreateBuffers()
    {
        Vector3[] vertices = _assetLoader.GetVertices("cube");
        uint [] indices = _assetLoader.GetIndices("cube");
        _indexCount = (uint) indices.Length;

         _vertexBuffer = _dx11Params.Device.CreateBuffer(vertices, BindFlags.VertexBuffer, ResourceUsage.Default);
        _indexBuffer = _dx11Params.Device.CreateBuffer(indices, BindFlags.IndexBuffer, ResourceUsage.Default);

        var bufferDesc = new BufferDescription
        {
            ByteWidth = 64,  // 4x4 Matrix (16 floats) * 4 bytes per float = 64 bytes
            Usage = ResourceUsage.Default,
            BindFlags = BindFlags.ConstantBuffer,
            CPUAccessFlags = CpuAccessFlags.None,
            MiscFlags = ResourceOptionFlags.None
        };

        _constantBuffer = _dx11Params.Device.CreateBuffer(bufferDesc);
        
    }
    
}