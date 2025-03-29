using System.Numerics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Rift.Components.FiniteStateMachines;
using Rift.Input;
using Rift.Components.Render;
using System;
using SharpDX;

using Rift.Config;
using BepuPhysics.Collidables;
using System.Diagnostics;
//Aimen
namespace Rift.UpdateSystem.Systems
{
    public class AreaSystem : EntityUpdateSystem
    {

        private ComponentMapper<AreaComponent> _areaMapper;

        private double lastSpawnTime = 0;

        public AreaSystem()
                    : base(Aspect.All(typeof(AreaComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _areaMapper = mapperService.GetMapper<AreaComponent>();
        }

        public override void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            Random random = new Random();

            double currentTime = gameTime.TotalGameTime.TotalSeconds;

            if (currentTime - lastSpawnTime >= GameConfig.Area.SpawnInterval)
            {
                SpawnItems(random);
                lastSpawnTime = currentTime;
            }
        }

        private void SpawnItems(Random random)
        {

            for (int i = 0; i < ActiveEntities.Count; i++)
            {
                var entity = ActiveEntities[i];
                var area = _areaMapper.Get(entity);

                if ((area == null) || (!area.SpawnTriggered))
                {
                    continue;
                }


                if (area._area_type == Enums.Areas.Fire)
                {
                    float max = -(GameConfig.Area.MixedAreaLegnth + GameConfig.Map.RiverWidth + GameConfig.Area.SpawnPadding);
                    float min = -GameConfig.Map.MapLength + GameConfig.Area.SpawnPadding;

                    SpawnItem(Enums.ItemTypes.Coal, min, max, area, random);
                    SpawnItem(Enums.ItemTypes.Iron, min, max, area, random);
                    SpawnItem(Enums.ItemTypes.CrystalWeak, min, max, area, random);
                }
                else if (area._area_type == Enums.Areas.Water)
                {
                    float max = GameConfig.Area.MixedAreaLegnth - GameConfig.Area.SpawnPadding;
                    float min = -GameConfig.Area.MixedAreaLegnth + GameConfig.Area.SpawnPadding;

                    SpawnItem(Enums.ItemTypes.CrystalStrong, min, max, area, random);
                    SpawnItem(Enums.ItemTypes.Diamond, min, max, area, random);
                }
                else if (area._area_type == Enums.Areas.Middle)
                {
                    float max = GameConfig.Map.MapLength - GameConfig.Area.SpawnPadding;
                    float min = GameConfig.Area.MixedAreaLegnth + GameConfig.Map.RiverWidth + GameConfig.Area.SpawnPadding;

                    SpawnItem(Enums.ItemTypes.Coal, min, max, area, random);
                    SpawnItem(Enums.ItemTypes.Iron, min, max, area, random);
                    SpawnItem(Enums.ItemTypes.CrystalWeak, min, max, area, random);

                }
            }
        }

        private void SpawnItem(Enums.ItemTypes itemType, float min, float max, AreaComponent area, Random random)
        {
            RenderComponent renderComponent = new RenderComponent("cube", "MatBlinn");

            double spawnChance = random.NextDouble();
            if (spawnChance > GameConfig.Area.SpawnChance)
            {
                return;
            }

            float x = random.NextFloat(-GameConfig.Map.MapWidth + GameConfig.Area.SpawnPadding, GameConfig.Map.MapWidth - GameConfig.Area.SpawnPadding);
            float y = random.NextFloat(min, max);

            TransformComponent itemTransformComponent = new TransformComponent(
                    new Vector3(x, 0.25f, y),
                    Matrix.Identity,
                    new Vector3(0.25f)
                );

            var material = "Red";

            switch (itemType)
            {
                case Enums.ItemTypes.Coal:
                    material = "Green";
                    break;
                case Enums.ItemTypes.Iron:
                    material = "Red";
                    break;
                case Enums.ItemTypes.CrystalWeak:
                    material = "Blue";
                    break;
                default:
                    break;
            }

            var physicsSimulation = PhysicsSimulation.Singleton;

            Box itemBox = new Box(2 * itemTransformComponent.Scale.X, 2 * itemTransformComponent.Scale.Y, 2 * itemTransformComponent.Scale.Z);
            physicsSimulation.AddShape("item", itemBox);

            EntityFactory.CreateItem(
            itemTransformComponent.Position,
            Matrix.Identity,
            itemTransformComponent.Scale,
            itemTransformComponent.Position,
            "item",
            material,
            Enums.ItemTypes.OrbSmall,
            renderComponent
            );
        }
    }
}