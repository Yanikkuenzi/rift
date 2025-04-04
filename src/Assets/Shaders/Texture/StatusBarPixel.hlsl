struct VS_OUTPUT
{
    float4 PositionCS : SV_POSITION;
    float3 TexCoords : TEXCOORD0;
    uint InstanceID : TEXCOORD1; 
};

Texture2DArray gTextureArray : register(t0);
SamplerState gSampler : register(s0);

StructuredBuffer<int> TextureIndices : register(t2);



float4 PS(VS_OUTPUT input) : SV_Target{
    int textureID = TextureIndices[input.InstanceID]; // z coordinate


    float2 uv = input.TexCoords.xy;
    float3 texCoord = float3(uv, textureID);


    return gTextureArray.Sample(gSampler, texCoord);

}