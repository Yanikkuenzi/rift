using System;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

using Quaternion = System.Numerics.Quaternion;
using Matrix = System.Numerics.Matrix4x4;

using Rift.Components;

using Vector3 = System.Numerics.Vector3;
using System.ComponentModel.DataAnnotations;
using Rift.Components.FiniteStateMachines;
using System.Numerics;
using Rift.Components.Render;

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
            MovementComponent movement = entity.Get<MovementComponent>();

            if (entity.Has<TargetComponent>())
            {
                transform.Position += entity.Get<MovementComponent>().Velocity * deltaTime;
            }

            if (entity.Has<CharacterComponent>())
            {
                CharacterComponent characterComponent = entity.Get<CharacterComponent>();

                if (transform.Position.Y < -1f) // Handle Character falling off the map, reset position manually
                {
                    entity.Disable<HaloComponent>();
                    PlayerFallingStateMachineComponent fallingstate = entity.Get<PlayerFallingStateMachineComponent>();
                    fallingstate.Fire(PlayerFallingTrigger.Fall);
                }

                // Updating character position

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
                    if (!bombEntity.Has<TransformComponent>())
                    {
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
            if (entity.Has<EffectComponent>())
            {
                var entityTransf = entity.Get<TransformComponent>();
                Quaternion rotationIncrement = Quaternion.CreateFromAxisAngle(Vector3.UnitY, 0.5f * deltaTime);
                entityTransf.Rotation = Quaternion.Multiply(entityTransf.Rotation, rotationIncrement);
            }
            if (entity.Has<StunnedIndicatorComponent>())
            {
                Logger.Maddie("Stunn Effect").Information("Hi i am updating the stun movement");

                var entityTransf = entity.Get<TransformComponent>();
                var stunnedIndicator = entity.Get<StunnedIndicatorComponent>();
                Quaternion rotationIncrement = Quaternion.CreateFromAxisAngle(Vector3.UnitY, 2f * deltaTime);
                entityTransf.Rotation = Quaternion.Multiply(entityTransf.Rotation, rotationIncrement);
                var parentPos = stunnedIndicator.ParentEntity.Get<TransformComponent>().Position;
                entityTransf.Position = new Vector3(parentPos.X, parentPos.Y + 2.0f, parentPos.Z);

            }
        }
    }


}