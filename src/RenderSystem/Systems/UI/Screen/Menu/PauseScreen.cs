using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
public class PauseScreen : ScreenBase{
    public PauseScreen(){

    }

    public override void Draw(GameTime gameTime)
    {
        if (ImGui.Begin("Pause Screen"))
        {
              if (ImGui.Button("Back To Game"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.Unpause);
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