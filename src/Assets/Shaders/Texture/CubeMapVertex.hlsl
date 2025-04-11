cbuffer MVPBuffer : register(b0)
{
    matrix ViewProjection;
};

cbuffer hello : register(b1)
{
    matrix worldMatrix;
};

struct VS_INPUT
{
    float3 Position : POSITION;
};

struct PS_INPUT
{
    float4 Position : SV_POSITION;
    float3 TexCoord : TEXCOORD;
};

PS_INPUT VS(VS_INPUT input)
{
    PS_INPUT output;
    float4 worldPosition = mul(float4(input.Position, 1.0), worldMatrix);
    output.Position = mul(worldPosition, ViewProjection);
   
    output.TexCoord = input.Position;
    
    return output;

}