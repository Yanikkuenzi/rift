using ImGuiNET;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Components.FiniteStateMachines;
public class LoadingScreen : IScreenBase{

    public LoadingScreen() {
    }

  
    public override void Draw(GameTime gameTime)
    {
        if (ImGui.Begin("Loading Screen"))
        {
              if (ImGui.Button("Continue To Game"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.StartGame);
                GameState.Singleton.Unpause();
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