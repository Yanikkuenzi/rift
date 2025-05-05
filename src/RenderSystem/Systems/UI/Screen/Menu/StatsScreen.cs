using ImGuiNET;
using Microsoft.Xna.Framework;
using Vector2 = System.Numerics.Vector2;
using Vector4 = System.Numerics.Vector4;

using Rift.Components.FiniteStateMachines;
public class StatsScreen : IScreenBase{

    
    public StatsScreen() {

    }


    public override void Draw(GameTime gameTime)
    {
    // Get draw list to draw directly on the screen
var drawList = ImGui.GetBackgroundDrawList();

// You can use screen coordinates to place your text
Vector2 basePosition = new Vector2(50, 50); // Top-left corner of stats screen
float lineHeight = 20f;

// Gather stats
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

// Draw each line
for (int i = 0; i < lines.Length; i++)
{
    drawList.AddText(basePosition + new Vector2(0, i * lineHeight), 
                     ImGui.GetColorU32(new Vector4(1f, 1f, 1f, 1f)), 
                     lines[i]);
    }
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

    
}