cbuffer ViewProjectionBuffer : register(b0)
{
    float4x4 ViewProjection;
};

cbuffer MeshMatrixBuffer : register(b1)
{
    float4x4 meshMatrix; // Bind pose transform of the mesh node
};

cbuffer WorldMatrixBuffer : register(b2)
{
    float4x4 worldMatrix; // Model transform (object → world)
};

StructuredBuffer<float4x4> NodeWorldMatrices : register(t0);
StructuredBuffer<float4x4> BoneOffsetMatrices : register(t1);


struct VS_INPUT
{
    float3 Position : POSITION;
    float3 Normal : NORMAL;
    float3 TexCoords : TEXCOORD;
    float3 Tangent : TANGENT;
    float3 BiTangent : BITANGENT;
    uint4 BoneIndices : BLENDINDICES0;
    float4 BoneWeights : BLENDWEIGHT0;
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

    float4 skinnedPosition = float4(0, 0, 0, 0);
    float3 skinnedNormal = float3(0, 0, 0);
    float3 skinnedTangent = float3(0, 0, 0);
    float3 skinnedBiTangent = float3(0, 0, 0);

    // Transform vertex from mesh local → skeleton space (bind-pose alignment)
    // float4 localPosition = mul(float4(input.Position, 1.0), meshMatrix);
    // float3 localNormal   = mul(input.Normal, (float3x3)meshMatrix);
    // float3 localTangent  = mul(input.Tangent, (float3x3)meshMatrix);
    // float3 localBiTangent= mul(input.BiTangent, (float3x3)meshMatrix);

    float4 localPosition = float4(input.Position, 1.0);
    float3 localNormal   = input.Normal;
    float3 localTangent  = input.Tangent;
    float3 localBiTangent= input.BiTangent;

    float totalWeight = 0;
    // Apply skinning using 4 bone weights
    for (int i = 0; i < 4; ++i)
    {
        int boneIndex = input.BoneIndices[i];
        float weight  = input.BoneWeights[i];

        if (weight > 0.0f)
        {
            float4x4 offset     =  BoneOffsetMatrices[boneIndex];      // inverse bind pose
            float4x4 animated   = transpose(NodeWorldMatrices[boneIndex]);       // node's current world transform

            float4x4 skinMatrix = mul(offset, animated);              // final bone matrix

            skinnedPosition   += mul(localPosition, skinMatrix) * weight;
            skinnedNormal     += mul(localNormal, (float3x3)skinMatrix) * weight;
            skinnedTangent    += mul(localTangent, (float3x3)skinMatrix) * weight;
            skinnedBiTangent  += mul(localBiTangent, (float3x3)skinMatrix) * weight;
            totalWeight += weight;
        }
    }

    if (totalWeight == 0){
        skinnedPosition = localPosition;
        skinnedNormal = localNormal;
        skinnedTangent = skinnedTangent;
        skinnedBiTangent = skinnedBiTangent;
    }

    // Transform to world space
    float4 worldPos = skinnedPosition;
    output.PositionCS = mul(worldPos, ViewProjection);
    output.WorldPos   = worldPos.xyz;

    float3x3 world3x3 = (float3x3)worldMatrix;
    output.NormalWS    = normalize(mul(skinnedNormal, world3x3));
    output.TangentWS   = normalize(mul(skinnedTangent, world3x3));
    output.BiTangentWS = normalize(mul(skinnedBiTangent, world3x3));

    output.TexCoords = input.TexCoords;
    return output;
}
