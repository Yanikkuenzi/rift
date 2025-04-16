using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Config;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Components.Render;
using System;
using Vector3 = System.Numerics.Vector3;
using Vector2 = System.Numerics.Vector2;
using Matrix = System.Numerics.Matrix4x4;
using BepuPhysics.Collidables;
using Rift.AudioSystem;

namespace Rift.UpdateSystem.Systems
{
    public class ForgeSystem : EntityUpdateSystem
    {
        private ComponentMapper<TransformComponent> _transformMapper;
        private ComponentMapper<ForgeComponent> _forgeMapper;
        private ComponentMapper<ForgeStateMachineComponent> _stateMachineMapper;
        private ComponentMapper<ItemStateMachineComponent> _itemStateMachineMapper;
        private ComponentMapper<BombStateMachineComponent> _bombStateMachineMapper;
        private ComponentMapper<RenderInstanceComponent> _renderInstanceMapper;
        private ComponentMapper<StatusBarComponent> _statusBarMapper;

        // Alternate item position on top of forge
        // May be removed in the future if items aren't displayed physically
        bool alternateOutput = false;

        public ForgeSystem()
            : base(Aspect.One(typeof(ForgeComponent)))
        { }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _forgeMapper = mapperService.GetMapper<ForgeComponent>();
            _stateMachineMapper = mapperService.GetMapper<ForgeStateMachineComponent>();
            _itemStateMachineMapper = mapperService.GetMapper<ItemStateMachineComponent>();
            _bombStateMachineMapper = mapperService.GetMapper<BombStateMachineComponent>();
            _renderInstanceMapper = mapperService.GetMapper<RenderInstanceComponent>();
            _statusBarMapper = mapperService.GetMapper<StatusBarComponent>();
        }

        // Main forge update loop
        public override void Update(GameTime gameTime)
        {
            foreach (var entity in ActiveEntities)
            {
                // If entity not forge, continue
                var transform = _transformMapper.Get(entity);
                var forge = _forgeMapper.Get(entity);
                if (forge == null)
                {
                    continue;
                }

                var stateMachine = _stateMachineMapper.Get(entity);
                var renderInstance = _renderInstanceMapper.Get(entity);

                bool coalBufferEmpty = forge.IsCoalBufferEmpty();
                bool itemBufferFull = forge.IsItemBufferFull();
                bool outputBufferFull = forge.IsOutputBufferFull();

                // Update FSM of forge
                stateMachine.UpdateState(gameTime, coalBufferEmpty, itemBufferFull, outputBufferFull);

                // Check if color change after state transition
                // Maybe in the future add a color when crafting is done (short 1-2 seconds indicator)
                ProcessColorChanges(stateMachine, renderInstance);

                // Check if coal needs to be removed from buffer and destroyed
                ProcessCoalRemoval(stateMachine, forge);

                // Create items after crafting
                if (stateMachine.CurrentState == ForgeState.Finished)
                {
                    ProcessCraftedItems(forge, stateMachine, transform, ref alternateOutput);
                }

                var statusBarComponent = _statusBarMapper.Get(entity);

                if (statusBarComponent != null) 
                {
                    UpdateStatusBar(statusBarComponent, stateMachine);
                }
            }
        }

        // Processes the color change triggers
        private void ProcessColorChanges(ForgeStateMachineComponent stateMachine, RenderInstanceComponent renderInstance)
        {
            if (stateMachine.changeColorCold)
            {
                renderInstance.changeMaterial("ForgeBase");
                stateMachine.changeColorCold = false;
            }

            if (stateMachine.changeColorWarm)
            {
                renderInstance.changeMaterial("Orange");
                stateMachine.changeColorWarm = false;
            }

            if (stateMachine.changeColorCrafting)
            {
                renderInstance.changeMaterial("Yellow");
                stateMachine.changeColorCrafting = false;
            }

            if (stateMachine.changeColorFull)
            {
                renderInstance.changeMaterial("Red");
                stateMachine.changeColorFull = false;
            }
        }

        // Removes coal from the forge buffer if needed and destroys it
        private void ProcessCoalRemoval(ForgeStateMachineComponent stateMachine, ForgeComponent forge)
        {
            if (stateMachine.CurrentState == ForgeState.Warm && stateMachine._tookCoal)
            {
                // Check if coal needs to be removed from buffer and destroyed
                ItemComponent coal = forge.RemoveFromCoalBuffer();
                ItemStateMachineComponent coalState = forge.RemoveFromCoalBufferStates();
                coalState.Fire(ItemTrigger.ForgeDestroy);
                stateMachine._tookCoal = false;
            }
        }

        // Processes item or bomb creation when crafting is done
        private void ProcessCraftedItems(ForgeComponent forge, ForgeStateMachineComponent stateMachine, TransformComponent transform, ref bool alternateOutput)
        {
            // Basic forge item creation
            if (forge.ForgeType == Enums.ForgeTypes.BasicForge)
            {
                // Check for small orb recipe and create item
                if (forge.HasItemCombination(Enums.ItemTypes.CrystalWeak, Enums.ItemTypes.Iron))
                {
                    RenderComponent renderComponent = new RenderComponent("orb1", "MatBlinn");

                    Vector3 pos = GetAlternatePosition(transform.Position, ref alternateOutput, new Vector3(1.5f, 0.0f, 0.6f), new Vector3(1.5f, 0.0f, -0.6f));

                    var physicsSimulation = PhysicsSimulation.Singleton;
                    Box itemBox = new Box(pos.X, pos.Y, pos.Z);
                    physicsSimulation.AddShape("item", itemBox);

                    Entity craftedItem = EntityFactory.CreateItem(
                        pos,
                        Matrix.Identity,
                        new Vector3(0.5f),
                        pos,
                        "item",
                        "DarkGreenGlow",
                        Enums.ItemTypes.OrbSmall,
                        renderComponent
                    );

                    // Prevent item from being picked up without interacting with forge
                    ItemStateMachineComponent craftedItemFSM = _itemStateMachineMapper.Get(craftedItem.Id);
                    craftedItemFSM.lockedForge = true;
                    craftedItemFSM.Fire(ItemTrigger.UseItem);

                    forge.AddToOutputBuffer(craftedItem);
                    Logger.Samuel($"Forge: {forge}").Information($"crafted small orb");
                }

                // Check for large orb recipe and create item
                if (forge.HasItemCombination(Enums.ItemTypes.CrystalStrong, Enums.ItemTypes.Iron))
                {
                    RenderComponent renderComponent = new RenderComponent("orb1", "MatBlinn");

                    Vector3 pos = GetAlternatePosition(transform.Position, ref alternateOutput, new Vector3(1.5f, 0.0f, 0.6f), new Vector3(1.5f, 0.0f, -0.6f));

                    var physicsSimulation = PhysicsSimulation.Singleton;
                    Box itemBox = new Box(pos.X, pos.Y, pos.Z);
                    physicsSimulation.AddShape("item", itemBox);

                    Entity craftedItem = EntityFactory.CreateItem(
                        pos,
                        Matrix.Identity,
                        new Vector3(0.25f),
                        pos,
                        "item",
                        "GreenGlow",
                        Enums.ItemTypes.OrbLarge,
                        renderComponent
                    );

                    // Prevent item from being picked up without interacting with forge
                    ItemStateMachineComponent craftedItemFSM = _itemStateMachineMapper.Get(craftedItem.Id);
                    craftedItemFSM.lockedForge = true;
                    craftedItemFSM.Fire(ItemTrigger.UseItem);

                    forge.AddToOutputBuffer(craftedItem);
                    Logger.Samuel($"Forge: {forge}").Information($"crafted large orb");
                }
    
                FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.OrbForgeDone, transform.Position);
            }

            // Bomb forge item creation
            if (forge.ForgeType == Enums.ForgeTypes.BombForge)
            {
                // Check for standard bomb recipe and create item
                if (forge.HasItemCombination(Enums.ItemTypes.CrystalWeak, Enums.ItemTypes.Iron))
                {
                    RenderComponent renderComponent = new RenderComponent("bomb", "MatBlinn");

                    Vector3 pos = GetAlternatePosition(transform.Position, ref alternateOutput, new Vector3(1.5f, 0.0f, 0.6f), new Vector3(1.5f, 0.0f, -0.6f));

                    var physicsSimulation = PhysicsSimulation.Singleton;
                    Box bombBox = new Box(pos.X, pos.Y, pos.Z);
                    physicsSimulation.AddShape("bomb", bombBox);

                    Entity craftedBomb = EntityFactory.CreateBomb(
                        pos,
                        Matrix.Identity,
                        new Vector3(0.7f),
                        "bomb",
                        "BombMaterial",
                        Enums.BombTypes.StandardBomb,
                        renderComponent
                    );

                    // Prevent item from being picked up without interacting with forge
                    BombStateMachineComponent craftedBombFSM = _bombStateMachineMapper.Get(craftedBomb.Id);
                    craftedBombFSM.lockedForge = true;

                    forge.AddToOutputBuffer(craftedBomb);
                    Logger.Samuel($"Forge: {forge}").Information($"crafted standard bomb");
                }

                // Check for river bomb recipe and create item
                if (forge.HasItemCombination(Enums.ItemTypes.Diamond, Enums.ItemTypes.Iron))
                {
                    RenderComponent renderComponent = new RenderComponent("bomb", "MatBlinn");

                    Vector3 pos = GetAlternatePosition(transform.Position, ref alternateOutput, new Vector3(1.5f, 0.0f, 0.6f), new Vector3(1.5f, 0.0f, -0.6f));

                    var physicsSimulation = PhysicsSimulation.Singleton;
                    Box bombBox = new Box(pos.X, pos.Y, pos.Z);
                    physicsSimulation.AddShape("bomb", bombBox);

                    Entity craftedBomb = EntityFactory.CreateBomb(
                        pos,
                        Matrix.Identity,
                        new Vector3(0.5f),
                        "bomb",
                        "BombMaterial",
                        Enums.BombTypes.RiverBomb,
                        renderComponent
                    );

                    // Prevent item from being picked up without interacting with forge
                    BombStateMachineComponent craftedBombFSM = _bombStateMachineMapper.Get(craftedBomb.Id);
                    craftedBombFSM.lockedForge = true;

                    forge.AddToOutputBuffer(craftedBomb);
                    Logger.Samuel($"Forge: {forge}").Information($"crafted river bomb");
                }
                FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.BombForgeDone, transform.Position);

            }

            // Remove items from input buffer and destroy them after crafting is done
            ItemComponent item1 = forge.RemoveFromItemBuffer();
            ItemComponent item2 = forge.RemoveFromItemBuffer();
            ItemStateMachineComponent itemState1 = forge.RemoveFromItemBufferStates();
            ItemStateMachineComponent itemState2 = forge.RemoveFromItemBufferStates();
            itemState1.Fire(ItemTrigger.ForgeDestroy);
            itemState2.Fire(ItemTrigger.ForgeDestroy);
            stateMachine._craftingTimer = 0;
        }

        // Alternate between output item location
        private Vector3 GetAlternatePosition(Vector3 basePosition, ref bool alternateFlag, Vector3 optionA, Vector3 optionB)
        {
            Vector3 offset = alternateFlag ? optionA : optionB;
            alternateFlag = !alternateFlag;
            return basePosition + offset;
        }

        // Update status bar based on left column of spritesheet
        private void UpdateStatusBar(StatusBarComponent statusBarComponent, ForgeStateMachineComponent stateMachine)
        {
            int totalFramesCoal = 6; // ignore empty sprite
            int totalFramesCrafting = 7;

            float progressCoal = (float)(stateMachine._coalTimer / GameConfig.Forge.heatDuration);
            float progressCrafting = (float)(stateMachine._craftingTimer / GameConfig.Forge.craftingDuration);

            progressCoal = Math.Clamp(progressCoal, 0f, 1f);
            progressCrafting = Math.Clamp(progressCrafting, 0f, 1f);

            // Inverted row index
            int frameCoal = totalFramesCoal - (int)(progressCoal * totalFramesCoal);

            // Normal row index
            int frameCrafting = (int)(progressCrafting * totalFramesCrafting);

            frameCoal = Math.Clamp(frameCoal, 1, totalFramesCoal);
            frameCrafting = Math.Clamp(frameCrafting, 0, totalFramesCrafting - 1);

            // Grab index at first column
            if (stateMachine.CurrentState == ForgeState.Cold) {
                statusBarComponent.StatusBars[0].SpriteIndex = new Vector2(0, 0);
                statusBarComponent.StatusBars[1].SpriteIndex = new Vector2(0, 0);
            } else {
                statusBarComponent.StatusBars[0].SpriteIndex = new Vector2(0, frameCoal);
                statusBarComponent.StatusBars[1].SpriteIndex = new Vector2(0, frameCrafting);
            }

            // Recompute sprite transform
            statusBarComponent.StatusBars[0].SetLocalTransform();
            statusBarComponent.StatusBars[1].SetLocalTransform();
        }
    }
}