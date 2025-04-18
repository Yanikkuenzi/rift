using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;


public class CharacterScreen : IScreenBase{

    public CharacterScreen() {

    }


    public override void Draw(GameTime gameTime)
    {
    
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.CharacterChoice)
        {
            IsActive = true;
        }

        else{
            IsActive = false;
        }
        
    }
}