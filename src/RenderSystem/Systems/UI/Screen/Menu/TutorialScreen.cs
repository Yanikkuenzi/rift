using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
using Rift.Loaders;
using Vector2 = System.Numerics.Vector2;
using Vector4 = System.Numerics.Vector4;
using Rift.Config;
using Rift.RenderSystem.Utils;
using System.Numerics;
using Rift.AudioSystem;


public class TutorialScreen : IScreenBase{

    private TutorialState currentTutorialState = TutorialState.Inactive;

    public TutorialScreen() {

    }

    private enum MenuOption
    {
        
        MainMenu = 0,
        QuitGame = 1
    }

    private readonly string[] _buttonLabels = { "MainMenu", "QuitGame" };
    private int _selectedIndex = 0; // Initialize to first option
    private bool _isActionTriggered = false;


    public override void Draw(GameTime gameTime)
    {
        currentTutorialState = GameState.GetTutorialStateFSM().CurrentState;

        



        switch(currentTutorialState)
        {
            case TutorialState.Inactive:
                
                
                break;
            case TutorialState.Loading:
                
                break;
            case TutorialState.Intro:
                DrawTutorialImage("TUT1Intro");
                break;
            case TutorialState.Movement:
                DrawTutorialImage("TUT2Mov");
                break;
            case TutorialState.Item:
                DrawTutorialImage("TUT3Item");
                break;
            case TutorialState.Stations:
                DrawTutorialImage("TUT4Stations");
                break;
            case TutorialState.Recipe:
                DrawTutorialImage("TUT5Recipe");
                break;
            case TutorialState.Crafting:
                DrawTutorialImage("TUT6Crafting");
                break;
            case TutorialState.Altar:
                DrawTutorialImage("TUT7Altar");
                break;
            case TutorialState.Effect:
                DrawTutorialImage("TUT8Effects");
                break;
            case TutorialState.Diamond:
                DrawTutorialImage("TUT9Diamond");
                break;
            case TutorialState.Bombs:
                DrawTutorialImage("TUT10Bomb");
                break;
            case TutorialState.Rock:
                DrawTutorialImage("TUT11Rocks");
                break;
            case TutorialState.Final:
                DrawTutorialImage("TUT12Final");
                break;
            case TutorialState.RestartMenu:
                DrawUI();
                break;
        }
    
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.Tutorial)
        {
            IsActive = true;
        }

        else{
            IsActive = false;
        }
        
    }

    private void DrawRestartMenu()
    {
         // Set window flags to make the menu window cleaner
    ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar | 
                                  ImGuiWindowFlags.NoResize | 
                                  ImGuiWindowFlags.NoMove | 
                                  ImGuiWindowFlags.NoBackground |
                                  ImGuiWindowFlags.NoScrollbar;
    
    // Center the window on screen
    
     float screenWidth = DX11Params.Singleton.Width; // 1920
    float screenHeight = DX11Params.Singleton.Height; //1080

    float windowWidth = GameConfig.UI.scalingWidth * screenWidth / 7.0f; // 400
    float windowHeight = GameConfig.UI.scalingHeight * screenHeight / 1.5f; // 1000
    Vector2 buttonSize = new Vector2(windowWidth * 0.88f, windowHeight * 0.175f);

    // Load textures for buttons
    var restartGameTex = AssetLoader.Singleton.GetImGuiPointer("UIRestartGame");
    var mainMenuTex = AssetLoader.Singleton.GetImGuiPointer("UIMainMenu");
    var quitTex = AssetLoader.Singleton.GetImGuiPointer("UIQuitGame");
    
    // Using System.Numerics.Vector2 instead of Microsoft.Xna.Framework.Vector2
    ImGui.SetNextWindowPos(new Vector2((screenWidth - windowWidth) * 0.5f, (screenHeight - windowHeight) * 0.5f));
    ImGui.SetNextWindowSize(new Vector2(windowWidth, windowHeight));
          
    // Set the background color to transparent
    ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0, 0, 0, 0));  
    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0f, 0f, 0f, 0f));  
    ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0f, 0f, 0f, 0f));   


    if (ImGui.Begin("RestartMenu", windowFlags))
    {
        float cursorPosX = (ImGui.GetWindowWidth() - buttonSize.X) * 0.5f;
        float totalButtonHeight = buttonSize.Y * 2 + ImGui.GetStyle().ItemSpacing.Y; // 2 buttons + 1 spacing
        float availableSpace = ImGui.GetWindowHeight();
        float startPosY = (availableSpace - totalButtonHeight) * 0.5f;

        ImGui.SetCursorPosY(startPosY); 
        
        ImGui.SetCursorPosX(cursorPosX);
        if (ImGui.ImageButton("Main Menu", mainMenuTex, buttonSize))
        {
            GameState.GetGameStateFSM().Fire(EGameTrigger.LoadMenu);
            GameState.GetTutorialStateFSM().Fire(TutorialTrigger.SetInactive);
            FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
            Logger.Leroy("UI").Information("clicked Main Menu button");
        }

        ImGui.Spacing();
        ImGui.SetCursorPosX(cursorPosX);
        if (ImGui.ImageButton("QuitGame", quitTex, buttonSize))
        {
            Logger.Leroy("UI").Information("clicked quit game button");
            FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
            GameState.GetGameStateFSM().Fire(EGameTrigger.QuitGame);
        }

        ImGui.End();
    }

    ImGui.PopStyleColor(3);
    }
    private void DrawUI(){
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

        if (ImGui.Begin("RestartMenu", windowFlags))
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

    private void DrawTutorialImage(string imageName)
    {
        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height; //1920 // 1080
        Vector2 imageSize = new Vector2(screenWidth/4.5f, screenHeight/2.16f);
        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                               ImGuiWindowFlags.NoResize |
                               ImGuiWindowFlags.NoMove |
                               ImGuiWindowFlags.NoBackground |
                               ImGuiWindowFlags.NoScrollbar |
                               ImGuiWindowFlags.NoNavInputs;

        // Calculate center X and bottom Y based on full screen
        float centerX = (screenWidth - imageSize.X) / 2.0f;
        float bottomY = screenHeight - imageSize.Y + 15; 

        // Set window position and size manually to cover the image's position
        ImGui.SetNextWindowPos(new Vector2(centerX, bottomY), ImGuiCond.Always);
        ImGui.SetNextWindowSize(imageSize, ImGuiCond.Always);

        // Create the window with no background, etc.
        ImGui.Begin("Tutorial", windowFlags);

        // Draw the image
        ImGui.Image(AssetLoader.Singleton.GetImGuiPointer(imageName), imageSize, new Vector2(0, 0), new Vector2(1, 1));

        ImGui.End();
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
            case MenuOption.MainMenu:
                return isSelected ? "UIFMainMenu" : "UIMainMenu";
                                
            case MenuOption.QuitGame:
                return isSelected ? "UIFQuitGame" : "UIQuitGame";
                
            default:
                return "UIStartGame";
        }
    }

    private void HandleButtonAction(MenuOption option)
    {
        PlayClickSound();
        switch (option)
        {
            case MenuOption.MainMenu:
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadMenu);
                Logger.Leroy("UI").Information("clicked Main Menu button");
                GameState.GetTutorialStateFSM().Fire(TutorialTrigger.SetInactive);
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
        FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
    }
}