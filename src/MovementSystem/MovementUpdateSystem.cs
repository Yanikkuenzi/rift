using System;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

using Quaternion = System.Numerics.Quaternion;
using Matrix = System.Numerics.Matrix4x4;

using Rift.Components;

using Vector3 = System.Numerics.Vector3;

public class MovementUpdateSystem : AEntitySetSystem<GameTime>
{

    private float _itemOffset = .7f;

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
            if (!entity.IsAlive) continue;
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
                    // Place the carried item in the player's hands
                    itemTransform.Position = transform.Position +
                                                Vector3.UnitY +
                                                _itemOffset * transform.Forward;
                }
                else if (bombMaybe.HasValue)
                {
                    Entity bombEntity = bombMaybe.Value;
                    if (!bombEntity.Has<TransformComponent>()) {
                        bombMaybe = null;
                        continue;
                    }

                    TransformComponent bombTransform = bombEntity.Get<TransformComponent>();
                    // Place the carried bomb in the player's hands
                    bombTransform.Position = transform.Position +
                                                Vector3.UnitY +
                                                _itemOffset * transform.Forward;
                }
            }
            if (entity.Has<EffectComponent>()) {
                Logger.Maddie("Prettyness").Information("Updatingeffects");
    
                var entityTransf = entity.Get<TransformComponent>();
                Matrix rotationMatrix = Matrix.CreateRotationY(0.5f * deltaTime); // ortationspeed = 0.5f radians
                Matrix currentRotationMatrix = Matrix.CreateFromQuaternion(entityTransf.Rotation);
                Matrix combinedRotation = currentRotationMatrix*rotationMatrix;
                entityTransf.Rotation = Quaternion.CreateFromRotationMatrix(combinedRotation);
            }
        }
    }
}