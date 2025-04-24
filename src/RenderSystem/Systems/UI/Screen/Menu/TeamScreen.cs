using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;


public class TeamScreen : IScreenBase{

    public TeamScreen() {

    }


    public override void Draw(GameTime gameTime)
    {
    
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.Menu)
        {
            IsActive = true;
        }

        else{
            IsActive = false;
        }
        
    }

}