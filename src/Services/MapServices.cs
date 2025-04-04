using System;
using System.CodeDom;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components.FiniteStateMachines;
using Rift.Loaders;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Rift.Components;
using Rift.Components.Render;
using BepuPhysics.Collidables;
using Quaternion = System.Numerics.Quaternion;

using Rift.Config;
using SharpGen.Runtime;
using BepuPhysics;

public class MapServices : EntitySystem
{

    private static MapServices _instance;

    public static MapServices Singleton
    {
        get
        {
            if (_instance == null)
            {
                throw new System.Exception("MapServices not Initialized");
            }
            return _instance;
        }
    }


    private MapServices()
    : base(Aspect.One())
    { }


    private static World _world;

    public override void Initialize(IComponentMapperService mapperService)
    {
    }

    public static void InitializeWorld(World world)
    {
        _world = world;
        DecorationComponent.InitializeWorld(_world);
        DecorationComponent.Singleton.AddTorchesAndDecoration();
        DecorationComponent.Singleton.AddCaveDecorations();
    }

    public static void Initialize(WorldBuilder worldBuilder)
    {
        if (_instance != null)
        {
            throw new InvalidOperationException("GameState Is already Initialized");
        }
        _instance = new MapServices();
        worldBuilder.AddSystem(_instance);
    }

    public void AddBoundary()
    {
        var physicsSimulation = PhysicsSimulation.Singleton;

        RenderComponent renderComponent = new RenderComponent("cube", "MatBlinn");
        RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent(renderComponent, "DarkGray");

        TransformComponent lowerWallTransformComponent = new TransformComponent(
                          new Vector3(GameConfig.Map.MapDepth / 2 + GameConfig.Map.WallWidth / 2, 0f, 0f),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.WallWidth, 3f, GameConfig.Map.MapWidth)
        );

        TransformComponent upperWallTransformComponent = new TransformComponent(
                          new Vector3(-GameConfig.Map.MapDepth / 2 - GameConfig.Map.WallWidth / 2, 0f, 0f),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.WallWidth, 3f, GameConfig.Map.MapWidth)
        );

        TransformComponent rightWallTransformComponent = new TransformComponent(
                          new Vector3(0f, 0f, -GameConfig.Map.MapWidth / 2 - GameConfig.Map.WallWidth / 2),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.MapDepth, 3f, GameConfig.Map.WallWidth)
        );

        TransformComponent leftWallTransformComponent = new TransformComponent(
                          new Vector3(0f, 0f, GameConfig.Map.MapWidth / 2 + GameConfig.Map.WallWidth / 2),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.MapDepth, 3f, GameConfig.Map.WallWidth)
        );

        var upperWall = _world.CreateEntity();
        upperWall.Attach(upperWallTransformComponent);
        //upperWall.Attach(renderInstanceComponent);

        var lowerWall = _world.CreateEntity();
        lowerWall.Attach(lowerWallTransformComponent);
        //lowerWall.Attach(renderInstanceComponent);

        var leftWall = _world.CreateEntity();
        leftWall.Attach(leftWallTransformComponent);
        //leftWall.Attach(renderInstanceComponent);

        var rightWall = _world.CreateEntity();
        rightWall.Attach(rightWallTransformComponent);
        //rightWall.Attach(renderInstanceComponent);


        Box horizontalWallBox = new Box(upperWallTransformComponent.Scale.X, upperWallTransformComponent.Scale.Y, upperWallTransformComponent.Scale.Z);
        Box verticalWallBox = new Box(leftWallTransformComponent.Scale.X, leftWallTransformComponent.Scale.Y, leftWallTransformComponent.Scale.Z);

        physicsSimulation.AddShape("horizontalWallBox", horizontalWallBox);
        physicsSimulation.AddShape("verticalWallBox", verticalWallBox);

        physicsSimulation.AddStaticEntity(upperWall, "horizontalWallBox", new Vector3(upperWallTransformComponent.Position.X, upperWallTransformComponent.Position.Y, upperWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        physicsSimulation.AddStaticEntity(lowerWall, "horizontalWallBox", new Vector3(lowerWallTransformComponent.Position.X, lowerWallTransformComponent.Position.Y, lowerWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        physicsSimulation.AddStaticEntity(leftWall, "verticalWallBox", new Vector3(leftWallTransformComponent.Position.X, leftWallTransformComponent.Position.Y, leftWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        physicsSimulation.AddStaticEntity(rightWall, "verticalWallBox", new Vector3(rightWallTransformComponent.Position.X, rightWallTransformComponent.Position.Y, rightWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

    }

    public void BuildMap()
    {

        var physicsSimulation = PhysicsSimulation.Singleton;

        MapStateMachineComponent mapStateMachine = new MapStateMachineComponent();
        MapComponent mapComponent = new MapComponent();
        RenderComponent renderComponent = new RenderComponent("cube", "MatBlinn");
        RenderComponent riverComponent = new RenderComponent("river", "MatBlinn");

        TransformComponent mapTransformComponent = new TransformComponent(
                       new Vector3(0f, 0f, 0f),
                       Matrix.Identity,
                       new Vector3(GameConfig.Map.MapDepth, 1f, GameConfig.Map.MapWidth)
        );

        TransformComponent waterRiverTransformComponent = new TransformComponent(
                          new Vector3(-5f, -1f, GameConfig.Area.MiddleAreaWidth / 2 + GameConfig.Map.RiverWidth / 2),
                          Matrix.Identity,
                          new Vector3(0.4f, 0.4f,0.4f)
        );

        TransformComponent lavaRiverTranformComponent = new TransformComponent(
                          new Vector3(-5f, -1f, -GameConfig.Area.MiddleAreaWidth / 2 - GameConfig.Map.RiverWidth / 2),
                          Matrix.Identity,
                          new Vector3(0.4f, 0.4f,0.4f)
        );

        RenderInstanceComponent waterRiverRenderInstanceComponent = new RenderInstanceComponent(riverComponent, "WaterRiver");

        RenderInstanceComponent lavaRiverRenderInstanceComponent = new RenderInstanceComponent(riverComponent, "LavaRiver");

        RenderInstanceComponent mapRenderInstanceComponent = new RenderInstanceComponent(renderComponent, "DarkGray");

        var map = _world.CreateEntity();
        map.Attach(mapComponent);
        map.Attach(mapStateMachine);
        map.Attach(mapTransformComponent);

        // Create transform components for instances
        Box groundBox = new Box(mapTransformComponent.Scale.X, mapTransformComponent.Scale.Y, mapTransformComponent.Scale.Z);

        Box waterRiverBox = new Box(waterRiverTransformComponent.Scale.X, 5f, waterRiverTransformComponent.Scale.Z);
        Box lavaRiverBox = new Box(lavaRiverTranformComponent.Scale.X, 5f, lavaRiverTranformComponent.Scale.Z);

        physicsSimulation.AddShape("groundBox", groundBox);
        physicsSimulation.AddShape("waterRiverBox", waterRiverBox);
        physicsSimulation.AddShape("lavaRiverBox", lavaRiverBox);

        var waterRiver = _world.CreateEntity();
        var lavaRiver = _world.CreateEntity();

        physicsSimulation.AddStaticEntity(map, "groundBox", 
                                            new Vector3(mapTransformComponent.Position.X,
                                                        mapTransformComponent.Position.Y,
                                                        mapTransformComponent.Position.Z),
                                            Quaternion.Identity, CollisionLayerMask.Environment, 
                                            PhysicsObjectType.Environment);

        StaticHandle waterRiverHandle = physicsSimulation.AddStaticEntity(waterRiver, "waterRiverBox", 
                                                                new Vector3(waterRiverTransformComponent.Position.X, waterRiverTransformComponent.Position.Y, waterRiverTransformComponent.Position.Z),
                                                                Quaternion.Identity, CollisionLayerMask.FireTeam, PhysicsObjectType.River);
        StaticHandle lavaRiverHandle = physicsSimulation.AddStaticEntity(lavaRiver, "lavaRiverBox", 
                                            new Vector3(lavaRiverTranformComponent.Position.X, lavaRiverTranformComponent.Position.Y, lavaRiverTranformComponent.Position.Z),
                                            Quaternion.Identity, CollisionLayerMask.WaterTeam, PhysicsObjectType.River);

        Vector3 fireAreaPositionOffset = new Vector3(0f, 1f, -GameConfig.Area.MiddleAreaWidth / 2 - GameConfig.Area.TeamAreaWidth / 2 - GameConfig.Map.RiverWidth);
        Vector3 waterAreaPositionOffset = new Vector3(0f, 1f, GameConfig.Area.MiddleAreaWidth / 2 + GameConfig.Area.TeamAreaWidth / 2 + GameConfig.Map.RiverWidth);
        Vector3 mixedAreaPositionOffset = new Vector3(0f, 1f, 0f);

        TransformComponent fireAreaTransformComponent = new TransformComponent(
                          new Vector3(fireAreaPositionOffset.X, fireAreaPositionOffset.Y - 1, fireAreaPositionOffset.Z),
                          Matrix.Identity,
                          new Vector3(GameConfig.Area.TeamAreaDepth, 1f, GameConfig.Area.TeamAreaWidth)
        );

        TransformComponent waterAreaTransformComponent = new TransformComponent(
                          new Vector3(waterAreaPositionOffset.X, waterAreaPositionOffset.Y - 1, waterAreaPositionOffset.Z),
                          Matrix.Identity,
                          new Vector3(GameConfig.Area.TeamAreaDepth, 1f, GameConfig.Area.TeamAreaWidth)
        );

        TransformComponent mixedAreaTransformComponent = new TransformComponent(
                          new Vector3(mixedAreaPositionOffset.X, mixedAreaPositionOffset.Y - 1, mixedAreaPositionOffset.Z),
                          Matrix.Identity,
                          new Vector3(GameConfig.Area.MiddleAreaDepth, 1f, GameConfig.Area.MiddleAreaWidth)
        );


        // Box waterAreaBox = new Box(waterAreaTransformComponent.Scale.X, waterAreaTransformComponent.Scale.Y, waterAreaTransformComponent.Scale.Z);
        // Box fireAreaBox = new Box(fireAreaTransformComponent.Scale.X, fireAreaTransformComponent.Scale.Y, fireAreaTransformComponent.Scale.Z);

        // physicsSimulation.AddShape("waterAreaBot", waterAreaBox);
        // physicsSimulation.AddShape("fireAreaBox", fireAreaBox);

        // Add the rivers
        RiverStateMachineComponent lavaRiverStateMachine = new RiverStateMachineComponent();
        RiverStateMachineComponent waterRiverStateMachine = new RiverStateMachineComponent();

        RiverComponent waterRiverComponent = new RiverComponent(waterRiverHandle, CollisionLayerMask.WaterTeam);
        RiverComponent lavaRiverComponent = new RiverComponent(lavaRiverHandle, CollisionLayerMask.FireTeam);

        waterRiver.Attach(waterRiverTransformComponent);
        waterRiver.Attach(waterRiverRenderInstanceComponent);
        waterRiver.Attach(waterRiverStateMachine);
        waterRiver.Attach(waterRiverComponent);

        lavaRiver.Attach(lavaRiverTranformComponent);
        lavaRiver.Attach(lavaRiverRenderInstanceComponent);
        lavaRiver.Attach(lavaRiverStateMachine);
        lavaRiver.Attach(lavaRiverComponent);


        AreaComponent.Initialize(_world);

        TerrainGenerator.Initialize();
        AreaComponent.FireAreaInstance.InitializeArea();
        AreaComponent.WaterAreaInstance.InitializeArea();
        AreaComponent.MiddleAreaInstance.InitializeArea();

        var fire = _world.CreateEntity();
        fire.Attach(AreaComponent.FireAreaInstance);
        fire.Attach(mapRenderInstanceComponent);
        fire.Attach(fireAreaTransformComponent);

        var water = _world.CreateEntity();
        water.Attach(AreaComponent.WaterAreaInstance);
        water.Attach(mapRenderInstanceComponent);
        water.Attach(waterAreaTransformComponent);

        // physicsSimulation.AddStaticEntity(fire, "fireAreaBox", new Vector3(fireAreaTransformComponent.Position.X, fireAreaTransformComponent.Position.Y, fireAreaTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Sensor, PhysicsObjectType.None);
        // physicsSimulation.AddStaticEntity(water, "waterAreaBox", new Vector3(waterAreaTransformComponent.Position.X, waterAreaTransformComponent.Position.Y, waterAreaTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Sensor, PhysicsObjectType.None);

        var middle = _world.CreateEntity();
        middle.Attach(AreaComponent.MiddleAreaInstance);
        middle.Attach(mapRenderInstanceComponent);
        middle.Attach(mixedAreaTransformComponent);

        AddBoundary();
    }

    public void AddLightening()
    {
        PointLightComponent pl1_c = new PointLightComponent(
                       new Vector3(6.0f, 2.0f, 1.0f),
                       new Vector3(1.0f, 1.0f, 1.0f),
                       1.0f,
                       15.0f);

        PointLightComponent pl2_c = new PointLightComponent(
                       new Vector3(-6.0f, 2.0f, 1.0f),
                       new Vector3(1.0f, 1.0f, 1.0f),
                       1.0f,
                       15.0f);

        PointLightComponent pl3_c = new PointLightComponent(
                        new Vector3(6.0f, 2.0f, -18.0f),
                        new Vector3(1.0f, 1.0f, 1.0f),
                        1.0f,
                        15.0f);

        PointLightComponent pl4_c = new PointLightComponent(
                        new Vector3(-6.0f, 2.0f, -18.0f),
                        new Vector3(1.0f, 1.0f, 1.0f),
                        1.0f,
                        15.0f);

        PointLightComponent pl5_c = new PointLightComponent(
                        new Vector3(6.0f, 2.0f, 18.0f),
                        new Vector3(1.0f, 1.0f, 1.0f),
                        1.0f,
                        15.0f);

        PointLightComponent pl6_c = new PointLightComponent(
                        new Vector3(-6.0f, 2.0f, 18.0f),
                        new Vector3(1.0f, 1.0f, 1.0f),
                        1.0f,
                        15.0f);
        // would like to add lights on top of the altar
        PointLightComponent redPointLight_c = new PointLightComponent(
                new Vector3(0.0f, 5.5f, 0.0f),    // Position at 0,3,0
                new Vector3(1.0f, 0.6f, 0.6f),    // Slightly reddish color
                1.0f,                            // Intensity
                1f                             // Range/radius
                );

        
        var pl1 = _world.CreateEntity();
        var pl2 = _world.CreateEntity();
        var pl3 = _world.CreateEntity();
        var pl4 = _world.CreateEntity();
        var pl5 = _world.CreateEntity();
        var pl6 = _world.CreateEntity();

        pl1.Attach(pl1_c);
        pl2.Attach(pl2_c);
        pl3.Attach(pl3_c);
        pl4.Attach(pl4_c);
        pl5.Attach(pl5_c);
        pl6.Attach(pl6_c);
        
        var redPointLight = _world.CreateEntity();
        redPointLight.Attach(redPointLight_c);
    }

    public void Pause()
    {
        // TODO: Aimen
    }

    public void UnPause()
    {
        // TODO: Aimen
    }

    public void DestroyAll()
    {
        // TODO: Aimen
    }


}