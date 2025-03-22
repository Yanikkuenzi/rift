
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

    var bodyReference = _physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);

    _physicsSimulation.PhysicsSim.Awakener.AwakenBody(bodyHandle);

    Vector3 desiredVelocity = movement.Velocity;

    Vector3 currentVelocity = bodyReference.Velocity.Linear;
    Vector3 horizontalCurrent = new Vector3(currentVelocity.X, 0, currentVelocity.Z);
    Vector3 horizontalTarget = new Vector3(desiredVelocity.X, 0, desiredVelocity.Z);

    Vector3 correction = horizontalTarget - horizontalCurrent;
    Vector3 impulse = correction * bodyReference.LocalInertia.InverseMass;

    bodyReference.ApplyLinearImpulse(impulse);

// Only rotate if there's some movement
    if (movement.Velocity.LengthSquared() > 0.001f)
    {
        // Flatten velocity to XZ plane and normalize
        Vector3 moveDirection = Vector3.Normalize(new Vector3(movement.Velocity.X, 0, movement.Velocity.Z));

        // Current forward vector
        Vector3 currentForward = Vector3.Transform(Vector3.UnitZ, transform.Rotation);

        // Flatten and normalize
        currentForward = Vector3.Normalize(new Vector3(currentForward.X, 0, currentForward.Z));

        // Compute target rotation
        Quaternion targetRotation = LookRotation(moveDirection, Vector3.UnitY);

        // Smoothly interpolate toward target rotation
        float rotationSpeed = 10f; // adjust for snappiness
        transform.Rotation = Quaternion.Slerp(transform.Rotation, targetRotation, rotationSpeed * deltaTime);
    }


    }
    }
public static Quaternion LookRotation(Vector3 forward, Vector3 up)
{
    forward = Vector3.Normalize(forward);
    Vector3 right = Vector3.Normalize(Vector3.Cross(up, forward));
    up = Vector3.Cross(forward, right);

    var matrix = new Matrix4x4(
        right.X, right.Y, right.Z, 0f,
        up.X, up.Y, up.Z, 0f,
        forward.X, forward.Y, forward.Z, 0f,
        0f, 0f, 0f, 1f
    );

    return Quaternion.CreateFromRotationMatrix(matrix);
}


         
    }


