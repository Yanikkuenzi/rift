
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

    private Keys Dash;
    private Keys Interact;

    public KeyboardControllerComponent(Keys up, Keys down, Keys left, Keys right) : base(){

        this.Up = up;
        this.Down = down;
        this.Left = left;
        this.Right = right;
        this.Dash = Keys.LeftShift;
        this.Interact = Keys.Space;
    }

    public KeyboardControllerComponent(): base(){
        this.Up = Keys.W;
        this.Down = Keys.S;
        this.Left = Keys.A;
        this.Right = Keys.D;
        this.Dash = Keys.LeftShift;
        this.Interact = Keys.Space;
    }


    public override void Update()
    {
        base.Reset();

        KeyboardStateExtended keyboardState = KeyboardExtended.GetState();
        
        if (keyboardState.IsKeyDown(Up)){
            Direction.X -= 1;
        }
        if (keyboardState.IsKeyDown(Down)){
            Direction.X += 1;
        }
        if (keyboardState.IsKeyDown(Left)){
            Direction.Z += 1;
        }
        if(keyboardState.IsKeyDown(Right)){
            Direction.Z -= 1;
        }

        if (Direction != Vector3.Zero){
            Vector3.Normalize(Direction);
        }

        IsDashPressed = keyboardState.IsKeyDown(Dash);
        IsInteractPressed = keyboardState.IsKeyDown(Interact);
        WasInteractPressed = keyboardState.WasKeyPressed(Interact);
    }
}