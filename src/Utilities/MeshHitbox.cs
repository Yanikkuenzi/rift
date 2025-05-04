
using System;
using BepuUtilities;
using Vector3 = System.Numerics.Vector3;



public static class MeshHitboxUtils
{
    public static (Vector3 min, Vector3 max) ComputeAABB(Vector3[] vertices)
    {
        if (vertices == null || vertices.Length == 0)
            throw new ArgumentException("Vertex array is empty.");

        Vector3 min = new Vector3(float.MaxValue);
        Vector3 max = new Vector3(float.MinValue);

        foreach (var v in vertices)
        {
            min = Vector3.Min(min, v);
            max = Vector3.Max(max, v);
        }

        return (min, max);
    }

    public static BoundingBox GetBoundingBox(Vector3[] vertices)
    {
        var (min, max) = ComputeAABB(vertices);
        return new BoundingBox(min, max);
    }
}
