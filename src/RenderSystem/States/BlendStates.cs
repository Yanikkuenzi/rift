using Vortice.Direct3D11;

    public static class BlendStates{
    /// <summary>
    /// Blending disabled. Used for opaque rendering (default state).
    /// </summary>
    public static ID3D11BlendState BlendDisabled;

    /// <summary>
    /// Additive blending. Common for particle effects, light accumulation, and glow.
    /// </summary>
    public static ID3D11BlendState AdditiveBlend;

    /// <summary>
    /// Alpha blending using source alpha. Standard for translucent objects like glass or UI elements.
    /// </summary>
    public static ID3D11BlendState AlphaBlend;

    /// <summary>
    /// Blending for premultiplied alpha. Avoids certain edge artifacts in alpha-blended rendering.
    /// </summary>
    public static ID3D11BlendState PreMultipliedAlphaBlend;

    /// <summary>
    /// Disables color writing. Useful when only updating depth or stencil buffers.
    /// </summary>
    public static ID3D11BlendState ColorWriteDisabled;

    /// <summary>
    /// Enables alpha-to-coverage. Used with MSAA for anti-aliased transparency (e.g., foliage).
    /// </summary>
    public static ID3D11BlendState AlphaToCoverage;

    /// <summary>
    /// Opacity mask blending using the second render target’s color as an alpha reference. Niche use in deferred lighting.
    /// </summary>
    public static ID3D11BlendState OpacityBlend;


    public static ID3D11BlendState Opacity;


    public static void Initialize(ID3D11Device device)
{
    
    BlendDisabled = device.CreateBlendState(
        CreateBlendDesc(
            alphaToCoverage: false,
            independentBlend: false,
            blendEnable: false,
            src: Blend.One,
            dst: Blend.Zero,
            op: BlendOperation.Add,
            srcAlpha: Blend.One,
            dstAlpha: Blend.Zero,
            alphaOp: BlendOperation.Add,
            writeMask: ColorWriteEnable.All));

    AdditiveBlend = device.CreateBlendState(
        CreateBlendDesc(
            alphaToCoverage: false,
            independentBlend: false,
            blendEnable: true,
            src: Blend.One,
            dst: Blend.One,
            op: BlendOperation.Add,
            srcAlpha: Blend.One,
            dstAlpha: Blend.One,
            alphaOp: BlendOperation.Add,
            writeMask: ColorWriteEnable.All)
        );

    AlphaBlend = device.CreateBlendState(
        CreateBlendDesc(
            alphaToCoverage: false,
            independentBlend: false,
            blendEnable: true,
            src: Blend.SourceAlpha,
            dst: Blend.InverseSourceAlpha,
            op: BlendOperation.Add,
            srcAlpha: Blend.One,
            dstAlpha: Blend.One,
            alphaOp: BlendOperation.Add,
            writeMask: ColorWriteEnable.All)
      );

    PreMultipliedAlphaBlend = device.CreateBlendState(
        CreateBlendDesc(
            alphaToCoverage: false,
            independentBlend: false,
            blendEnable: true,
            src: Blend.One,
            dst: Blend.InverseSourceAlpha,
            op: BlendOperation.Add,
            srcAlpha: Blend.One,
            dstAlpha: Blend.One,
            alphaOp: BlendOperation.Add,
            writeMask: ColorWriteEnable.All) 
            );

    ColorWriteDisabled = device.CreateBlendState(
        CreateBlendDesc(
            alphaToCoverage: false,
            independentBlend: false,
            blendEnable: false,
            src: Blend.SourceAlpha,
            dst: Blend.InverseSourceAlpha,
            op: BlendOperation.Add,
            srcAlpha: Blend.One,
            dstAlpha: Blend.One,
            alphaOp: BlendOperation.Add,
            writeMask: 0)
            );

    AlphaToCoverage = device.CreateBlendState(
        CreateBlendDesc(
            alphaToCoverage: true,
            independentBlend: false,
            blendEnable: false,
            src: Blend.SourceAlpha,
            dst: Blend.InverseSourceAlpha,
            op: BlendOperation.Add,
            srcAlpha: Blend.One,
            dstAlpha: Blend.One,
            alphaOp: BlendOperation.Add,
            writeMask: ColorWriteEnable.All)
            );

    OpacityBlend = device.CreateBlendState(
        CreateBlendDesc(
            alphaToCoverage: false,
            independentBlend: false,
            blendEnable: true,
            src: Blend.One,
            dst: Blend.InverseSource1Color,
            op: BlendOperation.Add,
            srcAlpha: Blend.One,
            dstAlpha: Blend.One,
            alphaOp: BlendOperation.Add,
            writeMask: ColorWriteEnable.All)
            );

    Opacity = device.CreateBlendState(
        CreateBlendDesc(
            alphaToCoverage: false,
            independentBlend: false,
            blendEnable: false,
            src: Blend.One,
            dst: Blend.Zero,
            op: BlendOperation.Add,
            srcAlpha: Blend.One,
            dstAlpha: Blend.Zero,
            alphaOp: BlendOperation.Add,
            writeMask: ColorWriteEnable.All)
            );
}

    private static BlendDescription CreateBlendDesc(
        bool alphaToCoverage, 
        bool independentBlend,
        bool blendEnable, 
        Blend src, 
        Blend dst, 
        BlendOperation op,
        Blend srcAlpha, 
        Blend dstAlpha, 
        BlendOperation alphaOp,
        ColorWriteEnable writeMask
        )
        {
            var desc = new BlendDescription
            {
                AlphaToCoverageEnable = alphaToCoverage,
                IndependentBlendEnable = independentBlend,
            };

            var rtBlend = new RenderTargetBlendDescription
            {
                BlendEnable = blendEnable,
                SourceBlend = src,
                DestinationBlend = dst,
                BlendOperation = op,
                SourceBlendAlpha = srcAlpha,
                DestinationBlendAlpha = dstAlpha,
                BlendOperationAlpha = alphaOp,
                RenderTargetWriteMask = writeMask
            };

            for (int i = 0; i < 8; i++)
                desc.RenderTarget[i] = rtBlend;

            return desc;
        }

}