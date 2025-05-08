using System;
using System.Diagnostics;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

using Rift.Components;
using Rift.Components.FiniteStateMachines;

namespace Rift.UpdateSystem.Systems
{
    public class TargetSystem : AEntitySetSystem<GameTime>
    {


        public TargetSystem(World world)
       : base(world.GetEntities().With<TargetComponent>().AsSet(), false)
        {
            Logger.Yanik("Target").Information("Target System Created");
        }

        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {
        }
    }
}