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

    // Clamp icon size to whole pixels to avoid blurriness and off-by-one rendering
    Vector2 iconSize = new Vector2(
        (float)Math.Floor(40 * scale),
        (float)Math.Floor(40 * scale)
    );

    const int SPRITES_PER_ROW = 7;
    const float ICON_WIDTH_UV = 0.142857f;
    const float ICON_HEIGHT_UV = 0.5f;

    // Tiny offset to avoid bleeding or cutting
    const float epsilon = 0.001f;

    // Shared height positioning with progress bar
    Vector2 baseImageSize = new Vector2(600, 40);
    Vector2 imageSize = new Vector2(baseImageSize.X * scaleX, baseImageSize.Y * scaleY);
    float barY = screenHeight - imageSize.Y - (35f * scaleY);

    // --- Water Team (left side) ---
    float waterBarX = 10f * scaleX;
    float waterIconStartX = waterBarX + imageSize.X + (10f * scaleX);

    ImGui.SetNextWindowPos(new Vector2(waterIconStartX, barY + 5f * scaleY), ImGuiCond.Always);
    ImGui.Begin("WaterIcons", windowFlags);

    for (int i = 0; i < HUDDataCollector.Singleton.ActiveEffectsWater.Count; i++)
    {
        int index = (int)HUDDataCollector.Singleton.ActiveEffectsWater[i].X;

        /* float u0 = index * ICON_WIDTH_UV + epsilon;
        float u1 = (index + 1) * ICON_WIDTH_UV - epsilon;

        Vector2 uv0 = new Vector2(u0, 0f + epsilon);
        Vector2 uv1 = new Vector2(u1, ICON_HEIGHT_UV - epsilon);
 */
        var iconName = getWaterIcon(index);
        var icon = AssetLoader.Singleton.GetImGuiPointer(iconName);

        ImGui.SetCursorPos(new Vector2(i * (iconSize.X + 4f), 0f));
        ImGui.Image(icon, iconSize);
    }

    ImGui.End();

    // --- Fire Team (right side) ---
    float fireBarX = screenWidth - imageSize.X - (22f * scaleX);
    float fireIconStartX = fireBarX - (HUDDataCollector.Singleton.ActiveEffectsFire.Count * (iconSize.X + 4f)) - (10f * scaleX);

    ImGui.SetNextWindowPos(new Vector2(fireIconStartX, barY + 5 * scaleY), ImGuiCond.Always);
    ImGui.Begin("FireIcons", windowFlags);

    for (int i = 0; i < HUDDataCollector.Singleton.ActiveEffectsFire.Count; i++)
    {
        int index = (int)HUDDataCollector.Singleton.ActiveEffectsFire[i].X;

        /* float u0 = index * ICON_WIDTH_UV + epsilon;
        float u1 = (index + 1) * ICON_WIDTH_UV - epsilon;

        Vector2 uv0 = new Vector2(u0, ICON_HEIGHT_UV + epsilon);
        Vector2 uv1 = new Vector2(u1, 1f - epsilon);
 */
        var iconName = getWaterIcon(index);
        var icon = AssetLoader.Singleton.GetImGuiPointer(iconName);

        ImGui.SetCursorPos(new Vector2(i * (iconSize.X + 4f), 0f));
        ImGui.Image(icon, iconSize);

        ImGui.SetCursorPos(new Vector2(i * (iconSize.X + 4f), 0f));
        ImGui.Image(icon, iconSize);
    }

    ImGui.End();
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