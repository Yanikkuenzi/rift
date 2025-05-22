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
using System;


public class TutorialScreen : IScreenBase
{

    private TutorialState currentTutorialState = TutorialState.Inactive;
    private float currentFireProgress = 0f;
    private float currentWaterProgress = 0f;

    // Animation speed 
    private const float ANIMATION_SPEED = 0.05f; // Units per second

    public TutorialScreen()
    {
        currentFireProgress = HUDDataCollector.Singleton.FireProgress;
        currentWaterProgress = HUDDataCollector.Singleton.WaterProgress;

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

        if (currentTutorialState != TutorialState.RestartMenu)
        {
            // Draw the tutorial image
            DrawProgressbar();
            DrawEffectIcons();
        }







        switch (currentTutorialState)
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
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            UpdateProgressValues(deltaTime);
        }

        else
        {
            IsActive = false;
        }

    }

    private void UpdateProgressValues(float deltaTime)
    {
        // Get target values
        float targetFire = HUDDataCollector.Singleton.FireProgress;
        float targetWater = HUDDataCollector.Singleton.WaterProgress;

        // Calculate the maximum change allowed this frame
        float maxChange = ANIMATION_SPEED * deltaTime * 100f; // Scale by 100 since progress is 0-100

        // Interpolate fire progress
        if (currentFireProgress < targetFire)
        {
            currentFireProgress = Math.Min(currentFireProgress + maxChange, targetFire);
        }
        else if (currentFireProgress > targetFire)
        {
            currentFireProgress = Math.Max(currentFireProgress - maxChange, targetFire);
        }

        // Interpolate water progress
        if (currentWaterProgress < targetWater)
        {
            currentWaterProgress = Math.Min(currentWaterProgress + maxChange, targetWater);
        }
        else if (currentWaterProgress > targetWater)
        {
            currentWaterProgress = Math.Max(currentWaterProgress - maxChange, targetWater);
        }
    }

    private void DrawProgressbar()
    {
        // Use the interpolated values instead of the raw values from HUDDataCollector
        float fireProgress = currentFireProgress;
        float waterProgress = currentWaterProgress;

        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;

        // Reference resolution (what you designed for)
        float referenceWidth = 1920f;
        float referenceHeight = 1000f;

        // Calculate scale factors for width and height
        float scaleX = screenWidth / referenceWidth;
        float scaleY = screenHeight / referenceHeight;

        // Load textures
        var emptyBarTex = AssetLoader.Singleton.GetImGuiPointer("HUDBar");
        var blueBarTex = AssetLoader.Singleton.GetImGuiPointer("HUDBlueBar");
        var redBarTex = AssetLoader.Singleton.GetImGuiPointer("HUDRedBar");

        // Scale the UI elements
        Vector2 baseImageSize = new Vector2(600, 40); // Original size
        Vector2 imageSize = new Vector2(baseImageSize.X * scaleX, baseImageSize.Y * scaleY);
        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                       ImGuiWindowFlags.NoResize |
                                       ImGuiWindowFlags.NoMove |
                                       ImGuiWindowFlags.NoBackground |
                                       ImGuiWindowFlags.NoScrollbar |
                                       ImGuiWindowFlags.NoNavInputs;

        // --- Left (normal) ---
        float leftX = 10f * scaleX;
        float bottomY = screenHeight - imageSize.Y - (35f * scaleY);

        ImGui.SetNextWindowPos(new Vector2(leftX, bottomY), ImGuiCond.Always);
        ImGui.SetNextWindowSize(imageSize, ImGuiCond.Always);

        ImGui.Begin("LeftProgressBar", windowFlags);
        ImGui.Image(
            emptyBarTex,
            imageSize,
            new Vector2(0, 0),  // UV Min (normal)
            new Vector2(1, 1)   // UV Max (normal)
        );

        ImGui.End();

        ImGui.SetNextWindowPos(new Vector2(leftX, bottomY), ImGuiCond.Always);
        ImGui.SetNextWindowSize(imageSize, ImGuiCond.Always);

        ImGui.Begin("BlueProgressBar", windowFlags);

        // Calculate new size based on water progress
        float progressRatioWater = Math.Clamp(waterProgress / 100f, 0f, 1f); // Clamp to 0..1 just to be safe
        Vector2 blueBarSize = new Vector2(imageSize.X * progressRatioWater, imageSize.Y - 1);

        ImGui.Image(
            blueBarTex,
            blueBarSize,        // Use scaled size
            new Vector2(0, 0),  // UV Min (normal)
            new Vector2(progressRatioWater, 1) // UV Max (scale UVs too so the texture doesn't get stretched weirdly)
        );

        ImGui.End();

        // --- Right (mirrored) ---
        float rightX = screenWidth - imageSize.X - (22f * scaleX);

        ImGui.SetNextWindowPos(new Vector2(rightX, bottomY), ImGuiCond.Always);
        ImGui.SetNextWindowSize(imageSize, ImGuiCond.Always);

        ImGui.Begin("RightProgressBar", windowFlags);

        ImGui.Image(
            emptyBarTex,
            imageSize,
            new Vector2(0, 0),  // UV Min (flipped horizontally)
            new Vector2(1, 1)   // UV Max (flipped horizontally)
        );

        ImGui.End();

        // --- Right (red progress fill, mirrored) ---
        ImGui.SetNextWindowPos(new Vector2(rightX, bottomY), ImGuiCond.Always);
        ImGui.SetNextWindowSize(imageSize, ImGuiCond.Always);

        // Calculate new size based on fire progress
        float progressRatioFire = Math.Clamp(fireProgress / 100f, 0f, 1f);
        float filledWidth = imageSize.X * progressRatioFire;
        Vector2 redBarSize = new Vector2(filledWidth, imageSize.Y - 1);

        // Move drawing start to the right side, minus the filled width
        Vector2 redBarPos = new Vector2(rightX + (imageSize.X - filledWidth), bottomY);

        ImGui.SetNextWindowPos(redBarPos, ImGuiCond.Always);
        ImGui.SetNextWindowSize(redBarSize, ImGuiCond.Always);
        ImGui.Begin("RedProgressBar", windowFlags);

        // UVs flipped for right-to-left fill
        ImGui.Image(
            redBarTex,
            redBarSize,
            new Vector2(1 - progressRatioFire, 0),
            new Vector2(1, 1)
        );

        ImGui.End();
    }
    private void DrawUI()
    {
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
            ImGui.Dummy(new Vector2(0, windowHeight * 0.15f));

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
        Vector2 imageSize = new Vector2(screenWidth / 4.5f, screenHeight / 2.16f);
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
                GameState.Singleton.ResetGame();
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
    
    private void DrawEffectIcons()
{
    var spriteSheet = AssetLoader.Singleton.GetImGuiPointer("EffectIcons");

    ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                    ImGuiWindowFlags.NoResize |
                                    ImGuiWindowFlags.NoMove |
                                    ImGuiWindowFlags.NoBackground |
                                    ImGuiWindowFlags.NoScrollbar |
                                    ImGuiWindowFlags.NoInputs;

    float referenceWidth = 1920f;
    float referenceHeight = 1000f;

    float screenWidth = DX11Params.Singleton.Width;
    float screenHeight = DX11Params.Singleton.Height;
    float scaleX = screenWidth / referenceWidth;
    float scaleY = screenHeight / referenceHeight;
    float scale = Math.Min(scaleX, scaleY);

    // Add DPI scaling check 
    float dpiScale = ImGui.GetIO().FontGlobalScale;
    if (dpiScale <= 0) dpiScale = 1.0f;
    
    // Apply additional scaling for high DPI displays
    scale *= dpiScale;

    // More conservative icon sizing with max size limit
    float baseIconSize = 64f;
    float scaledIconSize = baseIconSize * scale;
    
    // Limit maximum icon size to prevent oversizing on high DPI
    scaledIconSize = Math.Min(scaledIconSize, baseIconSize * 2f);
    
    // Ensure minimum size for visibility
    scaledIconSize = Math.Max(scaledIconSize, 32f);
    
    // Round to whole pixels to avoid rendering issues
    Vector2 iconSize = new Vector2(
        (float)Math.Round(scaledIconSize),
        (float)Math.Round(scaledIconSize)
    );

    // Increase padding for safety
    float basePadding = 20f;
    float padding = basePadding * scale;
    float iconSpacing = 4f * scale;

    // --- Water Team (top-left corner) ---
    float waterIconStartX = padding;
    float waterIconStartY = padding;

    // Add window padding to ensure content isn't clipped
    ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(5, 5));
    ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0);
    
    // Set window size with extra margin
    Vector2 waterWindowSize = new Vector2(
        HUDDataCollector.Singleton.ActiveEffectsWater.Count * (iconSize.X + iconSpacing) + 10,
        iconSize.Y + 10
    );

    ImGui.SetNextWindowPos(new Vector2(waterIconStartX, waterIconStartY), ImGuiCond.Always);
    ImGui.SetNextWindowSize(waterWindowSize, ImGuiCond.Always);
    
    ImGui.Begin("WaterIcons", windowFlags);

    for (int i = 0; i < HUDDataCollector.Singleton.ActiveEffectsWater.Count; i++)
    {
        int index = (int)HUDDataCollector.Singleton.ActiveEffectsWater[i].X;
        var iconName = getWaterIcon(index);
        var icon = AssetLoader.Singleton.GetImGuiPointer(iconName);

        // Use actual padding instead of SetCursorPos for more reliable rendering
        if (i > 0) ImGui.SameLine(0, iconSpacing);
        
        // Add clipping rectangle to ensure icon doesn't exceed bounds
        Vector2 pos = ImGui.GetCursorScreenPos();
        ImGui.GetWindowDrawList().PushClipRect(
            pos, 
            new Vector2(pos.X + iconSize.X, pos.Y + iconSize.Y), 
            true
        );
        
        ImGui.Image(icon, iconSize);
        
        ImGui.GetWindowDrawList().PopClipRect();
    }

    ImGui.End();
    ImGui.PopStyleVar(2);

    // --- Fire Team (top-right corner) ---
    // Calculate total width needed for fire icons
    float fireIconsTotalWidth = HUDDataCollector.Singleton.ActiveEffectsFire.Count * (iconSize.X + iconSpacing);
    float fireIconStartX = Math.Max(padding, screenWidth - fireIconsTotalWidth - padding);
    float fireIconStartY = padding;

    ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(5, 5));
    ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0);
    
    Vector2 fireWindowSize = new Vector2(
        fireIconsTotalWidth + 10,
        iconSize.Y + 10
    );

    ImGui.SetNextWindowPos(new Vector2(fireIconStartX, fireIconStartY), ImGuiCond.Always);
    ImGui.SetNextWindowSize(fireWindowSize, ImGuiCond.Always);
    
    ImGui.Begin("FireIcons", windowFlags);

    for (int i = 0; i < HUDDataCollector.Singleton.ActiveEffectsFire.Count; i++)
    {
        int index = (int)HUDDataCollector.Singleton.ActiveEffectsFire[i].X;
        var iconName = getFireIcon(index);
        var icon = AssetLoader.Singleton.GetImGuiPointer(iconName);

        if (i > 0) ImGui.SameLine(0, iconSpacing);
        
        // Add clipping rectangle
        Vector2 pos = ImGui.GetCursorScreenPos();
        ImGui.GetWindowDrawList().PushClipRect(
            pos, 
            new Vector2(pos.X + iconSize.X, pos.Y + iconSize.Y), 
            true
        );
        
        ImGui.Image(icon, iconSize);
        
        ImGui.GetWindowDrawList().PopClipRect();
    }

    ImGui.End();
    ImGui.PopStyleVar(2);
}

private string getFireIcon(int index){
    switch (index)
    {
        case 0:
            return "FireIcon0";
        case 1:
            return "FireIcon1";
        case 2:
            return "FireIcon2";
        case 3:
            return "FireIcon3";
        case 4:
            return "FireIcon4";
        case 5:
            return "FireIcon5";
        case 6:
            return "FireIcon6";

        default:
            throw new ArgumentOutOfRangeException(nameof(index), "Invalid index for fire icon.");
    }
}

private string getWaterIcon(int index){
    switch (index)
    {
        case 0:
            return "WaterIcon0";
        case 1:
            return "WaterIcon1";
        case 2:
            return "WaterIcon2";
        case 3:
            return "WaterIcon3";
        case 4:
            return "WaterIcon4";
        case 5:
            return "WaterIcon5";
        case 6:
            return "WaterIcon6";

        default:
            throw new ArgumentOutOfRangeException(nameof(index), "Invalid index for water icon.");
    }
}
}