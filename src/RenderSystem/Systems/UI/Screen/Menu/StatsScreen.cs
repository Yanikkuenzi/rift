using ImGuiNET;
using Microsoft.Xna.Framework;

using Rift.Components.FiniteStateMachines;
public class StatsScreen : IScreenBase{

    
    public StatsScreen() {

    }


    public override void Draw(GameTime gameTime)
{
    // Get the window size
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.Stats){
            
            IsActive = true;
        }
        
        else{
            IsActive = false;
        }
        
    }

    
}