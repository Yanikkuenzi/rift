using System.Numerics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.Render;

public class NodeAnimationUpdateSystem : EntityUpdateSystem
{

    private ComponentMapper<TransformComponent> _transformMapper;

    private ComponentMapper<SceneComponent> _sceneMapper;
    private ComponentMapper<AnimationComponent> _animationMapper;

    public NodeAnimationUpdateSystem() : base(Aspect.All(typeof(TransformComponent), typeof(SceneComponent), typeof(AnimationComponent)))
    {
    }

    public override void Initialize(IComponentMapperService mapperService)
    {
        _transformMapper = mapperService.GetMapper<TransformComponent>();
        _sceneMapper = mapperService.GetMapper<SceneComponent>();
        _animationMapper = mapperService.GetMapper<AnimationComponent>();

    }

    public override void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        foreach (var entity in ActiveEntities){
           
            AnimationComponent animationComponent = _animationMapper.Get(entity);
            if (!animationComponent.IsPlaying){
                continue;
            }
            TransformComponent transform = _transformMapper.Get(entity);
            SceneComponent sceneComponent = _sceneMapper.Get(entity);

            // currently okay to use assetLoader but ideally we would have one instance of the Node animation per entity

            animationComponent.Update(deltaTime);
            sceneComponent.AnimationInstance.UpdateAnimation(animationComponent.CurrentTimeTicks);
            sceneComponent.AnimationInstance.UpdateWorldTransforms(Matrix4x4.Transpose(transform.WorldMatrix));
        }
    }

}