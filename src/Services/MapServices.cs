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

public class MapServices : EntitySystem
{

    private static MapServices _instance;

    public static MapServices Singleton
    {
        get
        {
            if (_instance == null)
            {
                throw new System.Exception("PhysicsSimulation not Initialized");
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



    public void BuildMap()
    {

        var physicsSimulation = PhysicsSimulation.Singleton;

        MapStateMachineComponent mapStateMachine = new MapStateMachineComponent();
        MapComponent mapComponent = new MapComponent();
        RenderComponent renderComponent = new RenderComponent("cube", "MatBlinn");

        TransformComponent mapTransformComponent = new TransformComponent(
                       new Vector3(0f, .0f, 0f),
                       Matrix.Identity,
                       new Vector3(GameConfig.Map.MapWidth, 1f, GameConfig.Map.MapLength)
        );

        TransformComponent lowerWallTransformComponent = new TransformComponent(
                          new Vector3(GameConfig.Map.MapWidth + GameConfig.Map.WallWidth, 0f, 0f),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.WallWidth, 3f, GameConfig.Map.MapLength)
        );

        TransformComponent upperWallTransformComponent = new TransformComponent(
                          new Vector3(-(GameConfig.Map.MapWidth + GameConfig.Map.WallWidth), 0f, 0f),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.WallWidth, 3f, GameConfig.Map.MapLength)
        );

        TransformComponent rightWallTransformComponent = new TransformComponent(
                          new Vector3(0f, 0f, -(GameConfig.Map.MapLength + GameConfig.Map.WallWidth)),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.MapWidth, 3f, GameConfig.Map.WallWidth)
        );

        TransformComponent leftWallTransformComponent = new TransformComponent(
                          new Vector3(0f, 0f, GameConfig.Map.MapLength + GameConfig.Map.WallWidth),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.MapWidth, 3f, GameConfig.Map.WallWidth)
        );

        TransformComponent waterRiverTransformComponent = new TransformComponent(
                          new Vector3(0f, 0.8f, GameConfig.Area.MixedAreaLegnth + GameConfig.Map.RiverWidth),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.MapWidth, 0.8f, GameConfig.Map.RiverWidth)
        );

        TransformComponent lavaRiverTranformComponent = new TransformComponent(
                          new Vector3(0f, 0.8f, -GameConfig.Area.MixedAreaLegnth - GameConfig.Map.RiverWidth),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.MapWidth, 0.8f, GameConfig.Map.RiverWidth)
        );

        RenderInstanceComponent waterRiverRenderInstanceComponent = new RenderInstanceComponent(renderComponent, "Blue");

        RenderInstanceComponent lavaRiverRenderInstanceComponent = new RenderInstanceComponent(renderComponent, "Red");

        RenderInstanceComponent mapRenderInstanceComponent = new RenderInstanceComponent(renderComponent, "DarkGray");

        var upperWall = _world.CreateEntity();
        upperWall.Attach(upperWallTransformComponent);

        var lowerWall = _world.CreateEntity();
        lowerWall.Attach(lowerWallTransformComponent);

        var leftWall = _world.CreateEntity();
        leftWall.Attach(leftWallTransformComponent);

        var rightWall = _world.CreateEntity();
        rightWall.Attach(rightWallTransformComponent);

        var waterRiver = _world.CreateEntity();
        waterRiver.Attach(waterRiverTransformComponent);
        waterRiver.Attach(waterRiverRenderInstanceComponent);

        var lavaRiver = _world.CreateEntity();
        lavaRiver.Attach(lavaRiverTranformComponent);
        lavaRiver.Attach(lavaRiverRenderInstanceComponent);

        var map = _world.CreateEntity();
        map.Attach(mapComponent);
        map.Attach(mapStateMachine);
        map.Attach(mapTransformComponent);

        // Create transform components for instances
        Box groundBox = new Box(2 * mapTransformComponent.Scale.X, mapTransformComponent.Scale.Y, 2 * mapTransformComponent.Scale.Z);
        Box upperWallBox = new Box(2 * upperWallTransformComponent.Scale.X, 2 * upperWallTransformComponent.Scale.Y, 2 * upperWallTransformComponent.Scale.Z);
        Box lowerWallBox = new Box(2 * lowerWallTransformComponent.Scale.X, 2 * lowerWallTransformComponent.Scale.Y, 2 * lowerWallTransformComponent.Scale.Z);
        Box leftWallBox = new Box(2 * leftWallTransformComponent.Scale.X, 2 * leftWallTransformComponent.Scale.Y, 2 * leftWallTransformComponent.Scale.Z);
        Box rightWallBox = new Box(2 * rightWallTransformComponent.Scale.X, 2 * rightWallTransformComponent.Scale.Y, 2 * rightWallTransformComponent.Scale.Z);
        Box waterRiverBox = new Box(2 * waterRiverTransformComponent.Scale.X, 5f, 2 * waterRiverTransformComponent.Scale.Z);
        Box lavaRiverBox = new Box(2 * lavaRiverTranformComponent.Scale.X, 5f, 2 * lavaRiverTranformComponent.Scale.Z);

        physicsSimulation.AddShape("groundBox", groundBox);
        physicsSimulation.AddShape("upperWallBox", upperWallBox);
        physicsSimulation.AddShape("lowerWallBox", lowerWallBox);
        physicsSimulation.AddShape("leftWallBox", leftWallBox);
        physicsSimulation.AddShape("rightWallBox", rightWallBox);
        physicsSimulation.AddShape("waterRiverBox", waterRiverBox);
        physicsSimulation.AddShape("lavaRiverBox", lavaRiverBox);

        physicsSimulation.AddStaticEntity(map, "groundBox", new Vector3(mapTransformComponent.Position.X, mapTransformComponent.Position.Y, mapTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        physicsSimulation.AddStaticEntity(upperWall, "upperWallBox", new Vector3(upperWallTransformComponent.Position.X, upperWallTransformComponent.Position.Y, upperWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        physicsSimulation.AddStaticEntity(lowerWall, "lowerWallBox", new Vector3(lowerWallTransformComponent.Position.X, lowerWallTransformComponent.Position.Y, lowerWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        physicsSimulation.AddStaticEntity(leftWall, "leftWallBox", new Vector3(leftWallTransformComponent.Position.X, leftWallTransformComponent.Position.Y, leftWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        physicsSimulation.AddStaticEntity(rightWall, "rightWallBox", new Vector3(rightWallTransformComponent.Position.X, rightWallTransformComponent.Position.Y, rightWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        physicsSimulation.AddStaticEntity(waterRiver, "waterRiverBox", new Vector3(waterRiverTransformComponent.Position.X, waterRiverTransformComponent.Position.Y, waterRiverTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.FireTeam, PhysicsObjectType.Environment);
        physicsSimulation.AddStaticEntity(lavaRiver, "lavaRiverBox", new Vector3(lavaRiverTranformComponent.Position.X, lavaRiverTranformComponent.Position.Y, lavaRiverTranformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.WaterTeam, PhysicsObjectType.Environment);


        Vector3 fireAreaPositionOffset = new Vector3(0f, 2f, -GameConfig.Area.MixedAreaLegnth - GameConfig.Area.TeamAreaLength - 2 * GameConfig.Map.RiverWidth);
        Vector3 waterAreaPositionOffset = new Vector3(0f, 2f, GameConfig.Area.MixedAreaLegnth + GameConfig.Area.TeamAreaLength + 2 * GameConfig.Map.RiverWidth);
        Vector3 mixedAreaPositionOffset = new Vector3(0f, 2f, 0f);

        TransformComponent fireAreaTransformComponent = new TransformComponent(
                          new Vector3(fireAreaPositionOffset.X, fireAreaPositionOffset.Y - 1, fireAreaPositionOffset.Z),
                          Matrix.Identity,
                          new Vector3(GameConfig.Area.TeamAreaWidth, 1f, GameConfig.Area.TeamAreaLength)
        );

        TransformComponent waterAreaTransformComponent = new TransformComponent(
                          new Vector3(waterAreaPositionOffset.X, waterAreaPositionOffset.Y - 1, waterAreaPositionOffset.Z),
                          Matrix.Identity,
                          new Vector3(GameConfig.Area.TeamAreaWidth, 1f, GameConfig.Area.TeamAreaLength)
        );

        TransformComponent mixedAreaTransformComponent = new TransformComponent(
                          new Vector3(mixedAreaPositionOffset.X, mixedAreaPositionOffset.Y - 1, mixedAreaPositionOffset.Z),
                          Matrix.Identity,
                          new Vector3(GameConfig.Area.MixedAreaWidth, 1f, GameConfig.Area.MixedAreaLegnth)
        );

        AreaComponent fireArea = new AreaComponent(Rift.Enums.Areas.Fire, fireAreaPositionOffset, _world);
        AreaComponent waterArea = new AreaComponent(Rift.Enums.Areas.Water, waterAreaPositionOffset, _world);
        AreaComponent middleArea = new AreaComponent(Rift.Enums.Areas.Middle, mixedAreaPositionOffset, _world);

        TerrainGenerator.Initialize();
        fireArea.InitializeArea();
        waterArea.InitializeArea();
        middleArea.InitializeArea();

        var fire = _world.CreateEntity();
        fire.Attach(fireArea);
        fire.Attach(mapRenderInstanceComponent);
        fire.Attach(fireAreaTransformComponent);

        var water = _world.CreateEntity();
        water.Attach(waterArea);
        water.Attach(mapRenderInstanceComponent);
        water.Attach(waterAreaTransformComponent);

        var middle = _world.CreateEntity();
        middle.Attach(middleArea);
        middle.Attach(mapRenderInstanceComponent);
        middle.Attach(mixedAreaTransformComponent);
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