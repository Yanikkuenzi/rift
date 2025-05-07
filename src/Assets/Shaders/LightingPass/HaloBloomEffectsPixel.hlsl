struct PS_INPUT
{
    float4 PositionCS : SV_POSITION;
    float2 TexCoords : TEXCOORD;
};

cbuffer HaloParams : register(b6)
{
    float4 HaloObjectIDs[100];      
    float4 HaloColors[100];         
    int HaloCount;              
    float3 _haloBufferPadding;     
}

cbuffer CameraProjectionBuffer : register(b7)
{
    float4x4 ViewProjectionMatrix;
};

Texture2D PositionTexture : register(t3);
Texture2D DepthTexture : register(t5);
SamplerState SampleType : register(s0);

float2 WorldToUV(float3 worldPos)
{
    float4 clipPos = mul(float4(worldPos, 1.0), ViewProjectionMatrix);
    clipPos /= clipPos.w;
    return float2(clipPos.x * 0.5 + 0.5, -clipPos.y * 0.5 + 0.5);
}

//Watchout : it is hardcoded factor in deffered reder system > create render target
float2 WorldToUV_lowRes(float3 worldPos) 
{

    float4 clipPos = mul(float4(worldPos, 1.0), ViewProjectionMatrix);
    clipPos /= clipPos.w;
    float2 uv = float2(clipPos.x * 0.5 + 0.5, -clipPos.y * 0.5 + 0.5);

    float2 ResolutionScale = float2(4.0, 4.0); 
    uv /= ResolutionScale;
    return uv;
}

float3 CalculateHaloEffect(float3 worldPos, float2 texCoords)
{
    float3 result = float3(0, 0, 0);
    for (int i = 0; i < HaloCount; i++)
    {
    float3 haloCenterWS = HaloObjectIDs[i].xyz;
    float haloRadius = 0.01*HaloObjectIDs[i].w /4.0;                
    float3 haloColor = HaloColors[i].rgb;    
    float haloIntensity = 0.1*HaloColors[i].a;

    float2 haloUV = WorldToUV_lowRes(haloCenterWS);
    //haloUV = float2(0.3,0.3);
    

    float2 delta = texCoords - haloUV;
    float dist = length(delta);

    result += exp(-pow(dist / haloRadius, 2.5))* haloColor * haloIntensity;
    }

    return saturate(result) ;
}

float4 PS(PS_INPUT input) : SV_Target
{
    float4 worldPosData = PositionTexture.Sample(SampleType, input.TexCoords);
    float3 worldPos = worldPosData.xyz;
    
    float3 haloEffect = CalculateHaloEffect(worldPos, input.TexCoords);
    
    return float4(haloEffect, 1.0);
}