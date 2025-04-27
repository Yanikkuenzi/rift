
using BepuPhysics;

using Rift.Components;
using MonoGame.Extended.ECS.Systems;
using Microsoft.Xna.Framework;
using Vector3 = System.Numerics.Vector3;
using System.Numerics;

using Quaterion = System.Numerics.Quaternion;
using System;
using Quaternion = System.Numerics.Quaternion;
using Rift.Config;
using DefaultEcs.System;
using DefaultEcs;
namespace Rift;
public class KinematicBodyPhysicsUpdateSystem : AEntitySetSystem<GameTime>
{

    public KinematicBodyPhysicsUpdateSystem(World world) : base(
        world.GetEntities()
        .With<MovementComponent>()
        .With<TransformComponent>()
        .With<KinematicPhysicsComponent>()
        .AsSet()
        )
    {
    }
    protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        var physicsSimulation = PhysicsSimulation.Singleton;

        foreach (Entity entity in entities)
        {
            if (!entity.IsAlive) continue;
            TransformComponent transform = entity.Get<TransformComponent>();
            KinematicPhysicsComponent physics = entity.Get<KinematicPhysicsComponent>();

            var bodyHandle = physics.Body.Handle;
            var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);
            physicsSimulation.PhysicsSim.Awakener.AwakenBody(bodyHandle);

            bodyReference.Pose.Position = transform.Position;
        }
    }
}


