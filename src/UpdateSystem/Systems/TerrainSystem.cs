using System;
using Microsoft.Xna.Framework;
using DefaultEcs;
using DefaultEcs.System;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Rift.Components.Render;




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
            Random random = new Random();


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
                var transformComponent = entity.Get<TransformComponent>();
                //terrainComponent.UpdateTerrain(dt, transform.Position);
                if (stateMachine.CurrentState == TerrainState.Destroyed)
                {
                    //Logger.Aimen("Terrain").Information("Destroying terrain");
                    EntityFactory.DestroyTerrain(entity);

                    if (terrainComponent.TerrainType == Enums.Terrain.HasItem)
                    {

                        AreaComponent area = AreaComponent.GetAreaetAreaOfGlobalPosition(terrainComponent.Position);
                        var material = "RedCrystal";
                        var itemType = Enums.ItemTypes.CrystalStrong;

                        int crystalIndex2 = random.Next(1, 7);
                        var meshKey = $"crystal{crystalIndex2}";
                        RenderComponent renderComponent = new RenderComponent(meshKey, "MatBlinn");


                        Entity item = EntityFactory.CreateItem(
                        transformComponent.Position,
                            Matrix.Identity,
                            transformComponent.Scale,
                            transformComponent.Position,
                            "item",
                            material,
                            itemType,
                            renderComponent
                        );

                        (bool placed, _) = area._itemGrid.PlaceEntity(item, transformComponent.Position);

                        if (!placed)
                        {
                            Logger.Aimen("Item").Error($"Failed to place item {itemType} at {transformComponent.Position} in area {area._area_type}");
                            throw new Exception($"Failed to place item {itemType} at {transformComponent.Position} in area {area._area_type}");
                        }
                    }


                }

            }
        }
    }
}