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
        private ComponentMapper<MapComponent> _mapMapper;
        private RenderInstanceComponent _itemsInstanceComponent;
        private RenderInstanceComponent _coalInstanceComponent;
        public RenderInstanceComponent _ironRenderInstanceComponent;

        private double lastSpawnTime = 0;

        public AreaSystem()
                    : base(Aspect.One(typeof(AreaComponent), typeof(MapComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _areaMapper = mapperService.GetMapper<AreaComponent>();
            _mapMapper = mapperService.GetMapper<MapComponent>();
        }

        public override void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            Random random = new Random();

            for (int i = 0; i < ActiveEntities.Count; i++)
            {
                var entity = ActiveEntities[i];
                var map = _mapMapper.Get(entity);

                if (map == null)
                {
                    continue;
                }

                _itemsInstanceComponent = map._itemsInstanceComponent;
                _coalInstanceComponent = map._coalInstanceComponent;
                _ironRenderInstanceComponent = map._ironRenderInstanceComponent;
            }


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


                if (area._area == Enums.Areas.Fire)
                {
                    float max = -(GameConfig.Map.RIVERS + GameConfig.Map.RIVERWIDTH + GameConfig.Map.SPAWNPADDING);
                    float min = -GameConfig.Map.LENGTH + GameConfig.Map.SPAWNPADDING;

                    SpawnItem(Enums.ItemTypes.Coal, min, max, area, random);
                    SpawnItem(Enums.ItemTypes.Iron, min, max, area, random);
                    SpawnItem(Enums.ItemTypes.CrystalWeak, min, max, area, random);
                }
                else if (area._area == Enums.Areas.Water)
                {
                    float max = GameConfig.Map.RIVERS - GameConfig.Map.SPAWNPADDING;
                    float min = -GameConfig.Map.RIVERS + GameConfig.Map.SPAWNPADDING;

                    SpawnItem(Enums.ItemTypes.CrystalStrong, min, max, area, random);
                    SpawnItem(Enums.ItemTypes.Diamond, min, max, area, random);
                }
                else if (area._area == Enums.Areas.Middle)
                {
                    float max = GameConfig.Map.LENGTH - GameConfig.Map.SPAWNPADDING;
                    float min = GameConfig.Map.RIVERS + GameConfig.Map.RIVERWIDTH + GameConfig.Map.SPAWNPADDING;

                    SpawnItem(Enums.ItemTypes.Coal, min, max, area, random);
                    SpawnItem(Enums.ItemTypes.Iron, min, max, area, random);
                    SpawnItem(Enums.ItemTypes.CrystalWeak, min, max, area, random);

                }
            }
        }

        private void SpawnItem(Enums.ItemTypes itemType, float min, float max, AreaComponent area, Random random)
        {
            double spawnChance = random.NextDouble();
            if (spawnChance > GameConfig.Area.SpawnChance)
            {
                return;
            }

            float x = random.NextFloat(-GameConfig.Map.WIDTH + GameConfig.Map.SPAWNPADDING, GameConfig.Map.WIDTH - GameConfig.Map.SPAWNPADDING);
            float y = random.NextFloat(min, max);

            ItemStateMachineComponent itemFSM = new ItemStateMachineComponent();
            ItemComponent itemComponent = new ItemComponent(itemType, area._physicsSimulation);
            TransformComponent itemTransformComponent = new TransformComponent(
                    new Vector3(x, 0.25f, y),
                    Matrix.Identity,
                    new Vector3(0.25f)
                );
            MovementComponent itemMovementComponent = new MovementComponent(0f);


            Entity newItem = area._world.CreateEntity();
            newItem.Attach(itemTransformComponent);
            newItem.Attach(itemComponent);
            newItem.Attach(itemFSM);
            newItem.Attach(itemMovementComponent);

            switch (itemType)
            {
                case Enums.ItemTypes.Coal:
                    newItem.Attach(_coalInstanceComponent);
                    break;
                case Enums.ItemTypes.Iron:
                    newItem.Attach(_ironRenderInstanceComponent);
                    break;
                case Enums.ItemTypes.CrystalWeak:
                    newItem.Attach(_itemsInstanceComponent);
                    break;
                default:
                    break;
            }

            string itemId = "item_" + newItem.Id;

            Box itemBox = new Box(2 * itemTransformComponent.Scale.X, 2 * itemTransformComponent.Scale.Y, 2 * itemTransformComponent.Scale.Z);

            area._physicsSimulation.AddShape(itemId, itemBox);
            area._physicsSimulation.AddKinematicEntity(newItem, itemId, new Vector3(itemTransformComponent.Position.X, itemTransformComponent.Position.Y, itemTransformComponent.Position.Z), CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);
        }
    }
}