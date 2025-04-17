using BepuPhysics;

using Rift.Components;
using Microsoft.Xna.Framework;
using Vector3 = System.Numerics.Vector3;
using System.Numerics;
using Quaterion = System.Numerics.Quaternion;
using System;
using Quaternion = System.Numerics.Quaternion;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using DefaultEcs.System;
using DefaultEcs;

namespace Rift
{
    public class DynamicBodyPhysicsUpdateSystem  : AEntitySetSystem<GameTime>
    {

        public DynamicBodyPhysicsUpdateSystem(World world): base(
            world.GetEntities()
            .With<MovementComponent>()
            .With<TransformComponent>()
            .With<DynamicPhysicsComponent>()
            .AsSet()
            ){
        }

        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            var physicsSimulation = PhysicsSimulation.Singleton;
            
            foreach (var entity in entities)
            {
                MovementComponent movement = entity.Get<MovementComponent>();
                TransformComponent transform = entity.Get<TransformComponent>();
                DynamicPhysicsComponent physics =  entity.Get<DynamicPhysicsComponent>();
                var bodyHandle = physics.Body.Handle;
                var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);
                
                physicsSimulation.PhysicsSim.Awakener.AwakenBody(bodyHandle);
                
                bool isThrownBomb = false;
              
                isThrownBomb =  entity.Has<BombComponent>() && 
                                entity.Has<BombStateMachineComponent>() && 
                                entity.Get<BombStateMachineComponent>().CurrentState == BombState.Thrown;
            
                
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