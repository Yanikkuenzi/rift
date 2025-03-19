using System.Numerics;
using System.Runtime.InteropServices;

namespace Rift.RenderSystem.Utils;



[StructLayout(LayoutKind.Sequential, Pack =16)] // Ensure 16 byte alignment

public struct DirectionalLightData{
    public Vector3 Direction = Vector3.Zero;
    private float _padding = 0.0f;
    public Vector3 Color = Vector3.Zero;
    public float Intensity = 0.0f;
    public DirectionalLightData(){}
    public DirectionalLightData(Vector3 direction, Vector3 color, float intensity)
    {
        Direction = Vector3.Normalize(direction);
        _padding = 0;
        Color = color;
        Intensity = intensity;
    }
}