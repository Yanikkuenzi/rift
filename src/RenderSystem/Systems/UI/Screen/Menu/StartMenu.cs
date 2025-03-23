using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
public class StartMenu : ScreenBase{
    public StartMenu(){

    }

    public override void Draw(GameTime gameTime)
    {
        if (ImGui.Begin("StartMenu"))
        {

            if (ImGui.Button("Start Game"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadGame);
                Logger.Bruce("UI").Information("clicked buttton");
            }
        }
        ImGui.End();
    }

    public override void Update(GameTime gameTime)
    {
        if (GameState.GetGameStateFSM().CurrentState == EGameState.Menu){
            IsActive = true;
        }else{
            IsActive = false;
        }
        
    }
}