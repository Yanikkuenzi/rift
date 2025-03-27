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
                       new Vector3(GameConfig.Map.WIDTH, 1f, GameConfig.Map.LENGTH)
        );

        TransformComponent lowerWallTransformComponent = new TransformComponent(
                          new Vector3(GameConfig.Map.WIDTH + GameConfig.Map.WALLWIDTH, 0f, 0f),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.WALLWIDTH, 3f, GameConfig.Map.LENGTH)
        );

        TransformComponent upperWallTransformComponent = new TransformComponent(
                          new Vector3(-(GameConfig.Map.WIDTH + GameConfig.Map.WALLWIDTH), 0f, 0f),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.WALLWIDTH, 3f, GameConfig.Map.LENGTH)
        );

        TransformComponent rightWallTransformComponent = new TransformComponent(
                          new Vector3(0f, 0f, -(GameConfig.Map.LENGTH + GameConfig.Map.WALLWIDTH)),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.WIDTH, 3f, GameConfig.Map.WALLWIDTH)
        );

        TransformComponent leftWallTransformComponent = new TransformComponent(
                          new Vector3(0f, 0f, GameConfig.Map.LENGTH + GameConfig.Map.WALLWIDTH),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.WIDTH, 3f, GameConfig.Map.WALLWIDTH)
        );

        TransformComponent waterRiverTransformComponent = new TransformComponent(
                          new Vector3(0f, 0f, GameConfig.Map.RIVERS),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.WIDTH, 0.1f, GameConfig.Map.RIVERWIDTH)
        );

        TransformComponent lavaRiverTranformComponent = new TransformComponent(
                          new Vector3(0f, 0, -GameConfig.Map.RIVERS),
                          Matrix.Identity,
                          new Vector3(GameConfig.Map.WIDTH, 0.1f, GameConfig.Map.RIVERWIDTH)
        );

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

        var lavaRiver = _world.CreateEntity();
        lavaRiver.Attach(lavaRiverTranformComponent);

        AreaComponent fireArea = new AreaComponent(Rift.Enums.Areas.Fire);
        AreaComponent waterArea = new AreaComponent(Rift.Enums.Areas.Water);
        AreaComponent middleArea = new AreaComponent(Rift.Enums.Areas.Middle);

        var fire = _world.CreateEntity();
        fire.Attach(fireArea);

        var water = _world.CreateEntity();
        water.Attach(waterArea);

        var middle = _world.CreateEntity();
        middle.Attach(middleArea);

        RenderInstanceComponent mapRenderInstanceComponent = new RenderInstanceComponent(renderComponent, "DarkGray");

        var map = _world.CreateEntity();
        map.Attach(mapRenderInstanceComponent);
        map.Attach(mapComponent);
        map.Attach(mapStateMachine);
        map.Attach(mapTransformComponent);

        // Create transform components for instances
        TransformComponent playerTransformComponent1 = new TransformComponent(
                        new Vector3(GameConfig.Map.WIDTH - 5f, 10f, -(GameConfig.Map.RIVERS + 8f)),
                        Matrix.Identity,
                        new Vector3(0.5f)
        );

        TransformComponent playerTransformComponent2 = new TransformComponent(
                        new Vector3(GameConfig.Map.WIDTH - 5f, 10f, GameConfig.Map.RIVERS + 8f),
                        Matrix.Identity,
                        new Vector3(0.5f)
        );

        TransformComponent playerTransformComponent3 = new TransformComponent(
                       new Vector3(GameConfig.Map.WIDTH - 5f, 10f, -(GameConfig.Map.RIVERS + 12f)),
                       Matrix.Identity,
                       new Vector3(0.5f)
       );

        TransformComponent playerTransformComponent4 = new TransformComponent(
                        new Vector3(GameConfig.Map.WIDTH - 5f, 10f, GameConfig.Map.RIVERS + 12f),
                        Matrix.Identity,
                        new Vector3(0.5f)
        );


        RenderComponent characterRenderComponent = new RenderComponent(
                        "cube",
                        "MatBlinn"
        );

        EntityFactory.CreateCharacterEntity(playerTransformComponent1.Position, Matrix.Identity, playerTransformComponent1.Scale, "Fi'ya", Rift.Enums.Players.Player1, "Red", characterRenderComponent, true);
        EntityFactory.CreateCharacterEntity(playerTransformComponent2.Position, Matrix.Identity, playerTransformComponent2.Scale, "Woo'a", Rift.Enums.Players.Player2, "Blue", characterRenderComponent, true);
        EntityFactory.CreateCharacterEntity(playerTransformComponent3.Position, Matrix.Identity, playerTransformComponent3.Scale, "Fi'yo", Rift.Enums.Players.Player3, "Red", characterRenderComponent, true);
        EntityFactory.CreateCharacterEntity(playerTransformComponent4.Position, Matrix.Identity, playerTransformComponent4.Scale, "Woo'o", Rift.Enums.Players.Player4, "Blue", characterRenderComponent, true);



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

        // Some lights

        /* PointLightComponent pl1_c = new PointLightComponent(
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
        pl6.Attach(pl6_c);*/


        // Create forge components
        ForgeComponent forgeComponent1 = new ForgeComponent(Rift.Enums.ForgeTypes.BasicForge);
        ForgeComponent forgeComponent2 = new ForgeComponent(Rift.Enums.ForgeTypes.BasicForge);
        ForgeComponent forgeComponent3 = new ForgeComponent(Rift.Enums.ForgeTypes.BombForge);
        ForgeComponent forgeComponent4 = new ForgeComponent(Rift.Enums.ForgeTypes.BombForge);

        // Create forge fsm
        ForgeStateMachineComponent forgeFSM1 = new ForgeStateMachineComponent(Rift.Enums.ForgeTypes.BasicForge);
        ForgeStateMachineComponent forgeFSM2 = new ForgeStateMachineComponent(Rift.Enums.ForgeTypes.BasicForge);
        ForgeStateMachineComponent forgeFSM3 = new ForgeStateMachineComponent(Rift.Enums.ForgeTypes.BombForge);
        ForgeStateMachineComponent forgeFSM4 = new ForgeStateMachineComponent(Rift.Enums.ForgeTypes.BombForge);

        TransformComponent transformComponentForge1 = new TransformComponent(
                        new Vector3(-GameConfig.Map.WIDTH + GameConfig.Map.WALLWIDTH, 1f, -(GameConfig.Map.RIVERS + 7.0f)),
                        Matrix.Identity,
                        new Vector3(1f)
        );

        TransformComponent transformComponentForge2 = new TransformComponent(
                        new Vector3(-GameConfig.Map.WIDTH + GameConfig.Map.WALLWIDTH, 1f, GameConfig.Map.RIVERS + 7.0f),
                        Matrix.Identity,
                        new Vector3(1f)
        );

        TransformComponent transformComponentForge3 = new TransformComponent(
                        new Vector3(-GameConfig.Map.WIDTH, 1f, -(GameConfig.Map.RIVERS + 13.0f)),
                        Matrix.Identity,
                        new Vector3(1f)
        );

        TransformComponent transformComponentForge4 = new TransformComponent(
                        new Vector3(-GameConfig.Map.WIDTH, 1f, GameConfig.Map.RIVERS + 13.0f),
                        Matrix.Identity,
                        new Vector3(1f)
        );


        RenderInstanceComponent renderForgeInstanceComponent1 = new RenderInstanceComponent(renderComponent, "Red");
        RenderInstanceComponent renderForgeInstanceComponent2 = new RenderInstanceComponent(renderComponent, "Red");
        RenderInstanceComponent renderForgeInstanceComponent3 = new RenderInstanceComponent(renderComponent, "Blue");
        RenderInstanceComponent renderForgeInstanceComponent4 = new RenderInstanceComponent(renderComponent, "Blue");
        var entityForge1 = _world.CreateEntity();
        entityForge1.Attach(transformComponentForge1);
        entityForge1.Attach(renderForgeInstanceComponent1);
        entityForge1.Attach(forgeComponent1);
        entityForge1.Attach(forgeFSM1);

        var entityForge2 = _world.CreateEntity();
        entityForge2.Attach(transformComponentForge2);
        entityForge2.Attach(renderForgeInstanceComponent2);
        entityForge2.Attach(forgeComponent2);
        entityForge2.Attach(forgeFSM2);

        var entityForge3 = _world.CreateEntity();
        entityForge3.Attach(transformComponentForge3);
        entityForge3.Attach(renderForgeInstanceComponent3);
        entityForge3.Attach(forgeComponent3);
        entityForge3.Attach(forgeFSM3);

        var entityForge4 = _world.CreateEntity();
        entityForge4.Attach(transformComponentForge4);
        entityForge4.Attach(renderForgeInstanceComponent4);
        entityForge4.Attach(forgeComponent4);
        entityForge4.Attach(forgeFSM4);

        Box forgeBox = new Box(2 * transformComponentForge1.Scale.X, 2 * transformComponentForge1.Scale.Y, 2 * transformComponentForge1.Scale.Z);


        physicsSimulation.AddShape("forgeBox", forgeBox);


        physicsSimulation.AddStaticEntity(entityForge1, "forgeBox", new Vector3(transformComponentForge1.Position.X, transformComponentForge1.Position.Y, transformComponentForge1.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        physicsSimulation.AddStaticEntity(entityForge2, "forgeBox", new Vector3(transformComponentForge2.Position.X, transformComponentForge2.Position.Y, transformComponentForge2.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        physicsSimulation.AddStaticEntity(entityForge3, "forgeBox", new Vector3(transformComponentForge3.Position.X, transformComponentForge3.Position.Y, transformComponentForge3.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        physicsSimulation.AddStaticEntity(entityForge4, "forgeBox", new Vector3(transformComponentForge4.Position.X, transformComponentForge4.Position.Y, transformComponentForge4.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);


        TransformComponent transformComponentAltar = new TransformComponent(
                        new Vector3(0f, 0f, 0f),
                        Matrix.Identity,
                        new Vector3(2f, 0.1f, 2f)
        );

        AltarComponent altarComponent = new AltarComponent();
        AltarStateMachineComponent altarFSM = new AltarStateMachineComponent();
        RenderInstanceComponent altarRenderInstanceComponent = new RenderInstanceComponent(renderComponent, "DarkGray");

        var entityAltar = _world.CreateEntity();
        entityAltar.Attach(altarRenderInstanceComponent);
        entityAltar.Attach(transformComponentAltar);
        entityAltar.Attach(altarComponent);
        entityAltar.Attach(altarFSM);

        Box altarBox = new Box(0.5f * transformComponentAltar.Scale.X, 0.5f * transformComponentAltar.Scale.Y, 0.5f * transformComponentAltar.Scale.Z);
        physicsSimulation.AddShape("altarBox", altarBox);

        physicsSimulation.AddStaticEntity(entityAltar, "altarBox", new Vector3(transformComponentAltar.Position.X, transformComponentAltar.Position.Y, transformComponentAltar.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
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