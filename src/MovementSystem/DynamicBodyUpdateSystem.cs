
using Microsoft.Xna.Framework.Input;
using BepuPhysics;

using Rift.Config;
using Rift.Components;
using Microsoft.Xna.Framework;
using Vector3 = System.Numerics.Vector3;
using Quaternion = System.Numerics.Quaternion;

using DefaultEcs.System;
using DefaultEcs;
using System;
using Rift.Components.FiniteStateMachines;

namespace Rift;
public class DynamicBodyTransformUpdateSystem : AEntitySetSystem<GameTime>
{

    public DynamicBodyTransformUpdateSystem(World world) : base(
        world.GetEntities()
        .With<MovementComponent>()
        .With<TransformComponent>()
        .With<DynamicPhysicsComponent>()
        .AsSet())
    {
    }

    protected override void Update(GameTime state, ReadOnlySpan<Entity> entities)
    {
        float deltaTime = (float)state.ElapsedGameTime.TotalSeconds;
        var physicsSimulation = PhysicsSimulation.Singleton;

        foreach (Entity entity in entities)
        {
            if (!entity.IsAlive) continue;
            TransformComponent transform = entity.Get<TransformComponent>();
            MovementComponent movement = entity.Get<MovementComponent>();
            DynamicPhysicsComponent physics = entity.Get<DynamicPhysicsComponent>();

            var bodyHandle = physics.Body.Handle;
            var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);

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


