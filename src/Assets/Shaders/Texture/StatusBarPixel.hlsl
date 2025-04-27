// struct VS_OUTPUT
// {
//     float4 PositionCS : SV_POSITION;
//     float3 TexCoords : TEXCOORD0;
//     uint InstanceID : TEXCOORD1; 
// };

// SamplerState gSampler : register(s0);


// Texture2DArray gSpriteSheetArray : register(t0);
// StructuredBuffer<float2> SpriteData :register(t1);
// StructuredBuffer<int> TextureIndices : register(t2);
// StructuredBuffer<float2> SpriteFrames : register(t3);




// float4 PS(VS_OUTPUT input) : SV_Target{
//     int textureID = TextureIndices[input.InstanceID]; // z coordinate
//     float2 baseUV = input.TexCoords.xy;

//     float2 frame = SpriteFrames[input.InstanceID];
//     float2 UVScale = SpriteData[textureID];

//     float2 UVOffset = UVScale * frame;
//     float2 finalUV = UVOffset + baseUV * UVScale;

//     // float4 color = gTextureArray.Sample(gSampler, float3(finalUV, textureID));
//     float4 color = gSpriteSheetArray.Sample(gSampler, float3(finalUV, textureID));

//     return color;
// }


cbuffer UVScaleCB : register(b2)
{
    float2 gUVScale;  // SpriteSize / ImgSize
};
SamplerState gSampler     : register(s0);
Texture2D    gSpriteSheet : register(t0);
StructuredBuffer<float2> SpriteFrames : register(t1);

struct PSInput
{
    float4 PositionCS : SV_POSITION;
    float2 TexCoords  : TEXCOORD0;
    uint   InstanceID : TEXCOORD1;
};

float4 PS(PSInput IN) : SV_Target
{
    float2 frame = SpriteFrames[IN.InstanceID];
    float2 baseUV = IN.TexCoords;
    float2 finalUV = (frame + baseUV) * gUVScale;
    return gSpriteSheet.Sample(gSampler, finalUV);
}