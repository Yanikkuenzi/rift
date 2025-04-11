struct VS_INPUT
{
    float3 Position : POSITION;
    float2 TexCoord : TEXCOORD0;
};

struct VS_OUTPUT
{
    float4 PositionCS : SV_POSITION;
    float2 TexCoord   : TEXCOORD0;
};

VS_OUTPUT VS(VS_INPUT input)
{
    VS_OUTPUT output;
    output.PositionCS = float4(input.Position, 1.0);
    output.TexCoord = float2(input.TexCoord.x, 1.0 - input.TexCoord.y); // flip Y
    return output;
}
