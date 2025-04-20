cbuffer Projection : register(b0)
{
    float4x4 projection;
};

cbuffer View : register(b1)
{
    float4x4 view;
};

struct VS_INPUT
{
    float3 Position : POSITION;
};

struct VS_OUTPUT
{
    float4 PositionCS : SV_POSITION;
    float3 LocalDir : TEXCOORD0;
};

VS_OUTPUT VS(VS_INPUT input)
{
    VS_OUTPUT output;

    output.LocalDir = input.Position;

    output.PositionCS = mul(mul(float4(input.Position, 1.0), view), projection);
    return output;
}
