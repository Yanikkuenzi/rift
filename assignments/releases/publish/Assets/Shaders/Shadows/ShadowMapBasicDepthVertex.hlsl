
cbuffer ViewProjectionBuffer : register(b0)
{
    float4x4 LightSpaceMatrix;
};


cbuffer MeshOffset : register(b1){
    float4x4 meshOffsetMatrix;
};

struct InstanceData
{
    float4x4 World;
};


StructuredBuffer<InstanceData> InstanceBuffer : register(t0);



struct VS_INPUT
{
    float3 Position : POSITION;
    uint InstanceID : SV_InstanceID;
};

struct VS_OUTPUT
{
    float4 PositionCS : SV_POSITION;
};

VS_OUTPUT VS(VS_INPUT input)
{
    VS_OUTPUT output;

    matrix worldMatrix = InstanceBuffer[input.InstanceID].World;
    matrix worldOffset =   mul(meshOffsetMatrix, worldMatrix);
    float4 worldPos = mul(float4(input.Position, 1.0), worldMatrix);

    output.PositionCS = mul(worldPos, LightSpaceMatrix );

    return output;
}