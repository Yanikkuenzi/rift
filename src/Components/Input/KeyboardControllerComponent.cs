using System;
using System.Numerics;
using Microsoft.Xna.Framework;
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

    public KeyboardControllerComponent(Keys up, Keys down, Keys left, Keys right){
        this.Up = up;
        this.Down = down;
        this.Left = left;
        this.Right = right;
    }

    public KeyboardControllerComponent(){
        this.Up = Keys.W;
        this.Down = Keys.S;
        this.Left = Keys.A;
        this.Right = Keys.D;
    }

    public override void Update(MovementComponent movementComponent)
    {

        if (movementComponent == null){
            Console.WriteLine("No movement component detected");
            return;
        }

        KeyboardStateExtended keyboardState = KeyboardExtended.GetState();
        Vector3 direction = Vector3.Zero;

        if (keyboardState.IsKeyDown(Up)){
            direction.X -= 1;
        }
        if (keyboardState.IsKeyDown(Down)){
            direction.X += 1;
        }
        if (keyboardState.IsKeyDown(Left)){
            direction.Z += 1;
        }
        if(keyboardState.IsKeyDown(Right)){
            direction.Z -= 1;
        }

        if (direction != Vector3.Zero){
            Vector3.Normalize(direction);
        }

        movementComponent.Velocity = direction * movementComponent.Speed;
    }

   
}