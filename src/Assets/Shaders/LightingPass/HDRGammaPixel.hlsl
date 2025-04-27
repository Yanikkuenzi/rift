

struct PS_INPUT
{
    float4 PositionCS : SV_POSITION;
    float2 TexCoords : TEXCOORD;
};



Texture2D DirectLightRTV : register(t9);
Texture2D IndirectLightRTV : register(t10);


SamplerState SampleType : register(s0);



float4 PS(PS_INPUT input) : SV_Target
{

    float3 directLight = DirectLightRTV.SampleLevel(SampleType, input.TexCoords, 0).rgb;
    float3 indirectLight = IndirectLightRTV.SampleLevel(SampleType, input.TexCoords, 0).rgb;

    float3 color = indirectLight + directLight;
    color = color / (color + float3(1.0, 1.0, 1.0));
    color = pow(color, float3(1.0 / 2.2, 1.0 / 2.2, 1.0 / 2.2));

    return float4(color, 1.0);
}
