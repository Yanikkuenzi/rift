using BepuPhysics;
using MonoGame.Extended.ECS;
using Rift.Components;
using MonoGame.Extended.ECS.Systems;
using Microsoft.Xna.Framework;
using Vector3 = System.Numerics.Vector3;
using System.Numerics;
using Quaterion = System.Numerics.Quaternion;
using System;
using Quaternion = System.Numerics.Quaternion;
using Rift.Config;
using Rift.Components.FiniteStateMachines;

namespace Rift
{
    public class DynamicBodyPhysicsUpdateSystem : EntityUpdateSystem
    {
        private ComponentMapper<TransformComponent> _transformMapper;
        private ComponentMapper<MovementComponent> _movementMapper;
        private ComponentMapper<DynamicPhysicsComponent> _physicsMapper;
        private ComponentMapper<BombComponent> _bombMapper;
        private ComponentMapper<BombStateMachineComponent> _bombFsmMapper;

        public DynamicBodyPhysicsUpdateSystem()
            : base(Aspect.All(typeof(TransformComponent), typeof(MovementComponent), typeof(DynamicPhysicsComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _movementMapper = mapperService.GetMapper<MovementComponent>();
            _physicsMapper = mapperService.GetMapper<DynamicPhysicsComponent>();
            _bombMapper = mapperService.GetMapper<BombComponent>();
            _bombFsmMapper = mapperService.GetMapper<BombStateMachineComponent>();
        }

        public override void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            var physicsSimulation = PhysicsSimulation.Singleton;
            
            foreach (var entity in ActiveEntities)
            {
                var movement = _movementMapper.Get(entity);
                var transform = _transformMapper.Get(entity);
                var physics = _physicsMapper.Get(entity);
                var bodyHandle = physics.Body.Handle;
                var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);
                
                physicsSimulation.PhysicsSim.Awakener.AwakenBody(bodyHandle);
                
                bool isThrownBomb = false;
                if (_bombMapper != null && _bombFsmMapper != null)
                {
                    isThrownBomb = _bombMapper.Has(entity) && 
                                   _bombFsmMapper.Has(entity) && 
                                   _bombFsmMapper.Get(entity).CurrentState == BombState.Thrown;
                }
                
                if (isThrownBomb)
                {
                    transform.Position = bodyReference.Pose.Position;
                    Logger.Maddie("Bomb").Information($"Being thrown: {bodyReference.Velocity.Linear}");
                }
                else
                {
                    Vector3 currentVelocity = bodyReference.Velocity.Linear;
                    Vector3 horizontalCurrent = new Vector3(currentVelocity.X, 0, currentVelocity.Z);
                    Vector3 horizontalTarget;
                    Vector3 desiredVelocity;
                    
                    if (!movement.isDashing){
                        desiredVelocity = movement.Velocity;
                    }else{
                        desiredVelocity = transform.Forward * movement.Speed;
                    }
                    
                    horizontalTarget = new Vector3(desiredVelocity.X, 0, desiredVelocity.Z);
                    Vector3 correction = horizontalTarget - horizontalCurrent;
                    Vector3 impulse = correction * bodyReference.LocalInertia.InverseMass;
                    bodyReference.ApplyLinearImpulse(impulse);
                    
                    if (movement.Velocity.LengthSquared() > GameConfig.Epsilon && !movement.isDashing)
                    {
                        Vector3 moveDirection = Vector3.Normalize(new Vector3(movement.Velocity.X, 0, movement.Velocity.Z));
                        
                        Quaternion targetRotation = TransformComponent.LookRotation(moveDirection, Vector3.UnitY);
                        float rotationSpeed = 10f;
                        transform.Rotation = Quaternion.Slerp(transform.Rotation, targetRotation, rotationSpeed * deltaTime);
                    }
                    
                    transform.Position = bodyReference.Pose.Position;
                }
            }
        }
    }
}