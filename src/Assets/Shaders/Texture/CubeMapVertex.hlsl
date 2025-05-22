cbuffer MVPBuffer : register(b0)
{
    matrix invViewProj;
};

cbuffer hello : register(b1)
{
    matrix worldMatrix;
};

struct VS_INPUT
{
    float3 Position : POSITION;
    float2 TexCoord : TEXCOORD0;
};


// struct VS_INPUT
// {
//     float3 Position : POSITION;
// };

struct PS_INPUT
{
    float4 Position     : SV_POSITION;     // e.g. [-1, 1] clip space or screen space
    // float2 QuadUV       : TEXCOORD0;    // UVs for the fullscreen quad
    float3 CubeTexCoord : TEXCOORD0;    // Optional: precalculated cubemap direction
};


// PS_INPUT VS(VS_INPUT input)
// {
//     PS_INPUT output;
//     float4 worldPosition = mul(float4(input.Position, 1.0), worldMatrix);
//     output.Position = mul(worldPosition, ViewProjection);
   
//     output.TexCoord = input.Position;
    
//     return output;

// }


PS_INPUT VS(VS_INPUT input)
{
    PS_INPUT output;

    float2 uv = input.TexCoord;
    
    uv.y = 1.0 - uv.y; // Flip Y axis
    float4 clipPos = float4(uv * 2.0 - 1.0, 1.0, 1.0);
    float4 worldPos = mul(clipPos, invViewProj);
    worldPos/=worldPos.w;

    float3 camPos = mul(float4(0, 0, 0, 1), invViewProj).xyz;
    output.Position = float4(input.Position.xy,0.0,  1.0);
    // output.QuadUV = input.TexCoord;
    output.CubeTexCoord = normalize(worldPos.xyz - camPos);

    
    return output;

}