using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Rift.Components.Render;
using System;
using SharpDX;

using Rift.Config;
using BepuPhysics.Collidables;
using Rift.Components.FiniteStateMachines;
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


                if (area._area_type == Enums.Areas.Fire || area._area_type == Enums.Areas.Water)
                {
                    SpawnItem(Enums.ItemTypes.Coal, area, random);
                    SpawnItem(Enums.ItemTypes.Iron, area, random);
                    SpawnItem(Enums.ItemTypes.CrystalWeak, area, random);
                }
                else if (area._area_type == Enums.Areas.Middle)
                {
                    SpawnItem(Enums.ItemTypes.CrystalStrong, area, random);
                    SpawnItem(Enums.ItemTypes.Diamond, area, random);
                }

            }
        }

        private void SpawnItem(Enums.ItemTypes itemType, AreaComponent area, Random random)
        {
            RenderComponent renderComponent = new RenderComponent("cube", "MatBlinn");

            double spawnChance = random.NextDouble();
            if (spawnChance > GameConfig.Area.SpawnChance)
            {
                return;
            }

            Vector3 randomPosition = area._itemGrid.GetRandomFreePosition();

            TransformComponent itemTransformComponent = new TransformComponent(
                    new Vector3(area._position_offest.X + randomPosition.X, area._position_offest.Y + randomPosition.Y, area._position_offest.Z + randomPosition.Z),
                    Matrix.Identity,
                    new Vector3(0.25f)
                );

            var material = "Red";

            switch (itemType)
            {
                case Enums.ItemTypes.Coal:
                    material = "DarkGray";
                    break;
                case Enums.ItemTypes.Iron:
                    material = "Silver";
                    break;
                case Enums.ItemTypes.CrystalWeak:
                    material = "BluePlastic";
                    break;
                case Enums.ItemTypes.CrystalStrong:
                    material = "Red";
                    break;
                case Enums.ItemTypes.Diamond:
                    material = "Green";
                    break;
                default:
                    break;
            }

            var physicsSimulation = PhysicsSimulation.Singleton;

            Box itemBox = new Box(itemTransformComponent.Scale.X, itemTransformComponent.Scale.Y, itemTransformComponent.Scale.Z);
            physicsSimulation.AddShape("item", itemBox);

            EntityFactory.CreateItem(
            itemTransformComponent.Position,
            Matrix.Identity,
            itemTransformComponent.Scale,
            itemTransformComponent.Position,
            "item",
            material,
            itemType,
            renderComponent
            );
        }
    }
}