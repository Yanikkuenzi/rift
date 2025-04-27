using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
using Microsoft.Xna.Framework.Audio;
using Rift.AudioSystem;
using Vector2 = System.Numerics.Vector2;
using Rift.Loaders;
using Vector4 = System.Numerics.Vector4;
public class StartMenu : IScreenBase{
    public StartMenu() {

    }

  


    public override void Draw(GameTime gameTime)
{
    // Set window flags to make the menu window cleaner
    ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar | 
                                  ImGuiWindowFlags.NoResize | 
                                  ImGuiWindowFlags.NoMove | 
                                  ImGuiWindowFlags.NoBackground |
                                  ImGuiWindowFlags.NoScrollbar;
    
    // Center the window on screen
    
    float screenWidth = DX11Params.Singleton.Width; // 1500
    float screenHeight = DX11Params.Singleton.Height; //2800

    float windowWidth = GameConfig.UI.scalingWidth * screenWidth / 7.0f; // 400
    float windowHeight = GameConfig.UI.scalingHeight * screenHeight / 1.5f; // 1000
    Vector2 buttonSize = new Vector2(windowWidth * 0.88f, windowHeight * 0.175f);

    var backgroundTex = AssetLoader.Singleton.GetImGuiPointer("BackgroundMain");

    // Draw the background image first
           ImGui.GetBackgroundDrawList().AddImage(
            backgroundTex,
            new Vector2(0, 0), // Top-left corner
            new Vector2(screenWidth, screenHeight) // Bottom-right corner
        );
    

    // Load textures for buttons
    var startGameTex = AssetLoader.Singleton.GetImGuiPointer("UIStartGame");
    var tutorialTex = AssetLoader.Singleton.GetImGuiPointer("UITutorial");
    var optionsTex = AssetLoader.Singleton.GetImGuiPointer("UISettings");
    var quitTex = AssetLoader.Singleton.GetImGuiPointer("UIQuitGame");
    
    // Set the position and size of the window
    ImGui.SetNextWindowPos(new Vector2((screenWidth - windowWidth) * 0.5f, (screenHeight - windowHeight) * 0.5f));
    ImGui.SetNextWindowSize(new Vector2(windowWidth, windowHeight));
          
    // Set the background color to transparent
    ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0, 0, 0, 0));  
    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0f, 0f, 0f, 0f));  
    ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0f, 0f, 0f, 0f));   


    if (ImGui.Begin("StartMenu", windowFlags))
    {
        float cursorPosX = (ImGui.GetWindowWidth() - buttonSize.X) * 0.5f;

        ImGui.SetCursorPosX(cursorPosX);
        if (ImGui.ImageButton("StartGame", startGameTex, buttonSize))
        {
            GameState.GetGameStateFSM().Fire(EGameTrigger.LoadGame);
            FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
            Logger.Leroy("UI").Information("clicked start game button");
        }

        ImGui.Spacing();
        ImGui.SetCursorPosX(cursorPosX);
        if (ImGui.ImageButton("Tutorial", tutorialTex, buttonSize))
        {
            GameState.GetGameStateFSM().Fire(EGameTrigger.StartTutorial);
            GameState.GetTutorialStateFSM().Fire(TutorialTrigger.Next);
            Logger.Leroy("UI").Information("clicked Tutorial button");
            FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
          
        }

        ImGui.Spacing();
        ImGui.SetCursorPosX(cursorPosX);
        if (ImGui.ImageButton("Settings", optionsTex, buttonSize))
        {   
            GameState.GetGameStateFSM().Fire(EGameTrigger.LoadSettings);
            Logger.Leroy("UI").Information("clicked options button");
            FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
          
        }

        ImGui.Spacing();
        ImGui.SetCursorPosX(cursorPosX);
        if (ImGui.ImageButton("QuitGame", quitTex, buttonSize))
        {
            Logger.Leroy("UI").Information("clicked quit game button");
            GameState.GetGameStateFSM().Fire(EGameTrigger.QuitGame);
            
        }

        ImGui.End();
    }

    ImGui.PopStyleColor(3);
}

    public override void Update(GameTime gameTime)
    {
        if (GameState.GetGameStateFSM().CurrentState == EGameState.Menu){
            IsActive = true;
        }else{
            IsActive = false;
        }
        
    }
}