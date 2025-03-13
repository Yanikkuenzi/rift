using System.Numerics;


namespace Rift.RenderSystem.Utils
{
    public struct VertexData
    {
        public Vector3 Position;
        public Vector3 Normal;
        public VertexData() { }

        public VertexData(Vector3 position, Vector3 normal)
        {
            Position = position;
            Normal = normal;
        }
    }
}
