using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
public class RestartScreen : IScreenBase{

    
    public RestartScreen() {

    }


    public override void Draw(GameTime gameTime)
    {

    
        
        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar | 
                                  ImGuiWindowFlags.NoResize | 
                                  ImGuiWindowFlags.NoMove | 
                                  ImGuiWindowFlags.NoScrollbar;
    
    // Center the window on screen
    
     float screenWidth = DX11Params.Singleton.Width;
    float screenHeight = DX11Params.Singleton.Height;
    float windowWidth = 300;
    float windowHeight = 200;
    
    // Using System.Numerics.Vector2 instead of Microsoft.Xna.Framework.Vector2
    ImGui.SetNextWindowPos(new System.Numerics.Vector2((screenWidth - windowWidth) * 0.5f, (screenHeight - windowHeight) * 0.5f));
    ImGui.SetNextWindowSize(new System.Numerics.Vector2(windowWidth, windowHeight));
    
    if (ImGui.Begin("PauseMenu", windowFlags))
    {
        
            float buttonWidth = 200;
            float buttonHeight = 40;
            
        
            float cursorPosX = (ImGui.GetWindowWidth() - buttonWidth) * 0.5f;
            ImGui.GetIO().NavActive = true;
            
        
            ImGui.SetCursorPosX(cursorPosX);
            if (ImGui.Button("Restart Game", new System.Numerics.Vector2(buttonWidth, buttonHeight)))
            {
                Logger.Leroy("UI").Information("clicked Restart Button");
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadGame);
                GameState.Singleton.ResetGame();
            }

        

            ImGui.SetItemDefaultFocus();

            

            ImGui.Spacing(); 
            ImGui.SetCursorPosX(cursorPosX); //set horizontal position for next button
            if (ImGui.Button("Main Menu", new System.Numerics.Vector2(buttonWidth, buttonHeight)))
            {   
                GameState.GetGameStateFSM().Fire(EGameTrigger.LoadMenu);
                Logger.Leroy("UI").Information("clicked Main Menu button");
            
            }
            
            
            ImGui.Spacing(); 
            ImGui.SetCursorPosX(cursorPosX);
            if (ImGui.Button("Quit Game", new System.Numerics.Vector2(buttonWidth, buttonHeight)))
            {
                Logger.Leroy("UI").Information("clicked quit game button");
                GameState.GetGameStateFSM().Fire(EGameTrigger.QuitGame);
            }
            }
            ImGui.End();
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