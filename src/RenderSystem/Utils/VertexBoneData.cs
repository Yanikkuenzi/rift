using System.Numerics;
using System.Runtime.InteropServices;
using Vortice.Mathematics;

[StructLayout(LayoutKind.Explicit, Size = 32)]
public struct VertexBoneData
{
    [FieldOffset(0)]  public Int4 Indices;   // 4x Int32 = 16 bytes
    [FieldOffset(16)] public Vector4 Weights; // 4x float = 16 bytes
}
