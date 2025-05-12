using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using Rift.AudioSystem;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Vector2 = System.Numerics.Vector2;
using Vector4 = System.Numerics.Vector4;

public class SettingsScreen : IScreenBase
{
    private List<(int, int)> CurrentResolutions;
    private string[] ResolutionNames = {""};
    private int CurrentResolutionIndex = 0;
    private int PreviousResolutionIndex = 0;
    private bool _isComboOpen = false;
    private int _selectedButtonIndex = 0;
    private const int BUTTON_COUNT = 3;
    private bool _isTogglingFullscreen = false;
    private int _framesSinceFullscreenToggle = 0;
    
    public SettingsScreen() 
    {
        RefreshResolutionData();
    }
    
    private void RefreshResolutionData()
    {
        if (_isTogglingFullscreen) return;
        
        this.CurrentResolutions = DX11Params.Singleton.CurrentResolutions;
        this.CurrentResolutionIndex = DX11Params.Singleton.CurrentResolutionIndex;
        ResolutionNames = CurrentResolutions
            .Select(r => $"{r.Item1} x {r.Item2}")
            .ToArray();
        PreviousResolutionIndex = CurrentResolutionIndex;
    }
    
    public override void Draw(GameTime gameTime)
    {
        if (!IsActive) return;
        
        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;

        var backgroundTex = AssetLoader.Singleton.GetImGuiPointer("BackgroundMain");
        ImGui.GetBackgroundDrawList().AddImage(
            backgroundTex,
            new Vector2(0, 0),
            new Vector2(screenWidth, screenHeight)
        );
        
        float windowWidth = 500f;
        float windowHeight = 400f;
        
        ImGui.SetNextWindowPos(new Vector2((screenWidth - windowWidth) * 0.5f, (screenHeight - windowHeight) * 0.5f));
        ImGui.SetNextWindowSize(new Vector2(windowWidth, windowHeight));
        
        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoResize | 
                                      ImGuiWindowFlags.NoMove | 
                                      ImGuiWindowFlags.NoCollapse |
                                      ImGuiWindowFlags.NoScrollbar;
        
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 2.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding, 5.0f);
        
        if (ImGui.Begin("Graphics Settings", windowFlags))
        {
            HandleNavigation();
            
            ImGui.Dummy(new Vector2(0, 20));
            
            ImGui.PushID("ResolutionCombo");
            bool isResolutionSelected = _selectedButtonIndex == 0;
            if (isResolutionSelected)
            {
                ImGui.PushStyleColor(ImGuiCol.FrameBg, new Vector4(0.3f, 0.3f, 0.8f, 1.0f));
            }
            
            if (!_isTogglingFullscreen)
            {
                PreviousResolutionIndex = CurrentResolutionIndex;
            }
            
            if (ImGui.BeginCombo("Resolution", ResolutionNames[CurrentResolutionIndex]))
            {
                _isComboOpen = true;
                for (int i = 0; i < ResolutionNames.Length; i++)
                {
                    bool isSelected = (i == CurrentResolutionIndex);
                    if (ImGui.Selectable(ResolutionNames[i], isSelected))
                    {
                        CurrentResolutionIndex = i;
                        PlayClickSound();
                    }
                    if (isSelected)
                        ImGui.SetItemDefaultFocus();
                }
                ImGui.EndCombo();
            }
            else
            {
                _isComboOpen = false;
            }
            
            if (isResolutionSelected)
            {
                ImGui.PopStyleColor();
            }
            ImGui.PopID();
            
            ImGui.Dummy(new Vector2(0, 30));
            
            ImGui.PushID("ToggleFullscreen");
            bool isFullscreenSelected = _selectedButtonIndex == 1;
            if (isFullscreenSelected)
            {
                ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.3f, 0.3f, 0.8f, 1.0f));
                ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.4f, 0.4f, 0.9f, 1.0f));
            }
            
            if (ImGui.Button("Toggle FullScreen", new Vector2(200, 40)))
            {
                _isTogglingFullscreen = true;
                _framesSinceFullscreenToggle = 0;
                PlayClickSound();
            }
            
            if (isFullscreenSelected)
            {
                ImGui.PopStyleColor(2);
            }
            ImGui.PopID();
            
            ImGui.Dummy(new Vector2(0, 50));
            ImGui.Separator();
            ImGui.Dummy(new Vector2(0, 20));
            
            ImGui.PushID("BackButton");
            bool isBackSelected = _selectedButtonIndex == 2;
            if (isBackSelected)
            {
                ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.8f, 0.3f, 0.3f, 1.0f));
                ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.9f, 0.4f, 0.4f, 1.0f));
            }
            
            if (ImGui.Button("Back to Menu", new Vector2(150, 40)))
            {
                PlayClickSound();
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadMenu);
            }
            
            if (isBackSelected)
            {
                ImGui.PopStyleColor(2);
            }
            ImGui.PopID();
            
            ImGui.End();
        }
        
        ImGui.PopStyleVar(2);
        
        if (!_isTogglingFullscreen && CurrentResolutionIndex != PreviousResolutionIndex)
        {
            (int rWidth, int rHeight) = CurrentResolutions[CurrentResolutionIndex];
            DX11Params.Singleton.ResetResolution(rWidth, rHeight);
        }
    }
    
    private void HandleNavigation()
    {
        if (_isComboOpen) return;
        
        bool navActive = ImGui.GetIO().NavActive;
        
        bool upPressed = ImGui.IsKeyPressed(ImGuiKey.GamepadDpadUp) || ImGui.IsKeyPressed(ImGuiKey.UpArrow);
        bool downPressed = ImGui.IsKeyPressed(ImGuiKey.GamepadDpadDown) || ImGui.IsKeyPressed(ImGuiKey.DownArrow);
        bool selectPressed = ImGui.IsKeyPressed(ImGuiKey.GamepadFaceDown) || ImGui.IsKeyPressed(ImGuiKey.Enter) || 
                            ImGui.IsKeyPressed(ImGuiKey.Space) || ImGui.IsKeyPressed(ImGuiKey.GamepadStart);
        bool backPressed = ImGui.IsKeyPressed(ImGuiKey.GamepadFaceRight) || ImGui.IsKeyPressed(ImGuiKey.Escape);
        
        if (upPressed)
        {
            _selectedButtonIndex = (_selectedButtonIndex - 1 + BUTTON_COUNT) % BUTTON_COUNT;
            PlayNavigationSound();
        }
        else if (downPressed)
        {
            _selectedButtonIndex = (_selectedButtonIndex + 1) % BUTTON_COUNT;
            PlayNavigationSound();
        }
        
        if (selectPressed)
        {
            switch (_selectedButtonIndex)
            {
                case 0:
                    break;
                case 1:
                    _isTogglingFullscreen = true;
                    _framesSinceFullscreenToggle = 0;
                    PlayClickSound();
                    break;
                case 2:
                    PlayClickSound();
                    GameState.GetGameStateFSM().Fire(EGameTrigger.LoadMenu);
                    break;
            }
        }
        
        if (backPressed)
        {
            PlayClickSound();
            GameState.GetGameStateFSM().Fire(EGameTrigger.LoadMenu);
        }
    }
    
    public override void Update(GameTime gameTime)
    {  
        IsActive = GameState.GetGameStateFSM().CurrentState == EGameState.Settings;
        
        if (_isTogglingFullscreen)
        {
            _framesSinceFullscreenToggle++;
            
            if (_framesSinceFullscreenToggle == 2)
            {
                DX11Params.Singleton.ToggleFullScreen();
            }
            else if (_framesSinceFullscreenToggle >= 5)
            {
                _isTogglingFullscreen = false;
                RefreshResolutionData();
            }
        }
    }
    
    private void PlayClickSound()
    {
        FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
    }

    private void PlayNavigationSound()
    {
        FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.NavigationClick);
    }
}