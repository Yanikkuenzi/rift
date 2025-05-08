using System;
using Microsoft.Xna.Framework;
using Rift.Config;
using System.Runtime.InteropServices;
using Vector3 = System.Numerics.Vector3;
using DefaultEcs;
using Rift.AudioSystem;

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
        public double _coalTimer;

        // Timer to check if crafting is done
        public double _craftingTimer;

        // Flag to check if coal was taken from buffer
        public bool _tookCoal;

        // Alternate item position on top of forge
        // May be removed in the future if items aren't displayed physically
        public bool alternateCoalForge = false;
        public bool alternateOreForge = false;

        // Check if entered state to change color
        public bool changeColorCold = false;
        public bool changeColorWarm = false;
        public bool changeColorCrafting = false;
        public bool changeColorFull = false;

        // Used to handle increased forging speed
        private float _spedUpTimer = 0f;


        public Entity depositClose;
        public Entity depositFar;

        private ForgeState _startState = ForgeState.Cold;

        // Forge type reference
        public Enums.ForgeTypes Forge { get; private set; }

        public ForgeStateMachineComponent(Enums.ForgeTypes forge) : base(ForgeState.Cold)
        {
            SetLastState(_startState);
            Forge = forge;

            // State transitions
            _stateMachine.Configure(ForgeState.Cold)
                .Permit(ForgeTrigger.TakeCoal, ForgeState.Warm)
                .Permit(ForgeTrigger.Pause, ForgeState.Paused)
                .OnEntry(() => 
                {
                    changeColorCold = true;
                    Logger.Samuel($"Forge: {Forge}").Information("Entered Cold State");
                });

            _stateMachine.Configure(ForgeState.Warm)
                .Permit(ForgeTrigger.NoCoal, ForgeState.Cold)
                .Permit(ForgeTrigger.TakeItems, ForgeState.Crafting)
                .Permit(ForgeTrigger.Pause, ForgeState.Paused)
                .OnEntry(() => 
                {
                    changeColorWarm = true;
                    Logger.Samuel($"Forge: {Forge}").Information("Entered Warm State");
                });

            _stateMachine.Configure(ForgeState.Crafting)
                .Permit(ForgeTrigger.NoCoal, ForgeState.Cold)
                .Permit(ForgeTrigger.PutItem, ForgeState.Finished)
                .Permit(ForgeTrigger.Pause, ForgeState.Paused)
                .OnEntry(() =>
                {
                    changeColorCrafting = true;
                    Logger.Samuel($"Forge: {Forge}").Information("Entered Crafting State");
                });

            _stateMachine.Configure(ForgeState.Finished)
                .Permit(ForgeTrigger.NoCoal, ForgeState.Cold)
                .Permit(ForgeTrigger.OutputFull, ForgeState.Full)
                .Permit(ForgeTrigger.OutputNotFull, ForgeState.Warm)
                .Permit(ForgeTrigger.Pause, ForgeState.Paused)
                .OnEntry(() => Logger.Samuel($"Forge: {Forge}").Information("Entered Finished State"));

            _stateMachine.Configure(ForgeState.Full)
                .Permit(ForgeTrigger.NoCoal, ForgeState.Cold)
                .Permit(ForgeTrigger.OutputNotFull, ForgeState.Warm)
                .Permit(ForgeTrigger.Pause, ForgeState.Paused)
                .OnEntry(() => 
                {
                    changeColorFull = true;
                    Logger.Samuel($"Forge: {Forge}").Information("Entered Full State");
                });

            _stateMachine.Configure(ForgeState.Paused)
                .Permit(ForgeTrigger.OutputFull, ForgeState.Full)
                .Permit(ForgeTrigger.PutItem, ForgeState.Finished)
                .Permit(ForgeTrigger.TakeItems, ForgeState.Crafting)
                .Permit(ForgeTrigger.OutputNotFull, ForgeState.Warm)
                .Permit(ForgeTrigger.NoCoal, ForgeState.Cold)
                .OnEntry(() => Logger.Samuel($"Forge: {Forge}").Information("Entered Paused State"));
        }

        // Pause menu methods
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

        // Main FSM state transition method
        public void UpdateState(GameTime gameTime, bool IsCoalBufferEmpty, bool IsItemBufferFull, bool itemBufferEmpty, bool IsOutputBufferFull)
        {
            switch (CurrentState)
            {
                case ForgeState.Cold:
                    UpdateStateCold(IsCoalBufferEmpty);
                    break;
                case ForgeState.Warm:
                    UpdateStateWarm(gameTime, IsCoalBufferEmpty, IsItemBufferFull, itemBufferEmpty);
                    break;
                case ForgeState.Crafting:
                    UpdateStateCrafting(gameTime);
                    break;
                case ForgeState.Finished:
                    UpdateStateFinished(gameTime, IsOutputBufferFull);
                    break;
                case ForgeState.Full:
                    UpdateStateFull(gameTime, IsOutputBufferFull);
                    break;
                case ForgeState.Paused:
                    // Remain paused until unpause event occurs
                    break;
                default:
                    throw new Exception("Unknown forge state");
            }

            // Reduce timer handling increased crafting speed
            _spedUpTimer = MathF.Max(0, _spedUpTimer - (float)gameTime.ElapsedGameTime.TotalSeconds);
        }

        private void UpdateStateCold(bool isCoalBufferEmpty)
        {
            // If coal in buffer, transition to warm state and start timer
            if (!isCoalBufferEmpty)
            {
                _coalTimer = 0;
                _tookCoal = true;
                Fire(ForgeTrigger.TakeCoal);
            }
        }

        private void UpdateStateWarm(GameTime gameTime, bool isCoalBufferEmpty, bool isItemBufferFull, bool itemBufferEmpty)
        {
            _coalTimer += gameTime.ElapsedGameTime.TotalSeconds;

            // If timer runs out and no coal in buffer, transition to cold state
            // Else if coal in buffer, restart timer
            // Timer persists even after changing states, no reset at entry
            if (_coalTimer >= GameConfig.Forge.heatDuration)
            {
                if (isCoalBufferEmpty)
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
                if (Forge == Enums.ForgeTypes.BasicForge)
                {
                    // If item buffer full and forge warm, change to crafting state
                    if (isItemBufferFull)
                    {
                        Fire(ForgeTrigger.TakeItems);
                    }
                } else {
                    // Bomb forge only accepts one item
                    if (!itemBufferEmpty)
                    {
                        Fire(ForgeTrigger.TakeItems);
                    }
                }
            }
        }

        private void UpdateStateCrafting(GameTime gameTime)
        {
            _coalTimer += gameTime.ElapsedGameTime.TotalSeconds;

            float timePassed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_spedUpTimer > 0)
                timePassed *= GameConfig.Effects.CraftingSpeedMultiplier;
            
            _craftingTimer += timePassed;
            
            if (Forge == Enums.ForgeTypes.BasicForge) {
                 // If crafting done, change to finished state
                if (_craftingTimer >= GameConfig.Forge.craftingDuration)
                {
                    Fire(ForgeTrigger.PutItem);
                }
            } else {
                // If crafting done, change to finished state
                if (_craftingTimer >= GameConfig.Forge.bombCraftingDuration)
                {
                    Fire(ForgeTrigger.PutItem);
                }
            }
        }

        private void UpdateStateFinished(GameTime gameTime, bool isOutputBufferFull)
        {
            _coalTimer += gameTime.ElapsedGameTime.TotalSeconds;

            // If output full, wait until space is available, else change back to warm state
            if (isOutputBufferFull)
            {
                Fire(ForgeTrigger.OutputFull);
            }
            else
            {
                Fire(ForgeTrigger.OutputNotFull);
            }
        }

        private void UpdateStateFull(GameTime gameTime, bool isOutputBufferFull)
        {
            _coalTimer += gameTime.ElapsedGameTime.TotalSeconds;

            // Change back to warm state if output has available space
            if (!isOutputBufferFull)
            {
                Fire(ForgeTrigger.OutputNotFull);
            }
        }

        public void updateForgeOutputInteraction(Entity characterEntity, ForgeComponent forge,
        PlayerStateMachineComponent stateMachine, ForgeStateMachineComponent forgeFSM, Entity? deposit)
        {
            // Remove orb or bomb from output buffer and update its state
            if (forge.ForgeType == Enums.ForgeTypes.BasicForge)
            {
                Logger.Yanik($"Player {characterEntity}").Information($"trying to get item from output of basic forge");
                Logger.Samuel($"Player {characterEntity}").Information($"trying to get item from output of basic forge");

                int slot = (deposit == forgeFSM.depositClose) ? 0 : 1;

                Entity? craftedItem = forge.RemoveFromOutputBuffer(slot);
                if (!craftedItem.HasValue) {
                    Logger.Bruce("Forge").Error("The forge output Null");
                    return;
                }

                ItemStateMachineComponent craftedItemState = craftedItem.Value.Get<ItemStateMachineComponent>();
                craftedItemState.lockedForge = false;
                craftedItemState.Update(stateMachine, craftedItem.Value);
                characterEntity.Get<PlayerStateMachineComponent>().PickupItem(craftedItem.Value, false);
                var position = characterEntity.Get<TransformComponent>().Position;
                FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.PickUp, position);
            }
            else
            {
                Logger.Yanik($"Player {characterEntity}").Information($"trying to get item from output of bomb forge");
                Logger.Samuel($"Player {characterEntity}").Information($"trying to get item from output of bomb forge");

                int slot = (deposit == forgeFSM.depositClose) ? 0 : 1;

                Entity? craftedBomb = forge.RemoveFromOutputBuffer(slot);
                if (!craftedBomb.HasValue) {
                    Logger.Bruce("Forge").Error("The forge output Null");
                    return;
                }

                BombStateMachineComponent craftedBombState = craftedBomb.Value.Get<BombStateMachineComponent>();
                craftedBombState.lockedForge = false;
                craftedBombState.Update(stateMachine, craftedBomb.Value);
                characterEntity.Get<PlayerStateMachineComponent>().PickupItem(craftedBomb.Value, true);
                var position = characterEntity.Get<TransformComponent>().Position;
                FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.PickUp, position);
            }
        }

        public void updateForgeInputInteraction(in Entity characterEntity, CharacterComponent characterComponent, PlayerStateMachineComponent stateMachine, in Entity forgeEntity, ForgeComponent forgeComponent)
        {
            Logger.Yanik($"Player {characterEntity}").Information($"trying to put item in forge {forgeEntity}");

            if (!characterComponent.Item.HasValue){
                Logger.Bruce("Items").Information("character doesn't have a compoment");
            }
            Logger.Samuel($"Player {characterEntity}").Information($"trying to put item in forge {forgeEntity}");

            Entity itemEntity = characterComponent.Item.Value;
            ItemComponent itemComponent = itemEntity.Get<ItemComponent>();

            // Add to coal buffer of either basic or bomb forge
            if (itemComponent.ItemType == Enums.ItemTypes.Coal)
            {
                ProcessCoalInput(characterEntity, forgeEntity, forgeComponent, characterComponent, stateMachine, itemComponent);
                return;
            }

            // Interact with basic forge input buffer
            if (forgeComponent.ForgeType == Enums.ForgeTypes.BasicForge)
            {
                ProcessBasicOreInput(characterEntity, forgeEntity, forgeComponent, characterComponent, stateMachine, itemComponent);
            }

            // Interact with bomb forge input buffer
            if (forgeComponent.ForgeType == Enums.ForgeTypes.BombForge)
            {
                ProcessBombOreInput(characterEntity, forgeEntity, forgeComponent, characterComponent, stateMachine, itemComponent);
            }
        }

        // Helper method for processing coal input
        private void ProcessCoalInput(in Entity characterId, in Entity forgeId, ForgeComponent forge, CharacterComponent character,PlayerStateMachineComponent stateMachine,ItemComponent item)
        {
            if (forge.IsCoalBufferFull())
            {
                Logger.Samuel($"Forge {forgeId}").Information($"coal buffer is full");
            }
            else
            {
                // Define placement of item on top of forge
                TransformComponent itemTransform = character.Item.Value.Get<TransformComponent>();
                TransformComponent forgeTransform = forgeId.Get<TransformComponent>();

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

                // Add item to coal buffer and update its state, locking it in (no pick up)
                forge.AddToCoalBuffer(item);
                ItemStateMachineComponent itemState = character.Item.Value.Get<ItemStateMachineComponent>();
                forge.AddToCoalBufferStates(itemState);
                itemState.lockedForge = true;

                itemState.Update(stateMachine, character.Item.Value);
                Logger.Samuel($"Player {characterId}").Information($"added coal to forge {forgeId}");
            }
        }

        // Helper method for processing ore input for basic forge
        private void ProcessBasicOreInput(in Entity characterId, in Entity forgeId, ForgeComponent forge, CharacterComponent character,
            PlayerStateMachineComponent stateMachine, ItemComponent item)
        {
            // Allowed items to be combined with iron
            var allowedRecipe = new[] { Enums.ItemTypes.CrystalWeak, Enums.ItemTypes.CrystalStrong };

            // Check if correct item
            if (item.ItemType == Enums.ItemTypes.Iron || item.ItemType == Enums.ItemTypes.CrystalWeak || item.ItemType == Enums.ItemTypes.CrystalStrong)
            {
                if (forge.IsItemBufferFull())
                {
                    Logger.Samuel($"Basic Forge {forgeId}").Information($"item input buffer is full");
                }
                else
                {
                    // Prevent duplicate items in item buffer
                    if (IsValidOreCombination(forge, item.ItemType, allowedRecipe))
                    {
                        PlaceOreItem(character, forgeId, forge, stateMachine, item);
                        Logger.Samuel($"Player {characterId}").Information($"added {item.ItemType} to basic forge {forgeId}");
                    }
                }
            }
        }

        // Helper method for processing ore input for bomb forge
        private void ProcessBombOreInput(in Entity characterId, in Entity forgeId, ForgeComponent forge, CharacterComponent character,
            PlayerStateMachineComponent stateMachine, ItemComponent item)
        {
            // Allowed items to be combined with iron
            //var allowedRecipe = new[] { Enums.ItemTypes.CrystalWeak, Enums.ItemTypes.Diamond };

            // Check if correct item
            if (item.ItemType == Enums.ItemTypes.Iron /*|| item.ItemType == Enums.ItemTypes.CrystalWeak || item.ItemType == Enums.ItemTypes.Diamond*/)
            {
                if (!forge.IsItemBufferEmpty())
                {
                    Logger.Samuel($"Bomb Forge {forgeId}").Information($"item input buffer is full");
                }
                else
                {
                    // Prevent duplicate items in item buffer
                    //if (IsValidOreCombination(forge, item.ItemType, allowedRecipe))
                    //{
                        PlaceOreItem(character, forgeId, forge, stateMachine, item);
                        Logger.Samuel($"Player {characterId}").Information($"added {item.ItemType} to bomb forge {forgeId}");
                    //}
                }
            }
        }

        // Helper method to position the ore item and update its state for both basic and bomb forges
        private void PlaceOreItem(CharacterComponent character, Entity forgeId, ForgeComponent forge, PlayerStateMachineComponent stateMachine,ItemComponent item)
        {
            // Define placement of item on top of forge
            TransformComponent itemTransform = character.Item.Value.Get<TransformComponent>();
            TransformComponent forgeTransform = forgeId.Get<TransformComponent>();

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

            // Add item to input buffer and update its state, locking it in (no pick up)
            forge.AddToItemBuffer(item);
            ItemStateMachineComponent itemState = character.Item.Value.Get<ItemStateMachineComponent>();
            forge.AddToItemBufferStates(itemState);
            itemState.lockedForge = true;
            itemState.Update(stateMachine, character.Item.Value);
        }

        // Check if item is allowed to enter forge
        private bool IsValidOreCombination(ForgeComponent forge, Enums.ItemTypes newItemType, Enums.ItemTypes[] allowedCombos)
        {
            if (forge.IsItemBufferEmpty())
                return true;

            if (!forge.HasItem(Enums.ItemTypes.Iron) && newItemType == Enums.ItemTypes.Iron)
                return true;

            foreach (var comboItem in allowedCombos)
            {
                if (forge.HasItem(comboItem) && newItemType == Enums.ItemTypes.Iron)
                    return true;

                if (comboItem == newItemType && forge.HasItem(Enums.ItemTypes.Iron))
                    return true;
            }

            return false;
        }

        public void SpeedUpCrafting() {
            _spedUpTimer += GameConfig.Effects.CraftingSpeedChangeDuration;
        }
    }

}