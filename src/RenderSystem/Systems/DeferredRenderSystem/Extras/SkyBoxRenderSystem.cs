using System;
using System.Drawing.Text;
using System.Numerics;
using System.Runtime.InteropServices;
using Rift.Config;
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

    private string _vertexShader = "CubeMap";
    private string _pixelShader = "CubeMap";
    private string _inputLayout = "CubeMap";

    private uint _indexCount;
    public SkyBoxRenderSystem(CameraBuffer camera){
        AssetLoader assetLoader = AssetLoader.Singleton;


        _vertexBuffer = assetLoader.GetVertexBuffer("cube");
        _indexBuffer = assetLoader.GetIndexBuffer("cube");
        _indexCount = assetLoader.GetIndexCount("cube");

    }

    public void Draw()
    {           
    ID3D11DeviceContext context = DX11Params.Singleton.Context;
    AssetLoader assetLoader = AssetLoader.Singleton;

        BeginDraw();
        
        // 🔥 **Set Pipeline States**
         assetLoader.SetInputLayout(context, _inputLayout);
         
         context.IASetVertexBuffer(0, _vertexBuffer, (uint)Marshal.SizeOf<VertexData>());
         context.IASetIndexBuffer(_indexBuffer, Format.R32_UInt, 0);
         context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
         assetLoader.SetVertexShader(context, _vertexShader);
         assetLoader.SetPixelShader(context, _pixelShader);
        
        // Matrix4x4 world = Matrix4x4.Transpose(Matrix4x4.CreateScale(30f) * Matrix4x4.CreateRotationX(-1.5708f) * Matrix4x4.CreateTranslation(Vector3.Zero));
        // Matrix4x4 world = Matrix4x4.Transpose(Matrix4x4.CreateScale(30f) * Matrix4x4.CreateRotationX(-3.14159f) * Matrix4x4.CreateTranslation(Vector3.Zero));


        BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);
        BufferManager.Singleton.VSSetConstantBuffer(context, "SkyboxWorld", 1);

        AssetLoader.Singleton.PSSetCubeMap(context, GameConfig.Graphics.skyBoxName, 0);
        // AssetLoader.Singleton.PSSetPreFilteredEnv(context, "Sky", 0);
        // AssetLoader.Singleton.PSSetIrradianceMap(context, "Sky",0);

        context.DrawIndexed(_indexCount, 0, 0);
    }


    private void BeginDraw(){
        ID3D11DeviceContext context = DX11Params.Singleton.Context;

        context.OMSetRenderTargets(DX11Params.Singleton.BackBufferRTV, RenderTargetManager.Singleton.gBuffer.GetDepthStencil());
        context.RSSetViewport(new Viewport(
                0,
                0,
                (int)DX11Params.Singleton.Width,
                (int)DX11Params.Singleton.Height,
                0.0f,
                1.0f
            ));
        context.OMSetBlendState(BlendStates.BlendDisabled);
        context.OMSetDepthStencilState(DepthStencilStates.DepthEnabled);
        context.RSSetState(RasterizerStates.NoCull);
        context.PSSetSampler(0, SamplerStates.LinearClamp);

    }

    // private void CreateBuffers()
    // {
    //     var bufferDesc = new BufferDescription
    //     {
    //         Usage = ResourceUsage.Dynamic,
    //         BindFlags = BindFlags.ConstantBuffer,
    //         CPUAccessFlags = CpuAccessFlags.Write,
    //         MiscFlags = ResourceOptionFlags.None
    //     };
    //     ID3D11Device device = DX11Params.Singleton.Device;
    //     BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "SkyboxWorld", bufferDesc);
    // }
    
}