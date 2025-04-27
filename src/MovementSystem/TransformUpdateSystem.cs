using System;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

using Rift.Components;

public class TransformUpdateSystem : AEntitySetSystem<GameTime>
{

    // private ComponentMapper<TransformComponent> _transformMapper;

    // private ComponentMapper<MovementComponent> _movementMapper;

    public TransformUpdateSystem(World world): base(
        world.GetEntities()
        .With<MovementComponent>()
        .With<TransformComponent>()
        .AsSet()
        ){
    }


    protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
    {
    

        foreach (var entity in entities){
            if (!entity.IsAlive) continue;
            TransformComponent transform = entity.Get<TransformComponent>();
            transform.Update();
        }
    }

}