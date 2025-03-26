using ImGuiNET;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components.FiniteStateMachines;
public class GameHUD : IScreenBase{

    public GameHUD() {
    }
    

    public override void Draw(GameTime gameTime)
    {
        if (ImGui.Begin("GameHUD"))
        {
              if (ImGui.Button("Pause Game"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.Pause);
                GameState.Singleton.Pause();
                Logger.Bruce("UI").Information("clicked buttton");
            }

            ImGui.Text($"Fire Team: {HUDDataCollector.Singleton.FireTeam}");
            ImGui.Text($"Water Team: {HUDDataCollector.Singleton.WaterTeam}");
            
        }
        ImGui.End();
    }

    public override void Update(GameTime gameTime)
    {
        if (GameState.GetGameStateFSM().CurrentState == EGameState.Playing){
            IsActive = true;
        }else{
            IsActive = false;
        }
        
    }
}