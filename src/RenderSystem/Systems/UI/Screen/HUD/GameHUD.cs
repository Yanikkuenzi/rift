using ImGuiNET;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components.FiniteStateMachines;
public class GameHUD : IScreenBase{

    private ToggleItemTimerProcessingSystem _itemToggle;
    public GameHUD(ToggleItemTimerProcessingSystem itemToggle) {
        _itemToggle = itemToggle;
    }
    

    public override void Draw(GameTime gameTime)
    {
        if (ImGui.Begin("GameHUD"))
        {
              if (ImGui.Button("Pause Game"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.Pause);
                _itemToggle.Pause();
                Logger.Bruce("UI").Information("clicked buttton");
            }

            if (ImGui.Button("Win Fire"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.FireWins);
                _itemToggle.Pause();

                Logger.Bruce("UI").Information("clicked buttton");
            }

            if (ImGui.Button("Win Water"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.WaterWins);
                _itemToggle.Pause();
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