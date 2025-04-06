using System.Numerics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.Render;

public class NodeAnimationUpdateSystem : EntityUpdateSystem
{

    private ComponentMapper<TransformComponent> _transformMapper;
    private ComponentMapper<AnimationRuntimeComponent> _animationMapper;

    public NodeAnimationUpdateSystem() : base(Aspect.All(typeof(TransformComponent), typeof(AnimationRuntimeComponent)))
    {
    }

    public override void Initialize(IComponentMapperService mapperService)
    {
        _transformMapper = mapperService.GetMapper<TransformComponent>();
        _animationMapper = mapperService.GetMapper<AnimationRuntimeComponent>();

    }

    public override void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        foreach (var entity in ActiveEntities){
           
            AnimationRuntimeComponent animationComponent = _animationMapper.Get(entity);
            TransformComponent transform = _transformMapper.Get(entity);

            animationComponent.UpdateCurrentAnimationInstance(deltaTime, transform.WorldMatrix);
        }
    }

}