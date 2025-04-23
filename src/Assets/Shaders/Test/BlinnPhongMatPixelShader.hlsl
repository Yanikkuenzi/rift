struct VS_OUTPUT
{
    float4 PositionCS : SV_POSITION;
    float3 NormalWS : NORMAL;
    float3 TexCoords : TEXCOORD0;
    float3 TangentWS : TANGENT;
    float3 BiTangentWS : BITANGENT;
    float3 WorldPos : POSITION;
    uint InstanceID : TEXCOORD1;
};


struct PS_OUTPUT
{
    float4 Albedo : SV_Target0;
    float4 Normal : SV_Target1;
    float4 Emission_AO : SV_Target2;
    float4 Position : SV_Target3;
    float4 SpecularShininess : SV_Target4;
};

// struct MaterialData
// {
//     float3 Albedo;
//     float Opacity;
//     float3 Normal;
//     float _padding1;
//     float3 SpecularAlbedo;
//     float Shininess;
//     float AmbientOcclusion;
//     float Metallic;
//     float Roughness;
//     float _padding2;
//     float3 Emission;
//     float _padding3;
// };

// StructuredBuffer<MaterialData> Materials : register(t1);
StructuredBuffer<int> MaterialIndices : register(t2);

Texture2DArray Albedo : register(t12);
Texture2DArray Normal : register(t13);
Texture2DArray Metallic : register(t14);
Texture2DArray Roughness : register(t15);
Texture2DArray AO : register(t16);

SamplerState Sampler : register(s0);


PS_OUTPUT PS(VS_OUTPUT input)
{
    int materialIndex = 4;
    // float4 albedo = Albedo.Sample();
    float4 albedo =  Albedo.Sample(Sampler, float3( input.TexCoords.xy, materialIndex));
    float metallic = Metallic.Sample(Sampler, float3( input.TexCoords.xy, materialIndex)).r;
    float roughness = Roughness.Sample(Sampler, float3( input.TexCoords.xy, materialIndex)).r;
    float ao        = AO.Sample(Sampler, float3( input.TexCoords.xy, materialIndex)).r;
    
    
    float3 normalTS = Normal.Sample(Sampler, float3(input.TexCoords.xy, materialIndex)).xyz;
    normalTS = normalTS * 2.0f - 1.0f;
    normalTS = normalize(-normalTS);

    float3 T = normalize(input.TangentWS);
    float3 N = normalize(input.NormalWS);
    float3 B = normalize(input.BiTangentWS); 
    float3x3 TBN = float3x3(T, B, N);

    float3 normalWS = normalize(mul(normalTS, TBN)); 


    // MaterialData material = Materials[MaterialIndices[input.InstanceID]];
    
    
    PS_OUTPUT output;

    // Store Albedo and Opacity in Albedo render target
    output.Albedo = float4(albedo.rgb, 1);
    // Store Normal (Encoded in world space)
    // output.Normal = float4(normalize(input.NormalWS) * 0.5 + 0.5, material.Metallic);
    output.Normal = float4(normalize(normalWS) * 0.5 + 0.5, metallic);


    // Store Specular Albedo and Shininess
    output.SpecularShininess = float4(float3(1,1,1), roughness);

    // Store Emission and Ambient Occlusion
    output.Emission_AO = float4(float3(1, 1, 1), ao);
    
    output.Position = float4(input.WorldPos, 1.0);

    return output;
}