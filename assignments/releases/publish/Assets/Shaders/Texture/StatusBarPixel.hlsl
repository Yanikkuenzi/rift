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