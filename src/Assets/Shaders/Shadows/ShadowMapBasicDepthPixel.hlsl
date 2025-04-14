// ShadowDepth.hlsl (Pixel Shader)

struct VS_OUTPUT
{
    float4 PositionCS : SV_POSITION;
};
float4 PS(VS_OUTPUT input) : SV_Target
{
    // No need to output anything for depth-only rendering
    return float4(0.0, 0.0, 0.0, 0.0); 

}
