using System;
using Microsoft.Xna.Framework;
using Rift.Config;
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

        // Timer to check if crafting is done
        private double _craftingTimer;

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
                    _craftingTimer = 0;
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
        public void UpdateState(GameTime gameTime, bool IsCoalBufferEmpty, bool IsItemBufferFull, bool IsOutputBufferFull)
        {
            switch (CurrentState)
            {
                case ForgeState.Cold:
                    UpdateStateCold(IsCoalBufferEmpty);
                    break;
                case ForgeState.Warm:
                    UpdateStateWarm(gameTime, IsCoalBufferEmpty, IsItemBufferFull);
                    break;
                case ForgeState.Crafting:
                    UpdateStateCrafting(gameTime);
                    break;
                case ForgeState.Finished:
                    UpdateStateFinished(IsOutputBufferFull);
                    break;
                case ForgeState.Full:
                    UpdateStateFull(IsOutputBufferFull);
                    break;
                case ForgeState.Paused:
                    // Remain paused until unpause event occurs
                    break;
                default:
                    throw new Exception("Unknown forge state");
            }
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

        private void UpdateStateWarm(GameTime gameTime, bool isCoalBufferEmpty, bool isItemBufferFull)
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
                // If item buffer full and forge warm, change to crafting state
                if (isItemBufferFull)
                {
                    Fire(ForgeTrigger.TakeItems);
                }
            }
        }

        private void UpdateStateCrafting(GameTime gameTime)
        {
            _craftingTimer += gameTime.ElapsedGameTime.TotalSeconds;

            // If crafting done, change to finished state
            if (_craftingTimer >= GameConfig.Forge.craftingDuration)
            {
                Fire(ForgeTrigger.PutItem);
            }
        }

        private void UpdateStateFinished(bool isOutputBufferFull)
        {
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

        private void UpdateStateFull(bool isOutputBufferFull)
        {
            // Change back to warm state if output has available space
            if (!isOutputBufferFull)
            {
                Fire(ForgeTrigger.OutputNotFull);
            }
        }

        // PLayer interaction with output buffer
        public void updateForgeOutputInteraction(int characterId, int forgeId, ForgeComponent forge,
            ComponentMapper<ItemStateMachineComponent> itemStateMapper, PlayerStateMachineComponent stateMachine,
            ComponentMapper<BombStateMachineComponent> bombStateMapper)
        {
            // Remove orb or bomb from output buffer and update its state
            if (forge.ForgeType == Enums.ForgeTypes.BasicForge)
            {
                Logger.Samuel($"Player {characterId}").Information($"trying to get item from output of basic forge {forgeId}");

                Entity craftedItem = forge.RemoveFromOutputBuffer();
                ItemStateMachineComponent craftedItemState = itemStateMapper.Get(craftedItem.Id);
                craftedItemState.lockedForge = false;
                craftedItemState.Update(stateMachine, craftedItem.Id);
            }
            else
            {
                Logger.Samuel($"Player {characterId}").Information($"trying to get item from output of bomb forge {forgeId}");

                Entity craftedBomb = forge.RemoveFromOutputBuffer();
                BombStateMachineComponent craftedBombState = bombStateMapper.Get(craftedBomb.Id);
                craftedBombState.lockedForge = false;
                craftedBombState.Update(stateMachine, craftedBomb.Id);
            }
        }

        // Player interaction with input buffer
        public void updateForgeInputInteraction(int characterId, CharacterComponent character, PlayerStateMachineComponent stateMachine,
            int forgeId, ForgeComponent forge, ComponentMapper<ItemComponent> itemMapper,
            ComponentMapper<ItemStateMachineComponent> itemStateMapper, ComponentMapper<TransformComponent> transformMapper)
        {
            Logger.Samuel($"Player {characterId}").Information($"trying to put item in forge {forgeId}");

            // Get carried item
            ItemComponent item = itemMapper.Get(character.Item);

            // Add to coal buffer of either basic or bomb forge
            if (item.ItemType == Enums.ItemTypes.Coal)
            {
                ProcessCoalInput(characterId, forgeId, forge, character, stateMachine, itemStateMapper, transformMapper, item);
                return;
            }

            // Interact with basic forge input buffer
            if (forge.ForgeType == Enums.ForgeTypes.BasicForge)
            {
                ProcessBasicOreInput(characterId, forgeId, forge, character, stateMachine, item, itemStateMapper, transformMapper);
            }

            // Interact with bomb forge input buffer
            if (forge.ForgeType == Enums.ForgeTypes.BombForge)
            {
                ProcessBombOreInput(characterId, forgeId, forge, character, stateMachine, item, itemStateMapper, transformMapper);
            }
        }

        // Helper method for processing coal input
        private void ProcessCoalInput(int characterId, int forgeId, ForgeComponent forge, CharacterComponent character,
            PlayerStateMachineComponent stateMachine, ComponentMapper<ItemStateMachineComponent> itemStateMapper,
            ComponentMapper<TransformComponent> transformMapper, ItemComponent item)
        {
            if (forge.IsCoalBufferFull())
            {
                Logger.Samuel($"Forge {forgeId}").Information($"coal buffer is full");
            }
            else
            {
                // Define placement of item on top of forge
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

                // Add item to coal buffer and update its state, locking it in (no pick up)
                forge.AddToCoalBuffer(item);
                ItemStateMachineComponent itemState = itemStateMapper.Get(character.Item);
                forge.AddToCoalBufferStates(itemState);
                itemState.lockedForge = true;

                itemState.Update(stateMachine, character.Item);
                Logger.Samuel($"Player {characterId}").Information($"added coal to forge {forgeId}");
            }
        }

        // Helper method for processing ore input for basic forge
        private void ProcessBasicOreInput(int characterId, int forgeId, ForgeComponent forge, CharacterComponent character,
            PlayerStateMachineComponent stateMachine, ItemComponent item, ComponentMapper<ItemStateMachineComponent> itemStateMapper,
            ComponentMapper<TransformComponent> transformMapper)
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
                        PlaceOreItem(character, forgeId, forge, stateMachine, itemStateMapper, transformMapper, item);
                        Logger.Samuel($"Player {characterId}").Information($"added {item.ItemType} to basic forge {forgeId}");
                    }
                }
            }
        }

        // Helper method for processing ore input for bomb forge
        private void ProcessBombOreInput(int characterId, int forgeId, ForgeComponent forge, CharacterComponent character,
            PlayerStateMachineComponent stateMachine, ItemComponent item, ComponentMapper<ItemStateMachineComponent> itemStateMapper,
            ComponentMapper<TransformComponent> transformMapper)
        {
            // Allowed items to be combined with iron
            var allowedRecipe = new[] { Enums.ItemTypes.CrystalWeak, Enums.ItemTypes.Diamond };

            // Check if correct item
            if (item.ItemType == Enums.ItemTypes.Iron || item.ItemType == Enums.ItemTypes.CrystalWeak || item.ItemType == Enums.ItemTypes.Diamond)
            {
                if (forge.IsItemBufferFull())
                {
                    Logger.Samuel($"Bomb Forge {forgeId}").Information($"item input buffer is full");
                }
                else
                {
                    // Prevent duplicate items in item buffer
                    if (IsValidOreCombination(forge, item.ItemType, allowedRecipe))
                    {
                        PlaceOreItem(character, forgeId, forge, stateMachine, itemStateMapper, transformMapper, item);
                        Logger.Samuel($"Player {characterId}").Information($"added {item.ItemType} to bomb forge {forgeId}");
                    }
                }
            }
        }

        // Helper method to position the ore item and update its state for both basic and bomb forges
        private void PlaceOreItem(CharacterComponent character, int forgeId, ForgeComponent forge, PlayerStateMachineComponent stateMachine,
            ComponentMapper<ItemStateMachineComponent> itemStateMapper, ComponentMapper<TransformComponent> transformMapper, ItemComponent item)
        {
            // Define placement of item on top of forge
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

            // Add item to input buffer and update its state, locking it in (no pick up)
            forge.AddToItemBuffer(item);
            ItemStateMachineComponent itemState = itemStateMapper.Get(character.Item);
            forge.AddToItemBufferStates(itemState);
            itemState.lockedForge = true;
            itemState.Update(stateMachine, character.Item);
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
    }
}