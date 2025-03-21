using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;

public class TransformUpdateSystem : EntityUpdateSystem
{

    private ComponentMapper<TransformComponent> _transformMapper;

    private ComponentMapper<MovementComponent> _movementMapper;

    public TransformUpdateSystem() : base(Aspect.All(typeof(TransformComponent), typeof(MovementComponent)))
    {
    }

    public override void Initialize(IComponentMapperService mapperService)
    {
        _transformMapper = mapperService.GetMapper<TransformComponent>();
        _movementMapper = mapperService.GetMapper<MovementComponent>();

    }

    public override void Update(GameTime gameTime)
    {
    

        foreach (var entity in ActiveEntities){
            TransformComponent transform = _transformMapper.Get(entity);
            transform.Update();
        }
    }

}