using Microsoft.Xna.Framework;
using DefaultEcs;
using DefaultEcs.System;
using Rift.Components;

using Rift.Components.FiniteStateMachines;
namespace Rift.UpdateSystem.Systems
{
    public class TargetSystem : AEntitySetSystem<GameTime>
    {


         public TargetSystem(World world)
        : base(world.GetEntities().With<TargetComponent>().With<TransformComponent>().AsSet(), false)
        {
            Logger.Yanik("Target").Information("Target System Created");
        }

        protected override void Update(GameTime gameTime, in Entity entities)
        {
        }
        
    }
}