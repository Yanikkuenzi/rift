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

    public bool alternateCoalForge = false;
    public bool alternateOreForge = false;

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

    public void UpdateForge(CharacterComponent character, PlayerStateMachineComponent stateMachine, int characterId, ForgeComponent forge, int forgeId, 
    ComponentMapper<ItemComponent> itemMapper, ComponentMapper<ItemStateMachineComponent> itemStateMapper, ComponentMapper<TransformComponent> transformMapper) {
        if (WasForgeInteractPressed) {
            if (forgeId != -1 && character.Item == -1) {
                Console.WriteLine($"Player {characterId} is trying to get item from output of forge {forgeId}");

                Entity craftedItem = forge.RemoveFromOutputBuffer();
                ItemStateMachineComponent craftedItemState = itemStateMapper.Get(craftedItem.Id);
                craftedItemState.lockedForge = false;
                craftedItemState.Update(stateMachine, craftedItem.Id);


            } else if (forgeId != -1 && character.Item != -1) {

                // TODO: Need to transition this logic to somewhere else

                Console.WriteLine($"Player {characterId} is trying to interact with forge {forgeId}");

                ItemComponent item = itemMapper.Get(character.Item);

                if (item.ItemType == Enums.ItemTypes.Coal)
                {
                    if (forge.IsCoalBufferFull())
                    {
                        Console.WriteLine($"Coal buffer is full for forge {forgeId}");
                    } else {
                        TransformComponent itemTransform = transformMapper.Get(character.Item);
                        TransformComponent forgeTransform = transformMapper.Get(forgeId);

                        if (alternateCoalForge) {
                            itemTransform.Position = forgeTransform.Position + new Vector3(0.5f, 1.0f, -0.5f);
                            alternateCoalForge = false;
                        } else {
                            itemTransform.Position = forgeTransform.Position + new Vector3(-0.5f, 1.0f, -0.5f);
                            alternateCoalForge = true;
                        }

                        forge.AddToCoalBuffer(item);
                        ItemStateMachineComponent itemState = itemStateMapper.Get(character.Item);
                        forge.AddToCoalBufferStates(itemState);
                        itemState.lockedForge = true;

                        itemState.Update(stateMachine, character.Item);
                        Console.WriteLine($"Player {characterId} added coal to forge {forgeId}");
                    }
                    return;
                }

                if (forge.ForgeType == Enums.ForgeTypes.BasicForge) {
                    if (item.ItemType == Enums.ItemTypes.Iron || item.ItemType == Enums.ItemTypes.CrystalWeak || item.ItemType == Enums.ItemTypes.CrystalStrong) {
                        if (forge.IsItemBufferFull()) {
                            Console.WriteLine($"Item buffer is full for forge {forgeId}");
                        } else {
                            TransformComponent itemTransform = transformMapper.Get(character.Item);
                            TransformComponent forgeTransform = transformMapper.Get(forgeId);

                            if (alternateOreForge) {
                                itemTransform.Position = forgeTransform.Position + new Vector3(0.5f, 1.0f, 0.5f);
                                alternateOreForge = false;
                            } else {
                                itemTransform.Position = forgeTransform.Position + new Vector3(-0.5f, 1.0f, 0.5f);
                                alternateOreForge = true;
                            }

                            forge.AddToItemBuffer(item);
                            ItemStateMachineComponent itemState = itemStateMapper.Get(character.Item);
                            forge.AddToItemBufferStates(itemState);
                            itemState.lockedForge = true;

                            itemState.Update(stateMachine, character.Item);
                            Console.WriteLine($"Player {characterId} added item to forge {forgeId}");
                        }
                    }
                }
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