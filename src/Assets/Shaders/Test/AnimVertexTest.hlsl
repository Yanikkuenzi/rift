cbuffer ViewProjectionBuffer : register(b0)
{
    matrix ViewProjection;
};

cbuffer MeshOffset : register(b1){
    matrix worldMatrix;
};



struct VS_INPUT
{
    float3 Position : POSITION;
    float3 Normal : NORMAL;
    float3 TexCoords : TEXCOORD;
    float3 Tangent : TANGENT;
    float3 BiTangent : BITANGENT;
};

struct VS_OUTPUT
{
    float4 PositionCS : SV_POSITION;
    float3 NormalWS : NORMAL;
    float3 TexCoords : TEXCOORD0;
    float3 TangentWS : TANGENT;
    float3 BiTangentWS : BITANGENT;
    float3 WorldPos : POSITION;
};

VS_OUTPUT VS(VS_INPUT input)
{
    VS_OUTPUT output;

    float4 worldPos = mul(float4(input.Position, 1.0), worldMatrix);
    output.PositionCS = mul(worldPos, ViewProjection);
    
    output.WorldPos = worldPos.xyz;
    output.NormalWS = normalize(mul(float4(input.Normal, 0.0), worldMatrix).xyz);
    output.TangentWS = normalize(mul(input.Tangent, (float3x3) worldMatrix));
    output.BiTangentWS = normalize(mul(input.BiTangent, (float3x3) worldMatrix));
    
    output.TexCoords = input.TexCoords;

    return output;
}