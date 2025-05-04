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
       : base(world.GetEntities().With<TerrainComponent>().With<TerrainStateMachineComponent>().AsSet(), false)
        {
            Logger.Yanik("Target").Information("Target System Created");
        }

        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (entities.IsEmpty)
            {
                Logger.Yanik("Item").Information("No active Entities in Item System");
                return;
            }

            foreach (var entity in entities)
            {
                if (!entity.IsAlive) continue;
                var stateMachine = entity.Get<TerrainStateMachineComponent>();
                var terrainComponent = entity.Get<TerrainComponent>();

                stateMachine.UpdateState(gameTime, terrainComponent);

                if (stateMachine.CurrentState == TerrainState.Destroyed)
                {
                    EntityFactory.DestroyTerrain(entity);
                }
            }

        }

    }
}