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
    public BaseControllerComponent() { }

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

    public void UpdateForge(CharacterComponent character, int characterId, ForgeComponent forge, int forgeId, ComponentMapper<ItemComponent> itemMapper)
    {
        if (WasForgeInteractPressed)
        {
            if (forgeId != -1 && character.Item != -1)
            {
                Console.WriteLine($"Player {characterId} is trying to interact with forge {forgeId}");

                ItemComponent item = itemMapper.Get(character.Item);

                if (item.ItemType == Enums.ItemTypes.Coal)
                {
                    if (forge.IsCoalBufferFull())
                    {
                        Console.WriteLine($"Coal buffer is full for forge {forgeId}");
                    }
                    else
                    {
                        forge.AddToCoalBuffer(item);
                        Console.WriteLine($"Player {characterId} added coal to forge {forgeId}");
                    }
                }
            }
        }
    }

    public void Reset()
    {
        Direction = Vector3.Zero;
        IsDashPressed = false;
        IsInteractPressed = false;
        WasInteractPressed = false;
        WasDashPressed = false;
    }
}