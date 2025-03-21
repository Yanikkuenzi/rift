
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
    private ComponentMapper<MovementComponent> _characterMapper;
    private ComponentMapper<PhysicsComponent> _physicsMapper;
    private PhysicsSimulation _physicsSimulation;

    public DynamicBodyTransformUpdateSystem(PhysicsSimulation physicsSimulation)
        : base(Aspect.All(typeof(TransformComponent), typeof(DynamicPhysicsComponent)))
    {
        _physicsSimulation = physicsSimulation;
    }

    public override void Initialize(IComponentMapperService mapperService)
    {
        _transformMapper = mapperService.GetMapper<TransformComponent>();
        _physicsMapper = mapperService.GetMapper<PhysicsComponent>();
    }

    public override void Update(GameTime gameTime)
    {

        foreach (var entity in ActiveEntities)
        {
        var transform = _transformMapper.Get(entity);
        var physics = _physicsMapper.Get(entity);

        var bodyHandle = physics.Body.Handle;
        var bodyReference = _physicsSimulation.Simulation.Bodies.GetBodyReference(bodyHandle);

        transform.Position = bodyReference.Pose.Position;
        transform.Rotation = bodyReference.Pose.Orientation;
        transform.Update();
    
        }
    }
}


