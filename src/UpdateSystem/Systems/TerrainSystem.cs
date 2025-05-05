using System;
using Microsoft.Xna.Framework;
using DefaultEcs;
using DefaultEcs.System;
using Rift.Components;
using Rift.Components.FiniteStateMachines;



namespace Rift.UpdateSystem.Systems
{
    public class TerrainSystem : AEntitySetSystem<GameTime>
    {
        public TerrainSystem(World world)
            : base(world.GetEntities().With<TerrainComponent>().With<TerrainStateMachineComponent>().AsSet())
        {
            Logger.Aimen("Terrain").Information("TerrainSystem created");
        }

        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (entities.IsEmpty)
            {
                Logger.Aimen("Terrain").Information("No active Entities in Terrain System");
                return;
            }

            foreach (var entity in entities)
            {
                if (!entity.IsAlive) continue;
                var stateMachine = entity.Get<TerrainStateMachineComponent>();
                var terrainComponent = entity.Get<TerrainComponent>();
                //terrainComponent.UpdateTerrain(dt, transform.Position);
                if (stateMachine.CurrentState == TerrainState.Destroyed)
                {
                    EntityFactory.DestroyTerrain(entity);
                    Logger.Aimen("Terrain").Information("Destroying terrain");

                    if (terrainComponent.TerrainType == Enums.Terrain.HasItem)
                    {
                        Logger.Aimen("Terrain").Information("WIP, creating item on destroyed terrain");
                    }
                }

            }
        }
    }
}