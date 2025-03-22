using System;
using System.Net;
using System.Numerics;
using MonoGame.Extended.ECS;
using Rift.Components.FiniteStateMachines;
namespace Rift.Components;

public abstract class BaseControllerComponent{

    public Vector3 Direction = Vector3.Zero;
    public bool IsDashPressed { get; set; } = false;
    public bool IsInteractPressed { get; set; } = false;
    public bool IsForgeInteractPressed { get; set; } = false;
    public bool WasInteractPressed { get; set; } = false;

    public bool WasDashPressed {get; set;} = false;
    public bool WasForgeInteractPressed { get; set; } = false;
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

    public void Update(PlayerStateMachineComponent stateMachine, ItemStateMachineComponent itemState, int itemId) {
        if (WasInteractPressed) {
            // Console.WriteLine($"Trying to interact with item {item}");
           itemState.Update(stateMachine, itemId);
        }
    }
    public void Reset(){
        Direction = Vector3.Zero;
        IsDashPressed = false;
        IsInteractPressed = false;
        WasInteractPressed = false;
        WasDashPressed = false;
    }
}