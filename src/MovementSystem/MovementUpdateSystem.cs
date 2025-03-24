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
        Logger.Bruce("Movement").Error($"MovementUpdateSystem initialized");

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
                int bombId = _characterMapper.Get(entity).Bomb;
                // Player does not carry an item
                if (itemId != -1) {
                    TransformComponent itemTransform = _transformMapper.Get(itemId);
                    itemTransform.Position = transform.Position + Vector3.UnitY;
                    _transformMapper.Put(itemId, itemTransform);
                } else if (bombId != -1) {
                    TransformComponent bombTransform = _transformMapper.Get(bombId);
                    bombTransform.Position = transform.Position + Vector3.UnitY;
                    _transformMapper.Put(bombId, bombTransform);

                }

                
            }
        }
    }
}