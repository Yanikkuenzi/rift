using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
using System.Collections.Generic;
using System.Linq;
public class SettingsScreen : IScreenBase{

    private EGameState _winner;
    private EGameState _loser;
    public SettingsScreen() {
        this.CurrentResolutions = DX11Params.Singleton.CurrentResolutions;
        this.CurrentResolutionIndex = DX11Params.Singleton.CurrentResolutionIndex;
        ResolutionNames = CurrentResolutions
            .Select(r => $"{r.Item1} x {r.Item2}")
            .ToArray();
    }

    string[] ResolutionNames = {""};
    int CurrentResolutionIndex = 0;
    int PreviousResolutionIndex = 0;
    List<(int, int)> CurrentResolutions;


    public override void Draw(GameTime gameTime)
    {

                      
    ImGui.Begin("Graphcs Settings!");

      PreviousResolutionIndex = CurrentResolutionIndex;
        if (ImGui.BeginCombo("Resolution", ResolutionNames[CurrentResolutionIndex]))
        {
        for (int i = 0; i < ResolutionNames.Length; i++)
        {
            bool isSelected = (i == CurrentResolutionIndex);
            if (ImGui.Selectable(ResolutionNames[i], isSelected))
            {
                CurrentResolutionIndex = i;
            }

            if (isSelected)
                ImGui.SetItemDefaultFocus();
        }
        ImGui.EndCombo();
        }

        if (ImGui.Button("Toggle FullScreen Resolution")){
            DX11Params.Singleton.ToggleFullScreen();
        }
        ImGui.End();

        if (CurrentResolutionIndex != PreviousResolutionIndex){
            (int rWidth, int rHeight) = CurrentResolutions[CurrentResolutionIndex];
            DX11Params.Singleton.ResetResolution(rWidth, rHeight);
        }
        
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.Settings){
            IsActive = true;
        }
        else{
            IsActive = false;
        }
        
    }
}