struct VS_Input
{
    float3 Position : POSITION;
    float2 UV : TEXCOORD;
};

struct PS_Input
{
    float4 Position : SV_POSITION;
    float2 UV : TEXCOORD;
};

PS_Input VS(VS_Input input)
{
    PS_Input output;
    
    output.Position = float4(input.Position, 1.0);
    output.UV = input.UV;
    return output;
    
}