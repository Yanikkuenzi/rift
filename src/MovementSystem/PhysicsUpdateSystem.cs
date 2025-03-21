
using Microsoft.Xna.Framework.Input;
using BepuPhysics;
using MonoGame.Extended.ECS;
using Rift.Components;
using MonoGame.Extended.ECS.Systems;
using Microsoft.Xna.Framework;
using Vector3 = System.Numerics.Vector3;
using SharpDX.Direct2D1;

namespace Rift;
public class PhysicsUpdateSystem : EntityUpdateSystem
{
    private ComponentMapper<TransformComponent> _transformMapper;
    private ComponentMapper<MovementComponent> _characterMapper;
    private ComponentMapper<PhysicsComponent> _physicsMapper;
    private PhysicsSimulation _physicsSimulation;

    public PhysicsUpdateSystem(PhysicsSimulation physicsSimulation)
        : base(Aspect.All(typeof(TransformComponent), typeof(MovementComponent), typeof(PhysicsComponent)))
    {
        _physicsSimulation = physicsSimulation;
    }

    public override void Initialize(IComponentMapperService mapperService)
    {
        _transformMapper = mapperService.GetMapper<TransformComponent>();
        _characterMapper = mapperService.GetMapper<MovementComponent>();
        _physicsMapper = mapperService.GetMapper<PhysicsComponent>();
    }

    public override void Update(GameTime gameTime)
    {
    float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

    foreach (var entity in ActiveEntities)
    {
    var transform = _transformMapper.Get(entity);
    var character = _characterMapper.Get(entity);
    var physics = _physicsMapper.Get(entity);

    // Get the latest physics body reference
    var bodyHandle = physics.Body.Handle;

    var bodyReference = _physicsSimulation.Simulation.Bodies.GetBodyReference(bodyHandle);

    _physicsSimulation.Simulation.Awakener.AwakenBody(bodyHandle);

    // bodyReference.ApplyLinearImpulse(character.Velocity);
    // Apply velocity (zero if no input)
    bodyReference.Velocity.Linear = character.Velocity.LengthSquared() > 0 ? character.Velocity : Vector3.Zero;

    }

    if (deltaTime > 0.0f)
    {
    _physicsSimulation.Simulation.Timestep(deltaTime);
    }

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


