struct PointLight
{
    float3 Position;
    float Radius;
    float3 Color;
    float Intensity;
};

struct PS_INPUT
{
    float4 PositionCS : SV_POSITION;
    float2 TexCoords : TEXCOORD;
};

Texture2D AlbedoMap : register(t0);
Texture2D NormalMap : register(t1);
Texture2D Emission_AO_Map : register(t2);
Texture2D PositionTexture : register(t3);
Texture2D SpecularShininessMap : register(t4);


StructuredBuffer<PointLight> PointLightBuffer : register(t5);
TextureCube irradianceMap : register(t6);
TextureCube prefilterMap : register(t7);
Texture2D brdfLUT         : register(t8);

SamplerState SampleType : register(s0);

cbuffer CameraBuffer : register(b0)
{
    float3 CameraPosition;
    float _padding;
};

cbuffer SkyboxRotationBuffer : register(b1)
{
    float4x4 SkyboxRotation;
}

static const float PI = 3.14159265359;

float DistributionGGX(float3 N, float3 H, float roughness)
{
    float a = roughness * roughness;
    float a2 = a * a;
    float NdotH = max(dot(N, H), 0.0);
    float NdotH2 = NdotH * NdotH;

    float denom = (NdotH2 * (a2 - 1.0) + 1.0);
    denom = PI * denom * denom;

    return a2 / denom;
}

float GeometrySchlickGGX(float NdotV, float roughness)
{
    float r = roughness + 1.0;
    float k = (r * r) / 8.0;

    float denom = NdotV * (1.0 - k) + k;
    return NdotV / denom;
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
    return F0 + (1.0 - F0) * pow(1.0 - cosTheta, 5.0);
}

float3 fresnelSchlickRoughness(float cosTheta, float3 F0, float roughness)
{
    return F0 + (max(float3(1.0 - roughness, 1.0 - roughness, 1.0 - roughness), F0) - F0) * pow(1.0 - cosTheta, 5.0);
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
    float roughness = specularShininess.a;

    float3 N = normalize(normalData.rgb * 2.0 - 1.0);
    float3 V = normalize(CameraPosition - worldPos);
    float3 R = reflect(-V, N);


    
    // // N = mul((float3x3) SkyboxRotation, N);
    N = mul( N, (float3x3) SkyboxRotation);
    R = mul(R, (float3x3) SkyboxRotation);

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

    // IBL
    float3 F_IBL = fresnelSchlickRoughness(max(dot(N, V), 0.0), F0, roughness);
    float3 kS_IBL = F_IBL;
    float3 kD_IBL = (1.0 - kS_IBL) * (1.0 - metallic);

    float3 irradiance = irradianceMap.Sample(SampleType, N);
    float3 diffuse = irradiance * albedo;

    const float MAX_REFLECTION_LOD = 4.0;
    float3 prefilteredColor = prefilterMap.SampleLevel(SampleType, R, roughness * MAX_REFLECTION_LOD);
    float2 brdfSample = brdfLUT.Sample(SampleType, float2(max(dot(N, V), 0.0), roughness));

    float3 specularIBL = prefilteredColor * (F_IBL * brdfSample.x + brdfSample.y);
    float3 ambient = (kD_IBL * diffuse + specularIBL) * ambientOcclusion;

    float3 color = Lo + ambient;

    color = color / (color + float3(1.0, 1.0, 1.0));
    color = pow(color, float3(1.0 / 2.2, 1.0 / 2.2, 1.0 / 2.2));

    return float4(color, 1.0);
}
