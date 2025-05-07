using System;
using System.Numerics;
using BepuPhysics.Collidables;
using BepuUtilities;
using BepuUtilities.Memory;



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

    public static Mesh CreateMeshCollider(Vector3[] vertices, int[] indices, BufferPool pool)
    {
        if (vertices == null || indices == null)
            throw new ArgumentNullException("Vertex or index array is null.");
        if (indices.Length % 3 != 0)
            throw new ArgumentException("Indices must be divisible by 3 (triangles).");


        // Allocate and fill triangle buffer
        int triangleCount = indices.Length / 3;
        pool.Take<Triangle>(triangleCount, out var triangleBuffer);
        for (int i = 0; i < triangleCount; i++)
        {
            triangleBuffer[i] = new Triangle(
                vertices[indices[i * 3]],
                vertices[indices[i * 3 + 1]],
                vertices[indices[i * 3 + 2]]
            );
        }

        Logger.Aimen("Hitbox").Information($"MeshHitbox: Created mesh collider with {vertices.Length} vertices and {triangleCount} triangles.");

        // Create and return the mesh
        return new Mesh(triangleBuffer, Vector3.One, pool);
    }
}
