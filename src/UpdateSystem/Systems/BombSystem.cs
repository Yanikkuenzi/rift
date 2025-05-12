using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Security.Cryptography.Xml;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;
using Rift.AudioSystem;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Components.Render;
using Rift.Config;
using Rift.RenderSystem.Buffers;
using SharpGen.Runtime.Win32;
using Vector3 = System.Numerics.Vector3;

namespace Rift.UpdateSystem.Systems
{
    public class BombSystem : AEntitySetSystem<GameTime>
    {

        private readonly World _world;

        public BombSystem(World world)
       : base(world.GetEntities().With<BombComponent>().With<BombStateMachineComponent>().AsSet(), false)
        {
            _world = world;
            Logger.Maddie("Bomb").Information("Bomb System Created");
        }


        protected override void Update(GameTime gameTime, in Entity entity)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            var physicsSimulation = PhysicsSimulation.Singleton;

            // Bomb already exploded, can't update it anymore
            if (!entity.Has<BombComponent>())
            {
                Logger.Yanik("Bomb").Information($"Bomb already exploded, can't update it anymore");
                return;
            }
            var bomb = entity.Get<BombComponent>();
            var bombFsm = entity.Get<BombStateMachineComponent>();
            var renderInstance = entity.Get<RenderInstanceComponent>();
            var transform = entity.Get<TransformComponent>();

            bombFsm.UpdateState(gameTime, transform);
            /**
            if (bomb.BombType == Enums.BombTypes.StandardBomb)
            {
                if (bombFsm.IsCountdownActive)
                {
                    renderInstance.changeMaterial("GiantsOrange");
                }
                else
                {
                    renderInstance.changeMaterial("SelectiveYellow");
                }
            }**/


            // Hide the target, only show it when aiming
            bomb.TargetEntity.Get<RenderInstanceComponent>().IsVisible = false;
            switch (bombFsm.CurrentState)
            {
                case BombState.Thrown:
                    if (bombFsm.StartThrow)
                    {
                        if (entity.Has<KinematicPhysicsComponent>())
                        {
                            physicsSimulation.RemoveKinematicPhysicsEntity(entity);
                            entity.Remove<KinematicPhysicsComponent>();
                        }
                        var renderComponent = entity.Get<RenderComponent>();
                        physicsSimulation.AddDynamicEntity(entity, "bomb", renderComponent.modelName, entity.Get<TransformComponent>().Position, CollisionLayerMask.Environment, PhysicsObjectType.Bomb);
                        bombFsm.StartThrow = false;

                        Logger.Yanik("Bomb").Information($"Removed kinematic component from bomb and added dynamic");
                        Throw(entity, bombFsm, physicsSimulation);
                    }
                    Logger.Maddie("Bomb").Information($"Being thrown : {entity.Get<TransformComponent>().Position}");
                    break;

                case BombState.Exploding:
                    if (bombFsm.Explode)
                    {
                        if (bomb.BombType == Enums.BombTypes.StandardBomb)
                        {
                            triggerStandardExplodingEffects(entity, bomb, physicsSimulation);

                            // Show explosion animation using particles
                            EntityFactory.CreateParticleSystem(entity.Get<TransformComponent>().Position,
                                                                Vector3.UnitY,  // Particle direction
                                                                10f,            // Particle speed
                                                                500f,           // Particle spawn rate [particles/s]
                                                                2f,             // Particle lifetime [s]
                                                                .1f,            // Particle scale
                                                                .3f,            // Particle system lifetime [s]
                                                                5f,             // Particle speed spread
                                                                (float)Math.PI / 2 - .01f, // Direction spread [radians]
                                                                1f,             // Particle lifetime spread [s]
                                                                .05f,           // Particle scale spread
                                                                bomb.material);
                        }
                        else if (bomb.BombType == Enums.BombTypes.RiverBomb)
                        {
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
                        var kinematicComponent = entity.Get<KinematicPhysicsComponent>();
                        physicsSimulation.PhysicsSim.Bodies.Remove(kinematicComponent.Body.Handle);
                        physicsSimulation.RemoveKinematicPhysicsEntity(entity);
                        entity.Remove<KinematicPhysicsComponent>();
                    }

                    if (entity.Has<DynamicPhysicsComponent>())
                    {
                        var dynamicComponent = entity.Get<DynamicPhysicsComponent>();
                        physicsSimulation.PhysicsSim.Bodies.Remove(dynamicComponent.Body.Handle);
                        physicsSimulation.RemoveDynamicPhysicsEntity(entity);
                        entity.Remove<DynamicPhysicsComponent>();
                    }

                    EntityFactory.DestoryItem(entity);
                    break;
                case BombState.Aiming:
                    // Show the target while aiming
                    bomb.TargetEntity.Get<RenderInstanceComponent>().IsVisible = true;
                    break;
                default:
                    break;
            }
        }

        public void triggerStandardExplodingEffects(Entity entity, BombComponent bomb, PhysicsSimulation physicsSimulation)
        {
            var camera = CameraBuffer.Singleton;
            camera.ShakeCameraEffect(GameConfig.Bomb.CameraShakeIntensity, GameConfig.Bomb.CameraShakeDuration);

            Logger.Maddie("Bomb").Information("Bomb effectes are triggering");

            triggerExplodingShockwave(entity, bomb, physicsSimulation);

            if (!entity.Has<TransformComponent>())
            {
                Logger.Maddie("Bomb").Warning($"No transform found for entity {entity}!");
                return;
            }

            var transform = entity.Get<TransformComponent>();

            var bombPosition = transform.Position;
            var entities = physicsSimulation.GetAllNearbyEntitiesSphere(bombPosition, bomb.ExplosionRadius);

            FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.BombEvent, bombPosition);

            foreach (var nearbyEntity in entities)
            {
                if (nearbyEntity.entity.Has<PlayerStateMachineComponent>())
                {
                    var playerFSM = nearbyEntity.entity.Get<PlayerStateMachineComponent>();
                    playerFSM.Stun();
                    nearbyEntity.entity.Get<VibrationStateMachineComponent>().Vibrate(1);
                    HUDDataCollector.Singleton.TrackStunned(nearbyEntity.entity.Get<CharacterComponent>());
                    Logger.Aimen("Bomb").Information($"Player stunned!");
                }

                if (nearbyEntity.entity.Has<ItemStateMachineComponent>())
                {
                    var itemFSM = nearbyEntity.entity.Get<ItemStateMachineComponent>();
                    itemFSM.Fire(ItemTrigger.DestroyItem);
                    Logger.Aimen("Bomb").Information($"Item Destroyed!");
                }

                if (nearbyEntity.entity.Has<BombStateMachineComponent>()) 
                {   //hide target if it was active
                    var bombHit = nearbyEntity.entity.Get<BombStateMachineComponent>();
                    bombHit.Fire(BombTrigger.Drop);
                }

            }

            var terrainEntities = physicsSimulation.GetAllNearbyEntitiesSphere(bombPosition, bomb.TerrainDestructionRadius);

            foreach (var nearbyEntity in terrainEntities)
            {
                if (nearbyEntity.entity.Has<TerrainStateMachineComponent>())
                {
                    FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.RocksExplode, nearbyEntity.entity.Get<TransformComponent>().Position, 0.5f);

                    var terrainFSM = nearbyEntity.entity.Get<TerrainStateMachineComponent>();
                    var terrainTransformComponent = nearbyEntity.entity.Get<TransformComponent>();
                    var area = AreaComponent.GetAreaetAreaOfGlobalPosition(terrainTransformComponent.Position);

                    if ((area._area_type == Enums.Areas.Water && bomb.Team == Enums.Teams.FireTeam) || (area._area_type == Enums.Areas.Fire && bomb.Team == Enums.Teams.WaterTeam))
                    {
                        Logger.Aimen("Bomb").Information($"Terrain not destroyed because of opposite team!");
                    }
                    else
                    {
                        terrainFSM.Fire(TerrainTrigger.Destroy);
                    }
                }
            }

            foreach (Entity playerEntity in _world.GetEntities()
                       .With<PlayerStateMachineComponent>().AsEnumerable())
            {
                playerEntity.Get<VibrationStateMachineComponent>().Vibrate(0.2f);
            }
        }


        public void triggerExplodingShockwave(Entity entity, BombComponent bomb, PhysicsSimulation physicsSimulation)
        {
            var bombPosition = entity.Get<TransformComponent>().Position;
            float explosionRadius = bomb.ExplosionRadius; // How far the shockwave reaches
            float maxImpulse = GameConfig.Bomb.Impulse;// Maximum force applied at center

            var nearbyCharacters = physicsSimulation.GetAllNearbyEntitiesSphere(
                bombPosition,
                bomb.ExplosionRadius,
                PhysicsObjectType.Character // Assuming you only want to push players; adapt as needed
            );

            foreach (var character in nearbyCharacters)
            {

                // Find direction from bomb to target
                var targetPosition = character.entity.Get<TransformComponent>().Position;
                Vector3 pushDirection = Vector3.Normalize(targetPosition - bombPosition);

                //pushDirection.Y = 0.2f;

                float distance = Vector3.Distance(bombPosition, targetPosition);
                float distanceFactor = MathF.Max(0, 1f - (distance / explosionRadius)); // 1 at center, 0 at edge
                float impulseStrength = maxImpulse * distanceFactor;

                DynamicPhysicsComponent physics = character.entity.Get<DynamicPhysicsComponent>();
                var bodyHandle = physics.Body.Handle;
                var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);

                Vector3 impulse = pushDirection * impulseStrength;

                // Apply impulse to the character
                bodyReference.ApplyLinearImpulse(impulse);
            }
        }

        public void triggerRiverBlockingEffects(Entity entity, BombComponent bomb, PhysicsSimulation physicsSimulation)
        {
            Logger.Yanik("Bomb").Information("River bomb effectes are triggering");


            if (!entity.Has<TransformComponent>())
            {
                Logger.Maddie("Bomb").Warning($"No transform found for entity {entity}!");
                return;
            }

            var transform = entity.Get<TransformComponent>();

            var bombPosition = transform.Position;
            var entities = physicsSimulation.GetAllNearbyEntitiesBBox(bombPosition, bomb.ExplosionRadius, PhysicsObjectType.River);
            Logger.Yanik("Bomb").Information($"Explosion radius: {bomb.ExplosionRadius}");

            // TODO: work on collision detection
            foreach (var nearbyEntity in entities)
            {

                if (nearbyEntity.entity.Has<RiverComponent>() && nearbyEntity.entity.Has<RiverStateMachineComponent>())
                {
                    Logger.Yanik("Bomb").Information($"Found river in explosion radius: {nearbyEntity.entity}");
                    var river = nearbyEntity.entity.Get<RiverComponent>();
                    var riverFSM = nearbyEntity.entity.Get<RiverStateMachineComponent>();
                    riverFSM.Fire(RiverTrigger.Block);
                    Logger.Yanik("Bomb").Information($"Blocked river!");
                    break;
                }
            }

        }

        private void Throw(Entity entity, BombStateMachineComponent bombFsm, PhysicsSimulation physicsSimulation)
        {
            var physics = entity.Get<DynamicPhysicsComponent>();
            var bodyHandle = physics.Body.Handle;
            var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);
            physicsSimulation.PhysicsSim.Awakener.AwakenBody(bodyHandle);
            var bomb = entity.Get<BombComponent>();
            var transformStart = entity.Get<TransformComponent>();
            var transformEnd = bomb.TargetEntity.Get<TransformComponent>();

            /* // Vector from the curent position of the bomb to the target position
            Vector3 diff = (transformEnd.Position - transformStart.Position);
            // The maximum height over the current bomb position the throw should reach
            // Compute the Y-component of the throw vector using conservation of energy
            // E_potential = E_kinetic => mgh = 1/2 mv^2 => v = sqrt(2gh)
            Vector3 impulse = Vector3.Zero;
            impulse.Y = (float)Math.Sqrt(2 * GameConfig.Gravity * GameConfig.Bomb.ThrowHeight);
            // Compute the time the bomb needs to go up and come back down
            float t = 2 * impulse.Y / GameConfig.Gravity;
            // Compute the X and Z components of the throw vector using the time of flight
            impulse.X = diff.X / t;
            impulse.Z = diff.Z / t; */

            float gravity = GameConfig.Gravity;
            ComputeBallisticVelocityConstantSpeed(transformStart.Position, transformEnd.Position, gravity,
                                                    GameConfig.Bomb.LaunchSpeed, out Vector3 launchVelocity);

            bodyReference.ApplyLinearImpulse(launchVelocity);
            FMODSoundEffectsSystem.Instance.PlayProjectileSound(GameConfig.Audio.BombThrow, transformStart.Position, transformEnd.Position);
            // Logger.Aimen("Bomb").Information($"Bomb Thrown in direction : {impulse}");
        }

        public static Vector3 ComputeBallisticVelocity(Vector3 start, Vector3 target, float gravityMagnitude, float arcHeight)
        {
            Vector3 displacement = target - start;
            Vector3 displacementXZ = new Vector3(displacement.X, 0, displacement.Z);
            float horizontalDistance = displacementXZ.Length();

            if (horizontalDistance < 0.01f)
                return Vector3.Zero; // avoid division by zero

            float verticalDisplacement = displacement.Y;
            float timeToPeak = MathF.Sqrt(2 * arcHeight / gravityMagnitude);
            float totalFlightTime = timeToPeak + MathF.Sqrt(2 * (arcHeight - verticalDisplacement) / gravityMagnitude);

            Vector3 horizontalVelocity = displacementXZ / totalFlightTime;
            Vector3 verticalVelocity = Vector3.UnitY * MathF.Sqrt(2 * gravityMagnitude * arcHeight);

            return horizontalVelocity + verticalVelocity;
        }

        public static bool ComputeBallisticVelocityConstantSpeed(
        Vector3 start,
        Vector3 target,
        float gravityMagnitude,
        float launchSpeed,
        out Vector3 launchVelocity)
        {
            launchVelocity = Vector3.Zero;

            Vector3 displacement = target - start;
            Vector3 displacementXZ = new Vector3(displacement.X, 0, displacement.Z);
            float horizontalDistance = displacementXZ.Length();
            float verticalDistance = displacement.Y;

            if (horizontalDistance < 0.01f)
                return false; // No meaningful horizontal distance

            float speedSquared = launchSpeed * launchSpeed;
            float gravityTimesDistance = gravityMagnitude * horizontalDistance;

            float insideSqrt = speedSquared * speedSquared - gravityMagnitude * (gravityMagnitude * horizontalDistance * horizontalDistance + 2f * verticalDistance * speedSquared);

            if (insideSqrt < 0)
            {
                // No solution: the target is too far or launch speed is too small
                // increase the launch speed
                ComputeBallisticVelocityConstantSpeed(start, target, gravityMagnitude, launchSpeed * 1.5f, out launchVelocity);
                return true;
            }

            float sqrt = MathF.Sqrt(insideSqrt);

            // Two possible angles: choose the lower or higher arc
            float lowAngle = MathF.Atan2(speedSquared - sqrt, gravityTimesDistance);
            float highAngle = MathF.Atan2(speedSquared + sqrt, gravityTimesDistance);

            float chosenAngle = lowAngle; // Choose high arc for a nice curve

            Vector3 directionXZ = Vector3.Normalize(displacementXZ);

            launchVelocity = directionXZ * (launchSpeed * MathF.Cos(chosenAngle)) + Vector3.UnitY * (launchSpeed * MathF.Sin(chosenAngle));
            return true;
        }




        public void throwMovement(PhysicsSimulation physicsSimulation) { }

    }
}
