using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
using Rift.Loaders;
using Rift.RenderSystem.Utils;
using System;
using Vector2 = System.Numerics.Vector2;
using Rift.Enums;

using Rift.UpdateSystem.Systems;



public class StatsScreen : IScreenBase{

    
    public StatsScreen() {

    }


    public override void Draw(GameTime gameTime)
    {
        DrawBackground();
        DrawStatsOverlay();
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

    private void DrawBackground()
    {
        var backgroundTex = AssetLoader.Singleton.GetImGuiPointer("TeamScreen");
    
        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;
    
        ImGui.GetBackgroundDrawList().AddImage(
        backgroundTex,
        new Vector2(0, 0), 
        new Vector2(screenWidth, screenHeight)
        );
    }

   public void DrawStatsOverlay()
{
    ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                   ImGuiWindowFlags.NoResize |
                                   ImGuiWindowFlags.NoMove |
                                   ImGuiWindowFlags.NoBackground |
                                   ImGuiWindowFlags.NoScrollbar;

    float screenWidth = DX11Params.Singleton.Width;
    float screenHeight = DX11Params.Singleton.Height;
    float fontScale = 3.0f;

    ImGui.SetNextWindowPos(new System.Numerics.Vector2(0, 0));
    ImGui.SetNextWindowSize(new System.Numerics.Vector2(screenWidth, screenHeight));
    ImGui.Begin("StatsOverlay", windowFlags);

    ImGui.SetWindowFontScale(fontScale);

    var statsArray = HUDDataCollector.Singleton.PlayerStatsArray;
    float tableWidth = screenWidth * 0.85f;
    float centerX = (screenWidth - tableWidth) / 2f;

    ImGui.SetCursorPos(new System.Numerics.Vector2(centerX, screenHeight * 0.2f));

    if (ImGui.BeginTable("PlayerStatsTable", statsArray.Length, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg, new System.Numerics.Vector2(tableWidth, 0)))
    {
        // Header row - player names with their team
        ImGui.TableNextRow();
        for (int i = 0; i < statsArray.Length; i++)
        {
            ImGui.TableSetColumnIndex(i);
            // Get the team of the player using GetCharacterComponent method
            var characterComponent = PlayerServices.Singleton.GetCharacterComponent((Rift.Enums.Players)i); 
            ImGui.Text($"{statsArray[i].Name} ({characterComponent.Team})");
        }

        void AddRow(string label, Func<PlayerStats, int> statGetter)
        {
            ImGui.TableNextRow();
            for (int i = 0; i < statsArray.Length; i++)
            {
                ImGui.TableSetColumnIndex(i);
                ImGui.Text($"{label}: {statGetter(statsArray[i])}");
            }
        }

        // Stats rows
        AddRow("Small Orbs", ps => ps.SmallOrbs);
        AddRow("Large Orbs", ps => ps.LargeOrbs);
        AddRow("Small Effects", ps => ps.SmallEffects);
        AddRow("Large Effects", ps => ps.LargeEffects);
        AddRow("Stunned", ps => ps.Stunned);

        ImGui.EndTable();
    }

    ImGui.SetWindowFontScale(1.0f);
    ImGui.End();
}





    
}