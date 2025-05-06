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
        Logger.Leroy("UI").Information("Fire Progress: {0}, Water Progress: {1}", currentFireProgress, currentWaterProgress);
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
        Vector2 baseImageSize = new Vector2(950, 40); // Original size
        Vector2 imageSize = new Vector2(baseImageSize.X * scaleX, baseImageSize.Y * scaleY);
        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                       ImGuiWindowFlags.NoResize |
                                       ImGuiWindowFlags.NoMove |
                                       ImGuiWindowFlags.NoBackground |
                                       ImGuiWindowFlags.NoScrollbar |
                                       ImGuiWindowFlags.NoNavInputs;

        // --- Left (normal) ---
        float leftX = 22f * scaleX;
        float bottomY = screenHeight - imageSize.Y - (10f * scaleY);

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
}