using Microsoft.Xna.Framework;

using Rift.Components;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Rift.Components.Render;
using System;
using SharpDX;

using Rift.Config;
using BepuPhysics.Collidables;
using Rift.Components.FiniteStateMachines;
using DefaultEcs.System;
using DefaultEcs;
//Aimen
namespace Rift.UpdateSystem.Systems
{
    public class AreaSystem : AEntitySetSystem<GameTime>
    {
        private double lastSpawnTime = 0;

        private double lastRockSpawnTime = 0;

        public AreaSystem(World world)
                    : base(world.GetEntities().With<AreaComponent>().AsSet())
        {
        }

        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            Random random = new Random();

            double currentTime = gameTime.TotalGameTime.TotalSeconds;

            if (currentTime - lastSpawnTime >= GameConfig.Area.SpawnInterval)
            {
                SpawnItems(random, ref entities);
                lastSpawnTime = currentTime;
            }

            if (GameState.GetGameStateFSM().CurrentState == EGameState.Tutorial)
            {
                return;
            }

            if (currentTime - lastRockSpawnTime >= GameConfig.Area.RockSpawnInterval)
            {
                foreach (var entity in entities)
                {
                    if (!entity.IsAlive) continue;
                    var area = entity.Get<AreaComponent>();

                    if ((area == null) || (!area.SpawnTriggered))
                    {
                        continue;
                    }
                    if (GameConfig.Area.RockSpawnChance <= random.NextDouble())
                    {
                        continue;
                    }
                    SpawnRocks(area, random);
                }
                lastRockSpawnTime = currentTime;
            }

        }

        private void SpawnItems(Random random, ref readonly ReadOnlySpan<Entity> entities)
        {

            foreach (var entity in entities)
            {
                if (!entity.IsAlive) continue;
                var area = entity.Get<AreaComponent>();

                if ((area == null) || (!area.SpawnTriggered))
                {
                    continue;
                }



                SpawnItem(Enums.ItemTypes.Coal, area, random);
                SpawnItem(Enums.ItemTypes.Iron, area, random);
                SpawnItem(Enums.ItemTypes.CrystalWeak, area, random);
                if (area._area_type == Enums.Areas.Middle)
                {
                    SpawnItem(Enums.ItemTypes.CrystalStrong, area, random);
                    SpawnItem(Enums.ItemTypes.Diamond, area, random);
                }
            }
        }

        public void SpawnItem(Enums.ItemTypes itemType, AreaComponent area, Random random)
        {
            Vector3 randomPosition = area._itemGrid.GetRandomFreePosition();

            var material = "Red";
            string meshKey = "cube";
            Vector3 scale = new Vector3(0.7f);
            var itemSpawnChance = 0f;

            switch (itemType)
            {
                case Enums.ItemTypes.Coal:
                    itemSpawnChance = GameConfig.Item.Coal.SpawnChance;
                    material = "CharcoalGrey";
                    int rockIndex = random.Next(1, 6);

                    meshKey = $"rock{rockIndex}";
                    break;
                case Enums.ItemTypes.Iron:
                    itemSpawnChance = GameConfig.Item.Iron.SpawnChance;
                    meshKey = "metal";
                    material = "MediumGrey";

                    break;
                case Enums.ItemTypes.CrystalWeak:
                    itemSpawnChance = GameConfig.Item.CrystalWeak.SpawnChance;
                    material = "BlueCrystal";
                    int crystalIndex = random.Next(1, 7);
                    meshKey = $"crystal{crystalIndex}";
                    scale = new Vector3(scale.X * 2f, scale.Y * 2f, scale.Z * 2f);
                    break;
                case Enums.ItemTypes.CrystalStrong:
                    itemSpawnChance = GameConfig.Item.CrystalStrong.SpawnChance;
                    material = "RedCrystal";
                    int crystalIndex2 = random.Next(1, 7);
                    meshKey = $"crystal{crystalIndex2}";
                    scale = new Vector3(scale.X * 2.2f, scale.Y * 2.2f, scale.Z * 2.2f);
                    break;
                case Enums.ItemTypes.Diamond:
                    itemSpawnChance = GameConfig.Item.Diamond.SpawnChance;
                    material = "DiamondCrystal";
                    meshKey = "diamond";
                    break;
                case Enums.ItemTypes.OrbSmall:
                    meshKey = "orb1";
                    break;
                case Enums.ItemTypes.OrbLarge:
                    meshKey = "orb1";
                    scale = new Vector3(scale.X * 1.5f, scale.Y * 1.5f, scale.Z * 1.5f);
                    break;
                default:
                    break;
            }

            double spawnChance = random.NextDouble();
            if (itemSpawnChance <= spawnChance)
            {
                return;
            }

            TransformComponent itemTransformComponent = new TransformComponent(
            new Vector3(area._position_offset.X + randomPosition.X, area._position_offset.Y + randomPosition.Y, area._position_offset.Z + randomPosition.Z),
            Matrix.Identity,
            scale
            );
            RenderComponent renderComponent = new RenderComponent(meshKey, "MatBlinn");

            var physicsSimulation = PhysicsSimulation.Singleton;

            Box itemBox = new Box(itemTransformComponent.Scale.X, itemTransformComponent.Scale.Y, itemTransformComponent.Scale.Z);
            physicsSimulation.AddShape("item", itemBox);

            Entity item = EntityFactory.CreateItem(
            itemTransformComponent.Position,
            Matrix.Identity,
            itemTransformComponent.Scale,
            itemTransformComponent.Position,
            "item",
            material,
            itemType,
            renderComponent
            );

            (bool placed, _) = area._itemGrid.PlaceEntity(item, itemTransformComponent.Position);

            if (!placed)
            {
                Logger.Aimen("Item").Error($"Failed to place item {itemType} at {itemTransformComponent.Position} in area {area._area_type}");
                throw new Exception($"Failed to place item {itemType} at {itemTransformComponent.Position} in area {area._area_type}");
            }
        }

        public void SpawnRocks(AreaComponent area, Random random)
        {
            int maxAmount = GameConfig.Area.RockSpawnAmountMax;
            int minAmount = GameConfig.Area.RockSpawnAmountMin;
            if (area._area_type == Enums.Areas.Middle)
            {
                minAmount = minAmount / 2;
                maxAmount = maxAmount / 2;
            }

            Vector3[] positions = area._itemGrid.GenerateNewTerrain(minAmount, maxAmount);
            for (int i = 0; i < positions.Length; i++)
            {
                Vector3 position = positions[i];
                int rockIndex = random.Next(1, 7);
                string meshKey = $"bloc{rockIndex}";

                RenderComponent terrainRenderComponent = new RenderComponent(
                            meshKey,
                            "MatBlinn"
                );
                string[] materials = new string[] { "DarkGrey", "DarkGrey", "MediumGrey", "MediumGrey" };
                if (area._area_type == Enums.Areas.Fire) materials = [.. materials, "GiantsOrange"];
                else if (area._area_type == Enums.Areas.Water) materials = [.. materials, "VividBlue"];
                RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent(terrainRenderComponent, materials[random.Next(materials.Length)]);
                TransformComponent terrainTransformComponent = new TransformComponent(
                            new Vector3(position.X + area._position_offset.X, position.Y + area._position_offset.Y, position.Z + area._position_offset.Z),
                            Matrix.Identity,
                            new Vector3(0.50f, 2.5f, 0.50f)
                );

                EntityFactory.CreateTerrain(terrainTransformComponent.Position, Matrix.Identity,
                                                 terrainTransformComponent.Scale, terrainRenderComponent, renderInstanceComponent, false);

            }
        }

    }
}