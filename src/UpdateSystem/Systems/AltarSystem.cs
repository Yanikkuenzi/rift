using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Input;
using Rift.Enums;
using System;

//Leroy
namespace Rift.UpdateSystem.Systems {
    
    public class AltarSystem : EntityUpdateSystem
    {
        private ComponentMapper<ItemComponent> _itemMapper;
        private ComponentMapper<TransformComponent> _transformMapper;

        private ComponentMapper<AltarStateMachineComponent> _stateMachineMapper;

        private ComponentMapper<CharacterComponent> _characterMapper;

        private ComponentMapper<AltarComponent> _altarMapper;

        private PhysicsSimulation _physicsSimulation;

        public AltarSystem(PhysicsSimulation physicsSimulation) : base(Aspect.All(typeof(AltarStateMachineComponent), typeof(AltarComponent), typeof(TransformComponent))){
            _physicsSimulation = physicsSimulation;
        }

         public override void Initialize(IComponentMapperService mapperService)
        {
            _stateMachineMapper = mapperService.GetMapper<AltarStateMachineComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _itemMapper = mapperService.GetMapper<ItemComponent>();
            _characterMapper = mapperService.GetMapper<CharacterComponent>();
            _altarMapper = mapperService.GetMapper<AltarComponent>();
        }

        public override void Update(GameTime gameTime)
        {
            foreach (var entity in ActiveEntities)
            {
                var altarComponent = _altarMapper.Get(entity);
                var transform = _transformMapper.Get(entity);

                var nearbyEntities = _physicsSimulation. GetAllNearbyEntitiesBBox(transform.Position, 1f);

                foreach (var nearbyEntity in nearbyEntities)
                {
                    if (nearbyEntity.entityId == entity) continue;

                    if (_characterMapper.Has(nearbyEntity.entityId))
                    {
                        
                        var characterComponent = _characterMapper.Get(nearbyEntity.entityId);
                        if (characterComponent == null) {
                            Console.WriteLine($"null");
                             continue;
                        }

                           

                        int itemId = characterComponent.Item;
                        // Player does not carry an item

                        if(itemId == -1) continue;

                        if(_itemMapper.Has(itemId))
                        {
                            var itemComponent = _itemMapper.Get(itemId);
                           

                            if (itemComponent.ItemType == Enums.ItemTypes.CrystalWeak)
                            {
                                altarComponent.FireProgress += 26;
                                Console.WriteLine($"Fire progress is now: {altarComponent.FireProgress}");
                            }
                        }
                        

                        
                       
                        
                            
                            
                        }
                    }


                }
            }    
        }


        
    }
