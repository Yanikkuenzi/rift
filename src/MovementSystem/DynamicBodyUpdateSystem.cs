
using Microsoft.Xna.Framework.Input;
using BepuPhysics;

using Rift.Components;
using Microsoft.Xna.Framework;
using Vector3 = System.Numerics.Vector3;
using DefaultEcs.System;
using DefaultEcs;
using System;

namespace Rift;
public class DynamicBodyTransformUpdateSystem : AEntitySetSystem<GameTime>
{
    public DynamicBodyTransformUpdateSystem(World world)
        : base(world.GetEntities().With<TransformComponent>().With<DynamicPhysicsComponent>().AsSet())
    {
    }

    protected override void Update(GameTime state, ReadOnlySpan<Entity> entities)
    {
        var physicsSimulation = PhysicsSimulation.Singleton;
        foreach (Entity entity in entities){
            TransformComponent transform = entity.Get<TransformComponent>();
            DynamicPhysicsComponent physics = entity.Get<DynamicPhysicsComponent>();
            var bodyHandle = physics.Body.Handle;
            var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);
            transform.Position = bodyReference.Pose.Position;
        }

    }


}


