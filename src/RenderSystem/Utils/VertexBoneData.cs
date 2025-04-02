using System.Numerics;
using Vortice.Mathematics;

public struct VertexBoneData
{
    public Vector4 Weights; // e.g., (0.6, 0.3, 0.1, 0.0)
    public Int4 Indices;    // e.g., (1, 3, 7, 0)
}
