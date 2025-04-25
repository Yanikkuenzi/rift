
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Input;

using Vector3 = System.Numerics.Vector3;
namespace Rift.Components;

public class KeyboardControllerComponent : BaseControllerComponent
{

    private Keys Up;
    private Keys Down;
    private Keys Left;
    private Keys Right;
    private Keys AimUp;
    private Keys AimDown;
    private Keys AimLeft;
    private Keys AimRight;

    private Keys Dash;
    private Keys Interact;
    private Keys ForgeInteract;

    private Keys Charging;
    private Keys BombCheat;

    KeyboardStateExtended CurrentState;
    KeyboardStateExtended PreviousState;

    public KeyboardControllerComponent(Keys up, Keys down, Keys left, Keys right) : base(){

        this.Up = up;
        this.Down = down;
        this.Left = left;
        this.Right = right;
        this.Dash = Keys.LeftShift;
        this.Interact = Keys.Space;
        this.ForgeInteract = Keys.E;
        this.Charging = Keys.Enter;
        this.BombCheat = Keys.B;

        CurrentState = KeyboardExtended.GetState();
        PreviousState = CurrentState;
    }

    public KeyboardControllerComponent(): base(){
        this.Up = Keys.W;
        this.Down = Keys.S;
        this.Left = Keys.A;
        this.Right = Keys.D;
        this.AimUp = Keys.Up;
        this.AimDown = Keys.Down;
        this.AimLeft = Keys.Left;
        this.AimRight = Keys.Right;
        this.Dash = Keys.LeftShift;
        this.Interact = Keys.Space;
        this.ForgeInteract = Keys.E;
        this.Charging = Keys.Enter;
        this.BombCheat = Keys.B;
        
        CurrentState = KeyboardExtended.GetState();
        PreviousState = CurrentState;
    }


    public override void Update()
    {
        base.Reset();

        CurrentState = KeyboardExtended.GetState();
        
        if (CurrentState.IsKeyDown(Up)){
            Direction.X -= 1;
        }
        if (CurrentState.IsKeyDown(Down)){
            Direction.X += 1;
        }
        if (CurrentState.IsKeyDown(Left)){
            Direction.Z += 1;
        }
        if(CurrentState.IsKeyDown(Right)){
            Direction.Z -= 1;
        }

        if (Direction != Vector3.Zero){
            Vector3.Normalize(Direction);
        }

        if (CurrentState.IsKeyDown(AimUp)){
            Aim.X -= 1;
        }
        if (CurrentState.IsKeyDown(AimDown)){
            Aim.X += 1;
        }
        if (CurrentState.IsKeyDown(AimLeft)){
            Aim.Z += 1;
        }
        if(CurrentState.IsKeyDown(AimRight)){
            Aim.Z -= 1;
        }

        if (Aim != Vector3.Zero){
            Vector3.Normalize(Aim);
        }

        IsDashPressed = CurrentState.IsKeyDown(Dash);
        IsInteractPressed = CurrentState.IsKeyDown(Interact);
        WasInteractPressed = CurrentState.IsKeyDown(Interact) && !PreviousState.IsKeyDown(Interact);
        WasForgeInteractPressed = CurrentState.IsKeyDown(ForgeInteract) && !PreviousState.IsKeyDown(ForgeInteract);
        IsForgeInteractPressed = CurrentState.IsKeyDown(ForgeInteract);
        WasDashPressed = CurrentState.IsKeyDown(Dash) && !PreviousState.IsKeyDown(Dash);
        WasThrowPressed = CurrentState.IsKeyDown(Charging) && PreviousState.IsKeyUp(Charging);
        WasThrowReleased = CurrentState.IsKeyUp(Charging) && PreviousState.IsKeyDown(Charging);
        WasCheatBombsPressed = CurrentState.IsKeyUp(BombCheat) && PreviousState.IsKeyDown(BombCheat);
        PreviousState = CurrentState;
    }
}