TextureCube SkyBoxTexture : register(t0);
SamplerState SkyBoxSampler : register(s0);

struct PS_INPUT
{
    float4 Position : SV_POSITION;
    float3 TexCoord : TEXCOORD;
};

float4 PS(PS_INPUT input) : SV_Target
{
    float MIP = 1;
    float3 color = SkyBoxTexture.SampleLevel(SkyBoxSampler, input.TexCoord, MIP).rgb;

    
    color = color / (color + float3(1.0, 1.0, 1.0));

    color = pow(color, float3(1.0 / 2.2, 1.0 / 2.2, 1.0 / 2.2));
    return float4(color, 1.0);
}