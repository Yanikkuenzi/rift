using System;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

using Rift.Components;

using Vector3 = System.Numerics.Vector3;

public class MovementUpdateSystem : AEntitySetSystem<GameTime>
{

    private Vector3 _itemOffset = Vector3.UnitY;
    private Vector3 _bombOffset = Vector3.UnitY;

    public MovementUpdateSystem(World world) : base(
        world.GetEntities()
        .With<MovementComponent>()
        .With<TransformComponent>()
        .AsSet()
        )
    {


    }

    protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        foreach (var entity in entities)
        {
            TransformComponent transform = entity.Get<TransformComponent>();

            if (entity.Has<TargetComponent>())
            {
                transform.Position += entity.Get<MovementComponent>().Velocity * deltaTime;
            }

            if (entity.Has<CharacterComponent>())
            {
                // Updating character position
                CharacterComponent characterComponent = entity.Get<CharacterComponent>();
                Entity? itemMaybe = characterComponent.Item;
                Entity? bombMaybe = characterComponent.Bomb;
                // Player does not carry an item
                if (itemMaybe.HasValue)
                {

                    Entity itemEntity = itemMaybe.Value;
                    TransformComponent itemTransform = itemEntity.Get<TransformComponent>();
                    itemTransform.Position = transform.Position + _itemOffset; // change this to place the item in front of the player

                }
                else if (bombMaybe.HasValue)
                {

                    Entity bombEntity = bombMaybe.Value;
                    TransformComponent bombTransform = bombEntity.Get<TransformComponent>();
                    bombTransform.Position = transform.Position + _bombOffset; // change this to place the item in front of the player

                }
            }
        }
    }
}