using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class PaddedVector4Converter : JsonConverter<Vector4>
{
    public override Vector4 ReadJson(JsonReader reader, Type objectType, Vector4 existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.StartObject)
        {
            JObject obj = JObject.Load(reader);
            float x = obj["X"]?.Value<float>() ?? 0;
            float y = obj["Y"]?.Value<float>() ?? 0;
            float z = obj["Z"]?.Value<float>() ?? 0;
            float w = obj["W"]?.Value<float>() ?? 0;
            return new Vector4(x, y, z, w);
        }
        if (reader.TokenType == JsonToken.StartArray)
        {
            var arr = JArray.Load(reader).ToObject<float[]>();
            return arr.Length switch
            {
                1 => new Vector4(arr[0], 0, 0, 0),
                2 => new Vector4(arr[0], arr[1], 0, 0),
                3 => new Vector4(arr[0], arr[1], arr[2], 0),
                4 => new Vector4(arr[0], arr[1], arr[2], arr[3]),
                _ => throw new JsonSerializationException("Invalid Vector4 array length")
            };
        }
        if (reader.TokenType == JsonToken.Float || reader.TokenType == JsonToken.Integer)
        {
            float val = Convert.ToSingle(reader.Value);
            return new Vector4(val, 0, 0, 0);
        }

        throw new JsonSerializationException("Invalid Vector4 format");
    }

    public override void WriteJson(JsonWriter writer, Vector4 value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("X"); writer.WriteValue(value.X);
        writer.WritePropertyName("Y"); writer.WriteValue(value.Y);
        writer.WritePropertyName("Z"); writer.WriteValue(value.Z);
        writer.WritePropertyName("W"); writer.WriteValue(value.W);
        writer.WriteEndObject();
    }
}

