using System;
using System.Net;
using System.Numerics;
using MonoGame.Extended.ECS;
using Rift.Components.FiniteStateMachines;
namespace Rift.Components;

public abstract class BaseControllerComponent
{

    public Vector3 Direction = Vector3.Zero;
    public bool IsDashPressed { get; set; } = false;
    public bool IsInteractPressed { get; set; } = false;
    public bool IsForgeInteractPressed { get; set; } = false;
    public bool WasInteractPressed { get; set; } = false;

    public bool WasDashPressed { get; set; } = false;
    public bool WasForgeInteractPressed { get; set; } = false;
    public abstract void Update();
    public BaseControllerComponent(){}

    public void Update(MovementComponent movementComponent)
    {

        if (movementComponent == null)
        {
            Logger.Bruce($"Movement").Warning("No movement component detected");
            return;
        }
        movementComponent.Velocity = Direction * movementComponent.Speed;
    }

    public void Update(PlayerStateMachineComponent stateMachine, ItemStateMachineComponent itemState, int itemId)
    {
        if (WasInteractPressed)
        {
            itemState.Update(stateMachine, itemId);
        }
    }

    public void Update(PlayerStateMachineComponent stateMachine, BombStateMachineComponent bombState, int bombId)
    {
        if (WasInteractPressed)
        {
            bombState.Update(stateMachine, bombId);
        }
    }

    public void UpdateForge(CharacterComponent character, PlayerStateMachineComponent stateMachine, int characterId, ForgeComponent forge, ForgeStateMachineComponent forgeFSM, int forgeId, 
    ComponentMapper<ItemComponent> itemMapper, ComponentMapper<ItemStateMachineComponent> itemStateMapper, ComponentMapper<TransformComponent> transformMapper) {
        if (WasForgeInteractPressed) {
            if (forgeId != -1 && character.Item == -1) {
                if (!forge.IsOutputBufferEmpty()) {
                    forgeFSM.updateForgeOutputInteraction(characterId, forgeId, forge, itemStateMapper, stateMachine);
                }
            } else if (forgeId != -1 && character.Item != -1) {
                forgeFSM.updateForgeInputInteraction(characterId, character, stateMachine, forgeId, forge, itemMapper, itemStateMapper, transformMapper);
            }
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