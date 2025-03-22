using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;

using Vector3 = System.Numerics.Vector3;

public class MovementUpdateSystem : EntityUpdateSystem
{
    private ComponentMapper<MovementComponent> _movementMapper;

    private ComponentMapper<TransformComponent> _transformMapper;
    private ComponentMapper<CharacterComponent> _characterMapper;


    public MovementUpdateSystem() : base(Aspect.All(typeof(TransformComponent), typeof(MovementComponent)))
    {
    }

    public override void Initialize(IComponentMapperService mapperService)
    {
        Console.WriteLine("MovementUpdateSystem initialized");
        _transformMapper = mapperService.GetMapper<TransformComponent>();
        _movementMapper = mapperService.GetMapper<MovementComponent>();
        _characterMapper = mapperService.GetMapper<CharacterComponent>();
    }

    public override void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        foreach (var entity in ActiveEntities){
            TransformComponent transform = _transformMapper.Get(entity);
            MovementComponent movement = _movementMapper.Get(entity);

            transform.Position += movement.Velocity * deltaTime;
            
            if (_characterMapper.Has(entity)) {
                // Updating character position
                int itemId = _characterMapper.Get(entity).Item;
                // Player does not carry an item
                if (itemId == -1) continue;

                // Console.WriteLine($"Updating transform of entity {entity}, which is a character carrying item {itemId}");
                TransformComponent itemTransform = _transformMapper.Get(itemId);
                itemTransform.Position = transform.Position + Vector3.UnitY;
                _transformMapper.Put(itemId, itemTransform);
            }
        }
    }
}