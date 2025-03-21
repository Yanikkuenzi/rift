using System.Numerics;
using System.Runtime.InteropServices;


namespace Rift.RenderSystem.Utils
{
    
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


    [StructLayout(LayoutKind.Explicit, Size = 80)]
    public struct VertexData
    {
    [FieldOffset(0)] public Vector3 Vertex;
    [FieldOffset(16)] public Vector3 Normal;
    [FieldOffset(32)] public Vector3 TexCoords;
    [FieldOffset(48)] public Vector3 Tangent;
    [FieldOffset(64)] public Vector3 BiTangent;
}

}
