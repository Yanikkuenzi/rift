// Yanik

using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;
using System.Runtime.InteropServices;
using MonoGame.Extended.ECS;
using Vector3 = System.Numerics.Vector3;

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

        public void updateForgeOutputInteraction(int characterId, int forgeId, ForgeComponent forge, ComponentMapper<ItemStateMachineComponent> itemStateMapper,
        PlayerStateMachineComponent stateMachine, ComponentMapper<BombStateMachineComponent> bombStateMapper)
        {
            if (forge.ForgeType == Enums.ForgeTypes.BasicForge)
            {
                Logger.Yanik($"Player {characterId}").Information($"trying to get item from output of basic forge {forgeId}");

                Entity craftedItem = forge.RemoveFromOutputBuffer();
                ItemStateMachineComponent craftedItemState = itemStateMapper.Get(craftedItem.Id);
                craftedItemState.lockedForge = false;
                craftedItemState.Update(stateMachine, craftedItem.Id);
            }
            else
            {
                Logger.Yanik($"Player {characterId}").Information($"trying to get item from output of bomb forge {forgeId}");

                Entity craftedBomb = forge.RemoveFromOutputBuffer();
                BombStateMachineComponent craftedBombState = bombStateMapper.Get(craftedBomb.Id);
                craftedBombState.lockedForge = false;
                craftedBombState.Update(stateMachine, craftedBomb.Id);
            }


        }

        public void updateForgeInputInteraction(int characterId, CharacterComponent character, PlayerStateMachineComponent stateMachine, int forgeId, ForgeComponent forge,
            ComponentMapper<ItemComponent> itemMapper, ComponentMapper<ItemStateMachineComponent> itemStateMapper, ComponentMapper<TransformComponent> transformMapper)
        {
            Logger.Yanik($"Player {characterId}").Information($"trying to put item in forge {forgeId}");

            ItemComponent item = itemMapper.Get(character.Item);

            // add to coal buffer
            if (item.ItemType == Enums.ItemTypes.Coal)
            {
                if (forge.IsCoalBufferFull())
                {
                    Logger.Yanik($"Forge {forgeId}").Information($"coal buffer is full");
                }
                else
                {
                    //Logger.Yanik($"Check: ").Information($"entered coal else block");

                    TransformComponent itemTransform = transformMapper.Get(character.Item);
                    TransformComponent forgeTransform = transformMapper.Get(forgeId);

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

                    forge.AddToCoalBuffer(item);
                    ItemStateMachineComponent itemState = itemStateMapper.Get(character.Item);
                    forge.AddToCoalBufferStates(itemState);
                    itemState.lockedForge = true;

                    itemState.Update(stateMachine, character.Item);
                    Logger.Yanik($"Player {characterId}").Information($"added coal to forge {forgeId}");
                }
                return;
            }

            // interact with basic forge
            if (forge.ForgeType == Enums.ForgeTypes.BasicForge)
            {
                if (item.ItemType == Enums.ItemTypes.Iron || item.ItemType == Enums.ItemTypes.CrystalWeak || item.ItemType == Enums.ItemTypes.CrystalStrong)
                {
                    if (forge.IsItemBufferFull())
                    {
                        Logger.Yanik($"Basic Forge {forgeId}").Information($"item input buffer is full");
                    }
                    else
                    {
                        // very ugly way to prevent duplicate items in input buffer
                        if (forge.IsItemBufferEmpty() || (!forge.IsItemBufferEmpty() && item.ItemType == Enums.ItemTypes.Iron && (forge.HasItem(Enums.ItemTypes.CrystalWeak) || forge.HasItem(Enums.ItemTypes.CrystalStrong)))
                            || (!forge.IsItemBufferEmpty() && item.ItemType == Enums.ItemTypes.CrystalWeak && forge.HasItem(Enums.ItemTypes.Iron))
                            || (!forge.IsItemBufferEmpty() && item.ItemType == Enums.ItemTypes.CrystalStrong && forge.HasItem(Enums.ItemTypes.Iron)))
                        {

                            TransformComponent itemTransform = transformMapper.Get(character.Item);
                            TransformComponent forgeTransform = transformMapper.Get(forgeId);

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

                            forge.AddToItemBuffer(item);
                            ItemStateMachineComponent itemState = itemStateMapper.Get(character.Item);
                            forge.AddToItemBufferStates(itemState);
                            itemState.lockedForge = true;

                            itemState.Update(stateMachine, character.Item);
                            Logger.Yanik($"Player {characterId}").Information($"added {item.ItemType} to basic forge {forgeId}");
                        }
                    }
                }
            }

            // interact with bomb forge
            if (forge.ForgeType == Enums.ForgeTypes.BombForge)
            {
                if (item.ItemType == Enums.ItemTypes.Iron || item.ItemType == Enums.ItemTypes.CrystalWeak || item.ItemType == Enums.ItemTypes.Diamond)
                {
                    if (forge.IsItemBufferFull())
                    {
                        Logger.Yanik($"Bomb Forge {forgeId}").Information($"item input buffer is full");
                    }
                    else
                    {
                        // very ugly way to prevent duplicate items in input buffer
                        if (forge.IsItemBufferEmpty() || (!forge.IsItemBufferEmpty() && item.ItemType == Enums.ItemTypes.Iron && (forge.HasItem(Enums.ItemTypes.CrystalWeak) || forge.HasItem(Enums.ItemTypes.Diamond)))
                            || (!forge.IsItemBufferEmpty() && item.ItemType == Enums.ItemTypes.CrystalWeak && forge.HasItem(Enums.ItemTypes.Iron))
                            || (!forge.IsItemBufferEmpty() && item.ItemType == Enums.ItemTypes.Diamond && forge.HasItem(Enums.ItemTypes.Iron)))
                        {

                            TransformComponent itemTransform = transformMapper.Get(character.Item);
                            TransformComponent forgeTransform = transformMapper.Get(forgeId);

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

                            forge.AddToItemBuffer(item);
                            ItemStateMachineComponent itemState = itemStateMapper.Get(character.Item);
                            forge.AddToItemBufferStates(itemState);
                            itemState.lockedForge = true;

                            itemState.Update(stateMachine, character.Item);
                            Logger.Yanik($"Player {characterId}").Information($"added {item.ItemType} to bomb forge {forgeId}");
                        }
                    }
                }
            }
        }
    }
}