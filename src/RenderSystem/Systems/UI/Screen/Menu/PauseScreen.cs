using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
using Vector2 = System.Numerics.Vector2;
using Vector4 = System.Numerics.Vector4;
using Rift.Loaders;
using Rift.AudioSystem;

public class PauseScreen : IScreenBase
{
    public PauseScreen() { }
    bool settingsFlag = true;

    public override void Draw(GameTime gameTime)
    {
        // Set window flags to make the menu window cleaner
        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                      ImGuiWindowFlags.NoResize |
                                      ImGuiWindowFlags.NoMove |
                                      ImGuiWindowFlags.NoBackground |
                                      ImGuiWindowFlags.NoScrollbar;

        // Center the window on screen

        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;

        float windowWidth = GameConfig.UI.scalingWidth * screenWidth / 7.0f; // 400
        float windowHeight = GameConfig.UI.scalingHeight * screenHeight / 1.5f; // 1000
        Vector2 buttonSize = new Vector2(windowWidth * 0.88f, windowHeight * 0.175f);

        // Load textures for buttons
        var resumeTex = AssetLoader.Singleton.GetImGuiPointer("UIResume");
        var mainMenuTex = AssetLoader.Singleton.GetImGuiPointer("UIMainMenu");
        var optionsTex = AssetLoader.Singleton.GetImGuiPointer("UISettings");
        var quitTex = AssetLoader.Singleton.GetImGuiPointer("UIQuitGame");

        // Using System.Numerics.Vector2 instead of Microsoft.Xna.Framework.Vector2
        ImGui.SetNextWindowPos(new Vector2((screenWidth - windowWidth) * 0.5f, (screenHeight - windowHeight) * 0.5f));
        ImGui.SetNextWindowSize(new Vector2(windowWidth, windowHeight));

        // Set the background color to transparent
        ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0, 0, 0, 0));
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0f, 0f, 0f, 0f));
        ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0f, 0f, 0f, 0f));


        if (ImGui.Begin("PauseMenu", windowFlags))
        {
            float cursorPosX = (ImGui.GetWindowWidth() - buttonSize.X) * 0.5f;

           
           
            ImGui.SetCursorPosX(cursorPosX);
            if (ImGui.ImageButton("Resume", resumeTex, buttonSize))
            {
                if (GameState.GetGameStateFSM().previousState == EGameState.Tutorial)
                {
                    GameState.GetGameStateFSM().Fire(EGameTrigger.UnpauseTutorial);
                }
                else
                {
                    GameState.GetGameStateFSM().Fire(EGameTrigger.Unpause);
                }

                GameState.Singleton.Unpause();
                FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
                Logger.Leroy("UI").Information("clicked Resume Button");
            }

            ImGui.Spacing();
            ImGui.SetCursorPosX(cursorPosX);
            if (ImGui.ImageButton("Main Menu", mainMenuTex, buttonSize))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadMenu);
                FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
                Logger.Leroy("UI").Information("clicked Main Menu button");
            }

            ImGui.Spacing();
            ImGui.SetCursorPosX(cursorPosX);
            if (ImGui.ImageButton("Settings", optionsTex, buttonSize))
            {
                settingsFlag = !settingsFlag;
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadSettings);
                FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
                Logger.Leroy("UI").Information("clicked options button");
            }

            ImGui.Spacing();
            ImGui.SetCursorPosX(cursorPosX);
            if (ImGui.ImageButton("QuitGame", quitTex, buttonSize))
            {
                Logger.Leroy("UI").Information("clicked quit game button");
                FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
                GameState.GetGameStateFSM().Fire(EGameTrigger.QuitGame);
            }

            ImGui.End();
        }

        ImGui.PopStyleColor(3);

        if (settingsFlag)
        {
            // Set the position BEFORE ImGui.Begin
            ImGui.SetNextWindowPos(new Vector2(100, 100)); // Or ImGuiCond.Always

            // Begin the settings window
            ImGui.Begin("Game Settings");

            // Player settings
            if (ImGui.CollapsingHeader("Player Settings"))
            {
                ImGui.InputFloat("Dash Duration", ref GameConfig.Player.DashDuration);
                ImGui.InputFloat("Stun Duration", ref GameConfig.Player.StunDuration);
                ImGui.InputFloat("Base Movement Speed", ref GameConfig.Player.BaseMovementSpeed);
                ImGui.InputFloat("Dash Speed", ref GameConfig.Player.DashSpeed);
                ImGui.InputFloat("Carrying Speed Multiplier", ref GameConfig.Player.CarryingSpeedMultiplier);
            }

            // Forge settings
            if (ImGui.CollapsingHeader("Forge Settings"))
            {
                ImGui.InputFloat("Heat Duration", ref GameConfig.Forge.heatDuration);
                ImGui.InputFloat("Crafting Duration", ref GameConfig.Forge.craftingDuration);
            }

            // Area settings
            if (ImGui.CollapsingHeader("Area Settings"))
            {
                ImGui.InputFloat("Spawn Interval", ref GameConfig.Area.SpawnInterval);
            }

            // Crystal settings
            if (ImGui.CollapsingHeader("Crystal Settings"))
            {
                ImGui.InputInt("Strong Points", ref GameConfig.Crystal.StrongPoints);
                ImGui.InputInt("Weak Points", ref GameConfig.Crystal.WeakPoints);
            }

            // Bomb settings
            if (ImGui.CollapsingHeader("Bomb Settings"))
            {
                ImGui.InputFloat("Standard Bomb Countdown", ref GameConfig.Bomb.StandardBombCountdown);
                ImGui.InputFloat("River Bomb Countdown", ref GameConfig.Bomb.RiverBombCountdown);
                ImGui.InputFloat("Standard Bomb Radius", ref GameConfig.Bomb.StandardBombRadius);
                ImGui.InputFloat("River Bomb Radius", ref GameConfig.Bomb.RiverBombRadius);
                ImGui.InputFloat("Explosion Duration", ref GameConfig.Bomb.ExplosionDuration);
                ImGui.InputFloat("Standard Bomb Effect Duration", ref GameConfig.Bomb.StandardBombEffectDuration);
                ImGui.InputFloat("River Bomb Effect Duration", ref GameConfig.Bomb.RiverBombEffectDuration);
            }

            ImGui.End();

            ImGui.SetWindowFocus("PauseMenu");
        }
    }


    public override void Update(GameTime gameTime)
    {
        IsActive = (GameState.GetGameStateFSM().CurrentState == EGameState.Pausing);
    }
}