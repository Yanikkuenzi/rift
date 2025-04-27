using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
using Vector2 = System.Numerics.Vector2;
using Vector4 = System.Numerics.Vector4;
using Rift.Loaders;
public class RestartScreen : IScreenBase{

    
    public RestartScreen() {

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
        float totalButtonHeight = buttonSize.Y * 3 + ImGui.GetStyle().ItemSpacing.Y * 2; // 3 buttons + 2 spacings
        float availableSpace = ImGui.GetWindowHeight();
        float startPosY = (availableSpace - totalButtonHeight) * 0.5f;

    ImGui.SetCursorPosY(startPosY); 

        ImGui.SetCursorPosX(cursorPosX);
        if (ImGui.ImageButton("Restart Game", restartGameTex, buttonSize))
        {
            Logger.Leroy("UI").Information("clicked Restart Button");
            GameState.Singleton.ResetGame();
            GameState.GetGameStateFSM().Fire(EGameTrigger.LoadGame);
            
        }

        ImGui.Spacing();
        ImGui.SetCursorPosX(cursorPosX);
        if (ImGui.ImageButton("Main Menu", mainMenuTex, buttonSize))
        {
            GameState.GetGameStateFSM().Fire(EGameTrigger.LoadMenu);
            Logger.Leroy("UI").Information("clicked Main Menu button");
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
         if (GameState.GetGameStateFSM().CurrentState == EGameState.Final){
            IsActive = true;
        }
        else{
            IsActive = false;
        }
        
    }
}