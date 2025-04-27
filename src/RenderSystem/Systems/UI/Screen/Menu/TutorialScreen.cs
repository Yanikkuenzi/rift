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


    public override void Draw(GameTime gameTime)
    {
        currentTutorialState = GameState.GetTutorialStateFSM().CurrentState;

        



        switch(currentTutorialState)
        {
            case TutorialState.Inactive:
                
                
                break;
            case TutorialState.Loading:
                
                break;
            case TutorialState.Movement:
                DrawTutorialImage("TUT1Mov");
               
                break;
            case TutorialState.ItemInteraction:
                DrawTutorialImage("TUT2Item");
                break;
            case TutorialState.ForgeInteraction:
                DrawTutorialImage("TUT3Forge");
                break;
            case TutorialState.CraftingInteraction:
                DrawTutorialImage("TUT4Crafting");
                break;
            case TutorialState.AltarInteraction:
                DrawTutorialImage("TUT5Altar");
                break;

            case TutorialState.BombsInteraction:
                DrawTutorialImage("TUT6Bomb");
                break;
            case TutorialState.RiverBombsInteraction:
                DrawTutorialImage("TUT7River");
                break;

            case TutorialState.Completed:
                DrawTutorialImage("TUT8Final");
                break;

            case TutorialState.RestartMenu:
                DrawRestartMenu();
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

        ImGui.SetCursorPosY(startPosY); // <-- Center vertically!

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
}