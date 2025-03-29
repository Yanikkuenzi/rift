using MonoGame.Extended.ECS;
using Rift.DataStructures;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Rift.Components.Render;
using Rift.Config;
using System;
using Rift.Components.FiniteStateMachines;
using BepuPhysics.Collidables;
using Quaternion = System.Numerics.Quaternion;




namespace Rift.Components
{
    public class AreaComponent
    {

        private static AreaComponent _waterAreaiInstance;
        private static AreaComponent _fireAreaInstance;
        private static AreaComponent _middleAreaInstance;

        public static AreaComponent WaterAreaInstance
        {
            get
            {
                if (_waterAreaiInstance == null)
                {
                    throw new System.Exception("AreaComponent not Initialized");
                }
                return _waterAreaiInstance;
            }
        }

        public static AreaComponent FireAreaInstance
        {
            get
            {
                if (_fireAreaInstance == null)
                {
                    throw new System.Exception("AreaComponent not Initialized");
                }
                return _fireAreaInstance;
            }
        }

        public static AreaComponent MiddleAreaInstance
        {
            get
            {
                if (_middleAreaInstance == null)
                {
                    throw new System.Exception("AreaComponent not Initialized");
                }
                return _middleAreaInstance;
            }
        }


        public World _world;
        public Enums.Areas _area_type { get; private set; }
        public Vector3 _position_offest = new Vector3(0, 0, 0);
        public bool SpawnTriggered { get; set; } = true;
        public ItemGrid _itemGrid { get; private set; } = null;

        private PhysicsSimulation _physicsSimulation = PhysicsSimulation.Singleton;

        public static void Initialize(World world, bool spawnTriggered = true)
        {
            Vector3 waterAreaPositionOffset = new Vector3(0f, 2f, GameConfig.Area.MixedAreaLegnth + GameConfig.Area.TeamAreaLength + 2 * GameConfig.Map.RiverWidth);
            Vector3 fireAreaPositionOffset = new Vector3(0f, 2f, -GameConfig.Area.MixedAreaLegnth - GameConfig.Area.TeamAreaLength - 2 * GameConfig.Map.RiverWidth);
            Vector3 mixedAreaPositionOffset = new Vector3(0f, 2f, 0f);

            _waterAreaiInstance = new AreaComponent(Enums.Areas.Water, waterAreaPositionOffset, world, spawnTriggered);
            _fireAreaInstance = new AreaComponent(Enums.Areas.Fire, fireAreaPositionOffset, world, spawnTriggered);
            _middleAreaInstance = new AreaComponent(Enums.Areas.Middle, mixedAreaPositionOffset, world, spawnTriggered);

        }

        public AreaComponent(Enums.Areas area_type, Vector3 position_offest, World world, bool spawnTriggered = true)
        {
            _area_type = area_type;
            _position_offest = position_offest;
            _world = world;
            SpawnTriggered = spawnTriggered;
            _itemGrid = new ItemGrid(area_type);



        }

        public AreaComponent(Enums.Areas area_type, World world, bool spawnTriggered = true)
        {
            _area_type = area_type;
            _world = world;
            SpawnTriggered = spawnTriggered;
            _itemGrid = new ItemGrid(area_type);
        }

        private void CreateTerrain()
        {
            Vector3[] positions = _itemGrid.GenerateTerrain();

            RenderComponent terrainRenderComponent = new RenderComponent(
                            "cube",
                            "MatBlinn"
            );
            RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent(terrainRenderComponent, "Silver");

            for (int i = 0; i < positions.Length; i++)
            {
                Vector3 position = positions[i];
                TransformComponent terrainTransformComponent = new TransformComponent(
                            new Vector3(2 * position.X + _position_offest.X, 2 * position.Y + _position_offest.Y, 2 * position.Z + _position_offest.Z),
                            Matrix.Identity,
                            new Vector3(0.95f)
                );

                var entityTerrain = _world.CreateEntity();
                entityTerrain.Attach(terrainTransformComponent);
                entityTerrain.Attach(renderInstanceComponent);

                if (!_physicsSimulation.hasShape("terrainBox"))
                {
                    Box terrainBox = new Box(2 * terrainTransformComponent.Scale.X, 2 * terrainTransformComponent.Scale.Y, 2 * terrainTransformComponent.Scale.Z);
                    _physicsSimulation.AddShape("terrainBox", terrainBox);
                }

                _physicsSimulation.AddStaticEntity(entityTerrain, "terrainBox", new Vector3(terrainTransformComponent.Position.X, terrainTransformComponent.Position.Y, terrainTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
            }
        }
        private void CreatePlayers()
        {
            string material;
            string name1;
            string name2;
            Enums.Players player_1;
            Enums.Players player_2;

            switch (_area_type)
            {
                case Enums.Areas.Fire:
                    material = "Red";
                    player_1 = Enums.Players.Player1;
                    player_2 = Enums.Players.Player2;
                    name1 = "Fi'ya";
                    name2 = "Fi'yo";
                    break;
                case Enums.Areas.Water:
                    material = "Blue";
                    player_1 = Enums.Players.Player3;
                    player_2 = Enums.Players.Player4;
                    name1 = "Woo'a";
                    name2 = "Woo'o";
                    break;
                default:
                    throw new ArgumentOutOfRangeException("area_type", _area_type, null);
            }



            RenderComponent characterRenderComponent = new RenderComponent(
                            "cube",
                            "MatBlinn"
            );

            TransformComponent playerTransformComponent1 = new TransformComponent(
                        new Vector3(_position_offest.X + GameConfig.Area.TeamAreaWidth - 2f, _position_offest.Y + 4, _position_offest.Z + 2f),
                        Matrix.Identity,
                        new Vector3(0.5f)
            );

            TransformComponent playerTransformComponent2 = new TransformComponent(
                            new Vector3(_position_offest.X + GameConfig.Area.TeamAreaWidth - 2f, _position_offest.Y + 4, _position_offest.Z - 2f),
                            Matrix.Identity,
                            new Vector3(0.5f)
            );



            EntityFactory.CreateCharacterEntity(playerTransformComponent1.Position, Matrix.Identity, playerTransformComponent1.Scale, name1, player_1, material, characterRenderComponent, true);
            EntityFactory.CreateCharacterEntity(playerTransformComponent2.Position, Matrix.Identity, playerTransformComponent2.Scale, name2, player_2, material, characterRenderComponent, true);
        }
        private void CreateForges()
        {
            RenderComponent forgesRenderComponent = new RenderComponent(
                           "cube",
                           "MatBlinn"
           );

            // Create forge components
            ForgeComponent forgeComponent1 = new ForgeComponent(Enums.ForgeTypes.BasicForge);
            ForgeComponent forgeComponent2 = new ForgeComponent(Enums.ForgeTypes.BombForge);

            // Create forge fsm
            ForgeStateMachineComponent forgeFSM1 = new ForgeStateMachineComponent(Enums.ForgeTypes.BasicForge);
            ForgeStateMachineComponent forgeFSM2 = new ForgeStateMachineComponent(Enums.ForgeTypes.BombForge);

            var entityForge1 = _world.CreateEntity();
            var entityForge2 = _world.CreateEntity();

            var forge1Pos = _itemGrid.PlaceEntity(entityForge1, 0, 0).Item2;
            var forge2Pos = _itemGrid.PlaceEntity(entityForge2, 9, 9).Item2;

            TransformComponent transformComponentForge1 = new TransformComponent(
                            new Vector3(_position_offest.X - forge1Pos.X, _position_offest.Y + forge1Pos.Y, _position_offest.Z + forge1Pos.Z),
                            Matrix.Identity,
                            new Vector3(1f)
            );
            TransformComponent transformComponentForge2 = new TransformComponent(
                            new Vector3(_position_offest.X - forge2Pos.X, _position_offest.Y + forge2Pos.Y, _position_offest.Z - forge2Pos.Z),
                            Matrix.Identity,
                            new Vector3(1f)
            );

            RenderInstanceComponent renderForgeInstanceComponent1 = new RenderInstanceComponent(forgesRenderComponent, "Red");
            RenderInstanceComponent renderForgeInstanceComponent2 = new RenderInstanceComponent(forgesRenderComponent, "Blue");


            entityForge1.Attach(transformComponentForge1);
            entityForge1.Attach(renderForgeInstanceComponent1);
            entityForge1.Attach(forgeComponent1);
            entityForge1.Attach(forgeFSM1);

            entityForge2.Attach(transformComponentForge2);
            entityForge2.Attach(renderForgeInstanceComponent2);
            entityForge2.Attach(forgeComponent2);
            entityForge2.Attach(forgeFSM2);

            if (!_physicsSimulation.hasShape("forgeBox"))
            {
                Box forgeBox = new Box(2 * transformComponentForge1.Scale.X, 2 * transformComponentForge1.Scale.Y, 2 * transformComponentForge1.Scale.Z);
                _physicsSimulation.AddShape("forgeBox", forgeBox);

            }

            _physicsSimulation.AddStaticEntity(entityForge1, "forgeBox", new Vector3(transformComponentForge1.Position.X, transformComponentForge1.Position.Y, transformComponentForge1.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
            _physicsSimulation.AddStaticEntity(entityForge2, "forgeBox", new Vector3(transformComponentForge2.Position.X, transformComponentForge2.Position.Y, transformComponentForge2.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        }
        private void InitializeMiddleArea()
        {
            RenderComponent altarRenderComponent = new RenderComponent(
                                       "cube",
                                       "MatBlinn"
                       );

            TransformComponent transformComponentAltar = new TransformComponent(
                        new Vector3(_position_offest.X, _position_offest.Y, _position_offest.Z),
                        Matrix.Identity,
                        new Vector3(2f, 0.1f, 2f)
        );

            AltarComponent altarComponent = new AltarComponent();
            AltarStateMachineComponent altarFSM = new AltarStateMachineComponent();
            RenderInstanceComponent altarRenderInstanceComponent = new RenderInstanceComponent(altarRenderComponent, "Silver");

            var entityAltar = _world.CreateEntity();
            entityAltar.Attach(altarRenderInstanceComponent);
            entityAltar.Attach(transformComponentAltar);
            entityAltar.Attach(altarComponent);
            entityAltar.Attach(altarFSM);

            Box altarBox = new Box(0.5f * transformComponentAltar.Scale.X, 0.5f * transformComponentAltar.Scale.Y, 0.5f * transformComponentAltar.Scale.Z);
            _physicsSimulation.AddShape("altarBox", altarBox);

            _physicsSimulation.AddStaticEntity(entityAltar, "altarBox", new Vector3(transformComponentAltar.Position.X, transformComponentAltar.Position.Y, transformComponentAltar.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

        }

        public void InitializeArea()
        {
            if (_area_type == Enums.Areas.Middle)
            {
                InitializeMiddleArea();
                return;
            }

            CreatePlayers();
            CreateForges();
            CreateTerrain();
        }
    }
}