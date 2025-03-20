using System.Numerics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Input;
//Aimen
namespace Rift.UpdateSystem.Systems
{
    public class AreaSystem : EntityUpdateSystem
    {

        public AreaSystem(InputManager inputManager)
                    : base(Aspect.All(typeof(CharacterComponent), typeof(TransformComponent), typeof(PlayerStateMachineComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {

        }

        public override void Update(GameTime gameTime)
        {

        }
    }
}