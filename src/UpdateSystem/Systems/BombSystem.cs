using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Components.Render;
using Rift.Config;
using SharpGen.Runtime.Win32;
using Vector3 = System.Numerics.Vector3;

namespace Rift.UpdateSystem.Systems
{
    public class BombSystem : EntityUpdateSystem
    {
        private ComponentMapper<BombComponent> _bombMapper;
        private ComponentMapper<BombStateMachineComponent> _bombFsmMapper;
        private ComponentMapper<PlayerStateMachineComponent> _playerFSMMapper;
        private ComponentMapper<TransformComponent> _transformMapper;
        private ComponentMapper<KinematicPhysicsComponent> _kinematicPhysicsMapper;
        private ComponentMapper<DynamicPhysicsComponent> _dynamicPhysicsMapper;
        private ComponentMapper<DynamicPhysicsComponent> _physicsMapper;
        private ComponentMapper<RenderInstanceComponent> _renderInstanceMapper;
        private ComponentMapper<ItemStateMachineComponent> _itemFsmMapper;

        public BombSystem() : base(Aspect.All(typeof(BombComponent), typeof(BombStateMachineComponent))) {
            Logger.Maddie("Bomb").Information("BombSystem created");
        }
        
        public override void Initialize(IComponentMapperService mapperService) {
            Logger.Maddie("Bomb").Information("BombSystem initialized");
            _bombMapper = mapperService.GetMapper<BombComponent>();
            _bombFsmMapper = mapperService.GetMapper<BombStateMachineComponent>();
            _playerFSMMapper = mapperService.GetMapper<PlayerStateMachineComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _kinematicPhysicsMapper = mapperService.GetMapper<KinematicPhysicsComponent>();
            _dynamicPhysicsMapper = mapperService.GetMapper<DynamicPhysicsComponent>();
            _renderInstanceMapper = mapperService.GetMapper<RenderInstanceComponent>();
            _itemFsmMapper = mapperService.GetMapper<ItemStateMachineComponent>();
        }

        public override void Update(GameTime gameTime) {

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            var physicsSimulation = PhysicsSimulation.Singleton;
            

            if (ActiveEntities == null)
            {
                Logger.Maddie("Bomb").Information("No active Entities in Bomb System");

                return;
            }

            foreach (var entity in ActiveEntities) {
                var bomb = _bombMapper.Get(entity);
                var bombFsm = _bombFsmMapper.Get(entity);
                var renderInstance = _renderInstanceMapper.Get(entity);

                bombFsm.UpdateState(gameTime);

                if (bomb.BombType == Enums.BombTypes.StandardBomb) {
                    if (bombFsm.IsCountdownActive) {
                        renderInstance.changeMaterial("BombForgeEmission");
                    } else {
                        renderInstance.changeMaterial("BombMaterial");
                    }
                }
                

                switch (bombFsm.CurrentState) {
                    case BombState.Thrown:
                        var entityOb = GetEntity(entity);

                        if (bombFsm.StartThrow) {
                            if (_kinematicPhysicsMapper.Has(entity))
                            {
                                physicsSimulation.RemoveKinematicPhysicsEntity(entity);
                                entityOb.Detach<KinematicPhysicsComponent>();
                            }
                            physicsSimulation.AddDynamicEntity(entityOb, "bomb", _transformMapper.Get(entity).Position, CollisionLayerMask.Item | CollisionLayerMask.Environment, PhysicsObjectType.Item);
                            bombFsm.StartThrow = false;
                            
                            Logger.Maddie("Bomb").Information($"Removed kinematic component from bomb and added dynamic");
                            Throw(entity, bombFsm, physicsSimulation);
                        }
                        Logger.Maddie("Bomb").Information($"Being thrown : {_transformMapper.Get(entity).Position}");
                        


                        break;

                    case BombState.Exploding:
                        if (bombFsm.Explode) {
                            if (bomb.BombType == Enums.BombTypes.StandardBomb) 
                            {
                                triggerStandardExplodingEffects(entity, bomb, physicsSimulation);
                            } else if (bomb.BombType == Enums.BombTypes.RiverBomb) {
                                triggerRiverBlockingEffects(entity, bomb, physicsSimulation);
                            }
                            bombFsm.Explode = false;
                        }
                    
                        break;

                    case BombState.Expired:
                        
                        var entityObject = GetEntity(entity);
                        if (_kinematicPhysicsMapper.Has(entity))
                        {
                            physicsSimulation.RemoveKinematicPhysicsEntity(entity);
                            entityObject.Detach<KinematicPhysicsComponent>();
                        }
                            
                        if (_dynamicPhysicsMapper.Has(entity))
                        {
                            var dynamicComponent = _dynamicPhysicsMapper.Get(entity);
                            physicsSimulation.PhysicsSim.Bodies.Remove(dynamicComponent.Body.Handle);
                            entityObject.Detach<DynamicPhysicsComponent>();
                        }

                        entityObject.Detach<ItemComponent>();
                        entityObject.Detach<ItemStateMachineComponent>();
                        entityObject.Detach<TransformComponent>();

                        DestroyEntity(entity);
                        break;
                    default:
                        break;
                }

                _bombFsmMapper.Put(entity, bombFsm); // this is not a thing to use -- need to change this 
            }
        }

        public void triggerStandardExplodingEffects(int entityId, BombComponent bomb, PhysicsSimulation physicsSimulation) 
        {
            Logger.Maddie("Bomb").Information("Bomb effectes are triggering");

            var transform = _transformMapper.Get(entityId);
            if (transform == null)
            {
                Logger.Maddie("Bomb").Warning($"No transform found for entity {entityId}!");
                return;
            }
            
            var bombPosition = transform.Position;
            var entities = physicsSimulation.GetAllNearbyEntitiesSphere(bombPosition, bomb.ExplosionRadius);

            foreach (var nearbyEntity in entities)
            {
                if (_playerFSMMapper.Has(nearbyEntity.entityId))
                {
                    var playerFsm = _playerFSMMapper.Get(nearbyEntity.entityId);
                    playerFsm.Stun();
                    Logger.Maddie("Bomb").Information($"Player stunned!");
                }
                /**
                if (_itemFsmMapper.Has(nearbyEntity.entityId)) {
                    var itemToKill = _itemFsmMapper.Get(nearbyEntity.entityId);
                    itemToKill.Fire(ItemTrigger.DestroyItem);
                }**/

            }
    
        }

        public void triggerRiverBlockingEffects(int entityId, BombComponent bomb, PhysicsSimulation physicsSimulation) {}

        private void Throw(int entityId, BombStateMachineComponent bombFsm, PhysicsSimulation physicsSimulation) 
        {
            var physics = _dynamicPhysicsMapper.Get(entityId);
            var bodyHandle = physics.Body.Handle;
            var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);
            physicsSimulation.PhysicsSim.Awakener.AwakenBody(bodyHandle);
            Vector3 throwVector = bombFsm.ThrowDirection * bombFsm.ThrowForce;
            throwVector.Y = 5f;

            bodyReference.ApplyLinearImpulse(throwVector); 
            Logger.Maddie("Bomb").Information($"Bomb Thrown in direction : {throwVector}");

        }

        public void throwMovement(PhysicsSimulation physicsSimulation) {}


       


        //ThrowBomb
        public void ThrowBomb()
        {
            
        }

        
    }
}