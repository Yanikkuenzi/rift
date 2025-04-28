struct VS_OUTPUT
{
    float4 Position : SV_POSITION;
    float2 TexCoord : TEXCOORD;
};

VS_OUTPUT VS(uint id : SV_VertexID)
{
    VS_OUTPUT output;

    // Fullscreen triangle (clip space coordinates)
    float2 positions[3] =
    {
        float2(-1, -1), // Bottom-left
        float2(-1, 3), // Top-left (expanded)
        float2(3, -1) // Bottom-right (expanded)
    };

    float2 texCoords[3] =
    {
        float2(0, 1), // Bottom-left
        float2(0, -1), // Top-left (flipped UV)
        float2(2, 1) // Bottom-right (flipped UV)
    };

    output.Position = float4(positions[id], 0, 1);
    output.TexCoord = texCoords[id];

    return output;
}
