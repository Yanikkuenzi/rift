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
        private ComponentMapper<AreaStateMachineComponent> _stateMachineMapper;

        private double lastSpawnTime = 0;

        public AreaSystem()
                    : base(Aspect.All(typeof(AreaComponent), typeof(AreaStateMachineComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _areaMapper = mapperService.GetMapper<AreaComponent>();
            _stateMachineMapper = mapperService.GetMapper<AreaStateMachineComponent>();
        }

        public override void Update(GameTime gameTime)
        {
            Logger.Yanik("Area").Information("AreaSystem Update");
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            Random random = new Random();

            double currentTime = gameTime.TotalGameTime.TotalSeconds;

            if (currentTime - lastSpawnTime >= GameConfig.Area.SpawnInterval)
            {
                SpawnItems(random);
                lastSpawnTime = currentTime;
            }

            foreach (var entity in ActiveEntities)
            {
                var area = _areaMapper.Get(entity);
                var stateMachine = _stateMachineMapper.Get(entity);
                if (area == null || stateMachine == null) continue;
                // Middle area can't be blocked, does not have associated river
                if(area._area_type == Enums.Areas.Middle) continue;
                if (!area.PhysicsHandle.HasValue) throw new Exception("Area does not have a physics handle");

                // Update the state machine for each area
                // to count down time until the area is unblocked
                stateMachine.UpdateState(gameTime);

                // Perform actions on state change
                if (stateMachine.CurrentState == stateMachine.LastState) continue;

                var physicsSimulation = PhysicsSimulation.Singleton;
                // Add or remove the collision layer based on the area type
                // The fire time is temporarily blocked from crossing the fire river
                // The water team is temporarily blocked from crossing the water river.
                CollisionLayerMask mask = area._area_type == Enums.Areas.Fire ? CollisionLayerMask.FireTeam : CollisionLayerMask.WaterTeam;
                switch(stateMachine.CurrentState)
                {
                    case AreaState.Accessible:
                        physicsSimulation.RemoveCollisionLayer(area.PhysicsHandle.Value, mask);
                        break;

                    case AreaState.Blocked:
                        physicsSimulation.AddCollisionLayer(area.PhysicsHandle.Value, mask);
                        break;
                }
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