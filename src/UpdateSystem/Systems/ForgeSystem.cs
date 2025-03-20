using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Input;

//Samuel
namespace Rift.UpdateSystem.Systems 
{
    public class ForgeSystem : EntityUpdateSystem
    {
        private ComponentMapper<TransformComponent> _transformMapper;
        private ComponentMapper<ForgeComponent> _forgeMapper;
        private ComponentMapper<ForgeStateMachineComponent> _stateMachineMapper;

        public ForgeSystem()
            : base(Aspect.All(typeof(ForgeComponent), typeof(TransformComponent), typeof(ForgeStateMachineComponent))) {}

        public override void Initialize(IComponentMapperService mapperService)
        {
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _forgeMapper = mapperService.GetMapper<ForgeComponent>();
            _stateMachineMapper = mapperService.GetMapper<ForgeStateMachineComponent>();
        }


        public bool HasItemCombination(Enums.ItemTypes type1, Enums.ItemTypes type2)
        {
            if (buffer.Count != 2) return false;

            var types = buffer.Select(item => item.ItemType).ToList();
            return types.Contains(type1) && types.Contains(type2);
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
                    forge.RemoveFromCoalBuffer();
                    stateMachine._tookCoal = false;
                }

                if (stateMachine.CurrentState == ForgeState.Finished)
                {
                    ItemComponent item1 = forge.RemoveFromItemBuffer();
                    ItemComponent item2 = forge.RemoveFromItemBuffer();

                    if (forge.ForgeType == Enums.ForgeTypes.BasicForge)
                    {
                        if (forge.HasItemCombination(Enums.ItemTypes.CrystalWeak, Enums.ItemTypes.Iron))
                        {
                            ItemComponent craftedItem = new ItemComponent(Enums.ItemTypes.OrbSmall);
                            forge.AddToItemBuffer(craftedItem);
                        }

                        if (forge.HasItemCombination(Enums.ItemTypes.CrystalStrong, Enums.ItemTypes.Iron))
                        {
                            ItemComponent craftedItem = new ItemComponent(Enums.ItemTypes.OrbLarge);
                            forge.AddToItemBuffer(craftedItem);
                        }
                    }

                    // ADD BOMBS WHEN AVAILABLE
                    // if (forge.ForgeType == Enums.ForgeTypes.BombForge)
                    // {
                    //     if (forge.HasItemCombination(Enums.ItemTypes.CrystalWeak, Enums.ItemTypes.Iron))
                    //     {
                    //         ItemComponent craftedItem = new ItemComponent(Enums.ItemTypes.OrbSmall);
                    //         forge.AddToItemBuffer(craftedItem);
                    //     }

                    //     if (forge.HasItemCombination(Enums.ItemTypes.CrystalStrong, Enums.ItemTypes.Iron))
                    //     {
                    //         ItemComponent craftedItem = new ItemComponent(Enums.ItemTypes.OrbLarge);
                    //         forge.AddToItemBuffer(craftedItem);
                    //     }
                    // }
                }

                _stateMachineMapper.Put(entity, stateMachine);
            }
        }

    }
}