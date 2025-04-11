using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Components.Render;
using Rift.Input;
using Rift.Loaders;
using System;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using BepuPhysics.Collidables;
using Rift.AudioSystem;

//Samuel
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

        //private PhysicsSimulation _physicsSimulation;

        bool alternateOutput = false;

        //Box wall = new Box(0.5f, 0.5f, 0.5f);

        public ForgeSystem()
            : base(Aspect.One(typeof(ForgeComponent))) { }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _forgeMapper = mapperService.GetMapper<ForgeComponent>();
            _stateMachineMapper = mapperService.GetMapper<ForgeStateMachineComponent>();
            _itemStateMachineMapper = mapperService.GetMapper<ItemStateMachineComponent>();
            _bombStateMachineMapper = mapperService.GetMapper<BombStateMachineComponent>();
            _renderInstanceMapper = mapperService.GetMapper<RenderInstanceComponent>();
        }


        public override void Update(GameTime gameTime)
        {

            foreach (var entity in ActiveEntities)
            {

                var transform = _transformMapper.Get(entity);
                var forge = _forgeMapper.Get(entity);

                if (forge == null)
                {
                    continue;
                }

                

                var stateMachine = _stateMachineMapper.Get(entity);
                var renderInstance = _renderInstanceMapper.Get(entity);

                // ADD PLAYER INTERACTION

                bool coalBufferEmpty = forge.IsCoalBufferEmpty();
                bool itemBufferFull = forge.IsItemBufferFull();
                bool outputBufferFull = forge.IsOutputBufferFull();

                stateMachine.UpdateState(gameTime, coalBufferEmpty, itemBufferFull, outputBufferFull);

                if (stateMachine.CurrentState == ForgeState.Warm)
                {
                // Coal exists in the forge - switch to emissive material
                // Note - later we could change this to like a nice fire that activates when there is coal but for now just changing the material helps
                    if (forge.ForgeType == Enums.ForgeTypes.BasicForge)
                    {
                        renderInstance.changeMaterial("GreenGlow");
                    }
                    else if (forge.ForgeType == Enums.ForgeTypes.BombForge)
                    {
                        renderInstance.changeMaterial("BombForgeEmission");
                    }
                } else {
                    renderInstance.changeMaterial("ForgeBase");
                }

                if (stateMachine.CurrentState == ForgeState.Warm && stateMachine._tookCoal)
                {
                    ItemComponent coal = forge.RemoveFromCoalBuffer();
                    ItemStateMachineComponent coalState = forge.RemoveFromCoalBufferStates();
                    coalState.Fire(ItemTrigger.DestroyItem);
                    stateMachine._tookCoal = false;
                }

                if (stateMachine.CurrentState == ForgeState.Finished)
                {

                    if (forge.ForgeType == Enums.ForgeTypes.BasicForge)
                    {
                        if (forge.HasItemCombination(Enums.ItemTypes.CrystalWeak, Enums.ItemTypes.Iron))
                        {
                            RenderComponent renderComponent = new RenderComponent(
                                "orb1",
                                "MatBlinn");

                            Vector3 pos;

                            if (alternateOutput)
                            {
                                pos = new Vector3(1f, 0.0f, 0.4f);
                                alternateOutput = false;
                            }
                            else
                            {
                                pos = new Vector3(1f, 0.0f, -0.1f);
                                alternateOutput = true;
                            }

                            pos = transform.Position + pos;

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

                            ItemStateMachineComponent craftedItemFSM = _itemStateMachineMapper.Get(craftedItem.Id);
                            craftedItemFSM.lockedForge = true;
                            craftedItemFSM.Fire(ItemTrigger.UseItem);

                            forge.AddToOutputBuffer(craftedItem);
                            Logger.Samuel($"Forge: {forge}").Information($"crafted small orb");
                        }

                        if (forge.HasItemCombination(Enums.ItemTypes.CrystalStrong, Enums.ItemTypes.Iron))
                        {
                            RenderComponent renderComponent = new RenderComponent(
                                "orb1",
                                "MatBlinn"
                            );

                            Vector3 pos;

                            if (alternateOutput)
                            {
                                pos = new Vector3(1f, 0.0f, 0.4f);
                                alternateOutput = false;
                            }
                            else
                            {
                                pos = new Vector3(1f, 0.0f, -0.1f);
                                alternateOutput = true;
                            }

                            pos = transform.Position + pos;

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

                            ItemStateMachineComponent craftedItemFSM = _itemStateMachineMapper.Get(craftedItem.Id);
                            craftedItemFSM.lockedForge = true;
                            craftedItemFSM.Fire(ItemTrigger.UseItem);

                            forge.AddToOutputBuffer(craftedItem);
                            Logger.Samuel($"Forge: {forge}").Information($"crafted large orb");

                        }
                        SoundEffectsSystem.Instance.PlaySpatialSound("OrbForgeDone", transform.Position);
                    }


                    if (forge.ForgeType == Enums.ForgeTypes.BombForge)
                    {
                        if (forge.HasItemCombination(Enums.ItemTypes.CrystalWeak, Enums.ItemTypes.Iron))
                        {
                            RenderComponent renderComponent = new RenderComponent(
                                "bomb",
                                "MatBlinn");

                            Vector3 pos;

                            if (alternateOutput)
                            {
                                pos = new Vector3(-1f, 3.0f, 0.4f);
                                alternateOutput = false;
                            }
                            else
                            {
                                pos = new Vector3(-1f, 3.0f, -0.1f);
                                alternateOutput = true;
                            }

                            pos = transform.Position + pos;
                            Logger.Yanik("Bomb").Information("Crafting bomb at {pos}", pos);

                            var physicsSimulation = PhysicsSimulation.Singleton;

                            Entity craftedBomb = EntityFactory.CreateBomb(
                                pos,
                                Matrix.Identity,
                                new Vector3(0.7f),
                                "bomb",
                                "BombMaterial",
                                Enums.BombTypes.StandardBomb,
                                renderComponent
                                );

                            BombStateMachineComponent craftedBombFSM = _bombStateMachineMapper.Get(craftedBomb.Id);
                            craftedBombFSM.lockedForge = true;

                            forge.AddToOutputBuffer(craftedBomb);
                            Logger.Samuel($"Forge: {forge}").Information($"crafted standard bomb");
                        }

                        if (forge.HasItemCombination(Enums.ItemTypes.Diamond, Enums.ItemTypes.Iron))
                        {
                            RenderComponent renderComponent = new RenderComponent(
                                "cube",
                                "MatBlinn"
                            );

                            Vector3 pos;

                            if (alternateOutput)
                            {
                                pos = new Vector3(1f, 0.0f, 0.4f);
                                alternateOutput = false;
                            }
                            else
                            {
                                pos = new Vector3(1f, 0.0f, -0.1f);
                                alternateOutput = true;
                            }

                            pos = transform.Position + pos;

                            var physicsSimulation = PhysicsSimulation.Singleton;
                            Box bombBox = new Box(pos.X, pos.Y, pos.Z);
                            physicsSimulation.AddShape("bomb", bombBox);

                            Entity craftedBomb = EntityFactory.CreateBomb(
                                pos,
                                Matrix.Identity,
                                new Vector3(0.5f),
                                "bomb",
                                "Yellow",
                                Enums.BombTypes.RiverBomb,
                                renderComponent
                                );

                            BombStateMachineComponent craftedBombFSM = _bombStateMachineMapper.Get(craftedBomb.Id);
                            craftedBombFSM.lockedForge = true;

                            forge.AddToOutputBuffer(craftedBomb);
                            Logger.Samuel($"Forge: {forge}").Information($"crafted river bomb");

                        }
                        SoundEffectsSystem.Instance.PlaySpatialSound("BombForgeDone", transform.Position);
                    }



                    ItemComponent item1 = forge.RemoveFromItemBuffer();
                    ItemComponent item2 = forge.RemoveFromItemBuffer();
                    ItemStateMachineComponent itemState1 = forge.RemoveFromItemBufferStates();
                    ItemStateMachineComponent itemState2 = forge.RemoveFromItemBufferStates();
                    itemState1.Fire(ItemTrigger.DestroyItem);
                    itemState2.Fire(ItemTrigger.DestroyItem);
                }
            }
        }
    }
}