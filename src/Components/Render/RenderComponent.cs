
using Vortice.Direct3D11;
using Rift.RenderSystem.Utils;
using Rift.Loaders;

namespace Rift.Components.Render
{
    public class RenderComponent 
    {
        public ID3D11Buffer VertexBuffer;
        public ID3D11Buffer IndexBuffer;
        public ID3D11InputLayout InputLayout;
        public ID3D11VertexShader VertexShader;
        public ID3D11PixelShader PixelShader;
        public uint IndexCount;



        public MaterialData Material;

        public bool HasMaterial {get; private set;} = false;




        public RenderComponent(string modelName, string shaderName, AssetLoader assetLoader)
        {


            IndexCount = assetLoader.GetIndexCount(modelName);
            VertexBuffer = assetLoader.GetVertexBuffer(modelName);
            IndexBuffer = assetLoader.GetIndexBuffer(modelName);

            VertexShader = assetLoader.GetVertexShader(shaderName);
            PixelShader = assetLoader.GetPixelShader(shaderName);
            InputLayout = assetLoader.GetInputLayout(shaderName);

        }

        public void setMaterial( MaterialData material){
            Material = material;
            HasMaterial = true;
        }
    }
}
