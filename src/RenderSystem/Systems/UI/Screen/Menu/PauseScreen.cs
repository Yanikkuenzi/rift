using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
using Vector2 = System.Numerics.Vector2;
using Vector4 = System.Numerics.Vector4;
using Rift.Loaders;
using Rift.AudioSystem;
using System;

public class PauseScreen : IScreenBase
{
    public PauseScreen() { }
    bool settingsFlag = false;

    private enum MenuOption
    {
        Resume = 0,
        MainMenu = 1,
        Settings = 2,
        QuitGame = 3
    }

    private readonly string[] _buttonLabels = { "Resume", "MainMenu", "Settings", "QuitGame" };
    private int _selectedIndex = 0;
    private bool _isActionTriggered = false;

    public override void Update(GameTime gameTime)
    {
        IsActive = (GameState.GetGameStateFSM().CurrentState == EGameState.Pausing);
    }

    public override void Draw(GameTime gameTime)
    {
        if (!IsActive) return;
        DrawControllerOverlay(); 
        DrawUI();
    }

    private void DrawUI()
    {
        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;

        float referenceWidth = 1920f;
        float referenceHeight = 1000f;

        float scaleX = screenWidth / referenceWidth;
        float scaleY = screenHeight / referenceHeight;

        float windowWidth = screenWidth / 5.0f;
        float windowHeight = screenHeight / 1.5f;
        Vector2 buttonSize = new Vector2(windowWidth * 0.88f, windowHeight * 0.175f);

        ImGui.GetBackgroundDrawList().AddRectFilled(
            new Vector2(0, 0),
            new Vector2(screenWidth, screenHeight),
            ImGui.GetColorU32(new Vector4(0f, 0f, 0f, 0.85f))
        );

        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar | 
                                       ImGuiWindowFlags.NoResize | 
                                       ImGuiWindowFlags.NoMove | 
                                       ImGuiWindowFlags.NoBackground |
                                       ImGuiWindowFlags.NoScrollbar;
        
        ImGui.SetNextWindowPos(new Vector2((screenWidth - windowWidth) * 0.5f, (screenHeight - windowHeight) * 0.5f));
        ImGui.SetNextWindowSize(new Vector2(windowWidth, windowHeight));
        
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 0.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.ChildBorderSize, 0.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.PopupBorderSize, 0.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.TabBorderSize, 0.0f);

        ImGui.PushStyleColor(ImGuiCol.Border, new Vector4(0, 0, 0, 0));
        ImGui.PushStyleColor(ImGuiCol.BorderShadow, new Vector4(0, 0, 0, 0));

        if (ImGui.Begin("PauseMenu", windowFlags))
        {
            HandleNavigation();
            
            float cursorPosX = (ImGui.GetWindowWidth() - buttonSize.X) * 0.5f;
            float totalButtonsHeight = buttonSize.Y * 4 + ImGui.GetStyle().ItemSpacing.Y * 3;
            float startY = (ImGui.GetWindowHeight() - totalButtonsHeight) * 0.5f;
            
            ImGui.SetCursorPosY(startY);
            DrawMenuButtons(cursorPosX, buttonSize);
            
            ImGui.End();
        }

        ImGui.PopStyleColor(2);
        ImGui.PopStyleVar(5);

        if (_isActionTriggered)
        {
            HandleButtonAction((MenuOption)_selectedIndex);
            _isActionTriggered = false;
        }
    }

    private void HandleNavigation()
    {
        bool navActive = ImGui.GetIO().NavActive;
        
        if (navActive)
        {
            bool upPressed = ImGui.IsKeyPressed(ImGuiKey.GamepadDpadUp) || ImGui.IsKeyPressed(ImGuiKey.UpArrow);
            bool downPressed = ImGui.IsKeyPressed(ImGuiKey.GamepadDpadDown) || ImGui.IsKeyPressed(ImGuiKey.DownArrow);
            bool selectPressed = ImGui.IsKeyPressed(ImGuiKey.GamepadFaceDown) || ImGui.IsKeyPressed(ImGuiKey.Enter) || 
                                ImGui.IsKeyPressed(ImGuiKey.Space) || ImGui.IsKeyPressed(ImGuiKey.GamepadStart);
            
            if (upPressed)
            {
                int previousIndex = _selectedIndex;
                _selectedIndex = (_selectedIndex - 1 + _buttonLabels.Length) % _buttonLabels.Length;
                
                if (_selectedIndex != previousIndex)
                {
                    PlayNavigationSound();
                }
            }
            else if (downPressed)
            {
                int previousIndex = _selectedIndex;
                _selectedIndex = (_selectedIndex + 1) % _buttonLabels.Length;
                
                if (_selectedIndex != previousIndex)
                {
                    PlayNavigationSound();
                }
            }
            
            if (selectPressed)
            {
                _isActionTriggered = true;
                PlayClickSound();
            }
        }
    }

    private void DrawMenuButtons(float cursorPosX, Vector2 buttonSize)
    {
        for (int i = 0; i < _buttonLabels.Length; i++)
        {
            MenuOption option = (MenuOption)i;
            
            if (i > 0) ImGui.Spacing();
            
            ImGui.SetCursorPosX(cursorPosX);
            
            ImGui.PushID(_buttonLabels[i]);
            
            bool isSelected = _selectedIndex == i;
            
            string textureName = GetButtonTexture(option, isSelected);
            var buttonTexture = AssetLoader.Singleton.GetImGuiPointer(textureName);
            
            Vector2 buttonPos = ImGui.GetCursorPos();
            
            ImGui.InvisibleButton(_buttonLabels[i], buttonSize);
            
            ImGui.SetCursorPos(buttonPos);
            ImGui.Image(buttonTexture, buttonSize);
            
            if (ImGui.IsItemHovered() && _selectedIndex != i)
            {
                _selectedIndex = i;
                PlayNavigationSound();
            }
            
            if (ImGui.IsItemClicked())
            {
                HandleButtonAction(option);
                PlayClickSound();
            }
            
            ImGui.PopID();
        }
    }

    private string GetButtonTexture(MenuOption option, bool isSelected)
    {
        switch (option)
        {
            case MenuOption.Resume:
                return isSelected ? "UIFResume" : "UIResume";
                
            case MenuOption.MainMenu:
                return isSelected ? "UIFMainMenu" : "UIMainMenu";
                
            case MenuOption.Settings:
                return isSelected ? "UIFSettings" : "UISettings";
                
            case MenuOption.QuitGame:
                return isSelected ? "UIFQuitGame" : "UIQuitGame";
                
            default:
                return "UIStartGame";
        }
    }

    private void HandleButtonAction(MenuOption option)
    {
        switch (option)
        {
            case MenuOption.Resume:
                if (GameState.GetGameStateFSM().previousState == EGameState.Tutorial)
                {
                    GameState.GetGameStateFSM().Fire(EGameTrigger.UnpauseTutorial);
                }
                else
                {
                    GameState.GetGameStateFSM().Fire(EGameTrigger.Unpause);
                }

                GameState.Singleton.Unpause();
                PlayClickSound();
                Logger.Leroy("UI").Information("clicked Resume Button");
                break;
                
            case MenuOption.MainMenu:
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadMenu);
                PlayClickSound();
                Logger.Leroy("UI").Information("clicked Main Menu button");
                break;
                
            case MenuOption.Settings:
                settingsFlag = !settingsFlag;
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadSettings);
                PlayClickSound();
                Logger.Leroy("UI").Information("clicked options button");
                break;
                
            case MenuOption.QuitGame:
                Logger.Leroy("UI").Information("clicked quit game button");
                PlayClickSound();
                GameState.GetGameStateFSM().Fire(EGameTrigger.QuitGame);
                break;
        }
    }

    private void PlayClickSound()
    {
        FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
    }

    private void PlayNavigationSound()
    {
        FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.NavigationClick);
    }

    private void DrawControllerOverlay()
    {
        var controller = AssetLoader.Singleton.GetImGuiPointer("ControllerText");
        var iconLegend = AssetLoader.Singleton.GetImGuiPointer("IconLegend");
        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                      ImGuiWindowFlags.NoResize |
                                      ImGuiWindowFlags.NoMove |
                                      ImGuiWindowFlags.NoBackground |
                                      ImGuiWindowFlags.NoScrollbar |
                                      ImGuiWindowFlags.NoInputs;
        float referenceWidth = 1920f;
        float referenceHeight = 1080f;
        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;
        float scaleX = screenWidth / referenceWidth * 1.5f;
        float scaleY = screenHeight / referenceHeight * 1.5f;
        float scale = Math.Min(scaleX, scaleY);

        float sizeMultiplier = 0.15f;
        Vector2 baseImageSize = new Vector2(2830, 1700);
        Vector2 imageSize = new Vector2(baseImageSize.X * scale * sizeMultiplier, baseImageSize.Y * scale * sizeMultiplier);

        float padding = 50 * scale;

        Vector2 controllerPos = new Vector2(
            screenWidth - imageSize.X - padding,
            screenHeight - imageSize.Y - padding
        );

        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(0, 0));
        ImGui.SetNextWindowPos(controllerPos);
        ImGui.SetNextWindowSize(imageSize);
        if (ImGui.Begin("ControllerOverlay", windowFlags))
        {
            ImGui.Image(controller, imageSize);
            ImGui.End();
        }

        ImGui.PopStyleVar();

        sizeMultiplier = 0.12f;
        baseImageSize = new Vector2(3780, 2664);
        imageSize = new Vector2(baseImageSize.X * scale * sizeMultiplier, baseImageSize.Y * scale * sizeMultiplier);

        Vector2 iconLegendPos = new Vector2(
            padding,
            screenHeight - imageSize.Y - padding
        );

        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(0, 0));
        ImGui.SetNextWindowPos(iconLegendPos);
        ImGui.SetNextWindowSize(imageSize);
        if (ImGui.Begin("IconLegendOverlay", windowFlags))
        {
            ImGui.Image(iconLegend, imageSize);
            ImGui.End();
        }
        ImGui.PopStyleVar();
    }
}