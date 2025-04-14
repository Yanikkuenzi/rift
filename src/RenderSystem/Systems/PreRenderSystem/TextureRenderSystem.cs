using System;
using System.Numerics;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Rift.RenderSystem.Utils;
using System.Runtime.InteropServices; // Your DDSLoader class
using Rift.Loaders;
using Rift.RenderSystem.Buffers;

namespace Rift.RenderSystem;
public class TextureRenderSystem
{

    private ID3D11Buffer _vertexBuffer;
    private ID3D11Buffer _indexBuffer;
    private ID3D11ShaderResourceView _textureSRV;
    private CameraBuffer _cameraBuffer;
    private ID3D11BlendState _blendState;
    private ID3D11RasterizerState _rasterizerState; 
    private ID3D11DepthStencilState _depthStencilState;
    private ID3D11SamplerState _samplerState;

    private uint _indexCount = 6; // 2 Triangles for a full-screen quad

    private string _vertexShader = "TextureDebug";
    private string _pixelShader = "TextureDebug";
    private string _inputLayout = "TextureDebug";
    public TextureRenderSystem(CameraBuffer camera)
    {
        AssetLoader assetLoader = AssetLoader.Singleton;
        // _textureSRV = assetLoader.GetTextureShaderResourceView("TextureDebug");
        // CubeMapLoader.Singleton.EquiRectuanglarMaps.TryGetValue("Sky", out _textureSRV);
        _textureSRV = AssetLoader.Singleton.GetTextureShaderResourceView("TextureDebug");
        // _textureSRV = CubeMapLoader.Singleton.BRDFLUTSRV;
        _cameraBuffer = camera;



        CreateBuffers();
        InitStates();
    }

  
        // 🔥 **Define a Full-Screen Quad (Two Triangles)**
    VertexData5[] VertexData5 =
        {
            new VertexData5(new Vector3( 1,  1, 0), new Vector2(1, 0)),  // Top-right
            new VertexData5(new Vector3(-1,  1, 0), new Vector2(0, 0)),  // Top-left
            new VertexData5(new Vector3(-1, -1, 0), new Vector2(0, 1)),  // Bottom-left
            new VertexData5(new Vector3( 1, -1, 0), new Vector2(1, 1)),  // Bottom-right
        };

        

        int[] indices = { 2, 1, 0, 3, 2, 0}; // Two triangles
        // int[] indices = { 2, 1, 0, 3, 2, 0 }; // Two triangles
  private void CreateBuffers()
    {

        //  var vertices = _modelLoader.GetVertexData52("plane");
        //     var indices = _modelLoader.GetIndices("plane");

        //     _indexCount = (uint)indices.Length;
            _vertexBuffer = DX11Params.Singleton.Device.CreateBuffer(VertexData5, BindFlags.VertexBuffer, ResourceUsage.Default);
            _indexBuffer = DX11Params.Singleton.Device.CreateBuffer(indices, BindFlags.IndexBuffer, ResourceUsage.Default);
    }

   

    public void Draw()
    {   
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        BeginDraw();

        
        BufferManager.Singleton.UpdateConstantBuffer(context, "cameraProjection", Matrix4x4.Identity);

        // 🔥 **Set Pipeline States**
        assetLoader.SetInputLayout(context, _inputLayout);

        // context.IASetVertexBuffer(0, _vertexBuffer, (uint)Marshal.SizeOf<VertexData5>());
        // context.IASetIndexBuffer(_indexBuffer, Format.R32_UInt, 0);
        assetLoader.SetIndexBuffer(context, "FullScreenQuad", 0);
        assetLoader.SetVertexBuffer(context, "FullScreenQuad", 0);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

        assetLoader.SetVertexShader(context, _vertexShader);
        assetLoader.SetPixelShader(context, _pixelShader);
        BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);

        // 🔥 **Bind Texture**
        context.PSSetShaderResource(0, _textureSRV);
        context.PSSetSampler(0, _samplerState);

        // 🔥 **Draw**
        context.DrawIndexed(_indexCount, 0, 0);
    }

    private void BeginDraw(){
        ID3D11DeviceContext context = DX11Params.Singleton.Context;

        context.ClearRenderTargetView( DX11Params.Singleton.BackBufferRTV, new Vortice.Mathematics.Color4(0)
);
        context.OMSetRenderTargets(DX11Params.Singleton.BackBufferRTV, RenderTargetManager.Singleton.gBuffer.GetDepthStencil());
        context.ClearRenderTargetView(DX11Params.Singleton.BackBufferRTV, new Vortice.Mathematics.Color4(0, 0, 0, 1));
        context.RSSetViewport(0, 0, DX11Params.Singleton.Width, DX11Params.Singleton.Height, 0.0f, 1.0f);

        context.OMSetBlendState(BlendStates.BlendDisabled);
        context.RSSetState(RasterizerStates.NoCull);
        context.OMSetDepthStencilState(DepthStencilStates.DepthDisabled);
        context.PSSetSampler(0, SamplerStates.LinearClamp);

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
            ScissorEnable = false,     // Only enable if you're doing scissor tests
            DepthClipEnable = false,   //  Prevents clipping at near/far plane
            MultisampleEnable = false  // Set true if using MSAA
        };

        _rasterizerState= DX11Params.Singleton.Device.CreateRasterizerState(rasterDesc);
    }

    private void InitDepthStencilState(){

        DepthStencilDescription depthStencilDesc = new DepthStencilDescription
        {
            DepthEnable = false,  // Disable depth testing
            DepthWriteMask = DepthWriteMask.Zero,
            DepthFunc = ComparisonFunction.Always,
            StencilEnable = false  // Enable if you need stencil effects
        };

     _depthStencilState = DX11Params.Singleton.Device.CreateDepthStencilState(depthStencilDesc);
    }

     private void InitSamplerState()
    {
        var samplerDesc = new SamplerDescription
        {
            Filter = Filter.MinMagMipLinear,  // Smooth filtering
            AddressU = TextureAddressMode.Clamp,
            AddressV = TextureAddressMode.Clamp,
            AddressW = TextureAddressMode.Clamp
        };
        _samplerState = DX11Params.Singleton.Device.CreateSamplerState(samplerDesc);
    }

   
}
