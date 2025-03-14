using System;
using System.Numerics;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Rift.RenderSystem.Utils;
using System.Runtime.InteropServices; // Your DDSLoader class
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
public class TextureRenderSystem
{
    private DX11Params _dx11Params;
    private ID3D11VertexShader _vertexShader;
    private ID3D11PixelShader _pixelShader;
    private ID3D11InputLayout _inputLayout;
    private ID3D11Buffer _vertexBuffer;
    private ID3D11Buffer _indexBuffer;
    private ID3D11SamplerState _samplerState;
    private ID3D11ShaderResourceView _textureSRV;
    private CameraBuffer _cameraBuffer;

    private ID3D11BlendState _blendState;
    private ID3D11RasterizerState _rasterizerState; 
    private ID3D11DepthStencilState _depthStencilState;
    private uint _indexCount = 6; // 2 Triangles for a full-screen quad


    public TextureRenderSystem(DX11Params dX11Params, CameraBuffer camera, AssetLoader assetLoader)
    {
        _dx11Params = dX11Params;
        _textureSRV = assetLoader.GetTextureShaderResourceView("TextureDebug");
        _cameraBuffer = camera;
        _vertexShader = assetLoader.GetVertexShader("TextureDebug");
        _pixelShader = assetLoader.GetPixelShader("TextureDebug");
        _inputLayout = assetLoader.GetInputLayout("TextureDebug");


        CreateBuffers();
        InitStates();
    }

  
        // 🔥 **Define a Full-Screen Quad (Two Triangles)**
 VerTexData[] vertexData =
    {
        new VerTexData(new Vector3( 1,  1, 0), new Vector2(1, 0)),  // Top-right
        new VerTexData(new Vector3(-1,  1, 0), new Vector2(0, 0)),  // Top-left
        new VerTexData(new Vector3(-1, -1, 0), new Vector2(0, 1)),  // Bottom-left
        new VerTexData(new Vector3( 1, -1, 0), new Vector2(1, 1)),  // Bottom-right
    };

        

        int[] indices = { 2, 1, 0, 3, 2, 0}; // Two triangles
        // int[] indices = { 2, 1, 0, 3, 2, 0 }; // Two triangles
  private void CreateBuffers()
    {

        //  var vertices = _modelLoader.GetVertexData2("plane");
        //     var indices = _modelLoader.GetIndices("plane");

        //     _indexCount = (uint)indices.Length;
            _vertexBuffer = _dx11Params.Device.CreateBuffer(vertexData, BindFlags.VertexBuffer, ResourceUsage.Default);
            _indexBuffer = _dx11Params.Device.CreateBuffer(indices, BindFlags.IndexBuffer, ResourceUsage.Default);

    }

   

    public void Draw()
    {   
        BeginDraw();
        
        _cameraBuffer.UpdateCameraBuffer(_dx11Params.Context);
        // 🔥 **Set Pipeline States**
         _dx11Params.Context.IASetInputLayout(_inputLayout);
         _dx11Params.Context.IASetVertexBuffer(0, _vertexBuffer, (uint)Marshal.SizeOf<VerTexData>());
         _dx11Params.Context.IASetIndexBuffer(_indexBuffer, Format.R32_UInt, 0);
         _dx11Params.Context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
         _dx11Params.Context.VSSetShader(_vertexShader);
         _dx11Params.Context.PSSetShader(_pixelShader);
         _dx11Params.Context.VSSetConstantBuffer(0, _cameraBuffer.ConstantBuffer);

        // 🔥 **Bind Texture**
         _dx11Params.Context.PSSetShaderResource(0, _textureSRV);
         _dx11Params.Context.PSSetSampler(0, _samplerState);

        // 🔥 **Draw**
         _dx11Params.Context.DrawIndexed(_indexCount, 0, 0);
    }

    private void BeginDraw(){

        _dx11Params.Context.OMSetRenderTargets(_dx11Params.BackBufferRTV);
        _dx11Params.Context.ClearRenderTargetView(_dx11Params.BackBufferRTV, new Vortice.Mathematics.Color4(0, 0, 0, 1));
        _dx11Params.Context.RSSetViewport(0, 0, _dx11Params.Width, _dx11Params.Height, 0.0f, 1.0f);

        _dx11Params.Context.OMSetBlendState(_blendState);
        _dx11Params.Context.RSSetState(_rasterizerState);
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
            ScissorEnable = false,     // Only enable if you're doing scissor tests
            DepthClipEnable = false,   //  Prevents clipping at near/far plane
            MultisampleEnable = false  // Set true if using MSAA
        };

        _rasterizerState= _dx11Params.Device.CreateRasterizerState(rasterDesc);
    }

    private void InitDepthStencilState(){

        DepthStencilDescription depthStencilDesc = new DepthStencilDescription
        {
            DepthEnable = false,  // Disable depth testing
            DepthWriteMask = DepthWriteMask.Zero,
            DepthFunc = ComparisonFunction.Always,
            StencilEnable = false  // Enable if you need stencil effects
        };

     _depthStencilState = _dx11Params.Device.CreateDepthStencilState(depthStencilDesc);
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
        _samplerState = _dx11Params.Device.CreateSamplerState(samplerDesc);
    }

    [StructLayout(layoutKind: LayoutKind.Sequential, Pack = 1)]
    private struct VerTexData{
        public Vector3 Position;
        public Vector2 TexCoord;

        public VerTexData(Vector3 position, Vector2 texCoord){
            Position = position;
            TexCoord = texCoord;
        }
    }
}
