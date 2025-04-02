using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;

public class PauseScreen : IScreenBase
{
    public PauseScreen() { }

    public override void Draw(GameTime gameTime)
    {
        if (ImGui.Begin("Pause Screen"))
        {

            ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar | 
                                  ImGuiWindowFlags.NoResize | 
                                  ImGuiWindowFlags.NoMove | 
                                  ImGuiWindowFlags.NoScrollbar;
    
    // Center the window on screen
    
    float screenWidth = 1920;
    float screenHeight = 900;
    float windowWidth = 300;
    float windowHeight = 200;
    
    // Using System.Numerics.Vector2 instead of Microsoft.Xna.Framework.Vector2
    ImGui.SetNextWindowPos(new System.Numerics.Vector2((screenWidth - windowWidth) * 0.5f, (screenHeight - windowHeight) * 0.5f));
    ImGui.SetNextWindowSize(new System.Numerics.Vector2(windowWidth, windowHeight));
    
    if (ImGui.Begin("PauseMenu", windowFlags))
    {
        
            float buttonWidth = 200;
            float buttonHeight = 40;
            
        
            float cursorPosX = (ImGui.GetWindowWidth() - buttonWidth) * 0.5f;
            ImGui.GetIO().NavActive = true;
            
        
            ImGui.SetCursorPosX(cursorPosX);
            if (ImGui.Button("Resume", new System.Numerics.Vector2(buttonWidth, buttonHeight)))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.Unpause);
                GameState.Singleton.Unpause();
                Logger.Leroy("UI").Information("clicked Resume Button");
            }

        

            ImGui.SetItemDefaultFocus();

            

            ImGui.Spacing(); 
            ImGui.SetCursorPosX(cursorPosX); //set horizontal position for next button
            if (ImGui.Button("Main Menu", new System.Numerics.Vector2(buttonWidth, buttonHeight)))
            {
                Logger.Leroy("UI").Information("clicked Main Menu button");
            
            }
            
            
            
            ImGui.Spacing(); 
            ImGui.SetCursorPosX(cursorPosX); //set horizontal position for next button
            if (ImGui.Button("Options", new System.Numerics.Vector2(buttonWidth, buttonHeight)))
            {
                Logger.Leroy("UI").Information("clicked options button");
            
            }
            
            
            ImGui.Spacing(); 
            ImGui.SetCursorPosX(cursorPosX);
            if (ImGui.Button("Quit Game", new System.Numerics.Vector2(buttonWidth, buttonHeight)))
            {
                Logger.Leroy("UI").Information("clicked quit game button");
                GameState.GetGameStateFSM().Fire(EGameTrigger.QuitGame);
            }
            }
            ImGui.End();
        
            if (ImGui.Button("Back To Game"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.Unpause);
                GameState.Singleton.Unpause();
                Logger.Bruce("UI").Information("Clicked Back To Game");
            }

            if (ImGui.Button("Quit Game"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.QuitGame);
                GameState.Singleton.Pause();
                Logger.Bruce("UI").Information("Clicked Quit Game");
            }

            ImGui.Separator();
            ImGui.Text("Developer Config UI");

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
                ImGui.InputFloat("Spawn Chance", ref GameConfig.Area.SpawnChance);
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
        }
        ImGui.End();
    }

    public override void Update(GameTime gameTime)
    {
        IsActive = (GameState.GetGameStateFSM().CurrentState == EGameState.Pausing);
    }
}