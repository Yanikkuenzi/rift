using System.Numerics;


namespace Rift.RenderSystem.Utils
{
    public struct VertexData6
    {
        public Vector3 Position;
        public Vector3 Normal;
        public VertexData6() { }

        public VertexData6(Vector3 position, Vector3 normal)
        {
            Position = position;
            Normal = normal;
        }
    }
        public struct VertexData5
    {
        public Vector3 Position;
        public Vector2 TexCoord;
        public VertexData5() { }

        public VertexData5(Vector3 position, Vector2 texCoord)
        {
            Position = position;
            TexCoord = texCoord;
        }
    
}
}
