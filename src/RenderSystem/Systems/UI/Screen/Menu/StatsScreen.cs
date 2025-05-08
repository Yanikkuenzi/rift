using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
using System;



public class StatsScreen : IScreenBase{

    
    public StatsScreen() {

    }


    public override void Draw(GameTime gameTime)
    {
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
        // Header row - player names
        ImGui.TableNextRow();
        for (int i = 0; i < statsArray.Length; i++)
        {
            ImGui.TableSetColumnIndex(i);
            ImGui.Text(statsArray[i].Name);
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
        //AddRow("Bombs Thrown", ps => ps.BombsThrown);
        //AddRow("Bombs Hit", ps => ps.BombsHit);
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