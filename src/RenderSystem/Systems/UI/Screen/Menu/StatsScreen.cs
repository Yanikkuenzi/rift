using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;


using Rift.Components.FiniteStateMachines;
public class StatsScreen : IScreenBase{

    
    public StatsScreen() {

    }


    public override void Draw(GameTime gameTime)
    {
        DrawStatsOverlay();
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.Stats){
            
            IsActive = true;
        }
        
        else{
            IsActive = false;
        }
        
    }

    public void DrawStatsOverlay()
{
    ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                   ImGuiWindowFlags.NoResize |
                                   ImGuiWindowFlags.NoMove |
                                   ImGuiWindowFlags.NoBackground |
                                   ImGuiWindowFlags.NoScrollbar;

    float screenWidth = DX11Params.Singleton.Width;
    float screenHeight = DX11Params.Singleton.Height;

    float fontScale = 4f;
    float lineHeight = 30f * fontScale;

    var stats = HUDDataCollector.Singleton;

    string[] lines = new string[]
    {
        $"Fire Progress: {stats.FireProgress}",
        $"Water Progress: {stats.WaterProgress}",
        $"Bombs Crafted (Fire): {stats.BombsCraftedFireTeam}",
        $"Bombs Crafted (Water): {stats.BombsCraftedWaterTeam}",
        $"Small Orbs (Fire): {stats.SmallOrbFireTeam}",
        $"Small Orbs (Water): {stats.SmallOrbWaterTeam}",
        $"Large Orbs (Fire): {stats.LargeOrbFireTeam}",
        $"Large Orbs (Water): {stats.LargeOrbWaterTeam}",
    };

    float totalTextHeight = lines.Length * lineHeight;

    ImGui.SetNextWindowPos(new System.Numerics.Vector2(0, 0));
    ImGui.SetNextWindowSize(new System.Numerics.Vector2(screenWidth, screenHeight));
    ImGui.Begin("StatsOverlay", windowFlags);

    ImGui.SetWindowFontScale(fontScale);

    float startY = (screenHeight - totalTextHeight) / 2f;

    for (int i = 0; i < lines.Length; i++)
    {
        string line = lines[i];
        var textSize = ImGui.CalcTextSize(line); // This already includes scale when using SetWindowFontScale
        float posX = (screenWidth - textSize.X) / 2f;
        float posY = startY + i * lineHeight;

        ImGui.SetCursorPos(new System.Numerics.Vector2(posX, posY));
        ImGui.TextUnformatted(line);
    }

    ImGui.SetWindowFontScale(1.0f);
    ImGui.End();
}




    
}