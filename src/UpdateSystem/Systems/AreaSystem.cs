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

            double spawnChance = random.NextDouble();
            if (spawnChance > GameConfig.Area.SpawnChance)
            {
                return;
            }

            Vector3 randomPosition = area._itemGrid.GetRandomFreePosition();

            var material = "Red";
            string meshKey = "cube"; 
            Vector3 scale = new Vector3(0.7f);

            switch (itemType)
            {
                case Enums.ItemTypes.Coal:
                    material = "Coal";
                    int rockIndex = random.Next(1, 6); 
                    
                    meshKey = $"rock{rockIndex}";
                    break;
                case Enums.ItemTypes.Iron:
                    meshKey = "metal";
                    material = "Metal";
                    
                    break;
                case Enums.ItemTypes.CrystalWeak:
                    material = "BlueCrystal";
                    int crystalIndex = random.Next(1, 7);
                    meshKey = $"crystal{crystalIndex}";
                    scale = new Vector3(scale.X * 2f, scale.Y * 2f, scale.Z * 2f);
                    break;
                case Enums.ItemTypes.CrystalStrong:
                    material = "RedCrystal";
                    int crystalIndex2 = random.Next(1, 7);
                    meshKey = $"crystal{crystalIndex2}";
                    scale = new Vector3(scale.X * 2.2f, scale.Y * 2.2f, scale.Z * 2.2f);
                    break;
                case Enums.ItemTypes.Diamond:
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

            TransformComponent itemTransformComponent = new TransformComponent(
            new Vector3(area._position_offest.X + randomPosition.X, area._position_offest.Y + randomPosition.Y, area._position_offest.Z + randomPosition.Z),
            Matrix.Identity,
            scale
            );
            RenderComponent renderComponent = new RenderComponent(meshKey, "MatBlinn");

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