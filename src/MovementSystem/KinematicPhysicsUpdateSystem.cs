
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
using Rift.Config;
namespace Rift;
public class KinematicBodyPhysicsUpdateSystem : EntityUpdateSystem
{
    private ComponentMapper<TransformComponent> _transformMapper;
    private ComponentMapper<KinematicPhysicsComponent> _physicsMapper;

    public KinematicBodyPhysicsUpdateSystem()
        : base(Aspect.All(typeof(TransformComponent), typeof(MovementComponent), typeof(KinematicPhysicsComponent)))
    {
    }

    public override void Initialize(IComponentMapperService mapperService)
    {
        _transformMapper = mapperService.GetMapper<TransformComponent>();
        _physicsMapper = mapperService.GetMapper<KinematicPhysicsComponent>();
    }

    public override void Update(GameTime gameTime)
    {
    float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
    var physicsSimulation = PhysicsSimulation.Singleton;

    foreach (var entity in ActiveEntities)
    {

    
        var transform = _transformMapper.Get(entity);
        var physics = _physicsMapper.Get(entity);

        var bodyHandle = physics.Body.Handle;
        var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);
        physicsSimulation.PhysicsSim.Awakener.AwakenBody(bodyHandle);

        bodyReference.Pose.Position = transform.Position;

        }   
    }
}


