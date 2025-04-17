// Yanik

using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;
using System.Runtime.InteropServices;
using Vector3 = System.Numerics.Vector3;
using DefaultEcs;

namespace Rift.Components.FiniteStateMachines
{
    public enum ForgeState { Cold, Warm, Crafting, Finished, Full, Paused }
    public enum ForgeTrigger
    {
        TakeCoal,
        NoCoal,
        StillHaveCoal,
        TakeItems,
        PutItem,
        OutputFull,
        OutputNotFull,
        Pause
    }

    public class ForgeStateMachineComponent : StateMachineComponent<ForgeState, ForgeTrigger>
    {
        // Timer to check if forge still has fuel
        private double _coalTimer;

        private double _craftingTimer;

        // TODO: Timers still run at twice the speed of item timer

        // flag to check if coal was taken from buffer
        public bool _tookCoal;

        public bool alternateCoalForge = false;
        public bool alternateOreForge = false;

        private ForgeState _startState = ForgeState.Cold;
        // Forge reference
        public Enums.ForgeTypes Forge { get; private set; }


        public ForgeStateMachineComponent(Enums.ForgeTypes forge) : base(ForgeState.Cold)
        {

            SetLastState(_startState);

            Forge = forge;

            // State transitions
            _stateMachine.Configure(ForgeState.Cold)
                .Permit(ForgeTrigger.TakeCoal, ForgeState.Warm)
                .Permit(ForgeTrigger.Pause, ForgeState.Paused)
                .OnEntry(() => Logger.Yanik($"Forge: {Forge}").Information("Entered Cold State"));

            _stateMachine.Configure(ForgeState.Warm)
                .Permit(ForgeTrigger.NoCoal, ForgeState.Cold)
                .Permit(ForgeTrigger.TakeItems, ForgeState.Crafting)
                .Permit(ForgeTrigger.Pause, ForgeState.Paused)
                .OnEntry(() => Logger.Yanik($"Forge: {Forge}").Information("Entered Warm State"));

            _stateMachine.Configure(ForgeState.Crafting)
                .Permit(ForgeTrigger.NoCoal, ForgeState.Cold)
                .Permit(ForgeTrigger.PutItem, ForgeState.Finished)
                .Permit(ForgeTrigger.Pause, ForgeState.Paused)
                .OnEntry(() => Logger.Yanik($"Forge: {Forge}").Information("Entered Crafting State"));

            _stateMachine.Configure(ForgeState.Finished)
                .Permit(ForgeTrigger.NoCoal, ForgeState.Cold)
                .Permit(ForgeTrigger.OutputFull, ForgeState.Full)
                .Permit(ForgeTrigger.OutputNotFull, ForgeState.Warm)
                .Permit(ForgeTrigger.Pause, ForgeState.Paused)
                .OnEntry(() => Logger.Yanik($"Forge: {Forge}").Information("Entered Finished State"));

            _stateMachine.Configure(ForgeState.Full)
                .Permit(ForgeTrigger.NoCoal, ForgeState.Cold)
                .Permit(ForgeTrigger.OutputNotFull, ForgeState.Warm)
                .Permit(ForgeTrigger.Pause, ForgeState.Paused)
                .OnEntry(() => Logger.Yanik($"Forge: {Forge}").Information("Entered Full State"));

            _stateMachine.Configure(ForgeState.Paused)
                .Permit(ForgeTrigger.OutputFull, ForgeState.Full)
                .Permit(ForgeTrigger.PutItem, ForgeState.Finished)
                .Permit(ForgeTrigger.TakeItems, ForgeState.Crafting)
                .Permit(ForgeTrigger.OutputNotFull, ForgeState.Warm)
                .Permit(ForgeTrigger.NoCoal, ForgeState.Cold)
                .OnEntry(() => Logger.Yanik($"Forge: {Forge}").Information("Entered Paused State"));

        }

        public void Pause()
        {
            Fire(ForgeTrigger.Pause);
        }

        public void Unpause()
        {
            switch (LastState)
            {
                case ForgeState.Full:
                    Fire(ForgeTrigger.OutputFull);
                    break;
                case ForgeState.Finished:
                    Fire(ForgeTrigger.PutItem);
                    break;
                case ForgeState.Crafting:
                    Fire(ForgeTrigger.TakeItems);
                    break;
                case ForgeState.Warm:
                    Fire(ForgeTrigger.OutputNotFull);
                    break;
                case ForgeState.Cold:
                    Fire(ForgeTrigger.NoCoal);
                    break;
                case ForgeState.Paused:
                    Fire(ForgeTrigger.NoCoal);
                    break;
                default:
                    throw new Exception("Transition from paused state unkown");
            }
        }

        public void Reset()
        {
            Fire(ForgeTrigger.NoCoal);
        }

        public void UpdateState(GameTime gameTime, bool IsCoalBufferEmpty, bool IsItemBufferFull, bool IsOutputBufferFull)
        {
            switch (CurrentState)
            {
                case ForgeState.Cold:
                    if (!IsCoalBufferEmpty)
                    {
                        _coalTimer = 0;
                        _tookCoal = true;
                        Fire(ForgeTrigger.TakeCoal);
                    }
                    break;

                case ForgeState.Warm:
                    _coalTimer += gameTime.ElapsedGameTime.TotalSeconds;

                    // if (Math.Floor(_coalTimer) != Math.Floor(_coalTimer - gameTime.ElapsedGameTime.TotalSeconds))
                    // {
                    //     Logger.Yanik($"Forge: {Forge}").Information($"Coal: Timer {_coalTimer}");
                    // }

                    if (_coalTimer >= GameConfig.Forge.heatDuration)
                    {
                        if (IsCoalBufferEmpty)
                        {
                            Fire(ForgeTrigger.NoCoal);
                        }
                        else
                        {
                            _coalTimer = 0;
                            _tookCoal = true;
                        }
                    }
                    else
                    {
                        if (IsItemBufferFull)
                        {
                            _craftingTimer = 0;
                            Fire(ForgeTrigger.TakeItems);
                        }
                    }
                    break;

                case ForgeState.Crafting:
                    _craftingTimer += gameTime.ElapsedGameTime.TotalSeconds;

                    // if (Math.Floor(_craftingTimer) != Math.Floor(_craftingTimer - gameTime.ElapsedGameTime.TotalSeconds))
                    // {
                    //     Logger.Yanik($"Forge: {Forge}").Information($"Crafting: Timer {_craftingTimer}");
                    // }

                    if (_craftingTimer >= GameConfig.Forge.craftingDuration)
                    {
                        Fire(ForgeTrigger.PutItem);
                    }
                    break;

                case ForgeState.Finished:
                    if (IsOutputBufferFull)
                    {
                        Fire(ForgeTrigger.OutputFull);
                    }
                    else
                    {
                        Fire(ForgeTrigger.OutputNotFull);
                    }
                    break;

                case ForgeState.Full:
                    if (!IsOutputBufferFull)
                    {
                        Fire(ForgeTrigger.OutputNotFull);
                    }
                    break;
                case ForgeState.Paused:
                    break;
                default:
                    throw new Exception("Unknown forge state");
            }
        }

        public void updateForgeOutputInteraction(Entity characterEntity, Entity forgeEntity, ForgeComponent forge,
        PlayerStateMachineComponent stateMachine)
        {
            if (forge.ForgeType == Enums.ForgeTypes.BasicForge)
            {
                Logger.Yanik($"Player {characterEntity}").Information($"trying to get item from output of basic forge {forgeEntity}");

                Entity? craftedItem = forge.RemoveFromOutputBuffer();
                if (!craftedItem.HasValue) {
                    Logger.Bruce("Forge").Error("The forge output Null");
                    return;
                }

                ItemStateMachineComponent craftedItemState = craftedItem.Value.Get<ItemStateMachineComponent>();
                craftedItemState.lockedForge = false;
                craftedItemState.Update(stateMachine, craftedItem.Value);
            }
            else
            {
                Logger.Yanik($"Player {characterEntity}").Information($"trying to get item from output of bomb forge {forgeEntity}");

                Entity? craftedBomb = forge.RemoveFromOutputBuffer();
                if (!craftedBomb.HasValue) {
                    Logger.Bruce("Forge").Error("The forge output Null");
                    return;
                }

                BombStateMachineComponent craftedBombState = craftedBomb.Value.Get<BombStateMachineComponent>();
                craftedBombState.lockedForge = false;
                craftedBombState.Update(stateMachine, craftedBomb.Value);
            }


        }

        public void updateForgeInputInteraction(in Entity character, CharacterComponent characterComponent, PlayerStateMachineComponent stateMachine, in Entity forgeEntity, ForgeComponent forgeComponent)
        {
            Logger.Yanik($"Player {character}").Information($"trying to put item in forge {forgeEntity}");

            if (!characterComponent.Item.HasValue){
                Logger.Bruce("Items").Information("character doesn't have a compoment");
            }

            Entity itemEntity = characterComponent.Item.Value;
            ItemComponent itemComponent = itemEntity.Get<ItemComponent>();

            // add to coal buffer
            if (itemComponent.ItemType == Enums.ItemTypes.Coal)
            {
                if (forgeComponent.IsCoalBufferFull())
                {
                    Logger.Yanik($"Forge {forgeEntity}").Information($"coal buffer is full");
                }
                else
                {
                    //Logger.Yanik($"Check: ").Information($"entered coal else block");

                    TransformComponent itemTransform = itemEntity.Get<TransformComponent>();
                    TransformComponent forgeTransform = forgeEntity.Get<TransformComponent>();



                    if (alternateCoalForge)
                    {
                        itemTransform.Position = forgeTransform.Position + new Vector3(0.5f, 1.0f, -0.1f);
                        alternateCoalForge = false;
                    }
                    else
                    {
                        itemTransform.Position = forgeTransform.Position + new Vector3(0f, 1.0f, -0.1f);
                        alternateCoalForge = true;
                    }

                    forgeComponent.AddToCoalBuffer(itemComponent);
                    ItemStateMachineComponent itemState = itemEntity.Get<ItemStateMachineComponent>();
                    forgeComponent.AddToCoalBufferStates(itemState);
                    itemState.lockedForge = true;

                    itemState.Update(stateMachine, itemEntity);
                    Logger.Yanik($"Player {character}").Information($"added coal to forge {forgeEntity}");
                }
                return;
            }

            // interact with basic forge
            if (forgeComponent.ForgeType == Enums.ForgeTypes.BasicForge)
            {
                if (itemComponent.ItemType == Enums.ItemTypes.Iron || itemComponent.ItemType == Enums.ItemTypes.CrystalWeak || itemComponent.ItemType == Enums.ItemTypes.CrystalStrong)
                {
                    if (forgeComponent.IsItemBufferFull())
                    {
                        Logger.Yanik($"Basic Forge {forgeEntity}").Information($"item input buffer is full");
                    }
                    else
                    {
                        // very ugly way to prevent duplicate items in input buffer
                        if (forgeComponent.IsItemBufferEmpty() || (!forgeComponent.IsItemBufferEmpty() && itemComponent.ItemType == Enums.ItemTypes.Iron && (forgeComponent.HasItem(Enums.ItemTypes.CrystalWeak) || forgeComponent.HasItem(Enums.ItemTypes.CrystalStrong)))
                            || (!forgeComponent.IsItemBufferEmpty() && itemComponent.ItemType == Enums.ItemTypes.CrystalWeak && forgeComponent.HasItem(Enums.ItemTypes.Iron))
                            || (!forgeComponent.IsItemBufferEmpty() && itemComponent.ItemType == Enums.ItemTypes.CrystalStrong && forgeComponent.HasItem(Enums.ItemTypes.Iron)))
                        {

                            TransformComponent itemTransform = itemEntity.Get<TransformComponent>();
                            TransformComponent forgeTransform = forgeEntity.Get<TransformComponent>();



                            if (alternateOreForge)
                            {
                                itemTransform.Position = forgeTransform.Position + new Vector3(0.5f, 1.0f, 0.4f);
                                alternateOreForge = false;
                            }
                            else
                            {
                                itemTransform.Position = forgeTransform.Position + new Vector3(0f, 1.0f, 0.4f);
                                alternateOreForge = true;
                            }

                            forgeComponent.AddToItemBuffer(itemComponent);
                            ItemStateMachineComponent itemState = itemEntity.Get<ItemStateMachineComponent>();
                            forgeComponent.AddToItemBufferStates(itemState);
                            itemState.lockedForge = true;

                            itemState.Update(stateMachine, itemEntity);
                            Logger.Yanik($"Player {character}").Information($"added {itemComponent.ItemType} to basic forge {forgeEntity}");
                        }
                    }
                }
            }

            // interact with bomb forge
            if (forgeComponent.ForgeType == Enums.ForgeTypes.BombForge)
            {
                if (itemComponent.ItemType == Enums.ItemTypes.Iron || itemComponent.ItemType == Enums.ItemTypes.CrystalWeak || itemComponent.ItemType == Enums.ItemTypes.Diamond)
                {
                    if (forgeComponent.IsItemBufferFull())
                    {
                        Logger.Yanik($"Bomb Forge {forgeEntity}").Information($"item input buffer is full");
                    }
                    else
                    {
                        // very ugly way to prevent duplicate items in input buffer
                        if (forgeComponent.IsItemBufferEmpty() || (!forgeComponent.IsItemBufferEmpty() && itemComponent.ItemType == Enums.ItemTypes.Iron && (forgeComponent.HasItem(Enums.ItemTypes.CrystalWeak) || forgeComponent.HasItem(Enums.ItemTypes.Diamond)))
                            || (!forgeComponent.IsItemBufferEmpty() && itemComponent.ItemType == Enums.ItemTypes.CrystalWeak && forgeComponent.HasItem(Enums.ItemTypes.Iron))
                            || (!forgeComponent.IsItemBufferEmpty() && itemComponent.ItemType == Enums.ItemTypes.Diamond && forgeComponent.HasItem(Enums.ItemTypes.Iron)))
                        {

                            TransformComponent itemTransform = itemEntity.Get<TransformComponent>();
                            TransformComponent forgeTransform = forgeEntity.Get<TransformComponent>();



                            if (alternateOreForge)
                            {
                                itemTransform.Position = forgeTransform.Position + new Vector3(0.5f, 1.0f, 0.4f);
                                alternateOreForge = false;
                            }
                            else
                            {
                                itemTransform.Position = forgeTransform.Position + new Vector3(0f, 1.0f, 0.4f);
                                alternateOreForge = true;
                            }

                            forgeComponent.AddToItemBuffer(itemComponent);
                            ItemStateMachineComponent itemState = itemEntity.Get<ItemStateMachineComponent>();
                            forgeComponent.AddToItemBufferStates(itemState);
                            itemState.lockedForge = true;

                            itemState.Update(stateMachine, itemEntity);
                            Logger.Yanik($"Player {character}").Information($"added {itemComponent.ItemType} to bomb forge {forgeEntity}");
                        }
                    }
                }
            }
        }
    }
}