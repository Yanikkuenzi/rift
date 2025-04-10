


struct PointLight
{
    float3 Position;
    float Radius;
    float3 Color;
    float Intensity;
};

struct SpotLight
{
    float3 Position;
    float Range;
    float3 Direction;
    float Angle;
    float3 Color;
    float Intensity;
};

struct DirectionalLight
{
    float3 Direction;
    float _padding;
    float3 Color;
    float Intensity;
};



struct PS_INPUT
{
    float4 PositionCS : SV_POSITION;
    float2 TexCoords : TEXCOORD;
};


cbuffer CameraBuffer : register(b0)
{
    float3 CameraPosition;
    float _padding;
};

cbuffer AmbientLightBuffer : register(b1)
{
    float3 AmbientColor;
    float AmbientIntensity;
};

cbuffer DirectionalLightBuffer : register(b2)
{
    DirectionalLight GlobalDirectionalLight;
};


Texture2D AlbedoMap : register(t0);
Texture2D NormalMap : register(t1);
Texture2D Emission_AO_Map : register(t2);
Texture2D PositionTexture : register(t3);
Texture2D SpecularShininessMap : register(t4);

StructuredBuffer<PointLight> PointLightBuffer : register(t5);
StructuredBuffer<SpotLight> SpotLightBuffer : register(t6);


SamplerState SampleType : register(s0);

const static float PI = 3.14159265359;


float DistributionGGX(float3 N, float3 H, float roughness)
{
    float a = roughness * roughness;
    float a2 = a * a;
    float NdotH = max(dot(N, H), 0.0);
    float NdotH2 = NdotH * NdotH;
    float nom = a2;
    float denom = (NdotH2 * (a2 - 1.0) + 1.0);
    denom = PI * denom * denom;
    return nom / denom;
}

float GeometrySchlickGGX(float NdotV, float roughness)
{
    float r = (roughness + 1.0);
    float k = (r * r) / 8.0;

    float nom = NdotV;
    float denom = NdotV * (1.0 - k) + k;

    return nom / denom;
}

float GeometrySmith(float3 N, float3 V, float3 L, float roughness)
{
    float NdotV = max(dot(N, V), 0.0);
    float NdotL = max(dot(N, L), 0.0);
    float ggx2 = GeometrySchlickGGX(NdotV, roughness);
    float ggx1 = GeometrySchlickGGX(NdotL, roughness);

    return ggx1 * ggx2;
}

float3 fresnelSchlick(float cosTheta, float3 F0)
{
    return F0 + (1.0 - F0) * pow(clamp(1.0 - cosTheta, 0.0, 1.0), 5.0);
}
float4 PS(PS_INPUT input) : SV_Target
{
    // float4 albedoData = AlbedoMap.SampleLevel(SampleType, input.TexCoords, 0);
    // float4 normalData = NormalMap.SampleLevel(SampleType, input.TexCoords, 0);
    float4 specularShininess = SpecularShininessMap.SampleLevel(SampleType, input.TexCoords, 0);
    float4 emissionAO = Emission_AO_Map.SampleLevel(SampleType, input.TexCoords, 0);
    // float4 worldPosData = PositionTexture.SampleLevel(SampleType, input.TexCoords, 0);

    float4 albedoData = AlbedoMap.SampleLevel(SampleType, input.TexCoords, 0);
    if (!all(isfinite(albedoData.rgb)))
        return float4(1, 0, 1, 1); // bright pink if corrupted


    float4 normalData = NormalMap.SampleLevel(SampleType, input.TexCoords, 0);
    if (!all(isfinite(normalData.rgb)))
        return float4(1, 0, 0, 1); // red

    float4 worldPosData = PositionTexture.SampleLevel(SampleType, input.TexCoords, 0);
    if (!all(isfinite(worldPosData.xyz)))
        return float4(0, 1, 0, 1); // green

    // Decode G-Buffer
    float3 albedo = albedoData.rgb;
    float3 specularAlbedo = specularShininess.rgb;
    float3 emission = emissionAO.rgb;
    float ambientOcclusion = emissionAO.a;
    float3 worldPos = worldPosData.xyz;




    float metallic = normalData.a;
    // float roughness = max(specularShininess.a, 1.0);
    float roughness = specularShininess.a;

    float3 N = normalize(normalData.rgb * 2.0 - 1.0);
 
    float3 V = normalize(CameraPosition - worldPos);

    float3 F0 = float3(0.04f, 0.04f, 0.04f);
    // float F0 = albedo;
    F0 = lerp(F0, albedo, metallic);

    float3 Lo = float3(0.0, 0.0, 0.0);
    uint NumPointLights, stridePointLights;
    PointLightBuffer.GetDimensions(NumPointLights, stridePointLights);
    for (uint i = 0; i <4; i++)
    {
        float3 L = normalize(PointLightBuffer[i].Position - worldPos);
        float3 H = normalize(V + L); // avoid zero division

        float distance = length(PointLightBuffer[i].Position - worldPos);
        float attenuation = 1.0 / (distance * distance);
        float3 radiance = PointLightBuffer[i].Color * attenuation * 30;

        float NDF = DistributionGGX(N, H, roughness);
        float G = GeometrySmith(N, V, L, roughness);
        float3 F = fresnelSchlick(clamp(dot(H, V), 0.0, 1.0), F0);

        float3 numerator = NDF * G * F;
        float denominator = 4.0 * max(dot(N, V), 0.0) * max(dot(N, L), 0.0) + 0.0001;

        float3 specular = numerator / max(denominator, 0.0001);

        float3 kS = F;

        float3 kD = float3(1.0, 1.0, 1.0) - kS;

        kD *= 1.0 - metallic;

        float NdotL = max(dot(N, L), 0.0);

        Lo += (kD * albedo / PI + specular ) * radiance * NdotL ;

    }

    float3 ambient = float(0.03) * albedo;
    // float3 ambient = AmbientColor * 10 * albedo ;
    if (!all(isfinite(Lo.xyz)))
            return float4(0, 1, 0, 1); // green

    float3 color = ambient + Lo;

    color = color / (color + float3(1.0, 1.0, 1.0));

    color = pow(color, float3(1.0 / 2.2, 1.0 / 2.2, 1.0 / 2.2));

    // return float4(albedo, 1.0);     // check if albedo is loaded
    // return float4(N * 0.5 + 0.5, 1); // check normals
    // return float4(worldPos, 1); // see if world position makes sense
    // return float4(ambientOcclusion.xxx, 1); // check AO
    return float4(color, 1.0);


}
// float4 PS(PS_INPUT input) : SV_Target
// {


//     // Read G-Buffer
//     float4 albedoData = AlbedoMap.SampleLevel(SampleType, input.TexCoords, 0);
//     float4 normalData = NormalMap.SampleLevel(SampleType, input.TexCoords, 0);
//     float4 specularShininess = SpecularShininessMap.SampleLevel(SampleType, input.TexCoords, 0);
//     float4 emissionAO = Emission_AO_Map.SampleLevel(SampleType, input.TexCoords, 0);
//     float4 worldPosData = PositionTexture.SampleLevel(SampleType, input.TexCoords, 0);

//     // Decode G-Buffer
//     float3 albedo = albedoData.rgb;
//     float3 normal = normalize(normalData.rgb * 2.0 - 1.0);
//     float3 specularAlbedo = specularShininess.rgb;
//     float shininess = max(specularShininess.a, 1.0);
//     float3 emission = emissionAO.rgb;
//     float ambientOcclusion = emissionAO.a;
//     float3 worldPos = worldPosData.xyz;

//     // Compute View Direction
//     float3 viewDir = normalize(CameraPosition - worldPos);
//     float3 finalColor = albedo * 0.1;

//     uint NumPointLights, stridePointLights;
//     PointLightBuffer.GetDimensions(NumPointLights, stridePointLights);

//     for (uint i = 0; i < NumPointLights; i++)
//     {
//         float3 lightDir = normalize(PointLightBuffer[i].Position - worldPos);
//         float3 diffuse = max(dot(normal, lightDir), 0.0) * albedo * PointLightBuffer[i].Color;

//         float3 halfwayDir = normalize(lightDir + viewDir);
//         float3 spec = pow(max(dot(normal, halfwayDir), 0.0), 16.0);
//         float3 specular = PointLightBuffer[i].Color * spec * specularAlbedo;

//         float distance = length(PointLightBuffer[i].Position - worldPos);
//         float attenuation = saturate(1.0 - (distance * distance) / (PointLightBuffer[i].Radius * PointLightBuffer[i].Radius));
//         diffuse *= attenuation;
//         specular *= attenuation;
//         finalColor += diffuse + specular;

//     }

//     return float4(finalColor, 1.0);
// }
