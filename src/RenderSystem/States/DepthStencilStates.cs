using Vortice.Direct3D11;

    public static class DepthStencilStates
    {
    /// <summary>
    /// Completely disables depth testing. Use for full-screen effects or 2D overlays.
    /// </summary>
    public static ID3D11DepthStencilState DepthDisabled;

    /// <summary>
    /// Enables depth testing but disables depth writing. Use for transparent objects or sorted layers.
    /// </summary>
    public static ID3D11DepthStencilState DepthEnabled;

    /// <summary>
    /// Enables reversed Z-buffer testing (greater-equal comparison), no writes. Improves precision at far planes.
    /// </summary>
    public static ID3D11DepthStencilState ReverseDepthEnabled;

    /// <summary>
    /// Enables standard depth testing and writing. Default state for opaque geometry rendering.
    /// </summary>
    public static ID3D11DepthStencilState DepthWriteEnabled;

    /// <summary>
    /// Reverse-Z with depth writing enabled. Used in high-precision depth techniques (e.g., infinite projection).
    /// </summary>
    public static ID3D11DepthStencilState ReverseDepthWriteEnabled;

    /// <summary>
    /// Enables both depth and stencil writing. Ideal for marking stencil masks while maintaining depth accuracy.
    /// </summary>
    public static ID3D11DepthStencilState DepthStencilWriteEnabled;

    /// <summary>
    /// Enables stencil testing (read-only). Common for deferred decals or masking effects.
    /// </summary>
    public static ID3D11DepthStencilState StencilEnabled;


    public static void Initialize(ID3D11Device device)
    {
        DepthDisabled = device.CreateDepthStencilState(CreateDesc(
            depthEnable: false,
            writeMask: DepthWriteMask.Zero,
            depthFunc: ComparisonFunction.LessEqual,
            stencilEnable: false,
            stencilWriteMask: 0,
            stencilReadMask: 0xFF,
            stencilFunc: ComparisonFunction.Always,
            stencilOp: StencilOperation.Replace
        ));

        DepthEnabled = device.CreateDepthStencilState(CreateDesc(
            depthEnable: true,
            writeMask: DepthWriteMask.Zero,
            depthFunc: ComparisonFunction.LessEqual,
            stencilEnable: false,
            stencilWriteMask: 0xFF,
            stencilReadMask: 0xFF,
            stencilFunc: ComparisonFunction.Always,
            stencilOp: StencilOperation.Replace
        ));

        ReverseDepthEnabled = device.CreateDepthStencilState(CreateDesc(
            depthEnable: true,
            writeMask: DepthWriteMask.Zero,
            depthFunc: ComparisonFunction.GreaterEqual,
            stencilEnable: false,
            stencilWriteMask: 0xFF,
            stencilReadMask: 0xFF,
            stencilFunc: ComparisonFunction.Always,
            stencilOp: StencilOperation.Replace
        ));

        DepthWriteEnabled = device.CreateDepthStencilState(CreateDesc(
            depthEnable: true,
            writeMask: DepthWriteMask.All,
            depthFunc: ComparisonFunction.LessEqual,
            stencilEnable: false,
            stencilWriteMask: 0xFF,
            stencilReadMask: 0xFF,
            stencilFunc: ComparisonFunction.Always,
            stencilOp: StencilOperation.Replace
        ));

        ReverseDepthWriteEnabled = device.CreateDepthStencilState(CreateDesc(
            depthEnable: true,
            writeMask: DepthWriteMask.All,
            depthFunc: ComparisonFunction.GreaterEqual,
            stencilEnable: false,
            stencilWriteMask: 0xFF,
            stencilReadMask: 0xFF,
            stencilFunc: ComparisonFunction.Always,
            stencilOp: StencilOperation.Replace
        ));

        DepthStencilWriteEnabled = device.CreateDepthStencilState(CreateDesc(
            depthEnable: true,
            writeMask: DepthWriteMask.All,
            depthFunc: ComparisonFunction.LessEqual,
            stencilEnable: true,
            stencilWriteMask: 0xFF,
            stencilReadMask: 0xFF,
            stencilFunc: ComparisonFunction.Always,
            stencilOp: StencilOperation.Replace
        ));

        StencilEnabled = device.CreateDepthStencilState(CreateDesc(
            depthEnable: true,
            writeMask: DepthWriteMask.All,
            depthFunc: ComparisonFunction.LessEqual,
            stencilEnable: true,
            stencilWriteMask: 0,
            stencilReadMask: 0xFF,
            stencilFunc: ComparisonFunction.Equal,
            stencilOp: StencilOperation.Keep
        ));
    }

    private static DepthStencilDescription CreateDesc(
        bool depthEnable,
        DepthWriteMask writeMask,
        ComparisonFunction depthFunc,
        bool stencilEnable,
        byte stencilWriteMask,
        byte stencilReadMask,
        ComparisonFunction stencilFunc,
        StencilOperation stencilOp
    )
    {
        return new DepthStencilDescription
        {
            DepthEnable = depthEnable,
            DepthWriteMask = writeMask,
            DepthFunc = depthFunc,
            StencilEnable = stencilEnable,
            StencilReadMask = stencilReadMask,
            StencilWriteMask = stencilWriteMask,
            FrontFace = new DepthStencilOperationDescription
            {
                StencilDepthFailOp = StencilOperation.Keep,
                StencilFailOp = StencilOperation.Keep,
                StencilPassOp = stencilOp,
                StencilFunc = stencilFunc
            },
            BackFace = new DepthStencilOperationDescription
            {
                StencilDepthFailOp = StencilOperation.Keep,
                StencilFailOp = StencilOperation.Keep,
                StencilPassOp = stencilOp,
                StencilFunc = stencilFunc
            }
        };
    }
}
