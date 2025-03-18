using System.Numerics;
using System.Runtime.InteropServices;

namespace Rift.RenderSystem.Utils;

[StructLayout(LayoutKind.Sequential, Pack =16)] // Ensure 16 byte alignment
public struct MaterialData{
    public Vector3 Albedo = Vector3.Zero;
    public float Opacity = 0.0f;
    public Vector3 Normal = Vector3.Zero;
    private float _padding1 = 0.0f;

    public Vector3 SpecularAlbedo = Vector3.Zero;
    public float Shininess = 0.0f;

    public float AmbientOcclusion = 0.0f;
    private Vector3 _padding2 = Vector3.Zero;

    public Vector3 Emission = Vector3.Zero;
    private float _padding3 = 0.0f;

    public MaterialData(){}
}