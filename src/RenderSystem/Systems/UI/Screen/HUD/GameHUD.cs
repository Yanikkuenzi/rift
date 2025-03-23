using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
public class GameHUD : ScreenBase{
    public GameHUD(){

    }

    public override void Draw(GameTime gameTime)
    {
        if (ImGui.Begin("GameHUD"))
        {
              if (ImGui.Button("Pause Game"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.Pause);
                Logger.Bruce("UI").Information("clicked buttton");
            }

            if (ImGui.Button("Win Fire"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.FireWins);
                Logger.Bruce("UI").Information("clicked buttton");
            }

            if (ImGui.Button("Win Water"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.WaterWins);
                Logger.Bruce("UI").Information("clicked buttton");
            }

            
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