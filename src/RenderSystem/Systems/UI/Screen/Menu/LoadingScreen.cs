using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
public class LoadingScreen : ScreenBase{
    public LoadingScreen(){

    }

    public override void Draw(GameTime gameTime)
    {
        if (ImGui.Begin("Loading Screen"))
        {
              if (ImGui.Button("Continue To Game"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.StartGame);
                Logger.Bruce("UI").Information("clicked buttton");
            }
        }
        ImGui.End();
    }

    public override void Update(GameTime gameTime)
    {
        if (GameState.GetGameStateFSM().CurrentState == EGameState.Loading){
            IsActive = true;
        }else{
            IsActive = false;
        }
        
    }
}