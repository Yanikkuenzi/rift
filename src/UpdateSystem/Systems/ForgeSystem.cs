using Microsoft.Xna.Framework;

using Rift.Config;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Components.Render;
using System;
using Vector3 = System.Numerics.Vector3;
using Vector2 = System.Numerics.Vector2;
using Matrix = System.Numerics.Matrix4x4;
using BepuPhysics.Collidables;
using DefaultEcs;
using DefaultEcs.System;
using Rift.AudioSystem;
using Rift.Enums;
using System.Numerics;

namespace Rift.UpdateSystem.Systems
{
    public class ForgeSystem :  AEntitySetSystem<GameTime>
    {
        // private ComponentMapper<TransformComponent> _transformMapper;
        // private ComponentMapper<ForgeComponent> _forgeMapper;
        // private ComponentMapper<ForgeStateMachineComponent> _stateMachineMapper;
        // private ComponentMapper<ItemStateMachineComponent> _itemStateMachineMapper;
        // private ComponentMapper<BombStateMachineComponent> _bombStateMachineMapper;
        // private ComponentMapper<RenderInstanceComponent> _renderInstanceMapper;

        // Alternate item position on top of forge
        // May be removed in the future if items aren't displayed physically
        //bool alternateOutput = false;

        //Box wall = new Box(0.5f, 0.5f, 0.5f);

        public ForgeSystem(World world)
            : base(world.GetEntities().With<ForgeComponent>().AsSet()){}

       

        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {

            foreach (var entity in entities)
            {
                if (!entity.IsAlive) continue;
                var transform = entity.Get<TransformComponent>();
                var forge = entity.Get<ForgeComponent>();

                if (forge == null) continue;

                var stateMachine = entity.Get<ForgeStateMachineComponent>();
                var renderInstance = entity.Get<RenderInstanceComponent>();

                bool coalBufferEmpty = forge.IsCoalBufferEmpty();
                bool itemBufferFull = forge.IsItemBufferFull();
                bool itemBufferEmpty = forge.IsItemBufferEmpty();
                bool outputBufferFull = forge.IsOutputBufferFull();

                // Update FSM of forge
                stateMachine.UpdateState(gameTime, coalBufferEmpty, itemBufferFull, itemBufferEmpty, outputBufferFull);

                // Update the forge particle system
                ParticleSystemStateMachineComponent particleSystemFSM = forge.ParticleSystem.Get<ParticleSystemStateMachineComponent>();
                switch (stateMachine.CurrentState)
                {
                    case ForgeState.Full:
                    case ForgeState.Cold:
                        if (particleSystemFSM.CurrentState == ParticleSystemState.Active) particleSystemFSM.Fire(ParticleSystemTrigger.Deactivate);
                        break;
                    case ForgeState.Crafting:
                        if (particleSystemFSM.CurrentState == ParticleSystemState.Idle) particleSystemFSM.Fire(ParticleSystemTrigger.Activate);
                        if (forge.ForgeType == Enums.ForgeTypes.BombForge) {
                            if (forge.Team == Teams.FireTeam) forge.ParticleSystem.Get<ParticleSystemComponent>().Material = "SelectiveYellow";
                            else forge.ParticleSystem.Get<ParticleSystemComponent>().Material = "BrightPurple";
                        }
                        else forge.ParticleSystem.Get<ParticleSystemComponent>().Material = "GreenGlow";
                        break;
                    case ForgeState.Warm:
                        if (particleSystemFSM.CurrentState == ParticleSystemState.Idle) particleSystemFSM.Fire(ParticleSystemTrigger.Activate);
                        forge.ParticleSystem.Get<ParticleSystemComponent>().Material = "DarkGray";
                        break;
                }

                // Check if color change after state transition
                // Maybe in the future add a color when crafting is done (short 1-2 seconds indicator)
                ProcessColorChanges(forge, stateMachine, renderInstance);

                // Check if coal needs to be removed from buffer and destroyed
                ProcessCoalRemoval(stateMachine, forge);

                // Create items after crafting
                if (stateMachine.CurrentState == ForgeState.Finished)
                {
                    ProcessCraftedItems(forge, stateMachine, transform);
                }

                float statusBarTimer = (float)gameTime.TotalGameTime.TotalSeconds;

                if  (entity.Has<StatusBarComponent>()) 
                {
                    var statusBarComponent = entity.Get<StatusBarComponent>();

                    UpdateStatusBar(statusBarComponent, stateMachine, forge, statusBarTimer);
                }
            }
        }

        // Processes the color change triggers
        private void ProcessColorChanges(ForgeComponent forgeComponent, ForgeStateMachineComponent stateMachine, RenderInstanceComponent renderInstance)
        {
            
            if (forgeComponent.Team == Teams.FireTeam) {
            
                if (stateMachine.changeColorFull)
                {
                    renderInstance.changeMaterial("RedFire");
                    stateMachine.changeColorFull = false;
                } else {

                    if (forgeComponent.ForgeType == Enums.ForgeTypes.BasicForge) renderInstance.changeMaterial("VividRed");
                    else renderInstance.changeMaterial("GiantsOrange");

                }
            } else {
                if (stateMachine.changeColorFull)
                {
                    renderInstance.changeMaterial("BlueFire");
                    stateMachine.changeColorFull = false;
                } else {
                    if (forgeComponent.ForgeType == Enums.ForgeTypes.BasicForge) renderInstance.changeMaterial("VividBlue");
                    else renderInstance.changeMaterial("ElectricBlue");

                }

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
        private void ProcessCraftedItems(ForgeComponent forge, ForgeStateMachineComponent stateMachine, TransformComponent transform)
        {
            // Basic forge item creation
            if (forge.ForgeType == Enums.ForgeTypes.BasicForge)
            {
                // Check for small orb recipe and create item
                if (forge.HasItemCombination(Enums.ItemTypes.CrystalWeak, Enums.ItemTypes.Iron))
                {
                    RenderComponent renderComponent = new RenderComponent("orb1", "MatBlinn");

                    Vector3 pos = GetPositionOutput(forge.deposit1, forge.deposit2, forge, stateMachine);

                    int slot = forge.IsOutputBufferEmpty(0) ? 0 : 1;

                    var physicsSimulation = PhysicsSimulation.Singleton;
                    Box itemBox = new Box(pos.X, pos.Y, pos.Z);
                    physicsSimulation.AddShape("item", itemBox);

                    Entity craftedItem = EntityFactory.CreateItem(
                        pos,
                        Matrix.Identity,
                        new Vector3(0.3f),
                        pos,
                        "item",
                        "DarkGreenGlow",
                        Enums.ItemTypes.OrbSmall,
                        renderComponent
                    );

                    // Prevent item from being picked up without interacting with forge

                    ItemStateMachineComponent craftedItemFSM = craftedItem.Get<ItemStateMachineComponent>();
                    craftedItemFSM.lockedForge = true;
                    craftedItemFSM.Fire(ItemTrigger.UseItem);

                    forge.AddToOutputBuffer(slot, craftedItem);
                    Logger.Samuel($"Forge: {forge}").Information($"crafted small orb");
                }

                // Check for large orb recipe and create item
                if (forge.HasItemCombination(Enums.ItemTypes.CrystalStrong, Enums.ItemTypes.Iron))
                {
                    RenderComponent renderComponent = new RenderComponent("orb1", "MatBlinn");

                    Vector3 pos = GetPositionOutput(forge.deposit1, forge.deposit2, forge, stateMachine);

                    int slot = forge.IsOutputBufferEmpty(0) ? 0 : 1;

                    var physicsSimulation = PhysicsSimulation.Singleton;
                    Box itemBox = new Box(pos.X, pos.Y, pos.Z);
                    physicsSimulation.AddShape("item", itemBox);

                    Entity craftedItem = EntityFactory.CreateItem(
                        pos,
                        Matrix.Identity,
                        new Vector3(0.5f),
                        pos,
                        "item",
                        "GreenGlow",
                        Enums.ItemTypes.OrbLarge,
                        renderComponent
                    );

                    // Prevent item from being picked up without interacting with forge
                    ItemStateMachineComponent craftedItemFSM = craftedItem.Get<ItemStateMachineComponent>();
                    craftedItemFSM.lockedForge = true;
                    craftedItemFSM.Fire(ItemTrigger.UseItem);

                    forge.AddToOutputBuffer(slot, craftedItem);
                    Logger.Samuel($"Forge: {forge}").Information($"crafted large orb");
                }

                ItemComponent item1 = forge.RemoveFromItemBuffer();
                ItemComponent item2 = forge.RemoveFromItemBuffer();
                ItemStateMachineComponent itemState1 = forge.RemoveFromItemBufferStates();
                ItemStateMachineComponent itemState2 = forge.RemoveFromItemBufferStates();
                itemState1.Fire(ItemTrigger.ForgeDestroy);
                itemState2.Fire(ItemTrigger.ForgeDestroy);
                stateMachine._craftingTimer = 0;
    
                FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.OrbForgeDone, transform.Position);
            }

            // Bomb forge item creation
            if (forge.ForgeType == Enums.ForgeTypes.BombForge)
            {
                // Check for standard bomb recipe and create item (now only iron)
                if (forge.HasItem(Enums.ItemTypes.Iron))
                {
                    RenderComponent renderComponent = new RenderComponent("bomb", "MatBlinn");

                    Vector3 pos = GetPositionOutput(forge.deposit1, forge.deposit2, forge, stateMachine);

                    int slot = forge.IsOutputBufferEmpty(0) ? 0 : 1;

                    var physicsSimulation = PhysicsSimulation.Singleton;
                    Box bombBox = new Box(pos.X, pos.Y, pos.Z);
                    physicsSimulation.AddShape("bomb", bombBox);

                    Entity craftedBomb = EntityFactory.CreateBomb(
                        pos,
                        Matrix.Identity,
                        new Vector3(0.7f),
                        Enums.BombTypes.StandardBomb,
                        renderComponent,
                        forge.Team
                    );
                    // Prevent item from being picked up without interacting with forge
                    BombStateMachineComponent craftedBombFSM = craftedBomb.Get<BombStateMachineComponent>();
                    craftedBombFSM.lockedForge = true;

                    forge.AddToOutputBuffer(slot, craftedBomb);
                    Logger.Samuel($"Forge: {forge}").Information($"crafted standard bomb");
                }

                // // Check for river bomb recipe and create item
                // if (forge.HasItemCombination(Enums.ItemTypes.Diamond, Enums.ItemTypes.Iron))
                // {
                //     RenderComponent renderComponent = new RenderComponent("bomb", "MatBlinn");

                //     Vector3 pos = GetPositionOutput(forge.deposit1, forge.deposit2, forge, stateMachine);

                //     int slot = forge.IsOutputBufferEmpty(0) ? 0 : 1;

                //     var physicsSimulation = PhysicsSimulation.Singleton;
                //     Box bombBox = new Box(pos.X, pos.Y, pos.Z);
                //     physicsSimulation.AddShape("bomb", bombBox);

                //     Entity craftedBomb = EntityFactory.CreateBomb(
                //         pos,
                //         Matrix.Identity,
                //         new Vector3(0.5f),
                //         Enums.BombTypes.RiverBomb,
                //         renderComponent
                //     );

                //     // Prevent item from being picked up without interacting with forge

                //             BombStateMachineComponent craftedBombFSM = craftedBomb.Get<BombStateMachineComponent>();
                //             craftedBombFSM.lockedForge = true;

                //     forge.AddToOutputBuffer(slot, craftedBomb);
                //     Logger.Samuel($"Forge: {forge}").Information($"crafted river bomb");
                // }

                ItemComponent item1 = forge.RemoveFromItemBuffer();
                ItemStateMachineComponent itemState1 = forge.RemoveFromItemBufferStates();
                itemState1.Fire(ItemTrigger.ForgeDestroy);
                stateMachine._craftingTimer = 0;

                FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.BombForgeDone, transform.Position);

            }


            // Remove items from input buffer and destroy them after crafting is done
            // ItemComponent item1 = forge.RemoveFromItemBuffer();
            // ItemComponent item2 = forge.RemoveFromItemBuffer();
            // ItemStateMachineComponent itemState1 = forge.RemoveFromItemBufferStates();
            // ItemStateMachineComponent itemState2 = forge.RemoveFromItemBufferStates();
            // itemState1.Fire(ItemTrigger.ForgeDestroy);
            // itemState2.Fire(ItemTrigger.ForgeDestroy);
            // stateMachine._craftingTimer = 0;
        }

        // Position output item
        private Vector3 GetPositionOutput(Vector3 optionA, Vector3 optionB, ForgeComponent forge,  ForgeStateMachineComponent stateMachine)
        {
            Vector3 offset;

            if (forge.IsOutputBufferEmpty(0)) 
            {
                offset = optionA;
            } else {
                offset = optionB;
            }

            offset.Y += 2.0f;
            return  offset;
        }


        // Update status bar based on left column of spritesheet
        private void UpdateStatusBar(StatusBarComponent statusBarComponent, ForgeStateMachineComponent stateMachine, ForgeComponent forge, float timer)
        {
            bool switchOres = (((int)(timer / 1.5f)) & 1) == 0;
            bool switchCoal = (((int)(timer / 0.8f)) & 1) == 0;

            //int totalFramesCoal = 6; // ignore empty sprite
            int totalFramesCrafting = 7;

            //float progressCoal = (float)(stateMachine._coalTimer / GameConfig.Forge.heatDuration);
            float progressCrafting = (float)(stateMachine._craftingTimer / GameConfig.Forge.craftingDuration);
            float bombProgressCrafting = (float)(stateMachine._craftingTimer / GameConfig.Forge.bombCraftingDuration);


            //progressCoal = Math.Clamp(progressCoal, 0f, 1f);
            progressCrafting = Math.Clamp(progressCrafting, 0f, 1f);
            bombProgressCrafting = Math.Clamp(bombProgressCrafting, 0f, 1f);

            // Inverted row index
            //int frameCoal = totalFramesCoal - (int)(progressCoal * totalFramesCoal);

            // Normal row index
            int frameCrafting = (int)(progressCrafting * totalFramesCrafting);
            int bombFrameCrafting = (int)(bombProgressCrafting* totalFramesCrafting);

            //frameCoal = Math.Clamp(frameCoal, 1, totalFramesCoal);
            frameCrafting = Math.Clamp(frameCrafting, 0, totalFramesCrafting - 1);
            bombFrameCrafting = Math.Clamp(bombFrameCrafting, 0, totalFramesCrafting - 1);

            // Set up both timers 
            if (stateMachine.CurrentState == ForgeState.Cold) {
                //statusBarComponent.StatusBars[0].SpriteIndex = new Vector2(0, 0);
                statusBarComponent.StatusBars[1].SpriteIndex = new Vector2(0, 0);
            } else {
                if (forge.ForgeType == Enums.ForgeTypes.BasicForge) {
                    //statusBarComponent.StatusBars[0].SpriteIndex = new Vector2(0, frameCoal);
                    statusBarComponent.StatusBars[1].SpriteIndex = new Vector2(0, frameCrafting);
                } else {
                    //statusBarComponent.StatusBars[0].SpriteIndex = new Vector2(0, frameCoal);
                    statusBarComponent.StatusBars[1].SpriteIndex = new Vector2(0, bombFrameCrafting);
                }
            }

            // Set up warm state ore statusbars (currently hard-coded)
            if (forge.ForgeType == Enums.ForgeTypes.BasicForge) {
                if (forge.IsItemBufferEmpty()) {
                    statusBarComponent.StatusBars[3].SpriteIndex = new Vector2(1, 0);
                    statusBarComponent.StatusBars[4].SpriteIndex = new Vector2(1, 1);
                    statusBarComponent.StatusBars[5].SpriteIndex = new Vector2(1, 2);
                    statusBarComponent.StatusBars[6].SpriteIndex = new Vector2(1, 3);
                } else if (!forge.IsItemBufferFull()) {
                    statusBarComponent.StatusBars[4].SpriteIndex = new Vector2(0, 5);
                    statusBarComponent.StatusBars[6].SpriteIndex = new Vector2(1, 3);

                    var ore = forge.HasItem(Enums.ItemTypes.Iron)        ? Enums.ItemTypes.Iron
                            : forge.HasItem(Enums.ItemTypes.CrystalWeak)   ? Enums.ItemTypes.CrystalWeak
                            : forge.HasItem(Enums.ItemTypes.CrystalStrong) ? Enums.ItemTypes.CrystalStrong
                            : (Enums.ItemTypes)(-1);

                    var (idx3, idx5A, idx5B) = GetBasicForgeOreCombos(ore);

                    statusBarComponent.StatusBars[3].SpriteIndex = idx3;
                    statusBarComponent.StatusBars[5].SpriteIndex = switchOres ? idx5A : idx5B;
                } else {
                    var (t1, t2) = forge.GetItemBufferTypes();

                    statusBarComponent.StatusBars[6].SpriteIndex = new Vector2(1, 3);

                    Vector2 oreType1 = GetOrePrimaryIndex((Enums.ItemTypes)t1);
                    Vector2 oreType2 = GetOrePrimaryIndex((Enums.ItemTypes)t2);

                    statusBarComponent.StatusBars[3].SpriteIndex = oreType1;
                    statusBarComponent.StatusBars[4].SpriteIndex = new Vector2(0, 5);
                    statusBarComponent.StatusBars[5].SpriteIndex = oreType2;

                    if (stateMachine.CurrentState == ForgeState.Cold) {
                        statusBarComponent.StatusBars[6].IsActive = true;
                        statusBarComponent.StatusBars[6].SpriteIndex = switchCoal ? new Vector2(0, 3) : new Vector2(1, 3);
                    }
                }
            } else {
                if (forge.IsItemBufferEmpty()) {
                    //statusBarComponent.StatusBars[3].SpriteIndex = new Vector2(1, 3);
                    statusBarComponent.StatusBars[4].SpriteIndex = new Vector2(1, 0);
                    //statusBarComponent.StatusBars[5].SpriteIndex = new Vector2(1, 4);
                    statusBarComponent.StatusBars[6].SpriteIndex = new Vector2(0, 3);
                    statusBarComponent.StatusBars[6].SpriteIndex = new Vector2(1, 3);
                } else {
                    statusBarComponent.StatusBars[4].SpriteIndex = new Vector2(0, 0);

                    statusBarComponent.StatusBars[6].SpriteIndex = new Vector2(1, 3);

                    if (stateMachine.CurrentState == ForgeState.Cold) {
                        statusBarComponent.StatusBars[6].IsActive = true;
                        statusBarComponent.StatusBars[6].SpriteIndex = switchCoal ? new Vector2(0, 3) : new Vector2(1, 3);
                    }

                    /*var ore = forge.HasItem(Enums.ItemTypes.Iron)        ? Enums.ItemTypes.Iron
                            : forge.HasItem(Enums.ItemTypes.CrystalWeak)   ? Enums.ItemTypes.CrystalWeak
                            : forge.HasItem(Enums.ItemTypes.Diamond) ? Enums.ItemTypes.Diamond
                            : (Enums.ItemTypes)(-1);*/

                    //var (idx3, idx5A, idx5B) = GetBombForgeOreCombos(ore);

                    //statusBarComponent.StatusBars[3].SpriteIndex = idx3;
                    //statusBarComponent.StatusBars[5].SpriteIndex = switchOres ? idx5A : idx5B;
                } /*else {
                    var (t1, t2) = forge.GetItemBufferTypes();

                    Vector2 oreType1 = GetOrePrimaryIndex((Enums.ItemTypes)t1);
                    Vector2 oreType2 = GetOrePrimaryIndex((Enums.ItemTypes)t2);

                    statusBarComponent.StatusBars[3].SpriteIndex = oreType1;
                    statusBarComponent.StatusBars[4].SpriteIndex = new Vector2(1, 5);
                    statusBarComponent.StatusBars[5].SpriteIndex = oreType2;
                }*/
            }

            // Recompute sprite transform, 2 is speech bubble
            // statusBarComponent.StatusBars[0].SetLocalTransform();
            // statusBarComponent.StatusBars[1].SetLocalTransform();

            // statusBarComponent.StatusBars[3].SetLocalTransform();
            // statusBarComponent.StatusBars[4].SetLocalTransform();
            // statusBarComponent.StatusBars[5].SetLocalTransform();
        }

        private (Vector2 idx3, Vector2 idx5A, Vector2 idx5B) GetBasicForgeOreCombos(Enums.ItemTypes ore)
        {
            // in warm state, statusBars[4] is always (0,5), so we only return idx3 and the two idx5 options:
            switch (ore)
            {
                case Enums.ItemTypes.Iron:
                    return ( new Vector2(0, 0),
                            new Vector2(1, 1),
                            new Vector2(1, 2) );

                case Enums.ItemTypes.CrystalWeak:
                    return ( new Vector2(0, 1),
                            new Vector2(1, 0),
                            new Vector2(1, 0) );

                case Enums.ItemTypes.CrystalStrong:
                    return ( new Vector2(0, 2),
                            new Vector2(1, 0),
                            new Vector2(1, 0) );

                default:
                    // fallback to “cold” icons if somehow no ore
                    return ( new Vector2(1, 0),
                            new Vector2(1, 2),
                            new Vector2(1, 2) );
            }
        }

        private (Vector2 idx3, Vector2 idx5A, Vector2 idx5B) GetBombForgeOreCombos(Enums.ItemTypes ore)
        {
            // in warm state, statusBars[4] is always (0,5), so we only return idx3 and the two idx5 options:
            switch (ore)
            {
                case Enums.ItemTypes.Iron:
                    return ( new Vector2(0, 0),
                            new Vector2(1, 1),
                            new Vector2(1, 4) );

                case Enums.ItemTypes.CrystalWeak:
                    return ( new Vector2(0, 1),
                            new Vector2(1, 0),
                            new Vector2(1, 0) );

                case Enums.ItemTypes.Diamond:
                    return ( new Vector2(0, 4),
                            new Vector2(1, 0),
                            new Vector2(1, 0) );

                default:
                    // fallback to “cold” icons if somehow no ore
                    return ( new Vector2(1, 0),
                            new Vector2(1, 1),
                            new Vector2(1, 1) );
            }
        }

        private Vector2 GetOrePrimaryIndex(Enums.ItemTypes oreType)
        {
            return oreType switch
            {
                Enums.ItemTypes.Iron          => new Vector2(0, 0),
                Enums.ItemTypes.CrystalWeak   => new Vector2(0, 1),
                Enums.ItemTypes.CrystalStrong => new Vector2(0, 2),
                Enums.ItemTypes.Diamond       => new Vector2(0, 4),
                _                              => new Vector2(0, 0)  // fallback / empty
            };
        }
    }
}