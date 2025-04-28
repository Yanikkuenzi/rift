TextureCube environmentMap : register(t0);
SamplerState SampleType : register(s0);

struct PS_INPUT
{
    float4 PositionCS : SV_POSITION;
    float3 WorldPos : TEXCOORD0;
};

float4 PS(PS_INPUT input) : SV_Target
{
    // float3 N = normalize(input.WorldPos);
    float3 N = normalize(float3(input.WorldPos.x, -input.WorldPos.y, input.WorldPos.z));

    float3 irradiance = float3(0.0, 0.0, 0.0);

    float3 up = float3(0.0, 1.0, 0.0);
    float3 right = normalize(cross(up, N));
    up = normalize(cross(N, right));

    float sampleDelta = 0.01;
    float nrSamples = 0.0;
    float PI = 3.14159265359;

    for (float phi = 0.0; phi < 2.0 * PI; phi += sampleDelta)
    {
        for (float theta = 0.0; theta < 0.5 * PI; theta += sampleDelta)
        {
            float3 tangentSample = float3(
                sin(theta) * cos(phi),
                sin(theta) * sin(phi),
                cos(theta)
            );

            float3 sampleVec = tangentSample.x * right + tangentSample.y * up + tangentSample.z * N;
            float3 envColor = environmentMap.Sample(SampleType, sampleVec).rgb;

            irradiance += envColor * cos(theta) * sin(theta);
            nrSamples += 1.0;
        }
    }

    irradiance = PI * irradiance * (1.0 / nrSamples);

    return float4(irradiance, 1.0);
}