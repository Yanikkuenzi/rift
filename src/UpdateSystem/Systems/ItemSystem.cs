using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Input;

// Yanik
namespace Rift.UpdateSystem.Systems {
    public class ItemSystem : EntityUpdateSystem {

        private ComponentMapper<ItemComponent> _itemMapper;
        private ComponentMapper<TransformComponent> _transformMapper;
        private ComponentMapper<ItemStateMachineComponent> _stateMachineMapper;

        public ItemSystem() :
         base(Aspect.All(typeof(ItemComponent), typeof(TransformComponent), typeof(ItemStateMachineComponent))) 
        {
        }
        
        public override void Initialize(IComponentMapperService mapperService) {
            _itemMapper = mapperService.GetMapper<ItemComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _stateMachineMapper = mapperService.GetMapper<ItemStateMachineComponent>();
        }
        
        public override void Update(GameTime gameTime) {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            // TODO: Either here on in the player system, we have to
            // ensure that the transofrm of an item carried by a player
            // and the transform of the corresponding player match
            
            foreach (var entity in ActiveEntities) {
                var item = _itemMapper.Get(entity);
                var transform = _transformMapper.Get(entity);
                var stateMachine = _stateMachineMapper.Get(entity);
                
                stateMachine.UpdateState(gameTime);
                
                if (stateMachine.CurrentState == ItemState.Destroyed) {
                    DestroyEntity(entity);
                }

                _stateMachineMapper.Put(entity, stateMachine);
            }
        }

    }
}