struct PointLight
{
    float3 Position;
    float Radius;
    float3 Color;
    float Intensity;
};

cbuffer CameraBuffer : register(b0)
{
    float3 CameraPosition;
    float _padding;
};

Texture2D AlbedoMap : register(t0);
Texture2D NormalMap : register(t1);
Texture2D Emission_AO_Map : register(t2);
Texture2D PositionTexture : register(t3);
Texture2D SpecularShininessMap : register(t4);


StructuredBuffer<PointLight> PointLightBuffer : register(t5);
TextureCube irradianceMap : register(t6);

SamplerState SampleType : register(s0);


const static float PI = 3.14159265359;

struct PS_INPUT
{
    float4 PositionCS : SV_POSITION;
    float2 TexCoords : TEXCOORD;
};

// === Helper Functions ===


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

float3 fresnelSchlickRoughness(float cosTheta, float3 F0, float roughness){
    return F0 + (max(float3(1.0 - roughness, 1.0 - roughness, 1.0 - roughness), F0) - F0) * pow(clamp(1.0 - cosTheta, 0.0, 1.0), 5.0);
}

float4 PS(PS_INPUT input) : SV_Target
{

    float4 specularShininess = SpecularShininessMap.SampleLevel(SampleType, input.TexCoords, 0);
    float4 emissionAO = Emission_AO_Map.SampleLevel(SampleType, input.TexCoords, 0);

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

    float3 kS_amb = fresnelSchlickRoughness(max(dot(N, V), 0.0), F0, roughness);
    float3 kD_amb = (1.0 - kS_amb) * (1.0 - metallic);

    float3 irradiance = irradianceMap.Sample(SampleType, N).rgb;
    float3 diffuse = irradiance * albedo;
    float3 ambient = kD_amb * diffuse * ambientOcclusion;

    // float3 ambient = AmbientColor * 10 * albedo ;
    if (!all(isfinite(Lo.xyz)))
            return float4(0, 1, 0, 1); // green

    float3 color = ambient + Lo;

    color = color / (color + float3(1.0, 1.0, 1.0));

    color = pow(color, float3(1.0 / 2.2, 1.0 / 2.2, 1.0 / 2.2));


    return float4(color, 1.0);


}