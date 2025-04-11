using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Input;

// Yanik
namespace Rift.UpdateSystem.Systems
{
    public class ItemSystem : EntityUpdateSystem
    {

        private ComponentMapper<ItemComponent> _itemMapper;
        private ComponentMapper<TransformComponent> _transformMapper;
        private ComponentMapper<ItemStateMachineComponent> _stateMachineMapper;

        public ItemSystem() :
         base(Aspect.All(typeof(ItemComponent), /* typeof(TransformComponent), */ typeof(ItemStateMachineComponent)))
        {
            Logger.Yanik("Item").Information("ItemSystem created");
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            Logger.Yanik("Item").Information("ItemSystem Initialized");
            _itemMapper = mapperService.GetMapper<ItemComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _stateMachineMapper = mapperService.GetMapper<ItemStateMachineComponent>();
        }

        public override void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (ActiveEntities == null)
            {
                Logger.Yanik("Item").Information("No active Entities in Item System");

                return;
            }

            foreach (var entity in ActiveEntities)
            {
                // var item = _itemMapper.Get(entity);
                // var transform = _transformMapper.Get(entity);
                var stateMachine = _stateMachineMapper.Get(entity);
                var itemComponent = _itemMapper.Get(entity);
                var transform = _transformMapper.Get(entity);

                stateMachine.UpdateState(gameTime);

                if (stateMachine.CurrentState == ItemState.Destroyed)
                {
                    Logger.Aimen("Item").Information("REMOVING ITEM");
                    Logger.Maddie("Item").Information("REMOVING ITEM");

                    var entityObject = GetEntity(entity);
                    entityObject.Detach<KinematicPhysicsComponent>();
                    entityObject.Detach<ItemComponent>();
                    entityObject.Detach<ItemStateMachineComponent>();
                    entityObject.Detach<TransformComponent>();

                    itemComponent._physicsSimulation?.RemoveKinematicPhysicsEntity(entity);
                    DestroyEntity(entity);
                    Logger.Aimen("Item").Information("REMOVED ! ITEM");
                }

                _stateMachineMapper.Put(entity, stateMachine);
            }
        }

    }
}