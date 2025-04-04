using ImGuiNET;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Components.FiniteStateMachines;
public class VictoryScreen : IScreenBase{

    private EGameState _winner;
    private EGameState _loser;
    public VictoryScreen() {

    }


    public override void Draw(GameTime gameTime)
    {
        if (ImGui.Begin("Victory Screen"))
        {
              if (ImGui.Button("Play Again"))
            {
                GameState.GetGameStateFSM().Fire(EGameTrigger.RestartGame);
                HUDDataCollector.Singleton.Reset();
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

        if (GameState.GetGameStateFSM().CurrentState == EGameState.VictoryFire){
            _winner = EGameState.VictoryFire;
            _loser = EGameState.VictoryWater;
            IsActive = true;
        }else if (GameState.GetGameStateFSM().CurrentState == EGameState.VictoryWater){
            _winner = EGameState.VictoryWater;
            _loser = EGameState.VictoryFire;
            IsActive = true;
        }
        
        else{
            IsActive = false;
        }
        
    }
}