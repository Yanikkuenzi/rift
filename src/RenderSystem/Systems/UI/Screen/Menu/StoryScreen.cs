using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
using Rift.Loaders;
using Vector2 = System.Numerics.Vector2;
using Vector4 = System.Numerics.Vector4;
using Rift.Config;
using Rift.RenderSystem.Utils;
using System.Numerics;
using Rift.AudioSystem;
using System;


public class StoryScreen : IScreenBase{


    public StoryScreen() {
     

    }

  

   

    public override void Draw(GameTime gameTime)
    {
       

        



    
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.Story)
        {
            IsActive = true;
            
        }

        else{
            IsActive = false;
        }
        
    }

    

}