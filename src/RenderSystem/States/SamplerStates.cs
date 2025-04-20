using Vortice.Direct3D11;

public static class SamplerStates
{
    /// <summary>
    /// Linear filtering with texture wrapping. Good for smooth transitions and tiled textures.
    /// </summary>
    public static ID3D11SamplerState Linear;

    /// <summary>
    /// Linear filtering with clamp addressing. Ideal for non-repeating textures or screen-space quads.
    /// </summary>
    public static ID3D11SamplerState LinearClamp;

    /// <summary>
    /// Linear filtering with border color outside UV range. Use when needing a solid edge color.
    /// </summary>
    public static ID3D11SamplerState LinearBorder;

    /// <summary>
    /// Point filtering with clamp addressing. Useful for pixel-perfect rendering (e.g., UI, pixel art).
    /// </summary>
    public static ID3D11SamplerState Point;

    /// <summary>
    /// Anisotropic filtering with wrapping. Best for textured surfaces viewed at glancing angles.
    /// </summary>
    public static ID3D11SamplerState Anisotropic;

    /// <summary>
    /// Comparison sampler for basic shadow maps (point filtering). Used for hard-edged shadow comparisons.
    /// </summary>
    public static ID3D11SamplerState ShadowMap;

    /// <summary>
    /// Comparison sampler with PCF (Percentage Closer Filtering). Used for soft shadows from shadow maps.
    /// </summary>
    public static ID3D11SamplerState ShadowMapPCF;


    public static void Initialize(ID3D11Device device)
    {
        Linear = device.CreateSamplerState(CreateDesc(
            Filter.MinMagMipLinear,
            TextureAddressMode.Wrap,
            TextureAddressMode.Wrap,
            TextureAddressMode.Wrap,
            ComparisonFunction.Always,
            1,
            0.0f,
            0,
            float.MaxValue
        ));

        LinearClamp = device.CreateSamplerState(CreateDesc(
            Filter.MinMagMipLinear,
            TextureAddressMode.Clamp,
            TextureAddressMode.Clamp,
            TextureAddressMode.Clamp,
            ComparisonFunction.Always,
            1,
            0.0f,
            0,
            float.MaxValue
        ));

        LinearBorder = device.CreateSamplerState(CreateDesc(
            Filter.MinMagMipLinear,
            TextureAddressMode.Border,
            TextureAddressMode.Border,
            TextureAddressMode.Border,
            ComparisonFunction.Always,
            1,
            0.0f,
            0,
            float.MaxValue
        ));

        Point = device.CreateSamplerState(CreateDesc(
            Filter.MinMagMipPoint,
            TextureAddressMode.Clamp,
            TextureAddressMode.Clamp,
            TextureAddressMode.Clamp,
            ComparisonFunction.Always,
            1,
            0.0f,
            0,
            float.MaxValue
        ));

        Anisotropic = device.CreateSamplerState(CreateDesc(
            Filter.Anisotropic,
            TextureAddressMode.Wrap,
            TextureAddressMode.Wrap,
            TextureAddressMode.Wrap,
            ComparisonFunction.Always,
            16,
            0.0f,
            0,
            float.MaxValue
        ));

        // ShadowMap = device.CreateSamplerState(CreateDesc(
        //     Filter.ComparisonMinMagMipPoint,
        //     TextureAddressMode.Clamp,
        //     TextureAddressMode.Clamp,
        //     TextureAddressMode.Clamp,
        //     ComparisonFunction.LessEqual,
        //     1,
        //     0.0f,
        //     0,
        //     float.MaxValue
        // ));

        ShadowMapPCF = device.CreateSamplerState(CreateDesc(
            Filter.ComparisonMinMagMipLinear,
            TextureAddressMode.Clamp,
            TextureAddressMode.Clamp,
            TextureAddressMode.Clamp,
            ComparisonFunction.LessEqual,
            1,
            0.0f,
            0,
            float.MaxValue
        ));

        var shadowSamplerDesc = new SamplerDescription
        {
            Filter = Filter.ComparisonMinMagLinearMipPoint,
            AddressU = TextureAddressMode.Clamp,
            AddressV = TextureAddressMode.Clamp,
            AddressW = TextureAddressMode.Clamp,
            ComparisonFunc = ComparisonFunction.LessEqual, // Standard shadow map test
            BorderColor = new Vortice.Mathematics.Color4(1, 1, 1, 1),
            MinLOD = 0,
            MaxLOD = float.MaxValue
        };

     ShadowMap = device.CreateSamplerState(shadowSamplerDesc);

    }

    private static SamplerDescription CreateDesc(
        Filter filter,
        TextureAddressMode addressU,
        TextureAddressMode addressV,
        TextureAddressMode addressW,
        ComparisonFunction comparison,
        uint maxAniso,
        float mipLodBias,
        float minLod,
        float maxLod,
        bool shadow = false)
    {
        return new SamplerDescription
        {
            Filter = filter,
            AddressU = addressU,
            AddressV = addressV,
            AddressW = addressW,
            MipLODBias = mipLodBias,
            MaxAnisotropy = maxAniso,
            ComparisonFunc = comparison,
            BorderColor = new Vortice.Mathematics.Color4(0, 0, 0, 1),
            MinLOD = minLod,
            MaxLOD = maxLod
        };
    }
}
