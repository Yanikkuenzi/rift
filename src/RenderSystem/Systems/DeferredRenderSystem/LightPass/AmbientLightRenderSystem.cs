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

    private string _vertexShader = "ambient";
    private string _pixelShader = "ambient";
    private string _inputLayout = "ambient";
    private ID3D11SamplerState _samplerState;

    private uint _indexCount = 6; // 2 Triangles for a full-screen quad



    public AmbientLightRenderSystem(){
        CreateBuffers();
    }
    
    public void Draw(){

        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;
        // BeginDraw();
        context.UpdateSubresource(ambientColor, _constantBuffer);

      
        context.IASetVertexBuffer(0, _vertexBuffer, (uint)Marshal.SizeOf<VertexData5>());
        context.IASetIndexBuffer(_indexBuffer, Vortice.DXGI.Format.R32_UInt, 0);
        context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

        assetLoader.SetInputLayout(context, _inputLayout);

        assetLoader.SetVertexShader(context, _vertexShader);
        assetLoader.SetPixelShader(context, _pixelShader);


        context.PSSetConstantBuffer(0, _constantBuffer);
        context.PSSetSampler(0, _samplerState);


        context.DrawIndexed(_indexCount, 0, 0);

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