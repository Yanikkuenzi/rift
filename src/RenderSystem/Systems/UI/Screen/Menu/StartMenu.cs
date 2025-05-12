using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
using Rift.AudioSystem;
using Rift.Loaders;
using System.Numerics;
using Vector2 = System.Numerics.Vector2;
using Vector4 = System.Numerics.Vector4;

public class StartMenu : IScreenBase
{
    private enum MenuOption
    {
        StartGame = 0,
        Tutorial = 1,
        Story = 2,
        Settings = 3,
        QuitGame = 4
    }

    private readonly string[] _buttonLabels = { "StartGame", "Tutorial", "Story", "Settings", "QuitGame" };
    private int _selectedIndex = 0;
    private bool _isActionTriggered = false;

    public override void Update(GameTime gameTime)
    {
        IsActive = GameState.GetGameStateFSM().CurrentState == EGameState.Menu;
    }

    public override void Draw(GameTime gameTime)
    {
        if (!IsActive) return;

        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;

        float referenceWidth = 1920f;
        float referenceHeight = 1080f;

        float scaleX = screenWidth / referenceWidth;
        float scaleY = screenHeight / referenceHeight;

        float windowWidth = screenWidth / 5.0f;
        float windowHeight = screenHeight / 1.5f;
        Vector2 buttonSize = new Vector2(windowWidth * 0.7f, windowHeight * 0.155f);

        var backgroundTex = AssetLoader.Singleton.GetImGuiPointer("BackgroundMain");
        ImGui.GetBackgroundDrawList().AddImage(
            backgroundTex,
            new Vector2(0, 0),
            new Vector2(screenWidth, screenHeight)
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

        if (ImGui.Begin("StartMenu", windowFlags))
        {
            HandleNavigation();
            
            float cursorPosX = (ImGui.GetWindowWidth() - buttonSize.X) * 0.5f;
            
            ImGui.Dummy(new Vector2(0, windowHeight * 0.15f));
            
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
            case MenuOption.StartGame:
                return isSelected ? "UIFStartGame" : "UIStartGame";
                
            case MenuOption.Tutorial:
                return isSelected ? "UIFTutorial" : "UITutorial";

            case MenuOption.Story:
                return isSelected ? "UIFStory" : "UIStory";
                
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
            case MenuOption.StartGame:
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadGame);
                Logger.Leroy("UI").Information("clicked start game button");
                break;
                
            case MenuOption.Tutorial:
                GameState.GetGameStateFSM().Fire(EGameTrigger.StartTutorial);
                Logger.Leroy("UI").Information("clicked Tutorial button");
                break;
            
            case MenuOption.Story:
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadStory);
                Logger.Leroy("UI").Information("clicked Story button");
                break;
                
            case MenuOption.Settings:
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadSettings);
                Logger.Leroy("UI").Information("clicked options button");
                break;
                
            case MenuOption.QuitGame:
                Logger.Leroy("UI").Information("clicked quit game button");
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
}