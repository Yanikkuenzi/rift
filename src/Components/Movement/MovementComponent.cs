using System.Numerics;

namespace Rift.Components;

public class MovementComponent{

    // Important: this is the actual velocity of the character not adjusted for gameTime
    public Vector3 Velocity {get; set;} 
    public float Speed {get; set;}

    public MovementComponent(){
        Velocity = Vector3.Zero;
        Speed = 0f;
    }
    public MovementComponent(float speed){
        Velocity = Vector3.Zero;
        Speed = speed;
    }
}