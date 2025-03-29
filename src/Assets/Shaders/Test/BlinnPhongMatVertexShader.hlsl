cbuffer ViewProjectionBuffer : register(b0)
{
    matrix ViewProjection;
};

cbuffer MeshOffset : register(b1){
    matrix meshOffsetMatrix;
};


struct InstanceData
{
    float4x4 World;
};

StructuredBuffer<InstanceData> InstanceBuffer : register(t0);


struct VS_INPUT
{
    float3 Position : POSITION;
    float3 Normal : NORMAL;
    float3 TexCoords : TEXCOORD;
    float3 Tangent : TANGENT;
    float3 BiTangent : BITANGENT;
    uint InstanceID : SV_InstanceID;

};

struct VS_OUTPUT
{
    float4 PositionCS : SV_POSITION;
    float3 NormalWS : NORMAL;
    float3 TexCoords : TEXCOORD0;
    float3 TangentWS : TANGENT;
    float3 BiTangentWS : BITANGENT;
    float3 WorldPos : POSITION;
    uint InstanceID : TEXCOORD1; 
};

VS_OUTPUT VS(VS_INPUT input)
{
    VS_OUTPUT output;
    
    matrix worldMatrix = InstanceBuffer[input.InstanceID].World;

    matrix worldOffset =   mul(meshOffsetMatrix, worldMatrix);

    float4 worldPos = mul(float4(input.Position, 1.0), worldOffset);
    output.PositionCS = mul(worldPos, ViewProjection);
    
    output.WorldPos = worldPos.xyz;
    output.NormalWS = normalize(mul(float4(input.Normal, 0.0), worldOffset).xyz);
    output.TangentWS = normalize(mul(input.Tangent, (float3x3) worldOffset));
    output.BiTangentWS = normalize(mul(input.BiTangent, (float3x3) worldOffset));
    
    output.TexCoords = input.TexCoords;
    
    output.InstanceID = input.InstanceID;

    return output;
}