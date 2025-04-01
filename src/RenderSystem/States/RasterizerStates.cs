using Vortice.Direct3D11;

public static class RasterizerStates
{
    /// <summary>
    /// Renders all geometry without culling any faces. Useful for double-sided geometry or debugging.
    /// </summary>
    public static ID3D11RasterizerState NoCull;

    /// <summary>
    /// Culls front-facing polygons. Typically used for mirrored rendering or special materials.
    /// </summary>
    public static ID3D11RasterizerState FrontFaceCull;

    /// <summary>
    /// Front-face culling with scissor testing enabled. Useful for optimized mirror rendering or portals.
    /// </summary>
    public static ID3D11RasterizerState FrontFaceCullScissor;

    /// <summary>
    /// Culls back-facing polygons (default behavior). Efficient for solid models and general rendering.
    /// </summary>
    public static ID3D11RasterizerState BackFaceCull;

    /// <summary>
    /// Back-face culling with scissor testing enabled. Useful for tiled or region-based rendering.
    /// </summary>
    public static ID3D11RasterizerState BackFaceCullScissor;

    /// <summary>
    /// No culling and multisample disabled. Useful for shadow maps or offscreen rendering.
    /// </summary>
    public static ID3D11RasterizerState NoCullNoMS;

    /// <summary>
    /// No culling with scissor testing. Great for light volumes or rendering slices of geometry.
    /// </summary>
    public static ID3D11RasterizerState NoCullScissor;

    /// <summary>
    /// Renders geometry in wireframe. Primarily used for debugging geometry and visualization.
    /// </summary>
    public static ID3D11RasterizerState Wireframe;


    public static void Initialize(ID3D11Device device)
    {
        NoCull = device.CreateRasterizerState(CreateDesc(CullMode.None, FillMode.Solid, false, true, true, false));
        FrontFaceCull = device.CreateRasterizerState(CreateDesc(CullMode.Front, FillMode.Solid, false, true, true, false));
        FrontFaceCullScissor = device.CreateRasterizerState(CreateDesc(CullMode.Front, FillMode.Solid, true, true, true, true));
        BackFaceCull = device.CreateRasterizerState(CreateDesc(CullMode.Back, FillMode.Solid, false, true, true, false));
        BackFaceCullScissor = device.CreateRasterizerState(CreateDesc(CullMode.Back, FillMode.Solid, false, true, true, true));
        NoCullNoMS = device.CreateRasterizerState(CreateDesc(CullMode.None, FillMode.Solid, false, true, false, false));
        NoCullScissor = device.CreateRasterizerState(CreateDesc(CullMode.None, FillMode.Solid, false, true, true, true));
        Wireframe = device.CreateRasterizerState(CreateDesc(CullMode.None, FillMode.Wireframe, false, true, true, false));
    }

    private static RasterizerDescription CreateDesc(
        CullMode cull,
        FillMode fill,
        bool frontCCW,
        bool depthClip,
        bool multisample,
        bool scissor)
    {
        return new RasterizerDescription
        {
            CullMode = cull,
            FillMode = fill,
            FrontCounterClockwise = frontCCW,
            DepthClipEnable = depthClip,
            MultisampleEnable = multisample,
            ScissorEnable = scissor,
            AntialiasedLineEnable = false,
            DepthBias = 0,
            DepthBiasClamp = 0.0f,
            SlopeScaledDepthBias = 0.0f
        };
    }
}
