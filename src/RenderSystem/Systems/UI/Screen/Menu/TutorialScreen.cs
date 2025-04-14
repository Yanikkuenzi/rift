using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;


public class TutorialScreen : IScreenBase{

    public TutorialScreen() {

    }


    public override void Draw(GameTime gameTime)
    {
    
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.Tutorial)
        {
            IsActive = true;
        }

        else{
            IsActive = false;
        }
        
    }
}