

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

cbuffer LightProjBuffer : register(b1)
{
    matrix LightSpaceMatrix;
};

cbuffer LightPosBuffer : register(b2)
{
    float3 LightPosition;
    float shadowMapSize;
};


Texture2D DirectLightRTV : register(t9);
Texture2D IndirectLightRTV : register(t10);
Texture2D ShadowMap :  register(t11);

SamplerState SampleType : register(s0);
SamplerComparisonState ShadowSampler : register(s1); // Use ShadowMapPCF

Texture2D AlbedoMap : register(t0);
Texture2D NormalMap : register(t1);
Texture2D Emission_AO_Map : register(t2);
Texture2D PositionTexture : register(t3);
Texture2D SpecularShininessMap : register(t4);


float ShadowCalculation(float4 fragPosLightSpace)
{

    // Perspective divide
    float3 projCoords = fragPosLightSpace.xyz / fragPosLightSpace.w;

  
    projCoords.x = projCoords.x * 0.5 + 0.5f;
    projCoords.y = projCoords.y * 0.5 + 0.5f;
    projCoords.z = projCoords.z * 0.5 + 0.5;
    // float closestDepth = ShadowMap.Sample(SampleType, projCoords.xy).r;
    // float currentDetph = projCoords.z;
    // float shadow = currentDetph > closestDepth ? 1.0 : 0.0;

    float shadow = ShadowMap.SampleCmpLevelZero(ShadowSampler, projCoords.xy, projCoords.z);

    return shadow; 
}




float4 PS(PS_INPUT input) : SV_Target
{

    float3 directLight = DirectLightRTV.SampleLevel(SampleType, input.TexCoords, 0).rgb;
    float3 indirectLight = IndirectLightRTV.SampleLevel(SampleType, input.TexCoords, 0).rgb;

    float4 worldPosData = PositionTexture.SampleLevel(SampleType, input.TexCoords, 0);
    float3 worldPos = worldPosData.xyz;

    float4 fragPosLightSpace = mul( float4(worldPos, 1.0), LightSpaceMatrix );
    float shadow = ShadowCalculation(fragPosLightSpace);

    float3 color = directLight * (1- shadow) + indirectLight;

    // HDR Gamma
    // color = color / (color + float3(1.0, 1.0, 1.0));
    // color = pow(color, float3(1.0 / 2.2, 1.0 / 2.2, 1.0 / 2.2));

    float3 temp = fragPosLightSpace.xyz / fragPosLightSpace.w;

    return float4(shadow.xxx, 1.0);
}
