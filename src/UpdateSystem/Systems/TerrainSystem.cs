using System;
using Microsoft.Xna.Framework;
using DefaultEcs;
using DefaultEcs.System;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Quaternion = System.Numerics.Quaternion;
using MathNet.Numerics.Distributions;

using Rift.Components.Render;
using Rift.RenderSystem.Buffers;
using Rift.Config;




namespace Rift.UpdateSystem.Systems
{
    public class TerrainSystem : AEntitySetSystem<GameTime>
    {

        private Categorical _itemSpawnDist;

        private readonly World _world;
        public TerrainSystem(World world)
            : base(world.GetEntities().With<TerrainComponent>().With<TerrainStateMachineComponent>().AsSet())
        {
            _world = world;
            Random random = new Random();
            _itemSpawnDist = new Categorical(Config.GameConfig.Item.ProbabilityTerrainItem, random);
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
                var statemachine = entity.Get<TerrainStateMachineComponent>();
                var terrainComponent = entity.Get<TerrainComponent>();
                var transformComponent = entity.Get<TransformComponent>();

                statemachine.UpdateState(gameTime, entity);
                //terrainComponent.UpdateTerrain(dt, transform.Position);

                if (stateMachine.CurrentState == TerrainState.Destroyed)
                {
                    //Logger.Aimen("Terrain").Information("Destroying terrain");
                    EntityFactory.DestroyTerrain(entity);

                    if (terrainComponent.TerrainType == Enums.Terrain.HasItem)
                    {
                        AreaComponent area = AreaComponent.GetAreaetAreaOfGlobalPosition(terrainComponent.Position);

                        int itemIndex = _itemSpawnDist.Sample();
                        var itemType = (Enums.ItemTypes)itemIndex;

                        Entity item = EntityFactory.CreateItem(
                        transformComponent.Position,
                            Matrix.Identity,
                            transformComponent.Scale,
                            transformComponent.Position,
                            "item",
                            "",
                            itemType,
                            null
                        );

                        (bool placed, _) = area._itemGrid.PlaceEntity(item, transformComponent.Position);

                        if (!placed)
                        {
                            Logger.Aimen("Item").Error($"Failed to place item {itemType} at {transformComponent.Position} in area {area._area_type}");
                            throw new Exception($"Failed to place item {itemType} at {transformComponent.Position} in area {area._area_type}");
                        }
                    }
                }

                if (stateMachine.convertToStatic)
                {
                    PhysicsSimulation physicsSimulation = PhysicsSimulation.Singleton;

                    if (entity.Has<DynamicPhysicsComponent>())
                    {
                        physicsSimulation.RemoveDynamicPhysicsEntity(entity);
                        entity.Remove<MovementComponent>();
                    }
                    transformComponent.Update(new Vector3(transformComponent.Position.X, 1.0f, transformComponent.Position.Z));
                    physicsSimulation.AddStaticEntity(entity, "terrainBox", new Vector3(transformComponent.Position.X, 1.0f, transformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

                    var camera = CameraBuffer.Singleton;
                    camera.ShakeCameraEffect(GameConfig.Bomb.CameraShakeIntensity, GameConfig.Bomb.CameraShakeDuration);

                    foreach (Entity playerEntity in _world.GetEntities()
                                         .With<PlayerStateMachineComponent>().AsEnumerable())
                    {
                        playerEntity.Get<VibrationStateMachineComponent>().Vibrate(0.3f);
                    }
                    stateMachine.convertToStatic = false;
                }

            }
        }
    }
}