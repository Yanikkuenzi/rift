Texture2D equirectangularMap : register(t0);
SamplerState samplerState : register(s0);

const static float2 invAtan = float2(0.1591, 0.3183);

float2 SampleSphericalMap(float3 dir)
{
    float2 uv;
    uv.x = atan2(dir.z, dir.x);
    uv.y = asin(dir.y);
    uv *= invAtan;
    uv += 0.5;
    return uv;
}

struct VS_OUTPUT
{
    float4 PositionCS : SV_POSITION;
    float3 LocalDir : TEXCOORD0;
};

float4 PS(VS_OUTPUT WorldPos) : SV_Target
{
    float3 dir = normalize(WorldPos.LocalDir);
    float2 uv = SampleSphericalMap(dir);

    float3 color = equirectangularMap.Sample(samplerState, uv).rgb;
    return float4(color, 1.0);
}
