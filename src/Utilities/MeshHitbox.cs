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

    public static Mesh CreateMeshCollider(Vector3[] vertices, int[] indices, BufferPool pool, float shrinkFactor = 1.0f)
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
                vertices[indices[i * 3]] * shrinkFactor,
                vertices[indices[i * 3 + 1]] * shrinkFactor,
                vertices[indices[i * 3 + 2]] * shrinkFactor
            );
        }

        //Logger.Aimen("Hitbox").Information($"MeshHitbox: Created mesh collider with {vertices.Length} vertices and {triangleCount} triangles.");

        // Create and return the mesh
        return new Mesh(triangleBuffer, Vector3.One, pool);
    }

    public static ConvexHull CreateConvexHull(Vector3[] vertices, BufferPool pool, out Vector3 center)
    {
        if (vertices == null || vertices.Length < 4)
            throw new ArgumentException("Convex hull requires at least 4 non-coplanar vertices.");


        ShrinkPointCloud(vertices, 0.8f, out center);

        Logger.Aimen("Hitbox").Information($"ConvexHull: Center: {center}");

        // Convert to Span
        Span<Vector3> pointSpan = new Span<Vector3>(vertices);

        // Call the constructor
        var convexHull = new ConvexHull(pointSpan, pool, out center);
        Logger.Aimen("Hitbox").Information($"ConvexHull: center of convex hull: {center}");

        return convexHull;
    }

    public static Vector3[] ShrinkPointCloud(Vector3[] original, float shrinkFactor, out Vector3 center)
    {
        if (original == null || original.Length == 0)
            throw new ArgumentException("Point cloud is empty.");

        // Compute average center
        center = Vector3.Zero;
        foreach (var v in original)
            center += v;
        center /= original.Length;

        // Shrink points inward
        Vector3[] result = new Vector3[original.Length];
        for (int i = 0; i < original.Length; i++)
        {
            result[i] = center + (original[i] - center) * shrinkFactor;
        }

        return result;
    }
}
