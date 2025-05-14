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
using System;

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
    
    private EGameState _previousState;
    
    // UI Scaling constants
    private const float BASE_WINDOW_WIDTH = 500f;
    private const float BASE_WINDOW_HEIGHT = 400f;
    private const float BASE_BUTTON_WIDTH = 200f;
    private const float BASE_BUTTON_HEIGHT = 40f;
    private const float BASE_BACK_BUTTON_WIDTH = 150f;
    private const float FULLSCREEN_SCALE_FACTOR = 1.5f; // 50% larger in fullscreen
    
    public SettingsScreen() 
    {
        RefreshResolutionData();
    }
    
    private float GetUIScale()
    {
        // Base scale on resolution
        float baseScale = 1.0f;
        float currentHeight = DX11Params.Singleton.Height;
        
        // Scale based on height compared to 1080p baseline
        baseScale = currentHeight / 1080f;
        
        // Apply additional scaling for fullscreen
        if (DX11Params.Singleton.IsFullScreen)
        {
            baseScale *= FULLSCREEN_SCALE_FACTOR;
        }
        
        // Clamp to reasonable values
        return Math.Clamp(baseScale, 0.8f, 2.5f);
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
        float uiScale = GetUIScale();

        var backgroundTex = AssetLoader.Singleton.GetImGuiPointer("BackgroundMain");
        ImGui.GetBackgroundDrawList().AddImage(
            backgroundTex,
            new Vector2(0, 0),
            new Vector2(screenWidth, screenHeight)
        );
        
        // Scale window dimensions
        float windowWidth = BASE_WINDOW_WIDTH * uiScale;
        float windowHeight = BASE_WINDOW_HEIGHT * uiScale;
        
        ImGui.SetNextWindowPos(new Vector2((screenWidth - windowWidth) * 0.5f, (screenHeight - windowHeight) * 0.5f));
        ImGui.SetNextWindowSize(new Vector2(windowWidth, windowHeight));
        
        // Scale font
        float originalFontScale = ImGui.GetFont().Scale;
        ImGui.GetFont().Scale = uiScale;
        ImGui.PushFont(ImGui.GetFont());
        
        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoResize | 
                                      ImGuiWindowFlags.NoMove | 
                                      ImGuiWindowFlags.NoCollapse |
                                      ImGuiWindowFlags.NoScrollbar;
        
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 2.0f * uiScale);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding, 5.0f * uiScale);
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(8 * uiScale, 4 * uiScale));
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, new Vector2(4 * uiScale, 3 * uiScale));
        
        if (ImGui.Begin("Graphics Settings", windowFlags))
        {
            HandleNavigation();
            
            ImGui.Dummy(new Vector2(0, 20 * uiScale));
            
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
            
            ImGui.SetNextItemWidth(windowWidth * 0.8f);
            if (!DX11Params.Singleton.IsFullScreen)
            {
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
            }
            else
            {
                // Draw disabled combo text
                ImGui.TextColored(new Vector4(0.5f, 0.5f, 0.5f, 1.0f), ResolutionNames[CurrentResolutionIndex]);
            }

            
            if (isResolutionSelected)
            {
                ImGui.PopStyleColor();
            }
            ImGui.PopID();
            
            ImGui.Dummy(new Vector2(0, 30 * uiScale));
            
            ImGui.PushID("ToggleFullscreen");
            bool isFullscreenSelected = _selectedButtonIndex == 1;
            if (isFullscreenSelected)
            {
                ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.3f, 0.3f, 0.8f, 1.0f));
                ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.4f, 0.4f, 0.9f, 1.0f));
            }
            
            Vector2 toggleButtonSize = new Vector2(BASE_BUTTON_WIDTH * uiScale, BASE_BUTTON_HEIGHT * uiScale);
            if (ImGui.Button("Toggle FullScreen", toggleButtonSize))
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
            
            ImGui.Dummy(new Vector2(0, 50 * uiScale));
            ImGui.Separator();
            ImGui.Dummy(new Vector2(0, 20 * uiScale));
            
            ImGui.PushID("BackButton");
            bool isBackSelected = _selectedButtonIndex == 2;
            if (isBackSelected)
            {
                ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.8f, 0.3f, 0.3f, 1.0f));
                ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.9f, 0.4f, 0.4f, 1.0f));
            }
            
            Vector2 backButtonSize = new Vector2(BASE_BACK_BUTTON_WIDTH * uiScale, BASE_BUTTON_HEIGHT * uiScale);
            if (ImGui.Button("Back", backButtonSize))
            {
                PlayClickSound();
                ExitSettings();
            }
            
            if (isBackSelected)
            {
                ImGui.PopStyleColor(2);
            }
            ImGui.PopID();
            
            ImGui.End();
        }
        
        ImGui.PopStyleVar(4);
        
        // Restore original font scale
        ImGui.GetFont().Scale = originalFontScale;
        ImGui.PopFont();
        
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
                    ExitSettings();
                    break;
            }
        }
        
        if (backPressed)
        {
            PlayClickSound();
            ExitSettings();
        }
    }
    
    public override void Update(GameTime gameTime)
    {  
        if (!IsActive && GameState.GetGameStateFSM().CurrentState == EGameState.Settings)
        {
            _previousState = GameState.GetGameStateFSM().previousState;
        }
        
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

        RefreshResolutionData();
    }
    
    private void ExitSettings()
    {
        switch (_previousState)
        {
            case EGameState.Menu:
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadMenu);
                break;
            case EGameState.Playing:
                GameState.GetGameStateFSM().Fire(EGameTrigger.Unpause);
                break;
            case EGameState.Pausing:
                // When coming from pause, we need to use LoadMenu to get back to pause
                // or a specific trigger that transitions from Settings to Pausing
                GameState.GetGameStateFSM().Fire(EGameTrigger.QuitSettings);
                break;
            case EGameState.Tutorial:
                GameState.GetGameStateFSM().Fire(EGameTrigger.UnpauseTutorial);
                break;
            // Add more cases if needed for other states
            default:
                // Fallback to menu if we don't have a specific way to return
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadMenu);
                break;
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