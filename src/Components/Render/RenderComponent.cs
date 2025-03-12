using System;
using System.Collections.Generic;
using System.IO;
using Assimp;
using Vortice.Direct3D11;
using Vortice.DXGI;
using System.Numerics;
using Matrix4x4 = System.Numerics.Matrix4x4;
using Rift.RenderSystem.Utils;
using Rift.Loaders;

namespace Rift.Components.Render
{
    public class RenderComponent : IDisposable
    {
        public ID3D11Buffer VertexBuffer;
        public ID3D11Buffer IndexBuffer;
        public ID3D11InputLayout InputLayout;
        public ID3D11VertexShader VertexShader;
        public ID3D11PixelShader PixelShader;
        public uint IndexCount;

        public RenderComponent(ModelLoader modelLoader, string modelName, ShaderLoader shaderLoader, string shaderName, ID3D11Device device)
        {

            var vertices = modelLoader.GetVertexData(modelName);
            var indices = modelLoader.GetIndices(modelName);

            IndexCount = (uint)indices.Length;
            VertexBuffer = device.CreateBuffer(vertices, BindFlags.VertexBuffer, ResourceUsage.Default);
            IndexBuffer = device.CreateBuffer(indices, BindFlags.IndexBuffer, ResourceUsage.Default);


            VertexShader = shaderLoader.GetVertexShader(shaderName);
            PixelShader = shaderLoader.GetPixelShader(shaderName);
            InputLayout = shaderLoader.GetInputLayout(shaderName);

        }

        public void Dispose()
        {
            VertexBuffer?.Dispose();
            IndexBuffer?.Dispose();
            InputLayout?.Dispose();
            VertexShader?.Dispose();
            PixelShader?.Dispose();
        }
    }
}
