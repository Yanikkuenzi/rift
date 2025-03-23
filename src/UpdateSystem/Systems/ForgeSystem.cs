using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Input;
using System;

//Samuel
namespace Rift.UpdateSystem.Systems 
{
    public class ForgeSystem : EntityUpdateSystem
    {
        private ComponentMapper<TransformComponent> _transformMapper;
        private ComponentMapper<ForgeComponent> _forgeMapper;
        private ComponentMapper<ForgeStateMachineComponent> _stateMachineMapper;
        private ComponentMapper<ItemStateMachineComponent> _itemStateMachineMapper;

        public ForgeSystem()
            : base(Aspect.All(typeof(ForgeComponent), typeof(TransformComponent), typeof(ForgeStateMachineComponent))) {}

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
                var stateMachine = _stateMachineMapper.Get(entity);

                // ADD PLAYER INTERACTION

                bool coalBufferEmpty = forge.IsCoalBufferEmpty();
                bool itemBufferFull =  forge.IsItemBufferFull();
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
                            ItemComponent craftedItem = new ItemComponent(Enums.ItemTypes.OrbSmall);
                            forge.AddToOutputBuffer(craftedItem);
                            Console.WriteLine($"Forge {forge} crafted small Orb");
                        }

                        if (forge.HasItemCombination(Enums.ItemTypes.CrystalStrong, Enums.ItemTypes.Iron))
                        {
                            ItemComponent craftedItem = new ItemComponent(Enums.ItemTypes.OrbLarge);
                            forge.AddToOutputBuffer(craftedItem);
                            Console.WriteLine($"Forge {forge} crafted large Orb");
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