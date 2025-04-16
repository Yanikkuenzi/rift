using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
using Rift.Loaders;
using Vector2 = System.Numerics.Vector2;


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
            ImGui.Image(AssetLoader.Singleton.GetImGuiPointer("UIStartGame"), new Vector2(1920, 1080), new Vector2(0, 0), new Vector2(1, 1));
                
                break;
            case TutorialState.ItemInteraction:
                
                break;
            case TutorialState.ForgeInteraction:
                ImGui.Image(AssetLoader.Singleton.GetImGuiPointer("UIStartGame"), new Vector2(1920, 1080), new Vector2(0, 0), new Vector2(1, 1));
                break;
            case TutorialState.CraftingInteraction:
                
                break;
            case TutorialState.AltarInteraction:
            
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
}