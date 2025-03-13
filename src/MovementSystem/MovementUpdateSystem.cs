using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;

public class MovementUpdateSystem : EntityUpdateSystem
{
    private ComponentMapper<MovementComponent> _movementMapper;

    private ComponentMapper<TransformComponent> _transformMapper;


    public MovementUpdateSystem() : base(Aspect.All(typeof(TransformComponent), typeof(MovementComponent)))
    {
    }

    public override void Initialize(IComponentMapperService mapperService)
    {
        _transformMapper = mapperService.GetMapper<TransformComponent>();
        _movementMapper = mapperService.GetMapper<MovementComponent>();
    }

    public override void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        foreach (var entity in ActiveEntities){
            TransformComponent transform = _transformMapper.Get(entity);
            MovementComponent movement = _movementMapper.Get(entity);

            transform.Position += movement.Velocity * deltaTime;
        }
    }
}