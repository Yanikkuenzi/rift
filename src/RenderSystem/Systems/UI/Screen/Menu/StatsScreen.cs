using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
using Rift.Loaders;
using Rift.RenderSystem.Utils;
using System;
using Vector2 = System.Numerics.Vector2;
using Rift.Enums;

using Rift.UpdateSystem.Systems;
using System.Collections.Generic;



public class StatsScreen : IScreenBase{

    
    public StatsScreen() {

    }


    public override void Draw(GameTime gameTime)
    {
        DrawBackground();
        DrawStatsOverlay();
        DrawStartGameButton();
    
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

    var fullStatsArray = HUDDataCollector.Singleton.PlayerStatsArray;
    var filteredStats = new List<(PlayerStats stats, Rift.Enums.Teams team)>();

    for (int i = 0; i < fullStatsArray.Length; i++)
    {
        var characterComponent = PlayerServices.Singleton.GetCharacterComponent((Rift.Enums.Players)i);
        if (characterComponent.Team != Rift.Enums.Teams.Unassigned)
        {
            filteredStats.Add((fullStatsArray[i], characterComponent.Team));
        }
    }

    float tableWidth = screenWidth * 0.85f;
    float centerX = (screenWidth - tableWidth) / 2f;

    ImGui.SetCursorPos(new System.Numerics.Vector2(centerX, screenHeight * 0.2f));

    if (ImGui.BeginTable("PlayerStatsTable", filteredStats.Count, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg, new System.Numerics.Vector2(tableWidth, 0)))
    {
        // Header row - player names with their team on a new line
        ImGui.TableNextRow();
        for (int i = 0; i < filteredStats.Count; i++)
        {
            ImGui.TableSetColumnIndex(i);
            ImGui.Text(filteredStats[i].stats.Name);
            ImGui.Text(filteredStats[i].team.ToString());
        }

        void AddRow(string label, Func<PlayerStats, int> statGetter)
        {
            ImGui.TableNextRow();
            for (int i = 0; i < filteredStats.Count; i++)
            {
                ImGui.TableSetColumnIndex(i);
                ImGui.Text($"{label}: {statGetter(filteredStats[i].stats)}");
            }
        }

        // Stats rows
        AddRow("Small Orbs", ps => ps.SmallOrbs);
        AddRow("Large Orbs", ps => ps.LargeOrbs);
        AddRow("Small Effects", ps => ps.SmallEffects);
        AddRow("Large Effects", ps => ps.LargeEffects);
        AddRow("Bombs Thrown", ps => ps.BombsThrown);
        AddRow("Stunned", ps => ps.Stunned);


        ImGui.EndTable();
    }

    ImGui.SetWindowFontScale(1.0f);
    ImGui.End();
}

private void DrawStartGameButton()
{
    var startTex = AssetLoader.Singleton.GetImGuiPointer("Start");

    ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                    ImGuiWindowFlags.NoResize |
                                    ImGuiWindowFlags.NoMove |
                                    ImGuiWindowFlags.NoBackground |
                                    ImGuiWindowFlags.NoScrollbar |
                                    ImGuiWindowFlags.NoInputs;

    // Define reference resolution
    float referenceWidth = 1920f;
    float referenceHeight = 1080f;

    // Get current screen resolution
    float screenWidth = DX11Params.Singleton.Width;
    float screenHeight = DX11Params.Singleton.Height;

    // Uniform scaling to maintain consistency across aspect ratios
    float uniformScale = Math.Min(screenWidth / referenceWidth, screenHeight / referenceHeight);

    // Button size at reference scale
    float referenceImageWidth = 274f;
    float referenceImageHeight = 117f;

    // Scaled size
    float imageSizeWidth = referenceImageWidth * uniformScale;
    float imageSizeHeight = referenceImageHeight * uniformScale;

    // Optional margin from bottom
    float bottomMargin = 50f * uniformScale;

    // Center-bottom position
    float posX = (screenWidth - imageSizeWidth) / 2f;
    float posY = screenHeight - imageSizeHeight - bottomMargin;

    Vector2 position = new Vector2(posX, posY);

    ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(0, 0));
    ImGui.SetNextWindowPos(position, ImGuiCond.Always);
    ImGui.SetNextWindowSize(new Vector2(imageSizeWidth, imageSizeHeight), ImGuiCond.Always);
    ImGui.Begin("StartGameButton", windowFlags);
    ImGui.Image(startTex, new Vector2(imageSizeWidth, imageSizeHeight));
    ImGui.End();
    ImGui.PopStyleVar();
}













    
}