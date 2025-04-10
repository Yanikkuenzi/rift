
using Microsoft.Xna.Framework.Input;
using BepuPhysics;
using MonoGame.Extended.ECS;
using Rift.Components;
using MonoGame.Extended.ECS.Systems;
using Microsoft.Xna.Framework;
using Vector3 = System.Numerics.Vector3;

namespace Rift;
public class DynamicBodyTransformUpdateSystem : EntityUpdateSystem
{
    private ComponentMapper<TransformComponent> _transformMapper;
    private ComponentMapper<DynamicPhysicsComponent> _physicsMapper;

    public DynamicBodyTransformUpdateSystem()
        : base(Aspect.All(typeof(TransformComponent), typeof(DynamicPhysicsComponent)))
    {
    }

    public override void Initialize(IComponentMapperService mapperService)
    {
        _transformMapper = mapperService.GetMapper<TransformComponent>();
        _physicsMapper = mapperService.GetMapper<DynamicPhysicsComponent>();
    }

    public override void Update(GameTime gameTime)
    {
        var physicsSimulation = PhysicsSimulation.Singleton;

        foreach (var entity in ActiveEntities)
        {
            var transform = _transformMapper.Get(entity);
            var physics = _physicsMapper.Get(entity);

            var bodyHandle = physics.Body.Handle;
            var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);

            transform.Position = bodyReference.Pose.Position;
        }
    }
}


