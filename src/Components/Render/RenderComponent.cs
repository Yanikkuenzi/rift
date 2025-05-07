
using Vortice.Direct3D11;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using System.Numerics;

namespace Rift.Components.Render
{
    /// <summary>
    /// Used to group renderinstance components by Rendercomponent in DefaultECS
    /// </summary>
    public struct RenderKeyComponent
    {
        public RenderComponent renderComponent;
    }
    public class RenderComponent
    {
        public ID3D11Buffer VertexBuffer;
        public ID3D11Buffer IndexBuffer;

        public string PixelShader;
        public string VertexShader;
        public string InputLayout;

        public string modelName;


        public uint IndexCount;

        public Matrix4x4 MeshOffset;

        public MaterialData Material;

        public bool HasMaterial { get; private set; } = false;

        public RenderComponent(string modelName, string shaderName)
        {
            this.modelName = modelName;
            AssetLoader assetLoader = AssetLoader.Singleton;
            IndexCount = assetLoader.GetIndexCount(modelName);
            VertexBuffer = assetLoader.GetVertexBuffer(modelName);
            IndexBuffer = assetLoader.GetIndexBuffer(modelName);
            PixelShader = shaderName;
            VertexShader = shaderName;
            InputLayout = shaderName;
            MeshOffset = Matrix4x4.CreateScale(1f);
            // if (modelName.Equals("cube"))
            // {
            //     MeshOffset = Matrix4x4.CreateScale(0.5f);
            // }
        }

        public RenderComponent(string modelName, string vertexShaderName, string PixelShaderName, string InputLayoutName)
        {

            AssetLoader assetLoader = AssetLoader.Singleton;
            IndexCount = assetLoader.GetIndexCount(modelName);
            VertexBuffer = assetLoader.GetVertexBuffer(modelName);
            IndexBuffer = assetLoader.GetIndexBuffer(modelName);
            PixelShader = PixelShaderName;
            VertexShader = vertexShaderName;
            InputLayout = InputLayoutName;
            MeshOffset = Matrix4x4.CreateScale(1);
        }

    }
}
