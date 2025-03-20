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
using System.Diagnostics;
using System.Linq;
//Aimen
namespace Rift.UpdateSystem.Systems
{
    public class AreaSystem : EntityUpdateSystem
    {

        private ComponentMapper<AreaComponent> _areaMapper;
        private ComponentMapper<MapComponent> _mapMapper;
        private RenderInstanceComponent _itemsInstanceComponent;
        private RenderInstanceComponent _monkeyInstanceComponent;
        public RenderInstanceComponent _icoRenderInstanceComponent;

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

            float min = -2.0f;
            float max = 2.0f;

            for (int i = 0; i < ActiveEntities.Count; i++)
            {
                var entity = ActiveEntities[i];
                var map = _mapMapper.Get(entity);

                if (map == null)
                {
                    continue;
                }

                _itemsInstanceComponent = map._itemsInstanceComponent;
                _monkeyInstanceComponent = map._monkeyInstanceComponent;
                _icoRenderInstanceComponent = map._icoRenderInstanceComponent;
            }


            double currentTime = gameTime.TotalGameTime.TotalSeconds;

            if (currentTime - lastSpawnTime >= 2)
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

                if (area == null)
                {
                    continue;
                }


                if (area._area == Enums.Areas.Fire)
                {
                    float max = 0.0f;
                    float min = -2.0f;
                    SpawnItem(Enums.ItemTypes.Coal, min, max, area, random, 0.5f);
                    SpawnItem(Enums.ItemTypes.Iron, min, max, area, random, 0.5f);
                    SpawnItem(Enums.ItemTypes.CrystalWeak, min, max, area, random, 0.5f);
                }
                else if (area._area == Enums.Areas.Water)
                {

                }
                else if (area._area == Enums.Areas.Middle)
                {
                    float max = 2.0f;
                    float min = 0.0f;
                    SpawnItem(Enums.ItemTypes.Coal, min, max, area, random, 0.5f);
                    SpawnItem(Enums.ItemTypes.Iron, min, max, area, random, 0.5f);
                    SpawnItem(Enums.ItemTypes.CrystalWeak, min, max, area, random, 0.5f);

                }
            }
        }

        private void SpawnItem(Enums.ItemTypes itemType, float min, float max, AreaComponent area, Random random, float chance)
        {
            double spawnChance = random.NextDouble();
            if (spawnChance > chance)
            {
                return;
            }

            float x = random.NextFloat(-2.0f, 2.0f);
            float y = random.NextFloat(min, max);

            ItemStateMachineComponent itemFSM = new ItemStateMachineComponent();
            ItemComponent itemComponent = new ItemComponent(itemType);
            TransformComponent transformComponent1 = new TransformComponent(
                    new Vector3(x, 0.25f, y),
                    Matrix.Identity,
                    new Vector3(0.1f)
                );

            Entity newItem = area._world.CreateEntity();
            newItem.Attach(transformComponent1);
            newItem.Attach(itemComponent);
            newItem.Attach(itemFSM);

            switch (itemType)
            {
                case Enums.ItemTypes.Coal:
                    newItem.Attach(_itemsInstanceComponent);
                    break;
                case Enums.ItemTypes.Iron:
                    newItem.Attach(_monkeyInstanceComponent);
                    break;
                case Enums.ItemTypes.CrystalWeak:
                    newItem.Attach(_icoRenderInstanceComponent);
                    break;
                default:
                    break;
            }

            area._items.Append(itemComponent);
        }
    }
}