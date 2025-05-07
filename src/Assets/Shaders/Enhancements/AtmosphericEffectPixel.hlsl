//made by maddie - not used anymore but was the basis for making the pretty effects - now split into different shaders for performance
struct PS_INPUT
{
    float4 PositionCS : SV_POSITION;
    float2 TexCoords : TEXCOORD;
};

cbuffer CameraPositionBuffer : register(b0)
{
    float3 CameraPosition;
    float _padding;
};

cbuffer AOParams : register(b4)
{
    float4x4 ProjectionMatrix;
    float4x4 ViewMatrix;
    float AORadius;
    float AOStrength;
    float2 ScreenSize;
}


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

Texture2D DirectLightRTV : register(t9);
Texture2D IndirectLightRTV : register(t10);
Texture2D PositionTexture : register(t3);
Texture2D ShadowMapTexture : register(t11); 
Texture2D DepthTexture : register(t5);      
SamplerState SampleType : register(s0);

float3 AdjustSaturation(float3 color, float saturationFactor)
{
    float luminance = dot(color, float3(0.299, 0.587, 0.114));
    return lerp(float3(luminance, luminance, luminance), color, saturationFactor);
}

float2 WorldToUV(float3 worldPos)
{
    float4 clipPos = mul(float4(worldPos, 1.0), ViewProjectionMatrix);
    clipPos /= clipPos.w;
    return float2(clipPos.x * 0.5 + 0.5, -clipPos.y * 0.5 + 0.5);
}

float3 CalculateHaloEffect(float3 worldPos, float2 texCoords)
{
    float3 result = float3(0, 0, 0);
    for (int i = 0; i < HaloCount; i++)
    {
    float3 haloCenterWS = HaloObjectIDs[i].xyz;
    float haloRadius = 0.01*HaloObjectIDs[i].w;                
    float3 haloColor = HaloColors[i].rgb;    
    float haloIntensity = 0.1*HaloColors[i].a;

    float2 haloUV = WorldToUV(haloCenterWS);
    //haloUV = float2(0.3,0.3);
    

    float2 delta = texCoords - haloUV;
    float dist = length(delta);

    result += exp(-pow(dist / haloRadius, 2.5))* haloColor * haloIntensity;
    }

    return saturate(result) ;
}

float3 GetPositionFromDepth(float2 uv, float depth)
{
    float x = uv.x * 2.0 - 1.0;
    float y = (1.0 - uv.y) * 2.0 - 1.0;
    float4 clipPos = float4(x, y, depth, 1.0);
    float4 viewPos = mul(clipPos, ProjectionMatrix);
    return viewPos.xyz / viewPos.w;
}

float4 PS(PS_INPUT input) : SV_Target
{
    // BASIC LIGHTING
    float3 directLight = DirectLightRTV.SampleLevel(SampleType, input.TexCoords, 0).rgb;
    float3 indirectLight = IndirectLightRTV.SampleLevel(SampleType, input.TexCoords, 0).rgb;
    float3 color = indirectLight + directLight;
   
    color = color / (color + float3(1.0, 1.0, 1.0));
    float3 baseColor = pow(color, float3(1.0 / 2.2, 1.0 / 2.2, 1.0 / 2.2));
    //END BASIC LIGHITNG

    // EDGE DETECTION
    float4 worldPosData = PositionTexture.Sample(SampleType, input.TexCoords);
    float3 worldPos = worldPosData.xyz;
    float depth = DepthTexture.Sample(SampleType, input.TexCoords).r;

    float2 texelSize = float2(1.0 / 1920.0, 1.0 / 1080.0); // hardcoded
   
    float depthLeft = DepthTexture.Sample(SampleType, input.TexCoords + float2(-texelSize.x, 0)).r;
    float depthRight = DepthTexture.Sample(SampleType, input.TexCoords + float2(texelSize.x, 0)).r;
    float depthTop = DepthTexture.Sample(SampleType, input.TexCoords + float2(0, -texelSize.y)).r;
    float depthBottom = DepthTexture.Sample(SampleType, input.TexCoords + float2(0, texelSize.y)).r;

    float3 posLeft = PositionTexture.Sample(SampleType, input.TexCoords + float2(-texelSize.x, 0)).xyz;
    float3 posRight = PositionTexture.Sample(SampleType, input.TexCoords + float2(texelSize.x, 0)).xyz;
    float3 posTop = PositionTexture.Sample(SampleType, input.TexCoords + float2(0, -texelSize.y)).xyz;
    float3 posBottom = PositionTexture.Sample(SampleType, input.TexCoords + float2(0, texelSize.y)).xyz;

    float depthDiffX = abs(depthLeft - depthRight);
    float depthDiffY = abs(depthTop - depthBottom);

    float3 posDiffX = posRight - posLeft;
    float3 posDiffY = posTop - posBottom;
    float posLenX = length(posDiffX);
    float posLenY = length(posDiffY);

    // Parameters
    float depthThreshold = 0.01;
    float positionThreshold = 0.3;
    float edgeThickness = 0.6;
    float3 edgeColor = float3(0.0, 0.0, 0.0);

    float depthEdge = step(depthThreshold, max(depthDiffX, depthDiffY));

    float positionEdge = step(positionThreshold, max(posLenX, posLenY));

    float edge = max(depthEdge, positionEdge);
    edge = smoothstep(0.0, edgeThickness, edge);

    baseColor = lerp(baseColor, edgeColor, edge * 0.8);
    
    // END EDGE DETECTION
   
    // FOG GRADIENT
    float3 groundFog = float3(0.6, 0.6, 0.6);
    float maxFogHeight = 3.0;
   
    float heightRatio = (worldPos.y + 1.0) / maxFogHeight;
    float heightFactor = 1.0 - saturate(heightRatio);
   
    heightFactor = pow(heightFactor, 2.0);
   
    if (heightRatio < 1.0)
    {
        // fog strength
        float distanceFactor = length(CameraPosition - worldPos);
        float fogStrength = saturate(distanceFactor / 10.0) ;
       
        // reduce fog on bright ojects
        float luminance = dot(baseColor, float3(0.299, 0.587, 0.114));
        float brightnessFactor = saturate(luminance * 2.0 - 0.8);
        fogStrength *= (1.0 - brightnessFactor * 0.8);
       
        baseColor = lerp(baseColor, groundFog, fogStrength * heightFactor);
    }
    // END FOG
   
    // SIMPLE SSAO
    float ao = 1.0;
    float radius = 0.001; 
    
    // cardinal directions
    float2 directions[4] = {
        float2(1, 0), float2(-1, 0), 
        float2(0, 1), float2(0, -1)
    };
    
    for(int i = 0; i < 4; i++)
    {
        float2 sampleCoord = input.TexCoords + directions[i] * radius;
        float sampleDepth = DepthTexture.Sample(SampleType, sampleCoord).r;
        
        if(sampleDepth < depth - 0.001)
        {
            ao -= 0.1; 
        }
    }
    
    ao = saturate(ao); 
    baseColor *= ao; 
    // END SSAO

    //HALOS
    float3 haloEffect = CalculateHaloEffect(worldPos, input.TexCoords);
    baseColor += haloEffect;
    //END HALO
    

    // LIGHT SHAFT CENTER
    float3 LightColor = float3(0.5, 0.5, 0.5);
    float LightIntensity = 0.1;
    float2 LightPosition = float2(0.5, 0.5);
    float lightSourceSize = 0.01;
    float lightSource = saturate((lightSourceSize - length(input.TexCoords - LightPosition)) / lightSourceSize);
    
    float3 lightShaft = float3(0.0, 0.0, 0.0);
    float2 rayDir = normalize(LightPosition - input.TexCoords);
    float rayLength = length(LightPosition - input.TexCoords);
    
    float ray = 0.0;
    for(int i = 0; i < 16; i++)
    {
        float2 samplePos = input.TexCoords + rayDir * (float(i) / 32.0) * 0.2;
        ray += pow(1.0 - min(1.0, length(samplePos - LightPosition) * 10.0), 8.0) * (1.0 - float(i) / 32.0);
    }
    lightShaft = LightColor * ray * LightIntensity * (1.0 - rayLength);
   
    baseColor = baseColor + lightShaft;
    // END LIGHT SHAFT
   
    // VIGNETTE
    float2 uv = input.TexCoords * 2.0 - 1.0;
    float vignette = 1.0 - dot(uv, uv) * 0.3;
    float3 color_with_vignette = baseColor * vignette;
    // END VIGNETTE
   
    // COLOR GRADING with hardcoded parameters
    float Contrast = 1.2;        
    float Saturation = 1.2;      
    float3 ColorTint = float3(1.0, 1.02, 1.05);
    float Brightness = 1.3;      
   
    color_with_vignette = (color_with_vignette - 0.5f) * Contrast + 0.5f;
    color_with_vignette = AdjustSaturation(color_with_vignette, Saturation);
    color_with_vignette *= ColorTint;
    color_with_vignette *= Brightness;
    // END COLOR GRADING
   
    return float4(color_with_vignette, 1.0);
}