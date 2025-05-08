using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using Vector2 = System.Numerics.Vector2;
public class VictoryScreen : IScreenBase{

    private EGameState _winner;
    private EGameState _loser;
    public VictoryScreen() {

    }


    public override void Draw(GameTime gameTime)
{
    // Get the window size
    var windowSize = ImGui.GetIO().DisplaySize;
    
    ImGui.SetNextWindowPos(new System.Numerics.Vector2(0, 0));
    ImGui.SetNextWindowSize(windowSize);
    var backgroundTex = AssetLoader.Singleton.GetImGuiPointer("BackgroundMain");
    float screenWidth = DX11Params.Singleton.Width; 
    float screenHeight = DX11Params.Singleton.Height;

    ImGui.GetBackgroundDrawList().AddImage(
            backgroundTex,
            new Vector2(0, 0), // Top-left corner
            new Vector2(screenWidth, screenHeight) // Bottom-right corner
    );
    
    var windowFlags = ImGuiWindowFlags.NoTitleBar | 
                      ImGuiWindowFlags.NoResize | 
                      ImGuiWindowFlags.NoMove | 
                      ImGuiWindowFlags.NoScrollbar | 
                      ImGuiWindowFlags.NoBackground;
                      
    ImGui.Begin("Victory!", windowFlags);
    
    string winnerText = _winner == EGameState.VictoryFire ? " Fire Wins!" : " Water Wins!";
    
    var textSize = ImGui.CalcTextSize(winnerText);
    
    float fontScale = 3.0f;  
    ImGui.SetWindowFontScale(fontScale);
    
    textSize = ImGui.CalcTextSize(winnerText);
    
    float posX = (windowSize.X - textSize.X) * 0.5f;
    float posY = (windowSize.Y - textSize.Y) * 0.5f;
    
    ImGui.SetCursorPos(new System.Numerics.Vector2(posX, posY));
    ImGui.Text(winnerText);
    
    // Reset font scale for other UI elements
    ImGui.SetWindowFontScale(1.0f);
    
    ImGui.End();
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.VictoryFire){
            _winner = EGameState.VictoryFire;
            _loser = EGameState.VictoryWater;
            IsActive = true;
        }else if (GameState.GetGameStateFSM().CurrentState == EGameState.VictoryWater){
            _winner = EGameState.VictoryWater;
            _loser = EGameState.VictoryFire;
            IsActive = true;
        }
        
        else{
            IsActive = false;
        }
        
    }

    
}