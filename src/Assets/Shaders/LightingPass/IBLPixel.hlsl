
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

float3 fresnelSchlickRoughness(float cosTheta, float3 F0, float roughness)
{
    return F0 + (max(float3(1.0 - roughness, 1.0 - roughness, 1.0 - roughness), F0) - F0) * pow(1.0 - cosTheta, 5.0);
}

float4 PS(PS_INPUT input) : SV_Target
{

    float4 specularShininess = SpecularShininessMap.SampleLevel(SampleType, input.TexCoords, 0);
    float4 emissionAO = Emission_AO_Map.SampleLevel(SampleType, input.TexCoords, 0);
    float4 albedoData = AlbedoMap.SampleLevel(SampleType, input.TexCoords, 0);
    float4 normalData = NormalMap.SampleLevel(SampleType, input.TexCoords, 0);
    float4 worldPosData = PositionTexture.SampleLevel(SampleType, input.TexCoords, 0);
   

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


    
    N = mul( N, (float3x3) SkyboxRotation);
    R = mul(R, (float3x3) SkyboxRotation);

    float3 F0 = float3(0.04f, 0.04f, 0.04f);
    F0 = lerp(F0, albedo, metallic);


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

    return float4(ambient, 1.0);
}
