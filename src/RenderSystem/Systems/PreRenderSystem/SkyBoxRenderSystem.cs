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
    public SkyBoxRenderSystem(CameraBuffer camera){
        AssetLoader assetLoader = AssetLoader.Singleton;


        _cameraBuffer = camera;
        InitStates();
        CreateBuffers();
        _cubemapSRV = assetLoader.GetTextureShaderResourceView("CubeMap");
        _vertexShader = assetLoader.GetVertexShader("CubeMap");
        _pixelShader = assetLoader.GetPixelShader("CubeMap");
        _inputLayout = assetLoader.GetInputLayout("CubeMap");
        
        _vertexBuffer = assetLoader.GetVertexBuffer("cube");
        _indexBuffer = assetLoader.GetIndexBuffer("cube");
        _indexCount = assetLoader.GetIndexCount("cube");

    }

     public void Draw()
    {           
    ID3D11DeviceContext context = DX11Params.Singleton.Context;

        BeginDraw();
        
        _cameraBuffer.UpdateCameraBuffer(context);
        // 🔥 **Set Pipeline States**
         context.IASetInputLayout(_inputLayout);
         context.IASetVertexBuffer(0, _vertexBuffer, (uint)Marshal.SizeOf<VertexData>());
         context.IASetIndexBuffer(_indexBuffer, Format.R32_UInt, 0);
         context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
         context.VSSetShader(_vertexShader);
         context.PSSetShader(_pixelShader);

        Matrix4x4 world = Matrix4x4.Transpose(Matrix4x4.CreateScale(0.5f) * Matrix4x4.CreateRotationX(-1.5708f) * Matrix4x4.CreateTranslation(Vector3.Zero));
        context.UpdateSubresource(world, _constantBuffer);


         context.VSSetConstantBuffer(0,_cameraBuffer.ConstantBuffer);
          context.VSSetConstantBuffer(1, _constantBuffer);

        // 🔥 **Bind Texture**
         context.PSSetShaderResource(0, _cubemapSRV);
         context.PSSetSampler(0, _samplerState);

        // 🔥 **Draw**
         context.DrawIndexed(_indexCount, 0, 0);
    }


    private void BeginDraw(){
        ID3D11DeviceContext context = DX11Params.Singleton.Context;

        context.OMSetRenderTargets(DX11Params.Singleton.BackBufferRTV);
        context.ClearRenderTargetView(DX11Params.Singleton.BackBufferRTV, new Vortice.Mathematics.Color4(0, 0, 0, 0));
        context.RSSetViewport(0, 0, DX11Params.Singleton.Width, DX11Params.Singleton.Height, 0.0f, 1.0f);

        // context.OMSetBlendState(_blendState);
        // context.RSSetState(_rasterizerState);
        context.OMSetDepthStencilState(_depthStencilState, 0);
        context.PSSetSampler(0, _samplerState);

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

        _blendState = DX11Params.Singleton.Device.CreateBlendState(blendDesc);


    }

    private void InitRasterizationState(){
        RasterizerDescription rasterDesc = new RasterizerDescription
        {
            FillMode = FillMode.Solid,
            CullMode = CullMode.None,  //  No culling, since it's a fullscreen quad
            DepthClipEnable = true,   //  Prevents clipping at near/far plane
        };

        _rasterizerState= DX11Params.Singleton.Device.CreateRasterizerState(rasterDesc);
    }

    private void InitDepthStencilState(){

        DepthStencilDescription depthStencilDesc = new DepthStencilDescription
        {
            DepthEnable = true,  // Disable depth testing
            DepthWriteMask = DepthWriteMask.Zero,
            DepthFunc = ComparisonFunction.LessEqual,
        };

     _depthStencilState = DX11Params.Singleton.Device.CreateDepthStencilState(depthStencilDesc);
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
        _samplerState = DX11Params.Singleton.Device.CreateSamplerState(samplerDesc);
    }

     private void CreateBuffers()
    {

        var bufferDesc = new BufferDescription
        {
            ByteWidth = 64,  // 4x4 Matrix (16 floats) * 4 bytes per float = 64 bytes
            Usage = ResourceUsage.Default,
            BindFlags = BindFlags.ConstantBuffer,
            CPUAccessFlags = CpuAccessFlags.None,
            MiscFlags = ResourceOptionFlags.None
        };

        _constantBuffer = DX11Params.Singleton.Device.CreateBuffer(bufferDesc);
        
    }
    
}