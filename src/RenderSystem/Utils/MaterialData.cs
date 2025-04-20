using System;
using System.Numerics;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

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

    public float Metallic = 0.0f;

    public float Roughness = 0.0f;

    private float _padding2  = 0.0f;

    public Vector3 Emission = Vector3.Zero;
    private float _padding3 = 0.0f;

    public MaterialData(){}



        public MaterialData(Vector3 albedo, float opacity, Vector3 normal, Vector3 specularAlbedo, float shininess, float ambientOcclusion, Vector3 emission, float metallic = 0.5f, float roughness = 0.5f)
    {
        Albedo = albedo;
        Opacity = opacity;
        Normal = normal;
        _padding1 = 0;

        SpecularAlbedo = specularAlbedo;
        Shininess = shininess;

        AmbientOcclusion = ambientOcclusion;
        Metallic = metallic;
        Roughness = roughness;
        _padding2 = 0.0f;

        Emission = emission;
        _padding3 = 0;
    }
}

public class MaterialDataConverter : JsonConverter<MaterialData>
{
    public override MaterialData ReadJson(JsonReader reader, Type objectType, MaterialData existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
       var jsonObject = JObject.Load(reader);
         return new MaterialData
    {
        Albedo = jsonObject["Albedo"]?.ToObject<Vector3>() ?? new Vector3(1, 0, 0),
        Opacity = jsonObject["Opacity"]?.Value<float>() ?? 1.0f,
        Normal = jsonObject["Normal"]?.ToObject<Vector3>() ?? Vector3.UnitZ,
        SpecularAlbedo = jsonObject["SpecularAlbedo"]?.ToObject<Vector3>() ?? new Vector3(0.5f),
        Shininess = jsonObject["Shininess"]?.Value<float>() ?? 32.0f,
        AmbientOcclusion = jsonObject["AmbientOcclusion"]?.Value<float>() ?? 1.0f,
        Emission = jsonObject["Emission"]?.ToObject<Vector3>() ?? Vector3.Zero,
        Metallic = jsonObject["Metallic"]?.Value<float>() ?? 0.0f,
        Roughness = jsonObject["Roughness"]?.Value<float>() ?? 0.0f
    };
    }

    public override void WriteJson(JsonWriter writer, MaterialData value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("Albedo");
        serializer.Serialize(writer, value.Albedo);
        writer.WritePropertyName("Opacity");
        serializer.Serialize(writer, value.Opacity);
        writer.WritePropertyName("Normal");
        serializer.Serialize(writer, value.Normal);
        writer.WritePropertyName("SpecularAlbedo");
        serializer.Serialize(writer, value.SpecularAlbedo);
        writer.WritePropertyName("Shininess");
        serializer.Serialize(writer, value.Shininess);
        writer.WritePropertyName("AmbientOcclusion");
        serializer.Serialize(writer, value.AmbientOcclusion);
        writer.WritePropertyName("Emission");
        serializer.Serialize(writer, value.Emission);
        writer.WriteEndObject();
    }
}