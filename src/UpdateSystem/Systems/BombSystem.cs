using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Security.Cryptography.Xml;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Components.Render;
using Rift.Config;
using SharpGen.Runtime.Win32;
using Vector3 = System.Numerics.Vector3;

namespace Rift.UpdateSystem.Systems
{
    public class BombSystem : AEntitySetSystem<GameTime>
    {

         public BombSystem(World world)
        : base(world.GetEntities().With<BombComponent>().With<BombStateMachineComponent>().AsSet(), false)
        {
            Logger.Maddie("Bomb").Information("Bomb System Created");
        }
        

        protected override void Update(GameTime gameTime, in Entity entity) { 

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            var physicsSimulation = PhysicsSimulation.Singleton;
            

           

         
            var bomb = entity.Get<BombComponent>();
            var bombFsm = entity.Get<BombStateMachineComponent>();
            var renderInstance = entity.Get<RenderInstanceComponent>();;

            bombFsm.UpdateState(gameTime);

            if (bomb.BombType == Enums.BombTypes.StandardBomb) {
                if (bombFsm.IsCountdownActive) {
                    renderInstance.changeMaterial("BombForgeEmission");
                } else {
                    renderInstance.changeMaterial("BombMaterial");
                }
            }
            
            if (bomb.BombType == Enums.BombTypes.StandardBomb) {
                if (bombFsm.IsCountdownActive) {
                    renderInstance.changeMaterial("BombForgeEmission");
                } else {
                    renderInstance.changeMaterial("BombMaterial");
                }
            }

            switch (bombFsm.CurrentState) {
                case BombState.Thrown:

                    if (bombFsm.StartThrow) {
                        if (entity.Has<KinematicPhysicsComponent>())
                        {
                            physicsSimulation.RemoveKinematicPhysicsEntity(entity);
                            entity.Remove<KinematicPhysicsComponent>();
                        }
                        physicsSimulation.AddDynamicEntity(entity, "bomb", entity.Get<TransformComponent>().Position, CollisionLayerMask.Item | CollisionLayerMask.Environment, PhysicsObjectType.Item);
                        bombFsm.StartThrow = false;
                        
                        Logger.Maddie("Bomb").Information($"Removed kinematic component from bomb and added dynamic");
                        Throw(entity, bombFsm, physicsSimulation);
                    }
                    Logger.Maddie("Bomb").Information($"Being thrown : { entity.Get<TransformComponent>().Position}");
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
                    
                    if (entity.Has<KinematicPhysicsComponent>())
                    {
                        physicsSimulation.RemoveKinematicPhysicsEntity(entity);
                        entity.Remove<KinematicPhysicsComponent>();
                    }
                        
                    if (entity.Has<DynamicPhysicsComponent>())
                    {
                        var dynamicComponent = entity.Get<DynamicPhysicsComponent>();
                        physicsSimulation.PhysicsSim.Bodies.Remove(dynamicComponent.Body.Handle);
                        entity.Remove<DynamicPhysicsComponent>();
                    }

                    entity.Remove<ItemComponent>();
                    entity.Remove<ItemStateMachineComponent>();
                    entity.Remove<TransformComponent>();

                    entity.Dispose();
                    break;
                default:
                    break;
            }

        
        }

        public void triggerStandardExplodingEffects(Entity entity, BombComponent bomb, PhysicsSimulation physicsSimulation) 
        {
            Logger.Maddie("Bomb").Information("Bomb effectes are triggering");


            if (!entity.Has<TransformComponent>()){
                Logger.Maddie("Bomb").Warning($"No transform found for entity {entity}!");
                return;
            }

            var transform = entity.Get<TransformComponent>();
            
            var bombPosition = transform.Position;
            var entities = physicsSimulation.GetAllNearbyEntitiesSphere(bombPosition, bomb.ExplosionRadius);

            foreach (var nearbyEntity in entities)
            {   
                if (nearbyEntity.entity.Has<PlayerStateMachineComponent>()){
                    var playerFSM = nearbyEntity.entity.Get<PlayerStateMachineComponent>();
                    playerFSM.Stun();
                    Logger.Maddie("Bomb").Information($"Player stunned!");
                }
            }
    
        }

        public void triggerRiverBlockingEffects(Entity entity, BombComponent bomb, PhysicsSimulation physicsSimulation) {
            Logger.Yanik("Bomb").Information("River bomb effectes are triggering");
            
            
            if (!entity.Has<TransformComponent>()){
                Logger.Maddie("Bomb").Warning($"No transform found for entity {entity}!");
                return;
            }

            var transform = entity.Get<TransformComponent>();
            
            var bombPosition = transform.Position;
            var entities = physicsSimulation.GetAllNearbyEntitiesBBox(bombPosition, bomb.ExplosionRadius, PhysicsObjectType.River);
            Logger.Yanik("Bomb").Information($"Explosion radius: {bomb.ExplosionRadius}");

            // TODO: work on collision detection
            foreach (var nearbyEntity in entities) {

                if (nearbyEntity.entity.Has<RiverComponent>() && nearbyEntity.entity.Has<RiverStateMachineComponent>()){
                    Logger.Yanik("Bomb").Information($"Found river in explosion radius: {nearbyEntity.entity}");

                    var river = nearbyEntity.entity.Get<RiverComponent>();
                    var riverFSM = nearbyEntity.entity.Get<RiverStateMachineComponent>();
                    riverFSM.Fire(RiverTrigger.Block);
                    Logger.Yanik("Bomb").Information($"Blocked river!");
                    break;
                }
            }

        }

        private void Throw(Entity entityId, BombStateMachineComponent bombFsm, PhysicsSimulation physicsSimulation) 
        {
            var physics = entityId.Get<DynamicPhysicsComponent>();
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