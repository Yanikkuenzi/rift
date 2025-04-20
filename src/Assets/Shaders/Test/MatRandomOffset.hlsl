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
struct NormalData
{
    float4x4 Normal;
};

StructuredBuffer<InstanceData> InstanceBuffer : register(t0);
StructuredBuffer<NormalData> NormalBuffer : register(t1);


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

float Random(float3 seed)
{
    return frac(sin(dot(seed, float3(12.9898, 78.233, 37.719))) * 43758.5453);
}

VS_OUTPUT VS(VS_INPUT input)
{
    VS_OUTPUT output;

    
    float3 randOffset;
    randOffset.x = input.Position.x;
    randOffset.y = Random(input.Position.zyx) * 0.1;
    randOffset.z = input.Position.z;
    
    matrix worldMatrix = InstanceBuffer[input.InstanceID].World;
    matrix normalMatrix = NormalBuffer[input.InstanceID].Normal;
    matrix worldOffset =   mul(meshOffsetMatrix, worldMatrix);

    float4 worldPos = mul(float4(randOffset, 1.0), worldOffset);
    output.PositionCS = mul(worldPos, ViewProjection);
    
    output.WorldPos = worldPos.xyz;
    output.NormalWS = normalize(mul(float4(input.Normal, 0.0),worldOffset).xyz);
    output.TangentWS = normalize(mul(input.Tangent, (float3x3) normalMatrix));
    output.BiTangentWS = normalize(mul(input.BiTangent, (float3x3) normalMatrix));

    // output.NormalWS = normalize(mul(float4(input.Normal, 0.0), worldMatrix).xyz);
    // output.TangentWS = normalize(mul(input.Tangent, (float3x3) worldMatrix));
    // output.BiTangentWS = normalize(mul(input.BiTangent, (float3x3) worldMatrix));

    output.TexCoords = input.TexCoords;
    
    output.InstanceID = input.InstanceID;

    return output;
}