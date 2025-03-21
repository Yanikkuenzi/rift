using System;
using System.Numerics;
using MonoGame.Extended.ECS;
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

    public void Update(PlayerStateMachineComponent stateMachine, int item){
        // TODO: fix issue with interaction using keyboard
        if (WasInteractPressed) {
            Console.WriteLine($"Trying to interact with item {item}");
            if (stateMachine.IsCarrying) {
                stateMachine.DropItem();
            } else {
                if (item != -1) stateMachine.PickupItem(item);
            }
        }
    }
    public void Reset(){
        Direction = Vector3.Zero;
        IsDashPressed = false;
        IsInteractPressed = false;
        WasInteractPressed = false;
    }
}