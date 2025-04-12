using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
public class SettingsScreen : IScreenBase{

    private EGameState _winner;
    private EGameState _loser;
    public SettingsScreen() {

    }


    public override void Draw(GameTime gameTime)
    {
   
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.VictoryFire){
            IsActive = true;
        }
        else{
            IsActive = false;
        }
        
    }
}