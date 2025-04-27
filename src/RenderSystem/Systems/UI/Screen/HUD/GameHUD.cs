using ImGuiNET;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components.FiniteStateMachines;
using Microsoft.Xna.Framework.Input;
using System;
public class GameHUD : IScreenBase{

    public GameHUD() {
    }
    

    public override void Draw(GameTime gameTime)
    {
        DrawProgessbar();

        if (ImGui.Begin("GameHUD"))
        {
            ImGui.Text($"Fire Team: {HUDDataCollector.Singleton.FireProgress}");
            ImGui.Text($"Water Team: {HUDDataCollector.Singleton.WaterProgress}");            
        }
        ImGui.End();
    }

    public override void Update(GameTime gameTime)
    {
        if (GameState.GetGameStateFSM().CurrentState == EGameState.Playing){
            IsActive = true;
        }else{
            IsActive = false;
        }
        
    }

    private void DrawProgessbar(){

    }

       
}