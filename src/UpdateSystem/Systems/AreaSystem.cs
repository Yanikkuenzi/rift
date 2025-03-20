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
//Aimen
namespace Rift.UpdateSystem.Systems
{
    public class AreaSystem : EntityUpdateSystem
    {

        private ComponentMapper<AreaComponent> _areaMapper;
        private ComponentMapper<MapComponent> _mapMapper;
        private RenderInstanceComponent _itemsInstanceComponent;
        private RenderInstanceComponent _monkeyInstanceComponent;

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
            }

            if (gameTime.TotalGameTime.TotalSeconds % 10 == 0)
            {
                SpawnItems(min, max, random);
            }


        }

        private void SpawnItems(float min, float max, Random random)
        {

            for (int i = 0; i < ActiveEntities.Count; i++)
            {
                var entity = ActiveEntities[i];
                var area = _areaMapper.Get(entity);

                if (area == null)
                {
                    continue;
                }

                double spawnChance = random.NextDouble();
                if (spawnChance > 0.5)
                {
                    continue;
                }


                if (area._area == Enums.Areas.Fire)
                {
                    float x = random.NextFloat(min, max);
                    float y = random.NextFloat(min, max);
                    float z = random.NextFloat(min, max);

                    TransformComponent transformComponent1 = new TransformComponent(
                        new Vector3(x, y, z),
                        Matrix.Identity,
                        new Vector3(0.5f)
                    );

                    Entity newItem = area._world.CreateEntity();
                    newItem.Attach(transformComponent1);
                    newItem.Attach(_monkeyInstanceComponent);

                }
                else if (area._area == Enums.Areas.Water)
                {

                }
                else if (area._area == Enums.Areas.Middle)
                {
                    float x = random.NextFloat(min, max);
                    float y = random.NextFloat(min, max);
                    float z = random.NextFloat(min, max);

                    TransformComponent transformComponent1 = new TransformComponent(
                        new Vector3(x, y, z),
                        Matrix.Identity,
                        new Vector3(0.5f)
                    );

                    Entity newItem = area._world.CreateEntity();
                    newItem.Attach(transformComponent1);
                    newItem.Attach(_itemsInstanceComponent);
                }
            }
        }
    }
}