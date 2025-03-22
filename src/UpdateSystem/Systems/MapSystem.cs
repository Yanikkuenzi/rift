using System.Numerics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Input;
// Aimen
namespace Rift.UpdateSystem.Systems
{
    public class MapSystem : EntityUpdateSystem
    {

        public MapSystem()
                    : base(Aspect.All(typeof(MapComponent)))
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