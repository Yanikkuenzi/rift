cbuffer ViewProjectionBuffer : register(b0)
{
    matrix ViewProjection;
};

cbuffer MeshOffset : register(b1){
    matrix worldMatrix;
};

StructuredBuffer<float4x4> BoneMatrices : register(t0);



struct VS_INPUT
{
    float3 Position : POSITION;
    float3 Normal : NORMAL;
    float3 TexCoords : TEXCOORD;
    float3 Tangent : TANGENT;
    float3 BiTangent : BITANGENT;
    uint4 BoneIndices   : BLENDINDICES0;
    float4 BoneWeights  : BLENDWEIGHT0;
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

// VS_OUTPUT VS(VS_INPUT input)
// {
//     VS_OUTPUT output;

//     float4 skinnedPosition = float4(0, 0, 0, 0);
//     float totalWeight = 0.0;

//     for (int i = 0; i < 4; ++i)
//     {
//         int boneIndex = input.BoneIndices[i];
//         float weight = input.BoneWeights[i];

//         if (weight > 0)
//         {
//             skinnedPosition += mul(BoneMatrices[boneIndex], float4(input.Position, 1.0)) * weight;
//             totalWeight += weight;
//         }
//     }

//     // Fallback for unskinned vertices
//     if (abs(totalWeight) == 0)
//     {
//         skinnedPosition = float4(input.Position, 1.0);
//     }

//     float4 worldPos = mul(skinnedPosition, worldMatrix);
//     output.PositionCS = mul(worldPos, ViewProjection);
    
//     output.WorldPos = worldPos.xyz;
//     output.NormalWS = normalize(mul(float4(input.Normal, 0.0), worldMatrix).xyz);
//     output.TangentWS = normalize(mul(input.Tangent, (float3x3) worldMatrix));
//     output.BiTangentWS = normalize(mul(input.BiTangent, (float3x3) worldMatrix));
    
//     output.TexCoords = input.TexCoords;

//     return output;
// }


VS_OUTPUT VS(VS_INPUT input)
{
    VS_OUTPUT output;

    float4 skinnedPosition = float4(0, 0, 0, 0);
    float3 skinnedNormal = float3(0, 0, 0);
    float3 skinnedTangent = float3(0, 0, 0);
    float3 skinnedBiTangent = float3(0, 0, 0);
    float totalWeight = 0.0;

    for (int i = 0; i < 4; ++i)
    {
        int boneIndex = input.BoneIndices[i];
        float weight = input.BoneWeights[i];



        if (weight > 0)
        {
            float4x4 boneMatrix = transpose(BoneMatrices[boneIndex]);

            skinnedPosition += mul(      boneMatrix , float4(input.Position,1.0) ) * weight;
            skinnedNormal    += mul( input.Normal, (float3x3)boneMatrix) * weight;
            skinnedTangent   += mul(input.Tangent, (float3x3)boneMatrix ) * weight;
            skinnedBiTangent += mul( input.BiTangent, (float3x3)boneMatrix) * weight;

            totalWeight += weight;
        }
    }

    // Fallback for unskinned vertices
    if (totalWeight == 0.0)
    {
        skinnedPosition = float4(input.Position, 1.0);
        skinnedNormal = input.Normal;
        skinnedTangent = input.Tangent;
        skinnedBiTangent = input.BiTangent;
    }

    // Apply world transform AFTER skinning
    float4 worldPos = mul(worldMatrix, skinnedPosition);
    // float4 worldPos = float4(input.Position, 1.0);
    output.PositionCS = mul( worldPos, ViewProjection);

    float3x3 world3x3 = (float3x3)worldMatrix;
    output.NormalWS    = normalize(mul( skinnedNormal, world3x3));
    output.TangentWS   = normalize(mul( skinnedTangent, world3x3));
    output.BiTangentWS = normalize(mul(skinnedBiTangent, world3x3));

    output.TexCoords = input.TexCoords;

    return output;
}
