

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






float4 PS(PS_INPUT input) : SV_Target
{

    float4 worldPosData = PositionTexture.SampleLevel(SampleType, input.TexCoords, 0);
    float3 worldPos = worldPosData.xyz;

    float4 fragPosLightSpace = mul( float4(worldPos, 1.0), LightSpaceMatrix );

    float3 color = fragPosLightSpace.xyz / fragPosLightSpace.w;

    return float4(color, 1.0);
}
