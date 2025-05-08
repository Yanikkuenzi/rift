struct PS_INPUT
{
    float4 PositionCS : SV_POSITION;
    float2 TexCoords : TEXCOORD;
};

Texture2D BaseEffectsTexture : register(t0);
Texture2D EffectsTexture : register(t1);
SamplerState SampleType : register(s0);

float3 AdjustSaturation(float3 color, float saturationFactor)
{
    float luminance = dot(color, float3(0.299, 0.587, 0.114));
    return lerp(float3(luminance, luminance, luminance), color, saturationFactor);
}

float4 PS(PS_INPUT input) : SV_Target
{
    float3 baseEffects = BaseEffectsTexture.Sample(SampleType, input.TexCoords).rgb;
    float3 effects = EffectsTexture.Sample(SampleType, input.TexCoords).rgb;
    
    float3 finalColor = baseEffects + effects;

    // VIGNETTE
    float2 uv = input.TexCoords * 2.0 - 1.0;
    float vignette = 1.0 - dot(uv, uv) * 0.3;
    float3 color_with_vignette = finalColor * vignette;
    // END VIGNETTE
   
    // COLOR GRADING with hardcoded parameters
    float Contrast = 1.2;        
    float Saturation = 1.3;      
    float3 ColorTint = float3(1.0, 1.02, 1.05);
    float Brightness = 1.4;      
   
    color_with_vignette = (color_with_vignette - 0.5f) * Contrast + 0.5f;
    color_with_vignette = AdjustSaturation(color_with_vignette, Saturation);
    color_with_vignette *= ColorTint;
    color_with_vignette *= Brightness;
    // END COLOR GRADING
    
    return float4(color_with_vignette, 1.0);
}