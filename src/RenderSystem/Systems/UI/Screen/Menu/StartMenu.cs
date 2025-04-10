using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
using Microsoft.Xna.Framework.Audio;
using Rift.AudioSystem;
public class StartMenu : IScreenBase{
    public StartMenu() {

    }

  


    public override void Draw(GameTime gameTime)
{
    // Set window flags to make the menu window cleaner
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
    
    if (ImGui.Begin("StartMenu", windowFlags))
    {
        
        float buttonWidth = 200;
        float buttonHeight = 40;
        
    
        float cursorPosX = (ImGui.GetWindowWidth() - buttonWidth) * 0.5f;
        ImGui.GetIO().NavActive = true;
        
        
      
        ImGui.SetCursorPosX(cursorPosX);
        if (ImGui.Button("Start Game", new System.Numerics.Vector2(buttonWidth, buttonHeight)))
        {
            GameState.GetGameStateFSM().Fire(EGameTrigger.LoadGame);
            SoundEffectsSystem.Instance.PlaySound("StandardClick");
            Logger.Leroy("UI").Information("clicked start game button");
        }

       

        ImGui.SetItemDefaultFocus();

        

        ImGui.Spacing(); 
        ImGui.SetCursorPosX(cursorPosX); //set horizontal position for next button
        if (ImGui.Button("Tutorial", new System.Numerics.Vector2(buttonWidth, buttonHeight)))
        {
            Logger.Leroy("UI").Information("clicked Tutorial button");
            SoundEffectsSystem.Instance.PlaySound("StandardClick");
          
        }
        
        
        
        ImGui.Spacing(); 
        ImGui.SetCursorPosX(cursorPosX); //set horizontal position for next button
        if (ImGui.Button("Options", new System.Numerics.Vector2(buttonWidth, buttonHeight)))
        {
            Logger.Leroy("UI").Information("clicked options button");
            SoundEffectsSystem.Instance.PlaySound("StandardClick");
          
        }
        
        
        ImGui.Spacing(); 
        ImGui.SetCursorPosX(cursorPosX);
        if (ImGui.Button("Quit Game", new System.Numerics.Vector2(buttonWidth, buttonHeight)))
        {
            Logger.Leroy("UI").Information("clicked quit game button");
            SoundEffectsSystem.Instance.PlaySound("StandardClick");
            GameState.GetGameStateFSM().Fire(EGameTrigger.QuitGame);
            
        }
    }
    ImGui.End();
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