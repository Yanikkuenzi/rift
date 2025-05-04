using System;
using Microsoft.Xna.Framework;
using DefaultEcs;
using DefaultEcs.System;
using Rift.Components;



namespace Rift.UpdateSystem.Systems
{
    public class TerrainSystem : AEntitySetSystem<GameTime>
    {
        public TerrainSystem(World world)
            : base(world.GetEntities().With<TerrainComponent>().AsSet())
        {
            Logger.Aimen("Terrain").Information("TerrainSystem created");
        }

        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {
            // No update logic for terrain at the moment
        }
    }
}