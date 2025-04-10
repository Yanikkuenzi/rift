using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.AudioSystem;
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
        private ComponentMapper<RiverComponent> _riverMapper;
        private ComponentMapper<RiverStateMachineComponent> _riverFSMMapper;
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
            _riverMapper = mapperService.GetMapper<RiverComponent>();
            _riverFSMMapper = mapperService.GetMapper<RiverStateMachineComponent>();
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
                var entityOb = GetEntity(entity);
                
                if (bomb.BombType == Enums.BombTypes.StandardBomb) {
                    if (bombFsm.IsCountdownActive) {
                        renderInstance.changeMaterial("BombForgeEmission");
                    } else {
                        renderInstance.changeMaterial("BombMaterial");
                    }
                }

                // Hide the target, only show it when aiming
                _renderInstanceMapper.Get(bomb.TargetEntity.Id).IsVisible = false;

                switch (bombFsm.CurrentState) {
                    case BombState.Thrown:
                        if (bombFsm.StartThrow) {
                            if (_kinematicPhysicsMapper.Has(entity))
                            {
                                physicsSimulation.RemoveKinematicPhysicsEntity(entity);
                                entityOb.Detach<KinematicPhysicsComponent>();
                            }
                            physicsSimulation.AddDynamicEntity(entityOb, "bomb", _transformMapper.Get(entity).Position, CollisionLayerMask.Environment, PhysicsObjectType.Bomb);
                            bombFsm.StartThrow = false;
                            
                            Logger.Yanik("Bomb").Information($"Removed kinematic component from bomb and added dynamic");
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
                            bombFsm.Fire(BombTrigger.Expire);
                            Logger.Yanik("Bomb").Information($"Bomb exploded!");
                        }
                    
                        break;

                    case BombState.Expired:
                        
                        if (_kinematicPhysicsMapper.Has(entity))
                        {
                            physicsSimulation.RemoveKinematicPhysicsEntity(entity);
                            entityOb.Detach<KinematicPhysicsComponent>();
                        }
                            
                        if (_dynamicPhysicsMapper.Has(entity))
                        {
                            var dynamicComponent = _dynamicPhysicsMapper.Get(entity);
                            physicsSimulation.PhysicsSim.Bodies.Remove(dynamicComponent.Body.Handle);
                            entityOb.Detach<DynamicPhysicsComponent>();
                        }

                        entityOb.Detach<ItemComponent>();
                        entityOb.Detach<ItemStateMachineComponent>();
                        entityOb.Detach<TransformComponent>();

                        DestroyEntity(bomb.TargetEntity.Id);
                        DestroyEntity(entity);
                        break;
                    case BombState.Aiming:
                        // Show the target while aiming
                        _renderInstanceMapper.Get(bomb.TargetEntity.Id).IsVisible = true;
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

            SoundEffectsSystem.Instance.PlayRandomSpatialSound("Bomb", bombPosition);

            foreach (var nearbyEntity in entities)
            {
                if (_playerFSMMapper.Has(nearbyEntity.entityId))
                {
                    var playerFsm = _playerFSMMapper.Get(nearbyEntity.entityId);
                    playerFsm.Stun();
                    Logger.Maddie("Bomb").Information($"Player stunned!");
                }
                // ADDED - desroy all objects in radius
                if (_itemFsmMapper.Has(nearbyEntity.entityId)) {
                    var itemFsm = _itemFsmMapper.Get(nearbyEntity.entityId);
                    itemFsm.Fire(ItemTrigger.DestroyItem);

                }

            }
    
        }

        public void triggerRiverBlockingEffects(int entityId, BombComponent bomb, PhysicsSimulation physicsSimulation) {
            Logger.Yanik("Bomb").Information("River bomb effectes are triggering");

            var transform = _transformMapper.Get(entityId);
            if (transform == null) {
                Logger.Yanik("Bomb").Error($"No transform found for entity {entityId}!");
                return;
            }
            
            var bombPosition = transform.Position;
            var entities = physicsSimulation.GetAllNearbyEntitiesBBox(bombPosition, bomb.ExplosionRadius, PhysicsObjectType.River);
            Logger.Yanik("Bomb").Information($"Explosion radius: {bomb.ExplosionRadius}");

            // TODO: work on collision detection
            foreach (var nearbyEntity in entities) {
                // Logger.Yanik("Bomb").Information($"Entity in explosion radius: {nearbyEntity.entityId}");
                if (_riverMapper.Has(nearbyEntity.entityId)) {
                    Logger.Yanik("Bomb").Information($"Found river in explosion radius: {nearbyEntity.entityId}");
                    var river = _riverMapper.Get(nearbyEntity.entityId);
                    var riverFsm = _riverFSMMapper.Get(nearbyEntity.entityId);
                    riverFsm.Fire(RiverTrigger.Block);
                    Logger.Yanik("Bomb").Information($"Blocked river!");
                    // Only block the closest river
                    break;
                }
            }

        }

        private void Throw(int entityId, BombStateMachineComponent bombFsm, PhysicsSimulation physicsSimulation) 
        {
            var physics = _dynamicPhysicsMapper.Get(entityId);
            var bodyHandle = physics.Body.Handle;
            var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);
            var bomb = _bombMapper.Get(entityId);
            var transformStart = _transformMapper.Get(entityId);
            var transformEnd = _transformMapper.Get(bomb.TargetEntity.Id);
            physicsSimulation.PhysicsSim.Awakener.AwakenBody(bodyHandle);

            // Vector from the curent position of the bomb to the target position
            Vector3 diff = (transformEnd.Position - transformStart.Position);
            // The maximum height over the current bomb position the throw should reach
            // Compute the Y-component of the throw vector using conservation of energy
            // E_potential = E_kinetic => mgh = 1/2 mv^2 => v = sqrt(2gh)
            Vector3 impulse = Vector3.Zero;
            impulse.Y = (float)Math.Sqrt(2* GameConfig.Gravity * GameConfig.Bomb.ThrowHeight);
            // Compute the time the bomb needs to go up and come back down
            float t = 2*impulse.Y / GameConfig.Gravity;
            // Compute the X and Z components of the throw vector using the time of flight
            impulse.X = diff.X / t;
            impulse.Z = diff.Z / t;

            bodyReference.ApplyLinearImpulse(impulse); 
            Logger.Yanik("Bomb").Information($"Bomb Thrown in direction : {impulse}");

        }

        public void throwMovement(PhysicsSimulation physicsSimulation) {}

    }
}