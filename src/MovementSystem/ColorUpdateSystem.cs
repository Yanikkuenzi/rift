
using Microsoft.Xna.Framework.Input;
using BepuPhysics;
using MonoGame.Extended.ECS;
using Rift.Components;
using MonoGame.Extended.ECS.Systems;
using Microsoft.Xna.Framework;
using Vector3 = System.Numerics.Vector3;
using Rift.Components.Render;

namespace Rift;
public class ColorUpdateSystem : EntityUpdateSystem
{
    private ComponentMapper<TransformComponent> _transformMapper;
    private ComponentMapper<MovementComponent> _characterMapper;
    private ComponentMapper<PhysicsComponent> _physicsMapper;
    private ComponentMapper<RenderInstanceComponent> _renderInstanceMapper;
    private PhysicsSimulation _physicsSimulation;

    public ColorUpdateSystem(PhysicsSimulation physicsSimulation)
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
        _physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 0.5f);
    
        }
    }
}


