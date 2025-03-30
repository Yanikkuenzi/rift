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

//Samuel
namespace Rift.UpdateSystem.Systems
{
    public class ForgeSystem : EntityUpdateSystem
    {
        private ComponentMapper<TransformComponent> _transformMapper;
        private ComponentMapper<ForgeComponent> _forgeMapper;
        private ComponentMapper<ForgeStateMachineComponent> _stateMachineMapper;
        private ComponentMapper<ItemStateMachineComponent> _itemStateMachineMapper;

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

                // ADD PLAYER INTERACTION

                bool coalBufferEmpty = forge.IsCoalBufferEmpty();
                bool itemBufferFull = forge.IsItemBufferFull();
                bool outputBufferFull = forge.IsOutputBufferFull();

                stateMachine.UpdateState(gameTime, coalBufferEmpty, itemBufferFull, outputBufferFull);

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
                                "cube",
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
                                new Vector3(0.25f),
                                pos,
                                "item",
                                "Orange",
                                Enums.ItemTypes.OrbSmall,
                                renderComponent
                                );

                            ItemStateMachineComponent craftedItemFSM = _itemStateMachineMapper.Get(craftedItem.Id);
                            craftedItemFSM.lockedForge = true;
                            craftedItemFSM.Fire(ItemTrigger.UseItem);

                            forge.AddToOutputBuffer(craftedItem);
                            Logger.Samuel($"Forge: {forge}").Information($"crafted small Orb");
                        }

                        if (forge.HasItemCombination(Enums.ItemTypes.CrystalStrong, Enums.ItemTypes.Iron))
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
                            Box itemBox = new Box(pos.X, pos.Y, pos.Z);
                            physicsSimulation.AddShape("item", itemBox);

                            Entity craftedItem = EntityFactory.CreateItem(
                                pos,
                                Matrix.Identity,
                                new Vector3(0.25f),
                                pos,
                                "item",
                                "Pink",
                                Enums.ItemTypes.OrbLarge,
                                renderComponent
                                );

                            ItemStateMachineComponent craftedItemFSM = _itemStateMachineMapper.Get(craftedItem.Id);
                            craftedItemFSM.lockedForge = true;
                            craftedItemFSM.Fire(ItemTrigger.UseItem);

                            forge.AddToOutputBuffer(craftedItem);
                            Logger.Samuel($"Forge: {forge}").Information($"crafted large Orb");

                        }
                    }

                    ItemComponent item1 = forge.RemoveFromItemBuffer();
                    ItemComponent item2 = forge.RemoveFromItemBuffer();
                    ItemStateMachineComponent itemState1 = forge.RemoveFromItemBufferStates();
                    ItemStateMachineComponent itemState2 = forge.RemoveFromItemBufferStates();
                    itemState1.Fire(ItemTrigger.DestroyItem);
                    itemState2.Fire(ItemTrigger.DestroyItem);





                    // ADD BOMBS WHEN AVAILABLE
                    // if (forge.ForgeType == Enums.ForgeTypes.BombForge)
                    // {
                    //     if (forge.HasItemCombination(Enums.ItemTypes.CrystalWeak, Enums.ItemTypes.Iron))
                    //     {
                    //         ItemComponent craftedItem = new ItemComponent(Enums.ItemTypes.OrbSmall);
                    //         forge.AddToItemBuffer(craftedItem);
                    //     }

                    //     if (forge.HasItemCombination(Enums.ItemTypes.CrystalStrong, Enums.ItemTypes.Diamond))
                    //     {
                    //         ItemComponent craftedItem = new ItemComponent(Enums.ItemTypes.OrbLarge);
                    //         forge.AddToItemBuffer(craftedItem);
                    //     }
                    // }
                }

                //_stateMachineMapper.Put(entity, stateMachine);
            }
        }
    }
}