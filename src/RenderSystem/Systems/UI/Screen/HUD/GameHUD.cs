using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
using Rift.Loaders;
using Vector2 = System.Numerics.Vector2;
using Rift.RenderSystem.Utils;
using System.Numerics;
using System;

public class GameHUD : IScreenBase {

    // Current interpolated values 
    private float currentFireProgress = 0f;
    private float currentWaterProgress = 0f;
    
    // Animation speed 
    private const float ANIMATION_SPEED = 0.05f; // Units per second

    public GameHUD() {
        currentFireProgress = HUDDataCollector.Singleton.FireProgress;
        currentWaterProgress = HUDDataCollector.Singleton.WaterProgress;
    }
    
    public override void Draw(GameTime gameTime)
    {
        DrawProgressbar();
        DrawEffectIcons();
    }

    public override void Update(GameTime gameTime)
    {
        if (GameState.GetGameStateFSM().CurrentState == EGameState.Playing){
            IsActive = true;
            
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            UpdateProgressValues(deltaTime);
        } else {
            IsActive = false;
        }
    }
    
    private void UpdateProgressValues(float deltaTime)
    {
        // Get target values
        float targetFire = HUDDataCollector.Singleton.FireProgress;
        float targetWater = HUDDataCollector.Singleton.WaterProgress;
        
        // Calculate the maximum change allowed this frame
        float maxChange = ANIMATION_SPEED * deltaTime * 100f; // Scale by 100 since progress is 0-100
        
        // Interpolate fire progress
        if (currentFireProgress < targetFire) {
            currentFireProgress = Math.Min(currentFireProgress + maxChange, targetFire);
        } else if (currentFireProgress > targetFire) {
            currentFireProgress = Math.Max(currentFireProgress - maxChange, targetFire);
        }
        
        // Interpolate water progress
        if (currentWaterProgress < targetWater) {
            currentWaterProgress = Math.Min(currentWaterProgress + maxChange, targetWater);
        } else if (currentWaterProgress > targetWater) {
            currentWaterProgress = Math.Max(currentWaterProgress - maxChange, targetWater);
        }
    }

    private void DrawProgressbar()
    {
        // Use the interpolated values instead of the raw values from HUDDataCollector
        float fireProgress = currentFireProgress;
        float waterProgress = currentWaterProgress;
        
        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;
        
        // Reference resolution (what you designed for)
        float referenceWidth = 1920f;
        float referenceHeight = 1000f;
        
        // Calculate scale factors for width and height
        float scaleX = screenWidth / referenceWidth;
        float scaleY = screenHeight / referenceHeight;

        // Load textures
        var emptyBarTex = AssetLoader.Singleton.GetImGuiPointer("HUDBar");
        var blueBarTex = AssetLoader.Singleton.GetImGuiPointer("HUDBlueBar");
        var redBarTex = AssetLoader.Singleton.GetImGuiPointer("HUDRedBar");
        
        // Scale the UI elements
        Vector2 baseImageSize = new Vector2(600, 40); // Original size
        Vector2 imageSize = new Vector2(baseImageSize.X * scaleX, baseImageSize.Y * scaleY);
        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                       ImGuiWindowFlags.NoResize |
                                       ImGuiWindowFlags.NoMove |
                                       ImGuiWindowFlags.NoBackground |
                                       ImGuiWindowFlags.NoScrollbar |
                                       ImGuiWindowFlags.NoNavInputs;

        // --- Left (normal) ---
        float leftX = 10f * scaleX;
        float bottomY = screenHeight - imageSize.Y - (35f * scaleY);

        ImGui.SetNextWindowPos(new Vector2(leftX, bottomY), ImGuiCond.Always);
        ImGui.SetNextWindowSize(imageSize, ImGuiCond.Always);

        ImGui.Begin("LeftProgressBar", windowFlags);
        ImGui.Image(
            emptyBarTex,
            imageSize,
            new Vector2(0, 0),  // UV Min (normal)
            new Vector2(1, 1)   // UV Max (normal)
        );

        ImGui.End();

        ImGui.SetNextWindowPos(new Vector2(leftX, bottomY), ImGuiCond.Always);
        ImGui.SetNextWindowSize(imageSize, ImGuiCond.Always);

        ImGui.Begin("BlueProgressBar", windowFlags);

        // Calculate new size based on water progress
        float progressRatioWater = Math.Clamp(waterProgress / 100f, 0f, 1f); // Clamp to 0..1 just to be safe
        Vector2 blueBarSize = new Vector2(imageSize.X * progressRatioWater, imageSize.Y - 1);

        ImGui.Image(
            blueBarTex,
            blueBarSize,        // Use scaled size
            new Vector2(0, 0),  // UV Min (normal)
            new Vector2(progressRatioWater, 1) // UV Max (scale UVs too so the texture doesn't get stretched weirdly)
        );

        ImGui.End();

        // --- Right (mirrored) ---
        float rightX = screenWidth - imageSize.X - (22f * scaleX);

        ImGui.SetNextWindowPos(new Vector2(rightX, bottomY), ImGuiCond.Always);
        ImGui.SetNextWindowSize(imageSize, ImGuiCond.Always);

        ImGui.Begin("RightProgressBar", windowFlags);

        ImGui.Image(
            emptyBarTex,
            imageSize,
            new Vector2(0, 0),  // UV Min (flipped horizontally)
            new Vector2(1, 1)   // UV Max (flipped horizontally)
        );

        ImGui.End();

        // --- Right (red progress fill, mirrored) ---
        ImGui.SetNextWindowPos(new Vector2(rightX, bottomY), ImGuiCond.Always);
        ImGui.SetNextWindowSize(imageSize, ImGuiCond.Always);

        // Calculate new size based on fire progress
        float progressRatioFire = Math.Clamp(fireProgress / 100f, 0f, 1f);
        float filledWidth = imageSize.X * progressRatioFire;
        Vector2 redBarSize = new Vector2(filledWidth, imageSize.Y - 1);

        // Move drawing start to the right side, minus the filled width
        Vector2 redBarPos = new Vector2(rightX + (imageSize.X - filledWidth), bottomY);

        ImGui.SetNextWindowPos(redBarPos, ImGuiCond.Always);
        ImGui.SetNextWindowSize(redBarSize, ImGuiCond.Always);
        ImGui.Begin("RedProgressBar", windowFlags);

        // UVs flipped for right-to-left fill
        ImGui.Image(
            redBarTex,
            redBarSize,
            new Vector2(1 - progressRatioFire, 0),
            new Vector2(1, 1)
        );

        ImGui.End();
    }

   
private void DrawEffectIcons()
{
    var spriteSheet = AssetLoader.Singleton.GetImGuiPointer("EffectIcons");

    ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                    ImGuiWindowFlags.NoResize |
                                    ImGuiWindowFlags.NoMove |
                                    ImGuiWindowFlags.NoBackground |
                                    ImGuiWindowFlags.NoScrollbar |
                                    ImGuiWindowFlags.NoInputs;

    float referenceWidth = 1920f;
    float referenceHeight = 1000f;

    float screenWidth = DX11Params.Singleton.Width;
    float screenHeight = DX11Params.Singleton.Height;
    float scaleX = screenWidth / referenceWidth;
    float scaleY = screenHeight / referenceHeight;
    float scale = Math.Min(scaleX, scaleY);

    // Add DPI scaling check 
    float dpiScale = ImGui.GetIO().FontGlobalScale;
    if (dpiScale <= 0) dpiScale = 1.0f;
    
    // Apply additional scaling for high DPI displays
    scale *= dpiScale;

    // More conservative icon sizing with max size limit
    float baseIconSize = 64f;
    float scaledIconSize = baseIconSize * scale;
    
    // Limit maximum icon size to prevent oversizing on high DPI
    scaledIconSize = Math.Min(scaledIconSize, baseIconSize * 2f);
    
    // Ensure minimum size for visibility
    scaledIconSize = Math.Max(scaledIconSize, 32f);
    
    // Round to whole pixels to avoid rendering issues
    Vector2 iconSize = new Vector2(
        (float)Math.Round(scaledIconSize),
        (float)Math.Round(scaledIconSize)
    );

    // Increase padding for safety
    float basePadding = 20f;
    float padding = basePadding * scale;
    float iconSpacing = 4f * scale;

    // --- Water Team (top-left corner) ---
    float waterIconStartX = padding;
    float waterIconStartY = padding;

    // Add window padding to ensure content isn't clipped
    ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(5, 5));
    ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0);
    
    // Set window size with extra margin
    Vector2 waterWindowSize = new Vector2(
        HUDDataCollector.Singleton.ActiveEffectsWater.Count * (iconSize.X + iconSpacing) + 10,
        iconSize.Y + 10
    );

    ImGui.SetNextWindowPos(new Vector2(waterIconStartX, waterIconStartY), ImGuiCond.Always);
    ImGui.SetNextWindowSize(waterWindowSize, ImGuiCond.Always);
    
    ImGui.Begin("WaterIcons", windowFlags);

    for (int i = 0; i < HUDDataCollector.Singleton.ActiveEffectsWater.Count; i++)
    {
        int index = (int)HUDDataCollector.Singleton.ActiveEffectsWater[i].X;
        var iconName = getWaterIcon(index);
        var icon = AssetLoader.Singleton.GetImGuiPointer(iconName);

        // Use actual padding instead of SetCursorPos for more reliable rendering
        if (i > 0) ImGui.SameLine(0, iconSpacing);
        
        // Add clipping rectangle to ensure icon doesn't exceed bounds
        Vector2 pos = ImGui.GetCursorScreenPos();
        ImGui.GetWindowDrawList().PushClipRect(
            pos, 
            new Vector2(pos.X + iconSize.X, pos.Y + iconSize.Y), 
            true
        );
        
        ImGui.Image(icon, iconSize);
        
        ImGui.GetWindowDrawList().PopClipRect();
    }

    ImGui.End();
    ImGui.PopStyleVar(2);

    // --- Fire Team (top-right corner) ---
    // Calculate total width needed for fire icons
    float fireIconsTotalWidth = HUDDataCollector.Singleton.ActiveEffectsFire.Count * (iconSize.X + iconSpacing);
    float fireIconStartX = Math.Max(padding, screenWidth - fireIconsTotalWidth - padding);
    float fireIconStartY = padding;

    ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(5, 5));
    ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0);
    
    Vector2 fireWindowSize = new Vector2(
        fireIconsTotalWidth + 10,
        iconSize.Y + 10
    );

    ImGui.SetNextWindowPos(new Vector2(fireIconStartX, fireIconStartY), ImGuiCond.Always);
    ImGui.SetNextWindowSize(fireWindowSize, ImGuiCond.Always);
    
    ImGui.Begin("FireIcons", windowFlags);

    for (int i = 0; i < HUDDataCollector.Singleton.ActiveEffectsFire.Count; i++)
    {
        int index = (int)HUDDataCollector.Singleton.ActiveEffectsFire[i].X;
        var iconName = getFireIcon(index);
        var icon = AssetLoader.Singleton.GetImGuiPointer(iconName);

        if (i > 0) ImGui.SameLine(0, iconSpacing);
        
        // Add clipping rectangle
        Vector2 pos = ImGui.GetCursorScreenPos();
        ImGui.GetWindowDrawList().PushClipRect(
            pos, 
            new Vector2(pos.X + iconSize.X, pos.Y + iconSize.Y), 
            true
        );
        
        ImGui.Image(icon, iconSize);
        
        ImGui.GetWindowDrawList().PopClipRect();
    }

    ImGui.End();
    ImGui.PopStyleVar(2);
}

private string getFireIcon(int index){
    switch (index)
    {
        case 0:
            return "FireIcon0";
        case 1:
            return "FireIcon1";
        case 2:
            return "FireIcon2";
        case 3:
            return "FireIcon3";
        case 4:
            return "FireIcon4";
        case 5:
            return "FireIcon5";
        case 6:
            return "FireIcon6";

        default:
            throw new ArgumentOutOfRangeException(nameof(index), "Invalid index for fire icon.");
    }
}

private string getWaterIcon(int index){
    switch (index)
    {
        case 0:
            return "WaterIcon0";
        case 1:
            return "WaterIcon1";
        case 2:
            return "WaterIcon2";
        case 3:
            return "WaterIcon3";
        case 4:
            return "WaterIcon4";
        case 5:
            return "WaterIcon5";
        case 6:
            return "WaterIcon6";

        default:
            throw new ArgumentOutOfRangeException(nameof(index), "Invalid index for water icon.");
    }
}



}