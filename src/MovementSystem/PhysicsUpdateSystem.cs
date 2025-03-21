
using Microsoft.Xna.Framework.Input;
using BepuPhysics;
using MonoGame.Extended.ECS;
using Rift.Components;
using MonoGame.Extended.ECS.Systems;
using Microsoft.Xna.Framework;
using Vector3 = System.Numerics.Vector3;

namespace Rift;
public class DynamicBodyPhysicsUpdateSystem : EntityUpdateSystem
{
    private ComponentMapper<TransformComponent> _transformMapper;
    private ComponentMapper<MovementComponent> _movementMapper;
    private ComponentMapper<DynamicPhysicsComponent> _physicsMapper;
    private PhysicsSimulation _physicsSimulation;

    public DynamicBodyPhysicsUpdateSystem(PhysicsSimulation physicsSimulation)
        : base(Aspect.All(typeof(TransformComponent), typeof(MovementComponent), typeof(DynamicPhysicsComponent)))
    {
        _physicsSimulation = physicsSimulation;
    }

    public override void Initialize(IComponentMapperService mapperService)
    {
        _transformMapper = mapperService.GetMapper<TransformComponent>();
        _movementMapper = mapperService.GetMapper<MovementComponent>();
        _physicsMapper = mapperService.GetMapper<DynamicPhysicsComponent>();
    }

    public override void Update(GameTime gameTime)
    {
    float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

    foreach (var entity in ActiveEntities)
    {
    var transform = _transformMapper.Get(entity);
    var movement = _movementMapper.Get(entity);
    var physics = _physicsMapper.Get(entity);

    // Get the latest physics body reference
    var bodyHandle = physics.Body.Handle;

    var bodyReference = _physicsSimulation.Simulation.Bodies.GetBodyReference(bodyHandle);

    _physicsSimulation.Simulation.Awakener.AwakenBody(bodyHandle);

    Vector3 desiredVelocity = movement.Velocity;

    Vector3 currentVelocity = bodyReference.Velocity.Linear;
    Vector3 horizontalCurrent = new Vector3(currentVelocity.X, 0, currentVelocity.Z);
    Vector3 horizontalTarget = new Vector3(desiredVelocity.X, 0, desiredVelocity.Z);

    Vector3 correction = horizontalTarget - horizontalCurrent;
    Vector3 impulse = correction * bodyReference.LocalInertia.InverseMass;

    bodyReference.ApplyLinearImpulse(impulse);
    }
    }


         
    }


