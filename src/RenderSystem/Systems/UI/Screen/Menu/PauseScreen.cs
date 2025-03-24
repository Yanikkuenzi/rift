using ImGuiNET;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components.FiniteStateMachines;
public class PauseScreen : IScreenBase    {
   

    private ToggleItemTimerProcessingSystem _itemToggle;
    public PauseScreen(ToggleItemTimerProcessingSystem itemToggle) {
        _itemToggle = itemToggle;
    }

    public override void Draw(GameTime gameTime)
    {
        if (ImGui.Begin("Pause Screen"))
        {
              if (ImGui.Button("Back To Game"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.Unpause);
                _itemToggle.UnPause();
                Logger.Bruce("UI").Information("clicked buttton");
            }

               if (ImGui.Button("Quit Game"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.QuitGame);
                Logger.Bruce("UI").Information("clicked buttton");
            }
        }

        
        ImGui.End();
    }

  

    public override void Update(GameTime gameTime)
    {
        if (GameState.GetGameStateFSM().CurrentState == EGameState.Pausing){
            IsActive = true;
        }else{
            IsActive = false;
        }
        
    }
}