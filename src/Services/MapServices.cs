using System;
using System.CodeDom;
using Microsoft.Xna.Framework;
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
using DefaultEcs;

public class MapServices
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

    private static World _world;

    private MapServices()
    { }

    public static void InitializeWorld(World world)
    {
        _world = world;
        DecorationComponent.InitializeWorld(_world);
    }

    public static void Initialize(World world)
    {
        if (_instance != null)
        {
            throw new InvalidOperationException("MapServices already initialized");
        }
        _instance = new MapServices();
    }
    public void AddBoundary()
    {
        var physicsSimulation = PhysicsSimulation.Singleton;

        RenderComponent renderComponent = new RenderComponent("cube", "MatBlinn");
        //RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent(renderComponent, "LemonLime");

        TransformComponent lowerWallTransformComponent = new TransformComponent(
                          new Vector3(GameConfig.Map.MapDepth / 2 + GameConfig.Map.WallWidth / 2, 0f, 0f),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.WallWidth, 100f, GameConfig.Map.MapWidth)
        );

        TransformComponent upperWallTransformComponent = new TransformComponent(
                          new Vector3(-GameConfig.Map.MapDepth / 2 - GameConfig.Map.WallWidth / 2, 0f, 0f),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.WallWidth, 100f, GameConfig.Map.MapWidth)
        );

        TransformComponent rightWallTransformComponent = new TransformComponent(
                          new Vector3(0f, 0f, -GameConfig.Map.MapWidth / 2 - GameConfig.Map.WallWidth / 2),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.MapDepth, 100f, GameConfig.Map.WallWidth)
        );

        TransformComponent leftWallTransformComponent = new TransformComponent(
                          new Vector3(0f, 0f, GameConfig.Map.MapWidth / 2 + GameConfig.Map.WallWidth / 2),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.MapDepth, 100f, GameConfig.Map.WallWidth)
        );

        var upperWall = _world.CreateEntity();
        upperWall.Set(upperWallTransformComponent);
        //upperWall.Set(renderInstanceComponent);

        var lowerWall = _world.CreateEntity();
        lowerWall.Set(lowerWallTransformComponent);
        //lowerWall.Set(renderInstanceComponent);

        var leftWall = _world.CreateEntity();
        leftWall.Set(leftWallTransformComponent);
        //leftWall.Set(renderInstanceComponent);

        var rightWall = _world.CreateEntity();
        rightWall.Set(rightWallTransformComponent);
        //rightWall.Set(renderInstanceComponent);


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

        
        DecorationComponent.Singleton.AddTorchesAndDecoration();
        DecorationComponent.Singleton.AddCaveDecorations();

        MapStateMachineComponent mapStateMachine = new MapStateMachineComponent();
        MapComponent mapComponent = new MapComponent();
        RenderComponent riverComponent = new RenderComponent("river", "MatBlinn");

        var riverRenderKey = new RenderKeyComponent();
        riverRenderKey.renderComponent = riverComponent;

        TransformComponent mapTransformComponent = new TransformComponent(
                       new Vector3(0f, 0f, 0f),
                       Matrix.Identity,
                       new Vector3(GameConfig.Map.MapDepth / 2, 1f, GameConfig.Map.MapWidth / 2)
        );

        TransformComponent waterRiverTransformComponent = new TransformComponent(
                          new Vector3(-5f, -1f, GameConfig.Area.MiddleAreaWidth / 2 + GameConfig.Map.RiverWidth / 2),
                          Matrix.Identity,
                          new Vector3(0.5f, 0.4f, 0.4f)
        );

        TransformComponent lavaRiverTranformComponent = new TransformComponent(
                          new Vector3(-5f, -1f, -GameConfig.Area.MiddleAreaWidth / 2 - GameConfig.Map.RiverWidth / 2),
                          Matrix.Identity,
                          new Vector3(0.5f, 0.4f, 0.4f)
        );


        TransformComponent waterRiverBoxTransformComponent = new TransformComponent(
                new Vector3(0f, 0f, GameConfig.Area.MiddleAreaWidth / 2 + GameConfig.Map.RiverWidth / 2),
                Matrix.Identity,
                new Vector3(GameConfig.Map.MapDepth, 0.8f, GameConfig.Map.RiverWidth)
                );

        TransformComponent lavaRiverBoxTranformComponent = new TransformComponent(
                new Vector3(0f, 0f, -GameConfig.Area.MiddleAreaWidth / 2 - GameConfig.Map.RiverWidth / 2),
                Matrix.Identity,
                new Vector3(GameConfig.Map.MapDepth, 0.8f, GameConfig.Map.RiverWidth)
                );

        RenderInstanceComponent waterRiverRenderInstanceComponent = new RenderInstanceComponent(riverComponent, "WaterRiver");
        RenderInstanceComponent lavaRiverRenderInstanceComponent = new RenderInstanceComponent(riverComponent, "LavaRiver");

        //RenderComponent renderComponent = new RenderComponent("cube", "MatBlinn");
        //var mapRenderKey = new RenderKeyComponent();
        //mapRenderKey.renderComponent = renderComponent;
        //RenderInstanceComponent mapRenderInstanceComponent = new RenderInstanceComponent(renderComponent, "DarkGray");

        var map = _world.CreateEntity();
        map.Set(mapComponent);
        map.Set(mapStateMachine);
        map.Set(mapTransformComponent);
        //map.Set(mapRenderInstanceComponent);
        //map.Set(mapRenderKey);



        // Create transform components for instances
        Box groundBox = new Box(mapTransformComponent.Scale.X * 2, mapTransformComponent.Scale.Y, mapTransformComponent.Scale.Z * 2);

        Box waterRiverBox = new Box(waterRiverBoxTransformComponent.Scale.X, 5f, waterRiverBoxTransformComponent.Scale.Z);
        Box lavaRiverBox = new Box(lavaRiverBoxTranformComponent.Scale.X, 5f, lavaRiverBoxTranformComponent.Scale.Z);

        physicsSimulation.AddShape("groundBox", groundBox);
        physicsSimulation.AddShape("waterRiverBox", waterRiverBox);
        physicsSimulation.AddShape("lavaRiverBox", lavaRiverBox);

        physicsSimulation.AddStaticEntity(map, "groundBox",
                                            new Vector3(mapTransformComponent.Position.X,
                                                        mapTransformComponent.Position.Y,
                                                        mapTransformComponent.Position.Z),
                                            Quaternion.Identity, CollisionLayerMask.Environment,
                                            PhysicsObjectType.Environment);

        var waterRiver = _world.CreateEntity();
        var lavaRiver = _world.CreateEntity();

        StaticHandle waterRiverHandle = physicsSimulation.AddStaticEntity(waterRiver, "waterRiverBox",
                                                                new Vector3(waterRiverBoxTransformComponent.Position.X, waterRiverBoxTransformComponent.Position.Y, waterRiverBoxTransformComponent.Position.Z),
                                                                Quaternion.Identity, CollisionLayerMask.FireTeam, PhysicsObjectType.River);
        StaticHandle lavaRiverHandle = physicsSimulation.AddStaticEntity(lavaRiver, "lavaRiverBox",
                                            new Vector3(lavaRiverBoxTranformComponent.Position.X, lavaRiverBoxTranformComponent.Position.Y, lavaRiverBoxTranformComponent.Position.Z),
                                            Quaternion.Identity, CollisionLayerMask.WaterTeam, PhysicsObjectType.River);


        RiverStateMachineComponent lavaRiverStateMachine = new RiverStateMachineComponent();
        RiverStateMachineComponent waterRiverStateMachine = new RiverStateMachineComponent();

        RiverComponent waterRiverComponent = new RiverComponent(waterRiverHandle, CollisionLayerMask.WaterTeam);
        RiverComponent lavaRiverComponent = new RiverComponent(lavaRiverHandle, CollisionLayerMask.FireTeam);

        waterRiver.Set(waterRiverTransformComponent);
        waterRiver.Set(waterRiverRenderInstanceComponent);
        waterRiver.Set(waterRiverStateMachine);
        waterRiver.Set(waterRiverComponent);
        waterRiver.Set(riverRenderKey);

        lavaRiver.Set(lavaRiverTranformComponent);
        lavaRiver.Set(lavaRiverRenderInstanceComponent);
        lavaRiver.Set(lavaRiverStateMachine);
        lavaRiver.Set(lavaRiverComponent);
        lavaRiver.Set(riverRenderKey);


        AreaComponent.Initialize(_world); // Entry point to initialize each area and all entities in it like forge, altar, etc.
        TerrainGenerator terrainGenerator = TerrainGenerator.Singleton;

        AreaComponent.FireAreaInstance.InitializeArea();
        AreaComponent.WaterAreaInstance.InitializeArea();
        AreaComponent.MiddleAreaInstance.InitializeArea();

        AddBoundary();
        AddLightening();

        // var ps = EntityFactory.CreateParticleSystem(new Vector3(-13f, 5f, 0f), Vector3.UnitY, 15f, 10f, 4f, .1f, Single.MaxValue, 5f, (float)Math.PI / 3, 1f, .05f);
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

        pl1.Set(pl1_c);
        pl2.Set(pl2_c);
        pl3.Set(pl3_c);
        pl4.Set(pl4_c);
        pl5.Set(pl5_c);
        pl6.Set(pl6_c);

        var redPointLight = _world.CreateEntity();
        redPointLight.Set(redPointLight_c);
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
        // This function is called when the map is restarted or when the game is reset. So it should start on a clean slate.
        var physicsSimulation = PhysicsSimulation.Singleton;
        foreach (var entity in _world.GetEntities().With<StaticPhysicsComponent>().AsEnumerable())
        {
            physicsSimulation.RemoveStaticPhysicsEntity(entity);
        }

        foreach (var entity in _world.GetEntities().With<DynamicPhysicsComponent>().AsEnumerable())
        {
            physicsSimulation.RemoveDynamicPhysicsEntity(entity);
        }

        foreach (var entity in _world.GetEntities().With<KinematicPhysicsComponent>().AsEnumerable())
        {
            physicsSimulation.RemoveKinematicPhysicsEntity(entity);
        }

        foreach (var entity in _world.GetEntities().With<CharacterComponent>().AsEnumerable())
        {
            EntityFactory.DestroyCharacter(entity);
        }

        foreach (var entity in _world.GetEntities().With<ItemComponent>().AsEnumerable())
        {
            EntityFactory.DestoryItem(entity);
        }

        foreach (var entity in _world.GetEntities().With<MapComponent>().AsEnumerable())
            entity.Dispose();

        foreach (var entity in _world.GetEntities().With<AreaComponent>().AsEnumerable())
            entity.Dispose();

        foreach (var entity in _world.GetEntities().With<ForgeComponent>().AsEnumerable())
            entity.Dispose();

        foreach (var entity in _world.GetEntities().With<AltarComponent>().AsEnumerable())
            entity.Dispose();

        foreach (var entity in _world.GetEntities().With<DecorationComponent>().AsEnumerable())
            entity.Dispose();

        foreach (var entity in _world.GetEntities().With<TransformComponent>().AsEnumerable())
            entity.Dispose();

        foreach (var entity in _world.GetEntities().With<RenderComponent>().AsEnumerable())
            entity.Dispose();

        foreach (var entity in _world.GetEntities().With<RenderInstanceComponent>().AsEnumerable())
            entity.Dispose();

        foreach (var entity in _world.GetEntities().With<RenderKeyComponent>().AsEnumerable())
            entity.Dispose();

        foreach (var entity in _world.GetEntities().With<HaloComponent>().AsEnumerable())
            entity.Dispose();


    }

    

    
}