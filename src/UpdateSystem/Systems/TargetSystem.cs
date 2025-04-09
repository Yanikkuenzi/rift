using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;

using Rift.Components.FiniteStateMachines;
namespace Rift.UpdateSystem.Systems
{
    public class TargetSystem : EntityUpdateSystem
    {

        private ComponentMapper<RiverStateMachineComponent> _stateMachineMapper;
        private ComponentMapper<RiverComponent> _riverMapper;

        public TargetSystem()
                    : base(Aspect.All(typeof(RiverComponent), typeof(RiverStateMachineComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _stateMachineMapper = mapperService.GetMapper<RiverStateMachineComponent>();
            _riverMapper = mapperService.GetMapper<RiverComponent>();
        }

        public override void Update(GameTime gameTime)
        {
            foreach (var entity in ActiveEntities)
            {
            }

        }
        
    }
}