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
    public class DynamicBodyPhysicsUpdateSystem : AEntitySetSystem<GameTime>
    {

        public DynamicBodyPhysicsUpdateSystem(World world) : base(
            world.GetEntities()
            .With<MovementComponent>()
            .With<TransformComponent>()
            .With<DynamicPhysicsComponent>()
            .AsSet()
            )
        {
        }

        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            var physicsSimulation = PhysicsSimulation.Singleton;

            foreach (var entity in entities)
            {
                if (!entity.IsAlive) continue;
                MovementComponent movement = entity.Get<MovementComponent>();
                TransformComponent transform = entity.Get<TransformComponent>();
                DynamicPhysicsComponent physics = entity.Get<DynamicPhysicsComponent>();
                var bodyHandle = physics.Body.Handle;
                var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);

                physicsSimulation.PhysicsSim.Awakener.AwakenBody(bodyHandle);


                bool isThrownBomb = entity.Has<BombComponent>() &&
                                entity.Has<BombStateMachineComponent>() &&
                                entity.Get<BombStateMachineComponent>().CurrentState == BombState.Thrown;


                if (isThrownBomb)
                {
                    Logger.Yanik("Bomb").Information("Updating bomb");
                    return;
                }



                Vector3 currentVelocity = bodyReference.Velocity.Linear;

                Vector3 horizontalCurrent = new Vector3(currentVelocity.X, 0, currentVelocity.Z);
                Vector3 horizontalTarget = new Vector3(movement.Velocity.X, 0, movement.Velocity.Z);

                // this factor is used to make the players slide and drift for a smoother movement, The lower the value, the more the player will slide. The higher the value, the more the player will stick to the ground.
                float correctionFacotr = 6f;

                // The following lines are used to simulate impulse

                Vector3 deltaVelocity = horizontalTarget - horizontalCurrent; // Calculates delta_velocity
                Vector3 acceleration = deltaVelocity / deltaTime; // Calculates acceleration: a
                Vector3 force = acceleration / bodyReference.LocalInertia.InverseMass; // Calculates force: f = m*a

                Vector3 impulse = force * deltaTime; // Calculates impulse: I = f*t
                Vector3 impulseCorrected = impulse * correctionFacotr * deltaTime; // Adjusts the impulse to make it smoother

                // Check if PhysicalType is floating
                if (physicsSimulation.PhysicsObjectTypes[bodyHandle] == PhysicsObjectType.FloatingObject)
                {
                    // Apply floating force
                    impulseCorrected += new Vector3(0, 1.5f * GameConfig.Gravity * deltaTime, 0); // Adjust the Y value for floating force
                }

                bodyReference.ApplyLinearImpulse(impulseCorrected);


            }
        }
    }
}