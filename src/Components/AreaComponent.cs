using Rift.DataStructures;
using Vector3 = System.Numerics.Vector3;
using Vector2 = System.Numerics.Vector2;
using Matrix = System.Numerics.Matrix4x4;
using Rift.Components.Render;
using Rift.Config;
using System;
using Rift.Components.FiniteStateMachines;
using BepuPhysics.Collidables;
using Quaternion = System.Numerics.Quaternion;
using Rift.Enums;
using BepuPhysics;
using Assimp;
using DefaultEcs;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Rift.UpdateSystem.Systems;




namespace Rift.Components
{
    public class AreaComponent
    {

        private static AreaComponent _waterAreaInstance;
        private static AreaComponent _fireAreaInstance;
        private static AreaComponent _middleAreaInstance;

        public static AreaComponent WaterAreaInstance
        {
            get
            {
                if (_waterAreaInstance == null)
                {
                    throw new System.Exception("AreaComponent not Initialized");
                }
                return _waterAreaInstance;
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
            RenderComponent renderComponent = new RenderComponent("cube", "MatBlinn");

            RenderInstanceComponent middleRenderInstanceComponent = new RenderInstanceComponent(renderComponent, "Black");
            RenderInstanceComponent waterRenderInstanceComponent = new RenderInstanceComponent(renderComponent, "Black");
            RenderInstanceComponent fireRenderInstanceComponent = new RenderInstanceComponent(renderComponent, "Black");

            var mapRenderKey = new RenderKeyComponent();
            mapRenderKey.renderComponent = renderComponent;

            Vector3 waterAreaPositionOffset = new Vector3(0f, 1f, GameConfig.Area.MiddleAreaWidth / 2 + GameConfig.Area.TeamAreaWidth / 2 + GameConfig.Map.RiverWidth);
            Vector3 fireAreaPositionOffset = new Vector3(0f, 1f, -GameConfig.Area.MiddleAreaWidth / 2 - GameConfig.Area.TeamAreaWidth / 2 - GameConfig.Map.RiverWidth);
            Vector3 mixedAreaPositionOffset = new Vector3(0f, 1f, 0f);

            _waterAreaInstance = new AreaComponent(Enums.Areas.Water, waterAreaPositionOffset, world, spawnTriggered);
            _fireAreaInstance = new AreaComponent(Enums.Areas.Fire, fireAreaPositionOffset, world, spawnTriggered);
            _middleAreaInstance = new AreaComponent(Enums.Areas.Middle, mixedAreaPositionOffset, world, spawnTriggered);

            TransformComponent fireAreaTransformComponent = new TransformComponent(
                          new Vector3(fireAreaPositionOffset.X, fireAreaPositionOffset.Y - 1, fireAreaPositionOffset.Z),
                          Matrix.Identity,
                          new Vector3(GameConfig.Area.TeamAreaDepth / 2, 1f, GameConfig.Area.TeamAreaWidth / 2)
                          //new Vector3(1f)
            );

            TransformComponent waterAreaTransformComponent = new TransformComponent(
                            new Vector3(waterAreaPositionOffset.X, waterAreaPositionOffset.Y - 1, waterAreaPositionOffset.Z),
                            Matrix.Identity,
                            new Vector3(GameConfig.Area.TeamAreaDepth / 2, 1f, GameConfig.Area.TeamAreaWidth / 2)
                            //new Vector3(1f)
            );

            TransformComponent mixedAreaTransformComponent = new TransformComponent(
                            new Vector3(mixedAreaPositionOffset.X, mixedAreaPositionOffset.Y - 1, mixedAreaPositionOffset.Z),
                            Matrix.Identity,
                            //new Vector3(1f)
                            new Vector3(GameConfig.Area.MiddleAreaDepth / 2, 1f, GameConfig.Area.MiddleAreaWidth / 2)
            );

            var fire = world.CreateEntity();
            fire.Set(FireAreaInstance);
            fire.Set(fireRenderInstanceComponent);
            fire.Set(fireAreaTransformComponent);
            fire.Set(mapRenderKey);

            var water = world.CreateEntity();
            water.Set(WaterAreaInstance);
           water.Set(waterRenderInstanceComponent);
            water.Set(waterAreaTransformComponent);
            water.Set(mapRenderKey);

            var middle = world.CreateEntity();
            middle.Set(MiddleAreaInstance);
            middle.Set(middleRenderInstanceComponent);
            middle.Set(mixedAreaTransformComponent);
            middle.Set(mapRenderKey);
        }

        public static AreaComponent GetAreaetAreaOfGlobalPosition(Vector3 position)
        {

            if (position.Z > GameConfig.Area.MiddleAreaWidth / 2 + GameConfig.Map.RiverWidth)
            {
                return WaterAreaInstance;
            }
            else if (position.Z < -GameConfig.Area.MiddleAreaWidth / 2 - GameConfig.Map.RiverWidth)
            {
                return FireAreaInstance;
            }
            else
            {
                return MiddleAreaInstance;
            }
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

            Random random = new Random();
            for (int i = 0; i < positions.Length; i++)
            {
                int rockIndex = random.Next(1, 7);
                string meshKey = $"bloc{rockIndex}";

                RenderComponent terrainRenderComponent = new RenderComponent(
                            meshKey,
                            "MatBlinn"
                );
                string[] materials = new string[] { "LightGrey", "LightGrey", "MediumGrey", "MediumGrey"};
                if (_area_type == Areas.Fire) materials = [.. materials, "GiantsOrange"];
                else if (_area_type == Areas.Water) materials = [.. materials, "VividBlue"];
                RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent(terrainRenderComponent, materials[random.Next(materials.Length)]);
                Vector3 position = positions[i];
                TransformComponent terrainTransformComponent = new TransformComponent(
                            new Vector3(position.X + _position_offest.X, position.Y + _position_offest.Y, position.Z + _position_offest.Z),
                            Matrix.Identity,
                            new Vector3(0.7f, 2.5f, 0.7f)
                );

                var entityTerrain = _world.CreateEntity();
                entityTerrain.Set(terrainTransformComponent);
                entityTerrain.Set(renderInstanceComponent);

                var renderKey = new RenderKeyComponent();
                renderKey.renderComponent = terrainRenderComponent;
                entityTerrain.Set(renderKey);

                if (!_physicsSimulation.hasShape("terrainBox"))
                {
                    Box terrainBox = new Box(terrainTransformComponent.Scale.X, terrainTransformComponent.Scale.Y, terrainTransformComponent.Scale.Z);
                    _physicsSimulation.AddShape("terrainBox", terrainBox);
                }

                _physicsSimulation.AddStaticEntity(entityTerrain, "terrainBox", new Vector3(terrainTransformComponent.Position.X, terrainTransformComponent.Position.Y, terrainTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
            }
        }
        /* private void CreatePlayers()
        {
            string material;
            string name1;
            string name2;
            Enums.Players player_1;
            Enums.Players player_2;
            Teams team;

            switch (_area_type)
            {
                case Enums.Areas.Fire:
                    material = "Red";
                    player_1 = Enums.Players.Player1;
                    player_2 = Enums.Players.Player2;
                    team = Teams.FireTeam;
                    name1 = "Fi'ya";
                    name2 = "Fi'yo";
                    break;
                case Enums.Areas.Water:
                    material = "Blue";
                    player_1 = Enums.Players.Player3;
                    player_2 = Enums.Players.Player4;
                    team = Teams.WaterTeam;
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

            var player1Pos = _itemGrid.GetCoordinates(20, 13);
            var player2Pos = _itemGrid.GetCoordinates(20, 17);

            TransformComponent playerTransformComponent1 = new TransformComponent(
                        new Vector3(_position_offest.X + player1Pos.X, _position_offest.Y + player1Pos.Y + 4, _position_offest.Z + player1Pos.Z),
                        Matrix.Identity,
                        new Vector3(0.75f)
            );

            TransformComponent playerTransformComponent2 = new TransformComponent(
                        new Vector3(_position_offest.X + player2Pos.X, _position_offest.Y + player2Pos.Y + 4, _position_offest.Z + player2Pos.Z),
                        Matrix.Identity,
                        new Vector3(0.75f)
            );

            EntityFactory.CreateCharacterEntity(playerTransformComponent1.Position, Matrix.Identity,
                                                playerTransformComponent1.Scale, name1, player_1, material,
                                                characterRenderComponent, team, true);
            EntityFactory.CreateCharacterEntity(playerTransformComponent2.Position, Matrix.Identity,
                                                playerTransformComponent2.Scale, name2, player_2, material,
                                                characterRenderComponent, team, _area_type == Enums.Areas.Fire);
        } */

        private void CreatePlayers()
        {
            string material;
            string name1 = "";
            string name2 = "";
            Teams team;

            switch (_area_type)
            {
                case Enums.Areas.Fire:
                    material = "Red";
                    team = Teams.FireTeam;
                    name1 = "Fi'ya";
                    name2 = "Fi'yo";
                    break;
                case Enums.Areas.Water:
                    material = "Blue";
                    team = Teams.WaterTeam;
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

            var player1Pos = _itemGrid.GetCoordinates(20, 13);
            var player2Pos = _itemGrid.GetCoordinates(20, 17);

            TransformComponent playerTransformComponent1 = new TransformComponent(
                new Vector3(_position_offest.X + player1Pos.X, _position_offest.Y + player1Pos.Y + 4, _position_offest.Z + player1Pos.Z),
                Matrix.Identity,
                new Vector3(0.75f)
            );

            TransformComponent playerTransformComponent2 = new TransformComponent(
                new Vector3(_position_offest.X + player2Pos.X, _position_offest.Y + player2Pos.Y + 4, _position_offest.Z + player2Pos.Z),
                Matrix.Identity,
                new Vector3(0.75f)
            );

            var characters = PlayerServices.Singleton.GetCharactersInTeam(team);

            if (characters.Count >= 1)
            {
                EntityFactory.CreateCharacterEntity(
                    playerTransformComponent1.Position, 
                    Matrix.Identity,
                    playerTransformComponent1.Scale, 
                    name1, 
                    characters[0].Player, 
                    material,
                    characterRenderComponent,
                    characters[0],
                    team, 
                    true
                );
            }

            if (characters.Count >= 2)
            {
                EntityFactory.CreateCharacterEntity(
                    playerTransformComponent2.Position, 
                    Matrix.Identity,
                    playerTransformComponent2.Scale, 
                    name2, 
                    characters[1].Player, 
                    material,
                    characterRenderComponent, 
                    characters[1],
                    team, 
                    _area_type == Enums.Areas.Fire
                );
            }
}

        private void CreateForges()
        {
            RenderComponent OrbForgesRenderComponent = new RenderComponent(
                           "orb_forge",
                           "MatBlinn"
           );
            RenderComponent BombForgesRenderComponent = new RenderComponent(
                           "bomb_forge",
                           "MatBlinn"
           );

            // Create forge fsm
            ForgeStateMachineComponent forgeFSM1 = new ForgeStateMachineComponent(Enums.ForgeTypes.BasicForge);
            ForgeStateMachineComponent forgeFSM2 = new ForgeStateMachineComponent(Enums.ForgeTypes.BombForge);

            var entityForge1 = _world.CreateEntity();
            var entityForge2 = _world.CreateEntity();
            var forge1Pos = Vector3.Zero;
            var forge2Pos = Vector3.Zero;
            
            if (_area_type == Areas.Water) {
                forge1Pos = _itemGrid.PlaceEntity(entityForge1, 0, (int)(GameConfig.Area.TeamAreaWidth*0.77)).Item2;
                forge2Pos = _itemGrid.PlaceEntity(entityForge2, 0, (int)(GameConfig.Area.TeamAreaWidth*0.23)).Item2;
                
            } else if (_area_type == Areas.Fire) {
                
                forge1Pos = _itemGrid.PlaceEntity(entityForge1, 0, (int)(GameConfig.Area.TeamAreaWidth*0.23)).Item2;
                forge2Pos = _itemGrid.PlaceEntity(entityForge2, 0, (int)(GameConfig.Area.TeamAreaWidth*0.77)).Item2;

            }

            TransformComponent transformComponentForge1 = new TransformComponent(
                            new Vector3(_position_offest.X + forge1Pos.X, _position_offest.Y + forge1Pos.Y, _position_offest.Z + forge1Pos.Z),
                            Matrix.Identity,
                            new Vector3(1.5f)
            );
            TransformComponent transformComponentForge2 = new TransformComponent(
                            new Vector3(_position_offest.X + forge2Pos.X, _position_offest.Y + forge2Pos.Y, _position_offest.Z + forge2Pos.Z),
                            Matrix.Identity,
                            new Vector3(1.5f)
            );

            // Create forge components
            Teams team = _area_type == Areas.Fire ? Teams.FireTeam : Teams.WaterTeam;
            ForgeComponent forgeComponent1 = new ForgeComponent(Enums.ForgeTypes.BasicForge, team);
            ForgeComponent forgeComponent2 = new ForgeComponent(Enums.ForgeTypes.BombForge, team);

            // Create particle systems to visualize that the forge has coal
            Entity ps1 = EntityFactory.CreateParticleSystem(transformComponentForge1.Position + 4*Vector3.UnitY /* pos */, 
                                                            Vector3.UnitY /* direction */, 1f /* speed */, 50f /* spawnRate */,
                                                            2f /* particleLifetime */, .1f /* scale */, Single.MaxValue /* systemLifetime */,
                                                            1f /* speedSpread */, MathF.PI / 2 - 0.01f /* directionSpread */,
                                                            1f /* particleLifetimeSpread */, .045f /* scaleSpread */,
                                                            _area_type == Areas.Fire ? "RedFire" : "BlueFire" /* material */,
                                                            false /* affectedByGravity */);

            Entity ps2 = EntityFactory.CreateParticleSystem(transformComponentForge2.Position + 4*Vector3.UnitY /* pos */, 
                                                            Vector3.UnitY /* direction */, 1f /* speed */, 50f /* spawnRate */,
                                                            2f /* particleLifetime */, .1f /* scale */, Single.MaxValue /* systemLifetime */,
                                                            1f /* speedSpread */, MathF.PI / 2 - 0.01f /* directionSpread */,
                                                            1f /* particleLifetimeSpread */, .045f /* scaleSpread */,
                                                            _area_type == Areas.Fire ? "RedFire" : "BlueFire" /* material */,
                                                            false /* affectedByGravity */);

            // Deactivate them to start with, should only be active when coal is in the forge
            ps1.Get<ParticleSystemStateMachineComponent>().Fire(ParticleSystemTrigger.Deactivate);
            ps2.Get<ParticleSystemStateMachineComponent>().Fire(ParticleSystemTrigger.Deactivate);

            forgeComponent1.ParticleSystem = ps1;
            forgeComponent2.ParticleSystem = ps2;


            RenderInstanceComponent renderForgeInstanceComponent1 = new RenderInstanceComponent(OrbForgesRenderComponent, "ForgeBase");
            RenderInstanceComponent renderForgeInstanceComponent2 = new RenderInstanceComponent(OrbForgesRenderComponent, "ForgeBase");

            var renderKey = new RenderKeyComponent();
            renderKey.renderComponent = OrbForgesRenderComponent;
            entityForge1.Set(renderKey);
            entityForge2.Set(renderKey);

            List<StatusBar> statusBarsForge1;
            List<StatusBar> statusBarsForge2;

            if (_area_type == Areas.Fire)
            {
                statusBarsForge1 = new List<StatusBar> {
                new StatusBar(new Vector3(3.5f, 5f, 0), 0.5f, "StatusBar", new Vector2(0, 0), false, MathF.PI * 0.5f),
                new StatusBar(new Vector3(-1.5f, 5f, 0), 0.5f, "StatusBar", new Vector2(0, 0), false, MathF.PI * 0.5f),
                new StatusBar(new Vector3(0, 8.5f, 0), 2.5f, "SpeechBubbleStatusBar", new Vector2(0, 0), true),
                new StatusBar(new Vector3(-2, 14.8f, 8), 1.0f, "OreStatusBar", new Vector2(0, 0), true), // left
                new StatusBar(new Vector3(0, 14.8f, 8), 1.0f, "OreStatusBar", new Vector2(0, 0), true), // middle
                new StatusBar(new Vector3(2, 14.8f, 8), 1.0f, "OreStatusBar", new Vector2(0, 0), true) // right
                };

                statusBarsForge2 = new List<StatusBar> {
                new StatusBar(new Vector3(3.5f, 5f, 0), 0.5f, "StatusBar", new Vector2(0, 0), false, MathF.PI * 0.5f),
                new StatusBar(new Vector3(-1.5f, 5f, 0), 0.5f, "StatusBar", new Vector2(0, 0), false, MathF.PI * 0.5f),
                new StatusBar(new Vector3(0, 8.5f, 0), 2.5f, "SpeechBubbleStatusBar", new Vector2(0, 0), true),
                new StatusBar(new Vector3(-2, 14.1f, 8), 1.0f, "OreStatusBar", new Vector2(0, 0), true), // left
                new StatusBar(new Vector3(0, 14.1f, 8), 1.0f, "OreStatusBar", new Vector2(0, 0), true), // middle
                new StatusBar(new Vector3(2, 14.1f, 8), 1.0f, "OreStatusBar", new Vector2(0, 0), true) // right
                };
            }
            else
            {
                statusBarsForge1 = new List<StatusBar> {
                new StatusBar(new Vector3(3.5f, 5f, 0), 0.5f, "StatusBar", new Vector2(0, 0), false, MathF.PI * 0.5f),
                new StatusBar(new Vector3(-1.5f, 5f, 0), 0.5f, "StatusBar", new Vector2(0, 0), false, MathF.PI * 0.5f),
                new StatusBar(new Vector3(0, 8.5f, 0), 2.5f, "SpeechBubbleStatusBar", new Vector2(0, 0), true),
                new StatusBar(new Vector3(2, 14.8f, 8), 1.0f, "OreStatusBar", new Vector2(0, 0), true),
                new StatusBar(new Vector3(0, 14.8f, 8), 1.0f, "OreStatusBar", new Vector2(0, 0), true),
                new StatusBar(new Vector3(-2, 14.8f, 8), 1.0f, "OreStatusBar", new Vector2(0, 0), true)
                };

                statusBarsForge2 = new List<StatusBar> {
                new StatusBar(new Vector3(3.5f, 5f, 0), 0.5f, "StatusBar", new Vector2(0, 0), false, MathF.PI * 0.5f),
                new StatusBar(new Vector3(-1.5f, 5f, 0), 0.5f, "StatusBar", new Vector2(0, 0), false, MathF.PI * 0.5f),
                new StatusBar(new Vector3(0, 8.5f, 0), 2.5f, "SpeechBubbleStatusBar", new Vector2(0, 0), true),
                new StatusBar(new Vector3(2, 14.1f, 8), 1.0f, "OreStatusBar", new Vector2(0, 0), true),
                new StatusBar(new Vector3(0, 14.1f, 8), 1.0f, "OreStatusBar", new Vector2(0, 0), true),
                new StatusBar(new Vector3(-2, 14.1f, 8), 1.0f, "OreStatusBar", new Vector2(0, 0), true)
                };
            }

            var statusBarComponentForge1 = new StatusBarComponent(statusBarsForge1);
            var statusBarComponentForge2 = new StatusBarComponent(statusBarsForge2);

            entityForge1.Set(transformComponentForge1);
            entityForge1.Set(renderForgeInstanceComponent1);
            entityForge1.Set(forgeComponent1);
            entityForge1.Set(forgeFSM1);
            entityForge1.Set(statusBarComponentForge1);

            entityForge2.Set(transformComponentForge2);
            entityForge2.Set(renderForgeInstanceComponent2);
            entityForge2.Set(forgeComponent2);
            entityForge2.Set(forgeFSM2);
            entityForge2.Set(statusBarComponentForge2);
            if (!_physicsSimulation.hasShape("forgeBox"))
            {
                Box forgeBox = new Box(transformComponentForge1.Scale.X, transformComponentForge1.Scale.Y, transformComponentForge1.Scale.Z);
                _physicsSimulation.AddShape("forgeBox", forgeBox);

            }

            _physicsSimulation.AddStaticEntity(entityForge1, "forgeBox", new Vector3(transformComponentForge1.Position.X, transformComponentForge1.Position.Y, transformComponentForge1.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Forge);
            _physicsSimulation.AddStaticEntity(entityForge2, "forgeBox", new Vector3(transformComponentForge2.Position.X, transformComponentForge2.Position.Y, transformComponentForge2.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Forge);


            // Create orb above second forge

            var entityOrb = _world.CreateEntity();

            TransformComponent transformComponentOrb = new TransformComponent(
                    new Vector3(transformComponentForge1.Position.X, transformComponentForge1.Position.Y + 6.0f, transformComponentForge1.Position.Z),
                    Matrix.Identity,
                    new Vector3(0.7f)
            );
            //TODO : add bomb and orb meshes
            RenderComponent orbRenderComponent = new RenderComponent("orb1", "MatBlinn");
            RenderInstanceComponent renderOrbInstanceComponent = new RenderInstanceComponent(orbRenderComponent, "GreenGlow");
            entityOrb.Set(transformComponentOrb);
            entityOrb.Set(renderOrbInstanceComponent);

            var renderKey2 = new RenderKeyComponent();
            renderKey2.renderComponent = orbRenderComponent;
            entityOrb.Set(renderKey2);

            // Create bomb above second forge
            var entityBomb = _world.CreateEntity();
            TransformComponent transformComponentBomb = new TransformComponent(
                    new Vector3(transformComponentForge2.Position.X, transformComponentForge2.Position.Y + 6.0f, transformComponentForge2.Position.Z),
                    Matrix.Identity,
                    new Vector3(1f)
            );
            RenderComponent bombRenderComponent = new RenderComponent("bomb", "MatBlinn");
            RenderInstanceComponent renderBombInstanceComponent = new RenderInstanceComponent(bombRenderComponent, "BombForgeEmission");
            entityBomb.Set(transformComponentBomb);
            entityBomb.Set(renderBombInstanceComponent);

            var renderKey3 = new RenderKeyComponent();
            renderKey3.renderComponent = bombRenderComponent;
            entityBomb.Set(renderKey3);

            PointLightComponent orbLightComponent = new PointLightComponent(
                new Vector3(transformComponentForge1.Position.X, transformComponentForge1.Position.Y + 2.0f, transformComponentForge1.Position.Z),
                new Vector3(0.2f, 0.4f, 1.0f), // Blue light color
                5.0f,                          // Intensity
                15.0f                          // Range
            );

            var orbLightEntity = _world.CreateEntity();
            orbLightEntity.Set(orbLightComponent);

            // Add point light above bomb forge
            PointLightComponent bombLightComponent = new PointLightComponent(
                new Vector3(transformComponentForge2.Position.X, transformComponentForge2.Position.Y + 2.0f, transformComponentForge2.Position.Z),
                new Vector3(1.0f, 0.3f, 0.1f), // Red-orange light color
                5.0f,                          // Intensity
                15.0f                          // Range
            );

            var bombLightEntity = _world.CreateEntity();
            bombLightEntity.Set(bombLightComponent);

            //-------------------------------------- Deposit station creation ------------------------------------
            
            var entityDepositOrb1 = _world.CreateEntity();
            var entityDepositOrb2 = _world.CreateEntity();
            var entityDepositBomb1 = _world.CreateEntity();
            var entityDepositBomb2 = _world.CreateEntity();

            RenderComponent depositStation =  new RenderComponent(
                           "deposit_station",
                           "MatBlinn"
           );

           
            var deposit_orb1 = Vector3.Zero;
            var deposit_orb2 = Vector3.Zero;
            var deposit_bomb1 = Vector3.Zero;
            var deposit_bomb2 = Vector3.Zero;

            if (_area_type == Areas.Fire) {
                deposit_orb1 = _itemGrid.PlaceSecondaryEntity(entityDepositOrb1, 0, (int)(GameConfig.Area.TeamAreaWidth * 0.35)).Item2;
                deposit_orb2 = _itemGrid.PlaceSecondaryEntity(entityDepositOrb2, 0, (int)(GameConfig.Area.TeamAreaWidth * 0.45)).Item2; 
                deposit_bomb1 = _itemGrid.PlaceSecondaryEntity(entityDepositBomb1,0, (int)(GameConfig.Area.TeamAreaWidth * 0.55)).Item2;
                deposit_bomb2 = _itemGrid.PlaceSecondaryEntity(entityDepositBomb2,0, (int)(GameConfig.Area.TeamAreaWidth * 0.65)).Item2;

            } else if (_area_type == Areas.Water) {
                deposit_orb1 = _itemGrid.PlaceSecondaryEntity(entityDepositOrb1, 0, (int)(GameConfig.Area.TeamAreaWidth * 0.65)).Item2;
                deposit_orb2 = _itemGrid.PlaceSecondaryEntity(entityDepositOrb2, 0, (int)(GameConfig.Area.TeamAreaWidth * 0.55)).Item2;
                deposit_bomb1 = _itemGrid.PlaceSecondaryEntity(entityDepositBomb1,0, (int)(GameConfig.Area.TeamAreaWidth * 0.45)).Item2;
                deposit_bomb2 = _itemGrid.PlaceSecondaryEntity(entityDepositBomb2,0, (int)(GameConfig.Area.TeamAreaWidth * 0.35)).Item2;

            }
            
            TransformComponent transformDepositOrb1 = new TransformComponent(
                            new Vector3(_position_offest.X + deposit_orb1.X, _position_offest.Y + deposit_orb1.Y, _position_offest.Z + deposit_orb1.Z),
                            Matrix.Identity,
                            new Vector3(1.5f)
            );
            TransformComponent transformDepositOrb2 = new TransformComponent(
                            new Vector3(_position_offest.X + deposit_orb2.X, _position_offest.Y + deposit_orb2.Y, _position_offest.Z + deposit_orb2.Z),
                            Matrix.Identity,
                            new Vector3(1.5f)
            );
            TransformComponent transformDepositBomb1 = new TransformComponent(
                            new Vector3(_position_offest.X + deposit_bomb1.X, _position_offest.Y + deposit_bomb1.Y, _position_offest.Z + deposit_bomb1.Z),
                            Matrix.Identity,
                            new Vector3(1.5f)
            );
            TransformComponent transformDepositBomb2 = new TransformComponent(
                            new Vector3(_position_offest.X + deposit_bomb2.X, _position_offest.Y + deposit_bomb2.Y, _position_offest.Z + deposit_bomb2.Z),
                            Matrix.Identity,
                            new Vector3(1.5f)
            );

            RenderInstanceComponent renderDepositOrbInstanceComponent1 = new RenderInstanceComponent(depositStation, "ForgeBase");
            RenderInstanceComponent renderDepositOrbInstanceComponent2 = new RenderInstanceComponent(depositStation, "ForgeBase");
            RenderInstanceComponent renderDepositBombInstanceComponent1 = new RenderInstanceComponent(depositStation, "ForgeBase");
            RenderInstanceComponent renderDepositBombInstanceComponent2 = new RenderInstanceComponent(depositStation, "ForgeBase");

            DepositComponent depositComponentOrb1 = new DepositComponent();
            depositComponentOrb1.ForgeEntity = entityForge1;

            DepositComponent depositComponentOrb2 = new DepositComponent();
            depositComponentOrb2.ForgeEntity = entityForge1;

            DepositComponent depositComponentBomb1 = new DepositComponent();
            depositComponentBomb1.ForgeEntity = entityForge2;

            DepositComponent depositComponentBomb2 = new DepositComponent();
            depositComponentBomb2.ForgeEntity = entityForge2;

            entityDepositOrb1.Set(renderDepositOrbInstanceComponent1);
            entityDepositOrb1.Set(transformDepositOrb1);
            entityDepositOrb1.Set(depositComponentOrb1);

            entityDepositOrb2.Set(renderDepositOrbInstanceComponent2);
            entityDepositOrb2.Set(transformDepositOrb2);
            entityDepositOrb2.Set(depositComponentOrb2);
            
            entityDepositBomb1.Set(renderDepositBombInstanceComponent1);
            entityDepositBomb1.Set(transformDepositBomb1);
            entityDepositBomb1.Set(depositComponentBomb1);

            entityDepositBomb2.Set(renderDepositBombInstanceComponent2);
            entityDepositBomb2.Set(transformDepositBomb2);
            entityDepositBomb2.Set(depositComponentBomb2);

            var renderKeyDeposit1 = new RenderKeyComponent();
            renderKeyDeposit1.renderComponent = depositStation;
            entityDepositOrb1.Set(renderKeyDeposit1);

            var renderKeyDeposit2 = new RenderKeyComponent();
            renderKeyDeposit2.renderComponent = depositStation;
            entityDepositOrb2.Set(renderKeyDeposit2);

            var renderKeyDeposit3 = new RenderKeyComponent();
            renderKeyDeposit3.renderComponent = depositStation;
            entityDepositBomb1.Set(renderKeyDeposit3);

            var renderKeyDeposit4 = new RenderKeyComponent();
            renderKeyDeposit4.renderComponent = depositStation;
            entityDepositBomb2.Set(renderKeyDeposit4);

             if (!_physicsSimulation.hasShape("depositBox"))
            {
                Box depositBox = new Box(transformDepositOrb1.Scale.X, transformDepositOrb1.Scale.Y, transformDepositOrb1.Scale.Z);
                _physicsSimulation.AddShape("depositBox", depositBox);

            }

            _physicsSimulation.AddStaticEntity(entityDepositOrb1, "depositBox", new Vector3(transformDepositOrb1.Position.X, transformDepositOrb1.Position.Y, transformDepositOrb1.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Deposit);
            _physicsSimulation.AddStaticEntity(entityDepositOrb2, "depositBox", new Vector3(transformDepositOrb2.Position.X, transformDepositOrb2.Position.Y, transformDepositOrb2.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Deposit);
            _physicsSimulation.AddStaticEntity(entityDepositBomb1, "depositBox", new Vector3(transformDepositBomb1.Position.X, transformDepositBomb1.Position.Y, transformDepositBomb1.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Deposit);
            _physicsSimulation.AddStaticEntity(entityDepositBomb2, "depositBox", new Vector3(transformDepositBomb2.Position.X, transformDepositBomb2.Position.Y, transformDepositBomb2.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Deposit);

            forgeComponent1.deposit1 = transformDepositOrb1.Position;
            forgeComponent1.deposit2 = transformDepositOrb2.Position;
            forgeComponent2.deposit2 = transformDepositBomb1.Position;
            forgeComponent2.deposit1 = transformDepositBomb2.Position;

            forgeFSM1.depositClose = entityDepositOrb1;
            forgeFSM1.depositFar = entityDepositOrb2;
            forgeFSM2.depositClose = entityDepositBomb2;
            forgeFSM2.depositFar = entityDepositBomb1;

            //----------------------------------------------------------------------------------------------


        }
        private void InitializeMiddleArea()
        {
            RenderComponent altarRenderComponent = new RenderComponent(
                                       "altar",
                                       "MatBlinn"
                       );


            Vector3 position = new Vector3(_position_offest.X, _position_offest.Y, _position_offest.Z);

            var entityAltar = _world.CreateEntity();

            var altarPos = _itemGrid.PlaceEntity(entityAltar, position, 8, 8).Item2;

            TransformComponent transformComponentAltar = new TransformComponent(
                        position,
                        Matrix.Identity,
                        new Vector3(3f, 3f, 3f)
            );

            AltarComponent altarComponent = new AltarComponent();
            AltarStateMachineComponent altarFSM = new AltarStateMachineComponent();
            RenderInstanceComponent altarRenderInstanceComponent = new RenderInstanceComponent(altarRenderComponent, "White");

            entityAltar.Set(altarRenderInstanceComponent);
            entityAltar.Set(transformComponentAltar);
            entityAltar.Set(altarComponent);
            entityAltar.Set(altarFSM);


            var renderKey = new RenderKeyComponent();
            renderKey.renderComponent = altarRenderComponent;
            entityAltar.Set(renderKey);

            Box altarBox = new Box(transformComponentAltar.Scale.X, transformComponentAltar.Scale.Y, transformComponentAltar.Scale.Z);
            _physicsSimulation.AddShape("altarBox", altarBox);

            _physicsSimulation.AddStaticEntity(entityAltar, "altarBox", new Vector3(transformComponentAltar.Position.X, transformComponentAltar.Position.Y, transformComponentAltar.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

            CreateTerrain();
        }

        public void CreateEffectStations() {
            Entity effectStation = _world.CreateEntity();
            Vector3 effectStationPos = _itemGrid.PlaceEntity(effectStation, 0, _area_type == Areas.Water ? 0 : (int)_itemGrid.Cols - 1).Item2 + Vector3.UnitY;

            // This is hella nasty but there is a bug in the itemgrid system that fuckes up the positioning
            // In a perfect world, I would've fixed the bug but here we are...
            effectStationPos.Z *= 2.5f;

            TransformComponent effectStationTransformComponent = new TransformComponent(
                effectStationPos,
                Matrix.Identity,
                new Vector3(1)
            );

            EffectStateMachineComponent effectStationFSM = new EffectStateMachineComponent();
            EffectComponent effectComponent = new EffectComponent();
            RenderComponent effectStationRenderComponent = new RenderComponent("cube", "MatBlinn");
            RenderInstanceComponent effectStationRenderInstanceComponent = new RenderInstanceComponent(effectStationRenderComponent, "Cyan");
            RenderKeyComponent renderKey;
            renderKey.renderComponent = effectStationRenderComponent;

            effectStation.Set(effectStationTransformComponent);
            effectStation.Set(effectStationFSM);
            effectStation.Set(effectComponent);
            effectStation.Set(renderKey);
            effectStation.Set(effectStationRenderInstanceComponent);
            
            if (!_physicsSimulation.hasShape("effectStation"))
            {
                Box effectStationBox = new Box(1,1,1);
                _physicsSimulation.AddShape("effectStation", effectStationBox);
            }
            _physicsSimulation.AddStaticEntity(effectStation, "effectStation",
                    effectStationPos, Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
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
            CreateEffectStations();
        }
    }
}