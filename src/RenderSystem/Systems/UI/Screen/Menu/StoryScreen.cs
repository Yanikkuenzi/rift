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
using System.Security.Permissions;


public class StoryScreen : IScreenBase{

    private bool previous_state = false;


    public StoryScreen() {
     

    }

  

   

    public override void Draw(GameTime gameTime)
    {
        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;
       var backgroundTex = AssetLoader.Singleton.GetImGuiPointer("story");
        ImGui.GetBackgroundDrawList().AddImage(
            backgroundTex,
            new Vector2(0, 0),
            new Vector2(screenWidth, screenHeight)
        );
        previous_state = true;

        



    
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.Story)
        {
            IsActive = true;
            
        }

        else{
            IsActive = false;
            if (previous_state == true) {
                previous_state = false;
                FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
            }
        }
        
    }

    

}