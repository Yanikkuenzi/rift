struct VS_OUTPUT
{
    float4 PositionCS : SV_POSITION;
    float3 TexCoords : TEXCOORD0;
    uint InstanceID : TEXCOORD1; 
};

SamplerState gSampler : register(s0);


Texture2DArray gSpriteSheetArray : register(t0);
StructuredBuffer<float2> SpriteData :register(t1);
StructuredBuffer<int> TextureIndices : register(t2);
StructuredBuffer<float2> SpriteFrames : register(t3);




float4 PS(VS_OUTPUT input) : SV_Target{
    int textureID = TextureIndices[input.InstanceID]; // z coordinate
    float2 baseUV = input.TexCoords.xy;

    float2 frame = SpriteFrames[input.InstanceID];
    float2 UVScale = SpriteData[textureID];

    float2 UVOffset = UVScale * frame;
    float2 finalUV = UVOffset + baseUV * UVScale;

    // float4 color = gTextureArray.Sample(gSampler, float3(finalUV, textureID));
    float4 color = gSpriteSheetArray.Sample(gSampler, float3(finalUV, textureID));

    return color;
}