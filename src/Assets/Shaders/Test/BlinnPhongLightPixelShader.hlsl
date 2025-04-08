


struct PointLight
{
    float3 Position;
    float Radius;
    float3 Color;
    float Intensity;
};

struct SpotLight
{
    float3 Position;
    float Range;
    float3 Direction;
    float Angle;
    float3 Color;
    float Intensity;
};

struct DirectionalLight
{
    float3 Direction; 
    float _padding; 
    float3 Color; 
    float Intensity; 
};



struct PS_INPUT
{
    float4 PositionCS : SV_POSITION;
    float2 TexCoords : TEXCOORD;
};


cbuffer CameraBuffer : register(b0)
{
    float3 CameraPosition;
    float _padding;
};

cbuffer AmbientLightBuffer : register(b1)
{
    float3 AmbientColor;
    float AmbientIntensity;
};

cbuffer DirectionalLightBuffer : register(b2)
{
    DirectionalLight GlobalDirectionalLight;
};


Texture2D AlbedoMap : register(t0);
Texture2D NormalMap : register(t1);
Texture2D Emission_AO_Map : register(t2);
Texture2D PositionTexture : register(t3);
Texture2D SpecularShininessMap : register(t4);

StructuredBuffer<PointLight> PointLightBuffer : register(t5);
StructuredBuffer<SpotLight> SpotLightBuffer : register(t6);


SamplerState SampleType : register(s0);


float3 ComputeBlinnPhong(float3 normal, float3 viewDir, float3 lightDir, float3 lightColor, float intensity, float3 specularAlbedo, float shininess)
{
    float3 diffuse = max(dot(normal, lightDir), 0.0) * lightColor * intensity;

    // Ensure halfway vector is properly computed
    float3 halfwayDir = normalize(viewDir + lightDir);
    
    // Correct specular factor computation
    float specularFactor = pow(max(dot(normal, halfwayDir), 0.0001), shininess);
    
    // Specular reflection should not be overbrightened
    float3 specular = specularFactor * specularAlbedo * intensity * lightColor;
    
    return diffuse + specular;
}

float4 PS(PS_INPUT input) : SV_Target
{
    int i;

    // Read G-Buffer
    float4 albedoData = AlbedoMap.SampleLevel(SampleType, input.TexCoords, 0);
    float4 normalData = NormalMap.SampleLevel(SampleType, input.TexCoords, 0);
    float4 specularShininess = SpecularShininessMap.SampleLevel(SampleType, input.TexCoords, 0);
    float4 emissionAO = Emission_AO_Map.SampleLevel(SampleType, input.TexCoords, 0);
    float4 worldPosData = PositionTexture.SampleLevel(SampleType, input.TexCoords, 0);

    // Decode G-Buffer
    float3 albedo = albedoData.rgb;
    float3 normal = normalize(normalData.rgb * 2.0 - 1.0);
    float3 specularAlbedo = specularShininess.rgb;
    float shininess = max(specularShininess.a, 1.0);
    float3 emission = emissionAO.rgb;
    float ambientOcclusion = emissionAO.a;
    float3 worldPos = worldPosData.xyz;

    // Compute View Direction
    float3 viewDir = normalize(CameraPosition - worldPos);

    // Start with ambient lighting
    float3 finalColor = (AmbientColor * AmbientIntensity * ambientOcclusion) * albedo;
    
    uint NumPointLights, stridePointLights;
    PointLightBuffer.GetDimensions(NumPointLights, stridePointLights);

    // Process Point Lights
    for (i = 0; i < NumPointLights; i++)
    {
        float3 lightDir = PointLightBuffer[i].Position - worldPos;
        float distance = length(lightDir);
        lightDir = normalize(lightDir);

        // Light attenuation (quadratic falloff)
        float attenuation = saturate(1.0 - (distance * distance) / (PointLightBuffer[i].Radius * PointLightBuffer[i].Radius));

        finalColor += ComputeBlinnPhong(normal, viewDir, lightDir, PointLightBuffer[i].Color, PointLightBuffer[i].Intensity * attenuation, specularAlbedo, shininess) * albedo;
    }

    uint NumSpotLights, strideSpotLights;
    SpotLightBuffer.GetDimensions(NumSpotLights, strideSpotLights);

    // Process Spot Lights
    for (i = 0; i < NumSpotLights; i++)
    {
        float3 lightDir = SpotLightBuffer[i].Position - worldPos;
        float distance = length(lightDir);
        lightDir = normalize(lightDir);

        float spotEffect = saturate(dot(lightDir, SpotLightBuffer[i].Direction));

        // Distance attenuation
        float attenuation = saturate(1.0 - (distance * distance) / (SpotLightBuffer[i].Range * SpotLightBuffer[i].Range));

        if (spotEffect > SpotLightBuffer[i].Angle)
        {
            finalColor += ComputeBlinnPhong(normal, viewDir, lightDir, SpotLightBuffer[i].Color, SpotLightBuffer[i].Intensity * spotEffect * attenuation, specularAlbedo, shininess) * albedo;
        }
    }

    // Apply Directional Lighting (Fixing the specular issue)
    float3 lightDir = normalize(-GlobalDirectionalLight.Direction);
    float3 directionalLighting = ComputeBlinnPhong(normal, viewDir, lightDir, GlobalDirectionalLight.Color, GlobalDirectionalLight.Intensity, specularAlbedo, shininess) * albedo;

    finalColor += directionalLighting;

    // Add Emission
    finalColor += emission;

    return float4(finalColor, 1.0);
}
