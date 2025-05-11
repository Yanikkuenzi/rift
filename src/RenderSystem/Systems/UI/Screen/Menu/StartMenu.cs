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
    // Menu options
    private enum MenuOption
    {
        StartGame = 0,
        Tutorial = 1,
        Story = 2,
        Settings = 3,
        QuitGame = 4
    }

    private readonly string[] _buttonLabels = { "StartGame", "Tutorial", "Story", "Settings", "QuitGame" };
    private int _selectedIndex = 0; // Initialize to first option
    private bool _isActionTriggered = false;

    public override void Update(GameTime gameTime)
    {
        IsActive = GameState.GetGameStateFSM().CurrentState == EGameState.Menu;
    }

    public override void Draw(GameTime gameTime)
    {
        if (!IsActive) return;

        // Set up window parameters
        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;

        float referenceWidth = 1920f;
        float referenceHeight = 1000f;

        float scaleX = screenWidth / referenceWidth;
        float scaleY = screenHeight / referenceHeight;

        float windowWidth = screenWidth / 5.0f;
        float windowHeight = screenHeight / 1.5f;
        Vector2 buttonSize = new Vector2(windowWidth * 0.88f, windowHeight * 0.175f);

        // Draw background
        var backgroundTex = AssetLoader.Singleton.GetImGuiPointer("BackgroundMain");
        ImGui.GetBackgroundDrawList().AddImage(
            backgroundTex,
            new Vector2(0, 0),
            new Vector2(screenWidth, screenHeight)
        );

        // Configure window
        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar | 
                                      ImGuiWindowFlags.NoResize | 
                                      ImGuiWindowFlags.NoMove | 
                                      ImGuiWindowFlags.NoBackground |
                                      ImGuiWindowFlags.NoScrollbar;
        
        ImGui.SetNextWindowPos(new Vector2((screenWidth - windowWidth) * 0.5f, (screenHeight - windowHeight) * 0.5f));
        ImGui.SetNextWindowSize(new Vector2(windowWidth, windowHeight));
        
        // Critical: Set all outline sizes to zero
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 0.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.ChildBorderSize, 0.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.PopupBorderSize, 0.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.TabBorderSize, 0.0f);

        // Make all possible borders transparent
        ImGui.PushStyleColor(ImGuiCol.Border, new Vector4(0, 0, 0, 0));
        ImGui.PushStyleColor(ImGuiCol.BorderShadow, new Vector4(0, 0, 0, 0));

        if (ImGui.Begin("StartMenu", windowFlags))
        {
            // Handle navigation
            HandleNavigation();
            
            // Draw all menu buttons
            float cursorPosX = (ImGui.GetWindowWidth() - buttonSize.X) * 0.5f;
            DrawMenuButtons(cursorPosX, buttonSize);
            
            ImGui.End();
        }

        // Pop all style modifications
        ImGui.PopStyleColor(2);
        ImGui.PopStyleVar(5);

        // Handle action if triggered
        if (_isActionTriggered)
        {
            HandleButtonAction((MenuOption)_selectedIndex);
            _isActionTriggered = false;
        }
    }

    private void HandleNavigation()
    {
        bool navActive = ImGui.GetIO().NavActive;
        
        // Handle controller/keyboard navigation
        if (navActive)
        {
            bool upPressed = ImGui.IsKeyPressed(ImGuiKey.GamepadDpadUp) || ImGui.IsKeyPressed(ImGuiKey.UpArrow);
            bool downPressed = ImGui.IsKeyPressed(ImGuiKey.GamepadDpadDown) || ImGui.IsKeyPressed(ImGuiKey.DownArrow);
            bool selectPressed = ImGui.IsKeyPressed(ImGuiKey.GamepadFaceDown) || ImGui.IsKeyPressed(ImGuiKey.Enter) || 
                                ImGui.IsKeyPressed(ImGuiKey.Space) || ImGui.IsKeyPressed(ImGuiKey.GamepadStart);
            
            if (upPressed)
            {
                // Navigate up with wrap-around
                int previousIndex = _selectedIndex;
                _selectedIndex = (_selectedIndex - 1 + _buttonLabels.Length) % _buttonLabels.Length;
                
                if (_selectedIndex != previousIndex)
                {
                    PlayNavigationSound();
                }
            }
            else if (downPressed)
            {
                // Navigate down with wrap-around
                int previousIndex = _selectedIndex;
                _selectedIndex = (_selectedIndex + 1) % _buttonLabels.Length;
                
                if (_selectedIndex != previousIndex)
                {
                    PlayNavigationSound();
                }
            }
            
            // Check for selection input
            if (selectPressed)
            {
                _isActionTriggered = true;
                PlayClickSound();
            }
        }
    }

    private void DrawMenuButtons(float cursorPosX, Vector2 buttonSize)
    {
        // Draw each menu button
        for (int i = 0; i < _buttonLabels.Length; i++)
        {
            MenuOption option = (MenuOption)i;
            
            // Add spacing between buttons (but not before the first one)
            if (i > 0) ImGui.Spacing();
            
            // Set position for this button
            ImGui.SetCursorPosX(cursorPosX);
            
            // Push unique ID for this button
            ImGui.PushID(_buttonLabels[i]);
            
            // Determine if this button is the current selection
            bool isSelected = _selectedIndex == i;
            
            // Get the appropriate texture based on selection state
            string textureName = GetButtonTexture(option, isSelected);
            var buttonTexture = AssetLoader.Singleton.GetImGuiPointer(textureName);
            
            // Save cursor position before invisible button
            Vector2 buttonPos = ImGui.GetCursorPos();
            
            // Create invisible button for mouse interaction (same size as image)
            ImGui.InvisibleButton(_buttonLabels[i], buttonSize);
            
            // Draw the image at the original saved position
            ImGui.SetCursorPos(buttonPos);
            ImGui.Image(buttonTexture, buttonSize);
            
            // Handle mouse hover and click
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
        // Return the appropriate texture name based on the button and selection state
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