using System;
using System.Numerics;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

using Rift.Components;
using Rift.Components.Render;

public class NodeAnimationUpdateSystem : AEntitySetSystem<GameTime>
{
    public NodeAnimationUpdateSystem(World world): base(
        world.GetEntities()
        .With<AnimationRuntimeComponent>()
        .With<TransformComponent>()
        .AsSet()
        ){
        
    }

    protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        foreach (Entity entity in entities){
            if (!entity.IsAlive) continue;
            TransformComponent transform = entity.Get<TransformComponent>();
            AnimationRuntimeComponent animationComponent = entity.Get<AnimationRuntimeComponent>();

            animationComponent.UpdateCurrentAnimationInstance(deltaTime, transform.WorldMatrix);
        }
    }

}