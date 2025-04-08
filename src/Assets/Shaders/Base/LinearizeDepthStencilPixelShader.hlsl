struct PS_INPUT
{
    float4 Position : SV_POSITION;
    float2 TexCoord : TEXCOORD;
};

Texture2D texture0 : register(t0);
SamplerState sampler0 : register(s0);

float LinearizeDepth(float z, float nearPlane, float farPlane)
{
    return (2.0 * nearPlane) / (farPlane + nearPlane - z * (farPlane - nearPlane));
}


float4 PS(PS_INPUT input) : SV_Target
{
    float z = texture0.Sample(sampler0, input.TexCoord).r;
    float linearZ = LinearizeDepth(z, 0.1f, 100.0f);
    return float4(linearZ, linearZ, linearZ, 1.0);


}