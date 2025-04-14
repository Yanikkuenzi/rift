struct PS_INPUT
{
    float4 Position : SV_POSITION;
    float2 TexCoord : TEXCOORD;
};

Texture2D texture0 : register(t0);
SamplerState sampler0 : register(s0);

float4 PS(PS_INPUT input) : SV_Target
{
    float z = texture0.Sample(sampler0, input.TexCoord).r;
    return float4(z, z, z, 1.0);
}