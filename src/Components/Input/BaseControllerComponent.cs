using System;
using System.Numerics;
using Rift.Components.FiniteStateMachines;
namespace Rift.Components;

public abstract class BaseControllerComponent{

    public Vector3 Direction = Vector3.Zero;
    public bool IsDashPressed { get; set; } = false;
    public bool IsInteractPressed { get; set; } = false;
    public bool WasInteractPressed { get; set; } = false;
    public abstract void Update();
    public BaseControllerComponent(){}

    public void Update(MovementComponent movementComponent)
    {

        if (movementComponent == null){
            Console.WriteLine("No movement component detected");
            return;
        }
        movementComponent.Velocity = Direction * movementComponent.Speed;
    }

    public void Update(PlayerStateMachineComponent stateMachine){
        if (WasInteractPressed){
            if (stateMachine.IsCarrying)
            stateMachine.DropItem();
                    else
            stateMachine.PickupItem();
        }
    }
    public void Reset(){
        Direction = Vector3.Zero;
        IsDashPressed = false;
        IsInteractPressed = false;
        WasInteractPressed = false;
    }
}