using System;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

using Rift.Components;

public class InputMovementUpdateSystem : AEntitySetSystem<GameTime>
{

    public InputMovementUpdateSystem(World world) : base(
        world.GetEntities()
        .With<MovementComponent>()
        .WithEither<KeyboardControllerComponent>()
        .Or<GamepadControllerComponent>()
        .AsSet()
        )
    {

    }

    protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
    {
        foreach (Entity entity in entities)
        {

            if (!entity.IsAlive) continue;
            MovementComponent movementComponent = entity.Get<MovementComponent>();

            // Commected out because dead code

            /*  if (entity.Has<KeyboardControllerComponent>()){
                 KeyboardControllerComponent keyboard = entity.Get<KeyboardControllerComponent>();
                 keyboard.UpdateDirection(movementComponent);
             }

             if (entity.Has<GamepadControllerComponent>()){
                 GamepadControllerComponent gamepad = entity.Get<GamepadControllerComponent>();
                 gamepad.UpdateDirection(movementComponent);
             } */

        }
    }
}