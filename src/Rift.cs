using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.ECS;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using System;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using System.IO;
using Rift.Components;
using Rift.Components.Render;

using Rift.RenderSystem;
using MonoGame.Extended.Input;
using Rift.Backend;
using BepuPhysics.Collidables;
using BepuPhysics;
using BepuUtilities.Memory;
using BepuPhysics.CollisionDetection;
using Rift.Physics;
using System.Collections.Generic;
using System.Numerics;

using Quaternion = System.Numerics.Quaternion;
using Rift.Components.FiniteStateMachines;
using Rift.UpdateSystem.Systems;
using Rift.Config;
using ImGuiNET;

namespace Rift;

public class Rift : Game
{
    private GraphicsDeviceManager _graphics;
    private GBuffer _gBuffer;
    private DX11Params _dx11Params;
    private CameraBuffer _camera;
    private World _world;

    private MovementSystemManager _movementSystem;

    private BombSystem _bombSystem;
    private FullPassRenderer _renderSystem;


    private PhysicsSimulation _physicsSimulation;


    public Rift()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            GraphicsProfile = GraphicsProfile.HiDef,
            SynchronizeWithVerticalRetrace = true
        };

        Content.RootDirectory = "Content";
        IsFixedTimeStep = false;
        IsMouseVisible = true;

    }



    protected override void Initialize()
    {
        Logger.Initialize();
        InitializeMaddie();
        // In your Game class (or wherever you construct ImGuiInputManager)
        Window.TextInput += (sender, args) =>
        {
            if (!char.IsControl(args.Character))
                ImGui.GetIO().AddInputCharacter(args.Character);
        };

    }


    protected override void Update(GameTime gameTime)
    {
        KeyboardExtended.Update();

        if (GameState.GetGameStateFSM().CurrentState == EGameState.Playing){
            _movementSystem.Update(gameTime);
        }
        
        _renderSystem.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        SuppressDraw();
        _renderSystem.Draw(gameTime);
    }
    
    private void InitializeSingletons(WorldBuilder worldBuilder){
        uint width = (uint)GraphicsDevice.PresentationParameters.BackBufferWidth;
        uint height = (uint)GraphicsDevice.PresentationParameters.BackBufferHeight;
        
        DX11Params.Initialize(Window.Handle, height, width);
        PhysicsSimulation.Initialize();
        GBuffer.Initialize();
        TextureLoader.Initialize();
        MaterialLoader.Initialize();
        ModelLoader.Initialize();
        ShaderLoader.Initialize();
        AssetLoader.Initialize();
        GameState.Initialize();
        ItemServices.Initialize(worldBuilder);
        ForgeServices.Initialize(worldBuilder);


        _dx11Params = DX11Params.Singleton;
        _gBuffer = GBuffer.Singleton;
        _physicsSimulation = PhysicsSimulation.Singleton;
        
    }
    
    protected void InitializeYanik()
    {
        Logger.SetActiveUser("Yanik");
        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;

        _graphics.ApplyChanges();
        


        WorldBuilder worldBuilder = new WorldBuilder();
       InitializeSingletons(worldBuilder);
        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);
        _renderSystem = new FullPassRenderer( worldBuilder, _camera);
        _movementSystem = new MovementSystemManager(worldBuilder);

        _world = worldBuilder.Build();


        EntityFactory.Initialize(_world);
       
        // Create shared render component
        RenderComponent renderComponent = new RenderComponent(
                        "cube",
                        "MatBlinn"
        );

        RenderComponent planeRenderComponent = new RenderComponent(
                "plane",
                "MatBlinn"
        );


        TransformComponent planeTransformComponent = new TransformComponent(
                       new Vector3(0f, .0f, 0.0f),
                       Matrix.Identity,
                       new Vector3(7f)
        );

        RenderInstanceComponent planeRenderInstanceComponent = new RenderInstanceComponent
        (
            planeRenderComponent,
            "Blue"
        );

        var plane = _world.CreateEntity();
        plane.Attach(planeTransformComponent);
        plane.Attach(planeRenderInstanceComponent);

        PointLightComponent pl2 = new PointLightComponent(
                        new Vector3(0.0f, 2.0f, 1.0f),
                        new Vector3(1.0f, 1.0f, 1.0f),
                        1.0f,
                        9.0f);

        var entity4 = _world.CreateEntity();
        entity4.Attach(pl2);
        


        Capsule characterCapsule = new Capsule(.5f, 1.0f); // Height 2, radius 1
        Box groundBox = new Box(14, 1, 14);
        Box wall = new Box(0.5f, 0.5f, 0.5f);

        _physicsSimulation.AddShape("character", characterCapsule);
        _physicsSimulation.AddShape("groundBox", groundBox);
        _physicsSimulation.AddShape("wall", wall);

        _physicsSimulation.AddStaticEntity(plane, "groundBox", new Vector3(0, -1, 0), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

        EntityFactory.CreateItem(   
                        new Vector3(-2f, 0.25f, 1.0f),
                        Matrix.Identity,
                        new Vector3(0.25f),
                        new Vector3(-0.5f, .5f, 1.0f),
                        "wall",
                        "Red",
                        Enums.ItemTypes.Coal,
                        renderComponent
                        );


        EntityFactory.CreateCharacterEntity(
                        new Vector3(-0.5f, .5f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.5f),
                        "Fi'ya",
                        Enums.Players.Player1,
                        "Green",
                        renderComponent
                        );
        
        
        EntityFactory.CreateCharacterEntity(
                        new Vector3(0.5f, .5f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.5f),
                        "Woo'a",
                        Enums.Players.Player2,
                        "Red",
                        renderComponent,
                        true
                        );



      
    }

private void InitializeAimen()
    {
        Logger.SetActiveUser("Leroy");

        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 900;

        _graphics.ApplyChanges();

        
        WorldBuilder worldBuilder = new WorldBuilder();
        InitializeSingletons(worldBuilder);

        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);
        _renderSystem = new FullPassRenderer( worldBuilder, _camera);


        _movementSystem = new MovementSystemManager(worldBuilder);
        _world = worldBuilder.Build();

        EntityFactory.Initialize(_world);
        // Create shared render component

        RenderComponent renderComponent = new RenderComponent(
                 "cube",
                 "MatBlinn"
         );

        RenderComponent mapRenderComponent = new RenderComponent(
                "plane",
                "MatBlinn"
        );


        RenderInstanceComponent coalRenderInstanceComponent = new RenderInstanceComponent
        (
            renderComponent,
            "DarkGray"
        );

        RenderInstanceComponent ironRenderInstanceComponent = new RenderInstanceComponent
        (
            renderComponent,
            "Silver"
        );

        RenderInstanceComponent itemsRenderInstanceComponent = new RenderInstanceComponent
        (
            renderComponent,
            "GreenDark"
        );

        RenderInstanceComponent mapRenderInstanceComponent = new RenderInstanceComponent
       (
           mapRenderComponent,
           "Green"
       );

        RenderInstanceComponent renderForgeInstanceComponent = new RenderInstanceComponent
       (
          renderComponent,
           "BluePlastic"
       );

        RenderInstanceComponent renderBombForgeInstanceComponent = new RenderInstanceComponent
        (
           renderComponent,
            "RedMetal"
        );

        RenderInstanceComponent renderInstanceWaterComponent = new RenderInstanceComponent
        (
           renderComponent,
            "Blue"
        );

        RenderInstanceComponent renderInstanceFireComponent = new RenderInstanceComponent
       (
          renderComponent,
           "Red"
       );

        // ----------------------------------- Create map -----------------------------------
        MapStateMachineComponent mapStateMachine = new MapStateMachineComponent();


        MapComponent mapComponent = new MapComponent(
            _world,
            _physicsSimulation,
            itemsRenderInstanceComponent,
            coalRenderInstanceComponent,
            ironRenderInstanceComponent,
            AssetLoader.Singleton
        );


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
        //upperWall.Attach(renderInstanceComponent);

        var lowerWall = _world.CreateEntity();
        lowerWall.Attach(lowerWallTransformComponent);
        //lowerWall.Attach(renderInstanceComponent);

        var leftWall = _world.CreateEntity();
        leftWall.Attach(leftWallTransformComponent);
        //leftWall.Attach(renderInstance2Component);

        var rightWall = _world.CreateEntity();
        rightWall.Attach(rightWallTransformComponent);
        //rightWall.Attach(renderInstance2Component);

        var waterRiver = _world.CreateEntity();
        waterRiver.Attach(waterRiverTransformComponent);
        waterRiver.Attach(renderInstanceWaterComponent);

        var lavaRiver = _world.CreateEntity();
        lavaRiver.Attach(lavaRiverTranformComponent);
        lavaRiver.Attach(renderInstanceFireComponent);

        AreaComponent fireArea = new AreaComponent(Enums.Areas.Fire, _world, _physicsSimulation);
        AreaComponent waterArea = new AreaComponent(Enums.Areas.Water, _world, _physicsSimulation);
        AreaComponent middleArea = new AreaComponent(Enums.Areas.Middle, _world, _physicsSimulation);

        var fire = _world.CreateEntity();
        fire.Attach(fireArea);

        var water = _world.CreateEntity();
        water.Attach(waterArea);

        var middle = _world.CreateEntity();
        middle.Attach(middleArea);


        var map = _world.CreateEntity();
        map.Attach(mapRenderInstanceComponent);
        map.Attach(mapComponent);
        map.Attach(mapStateMachine);
        map.Attach(mapTransformComponent);
        map.Attach(mapRenderInstanceComponent);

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

        CharacterComponent characterComponent1 = new CharacterComponent(
            Enums.Players.Player1,
            Enums.Teams.FireTeam,
            "Fi'ya",
            1
        );

        CharacterComponent characterComponent2 = new CharacterComponent(
            Enums.Players.Player2,
            Enums.Teams.WaterTeam,
            "Woo'a",
            1
        );

        CharacterComponent characterComponent3 = new CharacterComponent(
            Enums.Players.Player3,
            Enums.Teams.FireTeam,
            "Fi'yo",
            1
        );

        CharacterComponent characterComponent4 = new CharacterComponent(
            Enums.Players.Player4,
            Enums.Teams.WaterTeam,
            "Woo'o",
            1
        );

        MovementComponent movementComponent1 = new MovementComponent(5f);
        MovementComponent movementComponent2 = new MovementComponent(5f);
        MovementComponent movementComponent3 = new MovementComponent(5f);
        MovementComponent movementComponent4 = new MovementComponent(5f);
        KeyboardControllerComponent keyboardControllerComponent = new KeyboardControllerComponent();
        GamepadControllerComponent gamepadControllerComponent1 = new GamepadControllerComponent(PlayerIndex.One);
        GamepadControllerComponent gamepadControllerComponent2 = new GamepadControllerComponent(PlayerIndex.Two);
        GamepadControllerComponent gamepadControllerComponent3 = new GamepadControllerComponent(PlayerIndex.Three);
        GamepadControllerComponent gamepadControllerComponent4 = new GamepadControllerComponent(PlayerIndex.Four);

        // Create entities
        var playerStateMachine1 = new PlayerStateMachineComponent(characterComponent1);
        var playerStateMachine2 = new PlayerStateMachineComponent(characterComponent2);
        var playerStateMachine3 = new PlayerStateMachineComponent(characterComponent3);
        var playerStateMachine4 = new PlayerStateMachineComponent(characterComponent4);

        // Create entities
        var player1 = _world.CreateEntity();
        player1.Attach(characterComponent1);
        player1.Attach(playerTransformComponent1);
        player1.Attach(renderInstanceFireComponent);
        player1.Attach(movementComponent1);
        player1.Attach(gamepadControllerComponent1);
        player1.Attach(playerStateMachine1);


        var player2 = _world.CreateEntity();
        player2.Attach(characterComponent2);
        player2.Attach(playerTransformComponent2);
        player2.Attach(renderInstanceWaterComponent);
        player2.Attach(movementComponent2);
        player2.Attach(keyboardControllerComponent);
        player2.Attach(playerStateMachine2);

        var player3 = _world.CreateEntity();
        player3.Attach(characterComponent3);
        player3.Attach(playerTransformComponent3);
        player3.Attach(renderInstanceFireComponent);
        player3.Attach(movementComponent3);
        player3.Attach(gamepadControllerComponent3);
        player3.Attach(playerStateMachine3);

        var player4 = _world.CreateEntity();
        player4.Attach(characterComponent4);
        player4.Attach(playerTransformComponent4);
        player4.Attach(renderInstanceWaterComponent);
        player4.Attach(movementComponent4);
        player4.Attach(gamepadControllerComponent4);
        player4.Attach(playerStateMachine4);


        Capsule characterCapsule1 = new Capsule(1 * playerTransformComponent1.Scale.X, 2 * playerTransformComponent1.Scale.Y);
        Capsule characterCapsule2 = new Capsule(1 * playerTransformComponent2.Scale.X, 2 * playerTransformComponent2.Scale.Y);
        Capsule characterCapsule3 = new Capsule(1 * playerTransformComponent3.Scale.X, 2 * playerTransformComponent3.Scale.Y);
        Capsule characterCapsule4 = new Capsule(1 * playerTransformComponent4.Scale.X, 2 * playerTransformComponent4.Scale.Y);

        Box groundBox = new Box(2 * mapTransformComponent.Scale.X, mapTransformComponent.Scale.Y, 2 * mapTransformComponent.Scale.Z);

        Box upperWallBox = new Box(2 * upperWallTransformComponent.Scale.X, 2 * upperWallTransformComponent.Scale.Y, 2 * upperWallTransformComponent.Scale.Z);
        Box lowerWallBox = new Box(2 * lowerWallTransformComponent.Scale.X, 2 * lowerWallTransformComponent.Scale.Y, 2 * lowerWallTransformComponent.Scale.Z);
        Box leftWallBox = new Box(2 * leftWallTransformComponent.Scale.X, 2 * leftWallTransformComponent.Scale.Y, 2 * leftWallTransformComponent.Scale.Z);
        Box rightWallBox = new Box(2 * rightWallTransformComponent.Scale.X, 2 * rightWallTransformComponent.Scale.Y, 2 * rightWallTransformComponent.Scale.Z);

        Box waterRiverBox = new Box(2 * waterRiverTransformComponent.Scale.X, 5f, 2 * waterRiverTransformComponent.Scale.Z);
        Box lavaRiverBox = new Box(2 * lavaRiverTranformComponent.Scale.X, 5f, 2 * lavaRiverTranformComponent.Scale.Z);

        _physicsSimulation.AddShape("character1", characterCapsule1);
        _physicsSimulation.AddShape("character2", characterCapsule2);
        _physicsSimulation.AddShape("character3", characterCapsule3);
        _physicsSimulation.AddShape("character4", characterCapsule4);

        _physicsSimulation.AddShape("groundBox", groundBox);

        _physicsSimulation.AddShape("upperWallBox", upperWallBox);
        _physicsSimulation.AddShape("lowerWallBox", lowerWallBox);
        _physicsSimulation.AddShape("leftWallBox", leftWallBox);
        _physicsSimulation.AddShape("rightWallBox", rightWallBox);
        _physicsSimulation.AddShape("waterRiverBox", waterRiverBox);
        _physicsSimulation.AddShape("lavaRiverBox", lavaRiverBox);


        _physicsSimulation.AddDynamicEntity(player1, "character1", new Vector3(playerTransformComponent1.Position.X, playerTransformComponent1.Position.Y, playerTransformComponent1.Position.Z), CollisionLayerMask.FireTeam | CollisionLayerMask.Character | CollisionLayerMask.Environment, PhysicsObjectType.Character);
        _physicsSimulation.AddDynamicEntity(player2, "character2", new Vector3(playerTransformComponent2.Position.X, playerTransformComponent2.Position.Y, playerTransformComponent2.Position.Z), CollisionLayerMask.WaterTeam | CollisionLayerMask.Character | CollisionLayerMask.Environment, PhysicsObjectType.Character);
        _physicsSimulation.AddDynamicEntity(player3, "character3", new Vector3(playerTransformComponent3.Position.X, playerTransformComponent3.Position.Y, playerTransformComponent3.Position.Z), CollisionLayerMask.FireTeam | CollisionLayerMask.Character | CollisionLayerMask.Environment, PhysicsObjectType.Character);
        _physicsSimulation.AddDynamicEntity(player4, "character4", new Vector3(playerTransformComponent4.Position.X, playerTransformComponent4.Position.Y, playerTransformComponent4.Position.Z), CollisionLayerMask.WaterTeam | CollisionLayerMask.Character | CollisionLayerMask.Environment, PhysicsObjectType.Character);
        _physicsSimulation.AddStaticEntity(map, "groundBox", new Vector3(mapTransformComponent.Position.X, mapTransformComponent.Position.Y, mapTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

        _physicsSimulation.AddStaticEntity(upperWall, "upperWallBox", new Vector3(upperWallTransformComponent.Position.X, upperWallTransformComponent.Position.Y, upperWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(lowerWall, "lowerWallBox", new Vector3(lowerWallTransformComponent.Position.X, lowerWallTransformComponent.Position.Y, lowerWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(leftWall, "leftWallBox", new Vector3(leftWallTransformComponent.Position.X, leftWallTransformComponent.Position.Y, leftWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(rightWall, "rightWallBox", new Vector3(rightWallTransformComponent.Position.X, rightWallTransformComponent.Position.Y, rightWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(waterRiver, "waterRiverBox", new Vector3(waterRiverTransformComponent.Position.X, waterRiverTransformComponent.Position.Y, waterRiverTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.FireTeam, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(lavaRiver, "lavaRiverBox", new Vector3(lavaRiverTranformComponent.Position.X, lavaRiverTranformComponent.Position.Y, lavaRiverTranformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.WaterTeam, PhysicsObjectType.Environment);

        // Some lights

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


        // Create forge components
        ForgeComponent forgeComponent1 = new ForgeComponent(Enums.ForgeTypes.BasicForge);
        ForgeComponent forgeComponent2 = new ForgeComponent(Enums.ForgeTypes.BasicForge);
        ForgeComponent forgeComponent3 = new ForgeComponent(Enums.ForgeTypes.BombForge);
        ForgeComponent forgeComponent4 = new ForgeComponent(Enums.ForgeTypes.BombForge);

        // Create forge fsm
        ForgeStateMachineComponent forgeFSM1 = new ForgeStateMachineComponent(Enums.ForgeTypes.BasicForge);
        ForgeStateMachineComponent forgeFSM2 = new ForgeStateMachineComponent(Enums.ForgeTypes.BasicForge);
        ForgeStateMachineComponent forgeFSM3 = new ForgeStateMachineComponent(Enums.ForgeTypes.BombForge);
        ForgeStateMachineComponent forgeFSM4 = new ForgeStateMachineComponent(Enums.ForgeTypes.BombForge);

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

        var entityForge1 = _world.CreateEntity();
        entityForge1.Attach(transformComponentForge1);
        entityForge1.Attach(renderForgeInstanceComponent);
        entityForge1.Attach(forgeComponent1);
        entityForge1.Attach(forgeFSM1);

        var entityForge2 = _world.CreateEntity();
        entityForge2.Attach(transformComponentForge2);
        entityForge2.Attach(renderForgeInstanceComponent);
        entityForge2.Attach(forgeComponent2);
        entityForge2.Attach(forgeFSM2);

        var entityForge3 = _world.CreateEntity();
        entityForge3.Attach(transformComponentForge3);
        entityForge3.Attach(renderBombForgeInstanceComponent);
        entityForge3.Attach(forgeComponent3);
        entityForge3.Attach(forgeFSM3);

        var entityForge4 = _world.CreateEntity();
        entityForge4.Attach(transformComponentForge4);
        entityForge4.Attach(renderBombForgeInstanceComponent);
        entityForge4.Attach(forgeComponent4);
        entityForge4.Attach(forgeFSM4);

        Box forgeBox_1 = new Box(2 * transformComponentForge1.Scale.X, 2 * transformComponentForge1.Scale.Y, 2 * transformComponentForge1.Scale.Z);
        Box forgeBox_2 = new Box(2 * transformComponentForge2.Scale.X, 2 * transformComponentForge2.Scale.Y, 2 * transformComponentForge2.Scale.Z);
        Box forgeBox_3 = new Box(2 * transformComponentForge3.Scale.X, 2 * transformComponentForge3.Scale.Y, 2 * transformComponentForge3.Scale.Z);
        Box forgeBox_4 = new Box(2 * transformComponentForge4.Scale.X, 2 * transformComponentForge4.Scale.Y, 2 * transformComponentForge4.Scale.Z);

        _physicsSimulation.AddShape("forgeBox_1", forgeBox_1);
        _physicsSimulation.AddShape("forgeBox_2", forgeBox_2);
        _physicsSimulation.AddShape("forgeBox_3", forgeBox_3);
        _physicsSimulation.AddShape("forgeBox_4", forgeBox_4);

        _physicsSimulation.AddStaticEntity(entityForge1, "forgeBox_1", new Vector3(transformComponentForge1.Position.X, transformComponentForge1.Position.Y, transformComponentForge1.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(entityForge2, "forgeBox_2", new Vector3(transformComponentForge2.Position.X, transformComponentForge2.Position.Y, transformComponentForge2.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(entityForge3, "forgeBox_3", new Vector3(transformComponentForge3.Position.X, transformComponentForge3.Position.Y, transformComponentForge3.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(entityForge4, "forgeBox_4", new Vector3(transformComponentForge4.Position.X, transformComponentForge4.Position.Y, transformComponentForge4.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);


        TransformComponent transformComponentAltar = new TransformComponent(
                        new Vector3(0f, 0f, 0f),
                        Matrix.Identity,
                        new Vector3(2f, 0.1f, 2f)
        );

        AltarComponent altarComponent = new AltarComponent();
        AltarStateMachineComponent altarFSM = new AltarStateMachineComponent();

        var entityAltar = _world.CreateEntity();
        entityAltar.Attach(coalRenderInstanceComponent);
        entityAltar.Attach(transformComponentAltar);
        entityAltar.Attach(altarComponent);
        entityAltar.Attach(altarFSM);

        Box altarBox = new Box(0.5f * transformComponentAltar.Scale.X, 0.5f * transformComponentAltar.Scale.Y, 0.5f * transformComponentAltar.Scale.Z);
        _physicsSimulation.AddShape("altarBox", altarBox);

        _physicsSimulation.AddStaticEntity(entityAltar, "altarBox", new Vector3(transformComponentAltar.Position.X, transformComponentAltar.Position.Y, transformComponentAltar.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);


        Box wall = new Box(0.5f, 0.5f, 0.5f);
        _physicsSimulation.AddShape("wall", wall);

        TransformComponent itemTransformComponent = new TransformComponent(
                        new Vector3(GameConfig.Map.WIDTH - 5f, 1f, -(GameConfig.Map.RIVERS + 8f)),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );
        ItemStateMachineComponent itemFSM = new ItemStateMachineComponent();
        ItemComponent itemComponent = new ItemComponent(Enums.ItemTypes.OrbLarge, _physicsSimulation);
        RenderInstanceComponent renderInstanceComponentCoal1 = new RenderInstanceComponent(renderComponent, "DarkGray");
        MovementComponent itemMovementComponent = new MovementComponent(0f);


        Entity newItem = _world.CreateEntity();
        newItem.Attach(itemTransformComponent);
        newItem.Attach(itemComponent);
        newItem.Attach(itemFSM);
        newItem.Attach(renderInstanceComponentCoal1);
        newItem.Attach(itemMovementComponent);


        _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(-2f, 0.25f, 1.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);

    }

    private void InitializeLeroy()
    {
        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 900;

        _graphics.ApplyChanges();

      

        WorldBuilder worldBuilder = new WorldBuilder();
       InitializeSingletons(worldBuilder);

      
        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);
        _renderSystem = new FullPassRenderer( worldBuilder, _camera);
        _movementSystem = new MovementSystemManager(worldBuilder);

        
        _world = worldBuilder.Build();




        MaterialData debugBlueMaterial = new MaterialData
        {
            Albedo = new Vector3(0.0f, 0.0f, 1.0f), // Blue color
            Opacity = 1.0f, // Fully opaque
            Normal = new Vector3(0.0f, 0.0f, 1.0f), // Default normal pointing up
            SpecularAlbedo = new Vector3(0.5f, 0.5f, 0.5f), // Medium specular reflection
            Shininess = 32.0f, // Moderate shininess
            AmbientOcclusion = 1.0f, // No occlusion
            Emission = new Vector3(0.0f, 0.0f, 0.0f) // No emission
        };


        // Create shared render component
        RenderComponent renderComponent = new RenderComponent(
                        "cube",
                        "MatBlinn"
        );


        MaterialData planeBlueMaterial = new MaterialData
        {
            Albedo = new Vector3(1.0f, 0.0f, 0.0f), // Blue color
            Opacity = 1.0f, // Fully opaque
            Normal = new Vector3(0.0f, 0.0f, 1.0f), // Default normal pointing up
            SpecularAlbedo = new Vector3(0.5f, 0.5f, 0.5f), // Medium specular reflection
            Shininess = 32.0f, // Moderate shininess
            AmbientOcclusion = 1.0f, // No occlusion
            Emission = new Vector3(0.0f, 0.0f, 0.0f) // No emission
        };

        RenderComponent planeRenderComponent = new RenderComponent(
                "plane",
                "MatBlinn"
        );


        TransformComponent planeTransformComponent = new TransformComponent(
                       new Vector3(0f, .0f, 0.0f),
                       Matrix.Identity,
                       new Vector3(7f)
        );

        RenderInstanceComponent planeRenderInstanceComponent = new RenderInstanceComponent
        (
            planeRenderComponent,
            "Blue"
        );

        var plane = _world.CreateEntity();
        plane.Attach(planeTransformComponent);
        plane.Attach(planeRenderInstanceComponent);

        // Create shared render instance component
        RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent
        (
           renderComponent,
            "Green"

        );

        // Create transform components for instances
        TransformComponent transformComponent1 = new TransformComponent(
                        new Vector3(-0.5f, .5f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.5f)
        );

        TransformComponent transformComponent2 = new TransformComponent(
                        new Vector3(0.5f, .5f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.5f)
        );

        MovementComponent movementComponent1 = new MovementComponent(5f);
        KeyboardControllerComponent keyboardControllerComponent = new KeyboardControllerComponent();
        CharacterComponent characterComponent1 = new CharacterComponent(Enums.Players.Player1, Enums.Teams.FireTeam,
            "Fi'ya",
            1
        );

        // Create entities
        /* var entity1 = _world.CreateEntity();
        entity1.Attach(transformComponent1);
        entity1.Attach(renderInstanceComponent);
        entity1.Attach(movementComponent1);
        entity1.Attach(keyboardControllerComponent);
        entity1.Attach(characterComponent1); */

        RenderInstanceComponent renderInstanceComponent2 = new RenderInstanceComponent(renderComponent, "Red");


        MovementComponent movementComponent2 = new MovementComponent(5f);
        GamepadControllerComponent gamepadControllerComponent = new GamepadControllerComponent();
        CharacterComponent characterComponent2 = new CharacterComponent(Enums.Players.Player2, Enums.Teams.WaterTeam,
            "Woo'a",
            1
        );
        // Create entities

        var entity2 = _world.CreateEntity();
        entity2.Attach(transformComponent2);
        entity2.Attach(renderInstanceComponent2);
        entity2.Attach(movementComponent2);
        entity2.Attach(gamepadControllerComponent);
        entity2.Attach(characterComponent2);
        // entity2.Attach(new KeyboardControllerComponent());

        // Create Altar
        AltarStateMachineComponent altarFSM = new AltarStateMachineComponent();

        TransformComponent transformComponentAltar = new TransformComponent(
                        new Vector3(3f, .5f, 3.0f),
                        Matrix.Identity,
                        new Vector3(0.5f)
        );

        AltarComponent altarComponent = new AltarComponent();

        var entity6 = _world.CreateEntity();
        entity6.Attach(transformComponentAltar);
        entity6.Attach(renderInstanceComponent);
        entity6.Attach(altarComponent);
        entity6.Attach(altarFSM);




        PointLightComponent pl2 = new PointLightComponent(
                        new Vector3(0.0f, 2.0f, 1.0f),
                        new Vector3(1.0f, 1.0f, 1.0f),
                        1.0f,
                        9.0f);

        var entity4 = _world.CreateEntity();
        entity4.Attach(pl2);

        TransformComponent itemTransformComponent = new TransformComponent(
                        new Vector3(-2f, 0.25f, 1.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );
        ItemStateMachineComponent itemFSM = new ItemStateMachineComponent();
        ItemComponent itemComponent = new ItemComponent(Enums.ItemTypes.OrbSmall, _physicsSimulation);


        RenderInstanceComponent itemsRenderInstanceComponent = new RenderInstanceComponent(renderComponent, "Green");


        MovementComponent itemMovementComponent = new MovementComponent(0f);

        Entity newItem = _world.CreateEntity();
        newItem.Attach(itemTransformComponent);
        newItem.Attach(itemComponent);
        newItem.Attach(itemFSM);
        newItem.Attach(itemsRenderInstanceComponent);
        newItem.Attach(itemMovementComponent);

        TransformComponent item2TransformComponent = new TransformComponent(
                        new Vector3(-0.5f, .5f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );

        ItemStateMachineComponent itemFSM2 = new ItemStateMachineComponent();
        ItemComponent itemComponent2 = new ItemComponent(Enums.ItemTypes.OrbLarge, _physicsSimulation);

        MovementComponent itemMovementComponent2 = new MovementComponent(0f);
        RenderInstanceComponent itemsRenderInstanceComponent2 = new RenderInstanceComponent(renderComponent, "Green");


        Entity newItem2 = _world.CreateEntity();
        newItem2.Attach(item2TransformComponent);
        newItem2.Attach(itemComponent2);
        newItem2.Attach(itemFSM2);
        newItem2.Attach(itemsRenderInstanceComponent2);
        newItem2.Attach(itemMovementComponent2);


        // 
        TransformComponent item3TransformComponent = new TransformComponent(
                new Vector3(-1.75f, 0.25f, 1.0f), // Position close to the first item (-2f, 0.25f, 1.0f)
                Matrix.Identity,
                new Vector3(0.25f)
);

        ItemStateMachineComponent itemFSM3 = new ItemStateMachineComponent();
        ItemComponent itemComponent3 = new ItemComponent(Enums.ItemTypes.OrbLarge, _physicsSimulation);
        MovementComponent itemMovementComponent3 = new MovementComponent(0f);
        RenderInstanceComponent itemsRenderInstanceComponent3 = new RenderInstanceComponent(renderComponent, "Blue"); // Changed to blue to differentiate

        Entity newItem3 = _world.CreateEntity();
        newItem3.Attach(item3TransformComponent);
        newItem3.Attach(itemComponent3);
        newItem3.Attach(itemFSM3);
        newItem3.Attach(itemsRenderInstanceComponent3);
        newItem3.Attach(itemMovementComponent3);

        // Add physics for the third item


        //

        var stateMachinePlayer1 = new PlayerStateMachineComponent(characterComponent1);
        var stateMachinePlayer2 = new PlayerStateMachineComponent(characterComponent2);

        Capsule characterCapsule = new Capsule(.5f, 1.0f); // Height 2, radius 1
        Box groundBox = new Box(14, 1, 14);
        Box wall = new Box(0.5f, 0.5f, 0.5f);

        _physicsSimulation.AddShape("character", characterCapsule);
        _physicsSimulation.AddShape("groundBox", groundBox);
        _physicsSimulation.AddShape("wall", wall);

        _physicsSimulation.AddKinematicEntity(newItem3, "wall", new Vector3(-1.75f, 0.25f, 1.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);

        _physicsSimulation.AddStaticEntity(plane, "groundBox", new Vector3(0, -1, 0), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        // _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(0.5f, .5f, 0.0f), Quaternion.Identity, true);
        _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(-0.5f, .5f, 1.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);

        //_physicsSimulation.AddDynamicEntity(entity1, "character", new Vector3(-0.5f, .5f, 0.0f), CollisionLayerMask.Character | CollisionLayerMask.Environment, PhysicsObjectType.Character);
        _physicsSimulation.AddDynamicEntity(entity2, "character", new Vector3(0.5f, .5f, 0.0f), CollisionLayerMask.Character | CollisionLayerMask.Environment, PhysicsObjectType.Character);

        //entity1.Attach(stateMachinePlayer1);
        entity2.Attach(stateMachinePlayer2);



    }

    private void InitializeSamuel()
    {
        Logger.SetActiveUser("Samuel");
        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 900;

        _graphics.ApplyChanges();
        // base.Initialize();




        WorldBuilder worldBuilder = new WorldBuilder();
        InitializeSingletons(worldBuilder);

        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);
        _renderSystem = new FullPassRenderer( worldBuilder, _camera);
        _movementSystem = new MovementSystemManager(worldBuilder);
        
        _world = worldBuilder.Build();


        EntityFactory.Initialize(_world);

        RenderComponent renderComponent = new RenderComponent(
                        "cube",
                        "MatBlinn"
        );

        RenderInstanceComponent itemsRenderInstanceComponent = new RenderInstanceComponent
        (
            renderComponent,
            "BluePlastic"
        );

        RenderInstanceComponent monkeyRenderInstanceComponent = new RenderInstanceComponent
        (
            renderComponent,
            "BluePlastic"
        );

        RenderInstanceComponent icoRenderInstanceComponent = new RenderInstanceComponent
        (
            renderComponent,
            "BluePlastic"
        );

        MapComponent mapComponent = new MapComponent(
            _world,
            _physicsSimulation,
            itemsRenderInstanceComponent,
            monkeyRenderInstanceComponent,
            icoRenderInstanceComponent, AssetLoader.Singleton
        );



        RenderComponent planeRenderComponent = new RenderComponent(
                "plane",
                "MatBlinn"
        );


        TransformComponent planeTransformComponent = new TransformComponent(
                       new Vector3(0f, .0f, 0.0f),
                       Matrix.Identity,
                       new Vector3(7f)
        );

        RenderInstanceComponent planeRenderInstanceComponent = new RenderInstanceComponent
        (
            planeRenderComponent,
            "Blue"
        );

        var plane = _world.CreateEntity();
        plane.Attach(planeTransformComponent);
        plane.Attach(planeRenderInstanceComponent);
        plane.Attach(mapComponent);

        // Create shared render instance component
        RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent
        (
           renderComponent,
            "Green"

        );

        // Create transform components for instances
        TransformComponent transformComponent1 = new TransformComponent(
                        new Vector3(-0.5f, .5f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.5f)
        );

        TransformComponent transformComponent2 = new TransformComponent(
                        new Vector3(0.5f, .5f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.5f)
        );

        MovementComponent movementComponent1 = new MovementComponent(5f);
        KeyboardControllerComponent keyboardControllerComponent = new KeyboardControllerComponent();
        CharacterComponent characterComponent1 = new CharacterComponent(Enums.Players.Player1, Enums.Teams.FireTeam,
            "Fi'ya",
            1
        );

        // Create entities
        var entity1 = _world.CreateEntity();
        entity1.Attach(transformComponent1);
        entity1.Attach(renderInstanceComponent);
        entity1.Attach(movementComponent1);
        entity1.Attach(keyboardControllerComponent);
        entity1.Attach(characterComponent1);

        RenderInstanceComponent renderInstanceComponent2 = new RenderInstanceComponent(renderComponent, "Red");


        MovementComponent movementComponent2 = new MovementComponent(5f);
        GamepadControllerComponent gamepadControllerComponent = new GamepadControllerComponent();
        CharacterComponent characterComponent2 = new CharacterComponent(Enums.Players.Player2, Enums.Teams.WaterTeam,
            "Woo'a",
            1
        );
        // Create entities

        var entity2 = _world.CreateEntity();
        entity2.Attach(transformComponent2);
        entity2.Attach(renderInstanceComponent2);
        entity2.Attach(movementComponent2);
        entity2.Attach(gamepadControllerComponent);
        entity2.Attach(characterComponent2);



        PointLightComponent pl2 = new PointLightComponent(
                        new Vector3(0.0f, 2.0f, 1.0f),
                        new Vector3(1.0f, 1.0f, 1.0f),
                        1.0f,
                        9.0f);

        var entity4 = _world.CreateEntity();
        entity4.Attach(pl2);

        TransformComponent itemTransformComponent = new TransformComponent(
                        new Vector3(-2f, 0.25f, 1.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );

        TransformComponent itemTransformComponent2 = new TransformComponent(
                        new Vector3(-4f, 0.25f, 1.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );

        TransformComponent itemTransformComponent3 = new TransformComponent(
                        new Vector3(-4f, 0.25f, 3.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );

        TransformComponent itemTransformComponent4 = new TransformComponent(
                        new Vector3(-2f, 0.25f, 3.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );

        TransformComponent itemTransformComponent5 = new TransformComponent(
                        new Vector3(0f, 0.25f, 3.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );

        TransformComponent itemTransformComponent6 = new TransformComponent(
                        new Vector3(2f, 0.25f, 3.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );

        ItemStateMachineComponent itemFSM = new ItemStateMachineComponent();
        ItemStateMachineComponent itemFSM2 = new ItemStateMachineComponent();
        ItemStateMachineComponent itemFSM3 = new ItemStateMachineComponent();
        ItemStateMachineComponent itemFSM4 = new ItemStateMachineComponent();
        ItemStateMachineComponent itemFSM5 = new ItemStateMachineComponent();
        ItemStateMachineComponent itemFSM6 = new ItemStateMachineComponent();

        ItemComponent itemComponent = new ItemComponent(Enums.ItemTypes.Coal, _physicsSimulation);
        ItemComponent itemComponent2 = new ItemComponent(Enums.ItemTypes.Coal, _physicsSimulation);
        ItemComponent itemComponent3 = new ItemComponent(Enums.ItemTypes.Coal, _physicsSimulation);
        ItemComponent itemComponent4 = new ItemComponent(Enums.ItemTypes.Coal, _physicsSimulation);
        ItemComponent itemComponent5 = new ItemComponent(Enums.ItemTypes.Iron, _physicsSimulation);
        ItemComponent itemComponent6 = new ItemComponent(Enums.ItemTypes.CrystalWeak, _physicsSimulation);

        // RenderInstanceComponent itemsRenderInstanceComponent = new RenderInstanceComponent
        // {
        //     RenderData = renderComponent
        // };

        RenderInstanceComponent renderInstanceComponentCoal1 = new RenderInstanceComponent(renderComponent, "DarkGray");
        RenderInstanceComponent renderInstanceComponentCoal2 = new RenderInstanceComponent(renderComponent, "DarkGray");
        RenderInstanceComponent renderInstanceComponentCoal3 = new RenderInstanceComponent(renderComponent, "DarkGray");
        RenderInstanceComponent renderInstanceComponentCoal4 = new RenderInstanceComponent(renderComponent, "DarkGray");
        RenderInstanceComponent renderInstanceComponentIron = new RenderInstanceComponent(renderComponent, "Silver");
        RenderInstanceComponent renderInstanceComponentSmallCrystal = new RenderInstanceComponent(renderComponent, "GreenDark");

        MovementComponent itemMovementComponent = new MovementComponent(0f);
        MovementComponent itemMovementComponent2 = new MovementComponent(0f);
        MovementComponent itemMovementComponent3 = new MovementComponent(0f);
        MovementComponent itemMovementComponent4 = new MovementComponent(0f);
        MovementComponent itemMovementComponent5 = new MovementComponent(0f);
        MovementComponent itemMovementComponent6 = new MovementComponent(0f);

        Entity newItem = _world.CreateEntity();
        newItem.Attach(itemTransformComponent);
        newItem.Attach(itemComponent);
        newItem.Attach(itemFSM);
        newItem.Attach(renderInstanceComponentCoal1);
        newItem.Attach(itemMovementComponent);

        Entity newItem2 = _world.CreateEntity();
        newItem2.Attach(itemTransformComponent2);
        newItem2.Attach(itemComponent2);
        newItem2.Attach(itemFSM2);
        newItem2.Attach(renderInstanceComponentCoal2);
        newItem2.Attach(itemMovementComponent2);

        Entity newItem3 = _world.CreateEntity();
        newItem3.Attach(itemTransformComponent3);
        newItem3.Attach(itemComponent3);
        newItem3.Attach(itemFSM3);
        newItem3.Attach(renderInstanceComponentCoal3);
        newItem3.Attach(itemMovementComponent3);

        Entity newItem4 = _world.CreateEntity();
        newItem4.Attach(itemTransformComponent4);
        newItem4.Attach(itemComponent4);
        newItem4.Attach(itemFSM4);
        newItem4.Attach(renderInstanceComponentCoal4);
        newItem4.Attach(itemMovementComponent4);

        Entity newItem5 = _world.CreateEntity();
        newItem5.Attach(itemTransformComponent5);
        newItem5.Attach(itemComponent5);
        newItem5.Attach(itemFSM5);
        newItem5.Attach(renderInstanceComponentIron);
        newItem5.Attach(itemMovementComponent5);

        Entity newItem6 = _world.CreateEntity();
        newItem6.Attach(itemTransformComponent6);
        newItem6.Attach(itemComponent6);
        newItem6.Attach(itemFSM6);
        newItem6.Attach(renderInstanceComponentSmallCrystal);
        newItem6.Attach(itemMovementComponent6);

        var stateMachinePlayer1 = new PlayerStateMachineComponent(characterComponent1);
        var stateMachinePlayer2 = new PlayerStateMachineComponent(characterComponent2);

        Capsule characterCapsule = new Capsule(1.0f, 2.0f); // Height 2, radius 1
        Box groundBox = new Box(14, 1, 14);
        Box forgeBox = new Box(1.0f, 1.0f, 1.0f);
        Box wall = new Box(0.5f, 0.5f, 0.5f);

        // Add forge transforms
        TransformComponent transformComponentForge1 = new TransformComponent(
                        new Vector3(5.0f, 0.5f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.75f)
        );

        TransformComponent transformComponentForge2 = new TransformComponent(
                        new Vector3(-5.0f, 0.5f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.75f)
        );

        TransformComponent transformComponentForge3 = new TransformComponent(
                        new Vector3(0.0f, 0.5f, 5.0f),
                        Matrix.Identity,
                        new Vector3(0.75f)
        );

        TransformComponent transformComponentForge4 = new TransformComponent(
                        new Vector3(0.0f, 0.5f, -5.0f),
                        Matrix.Identity,
                        new Vector3(0.75f)
        );

        RenderInstanceComponent renderInstanceComponentForge = new RenderInstanceComponent(renderComponent, "Purple");

        // Create forge components
        ForgeComponent forgeComponent1 = new ForgeComponent(Enums.ForgeTypes.BasicForge);
        ForgeComponent forgeComponent2 = new ForgeComponent(Enums.ForgeTypes.BasicForge);
        ForgeComponent forgeComponent3 = new ForgeComponent(Enums.ForgeTypes.BombForge);
        ForgeComponent forgeComponent4 = new ForgeComponent(Enums.ForgeTypes.BombForge);

        // Create forge fsm
        ForgeStateMachineComponent forgeFSM1 = new ForgeStateMachineComponent(Enums.ForgeTypes.BasicForge);
        ForgeStateMachineComponent forgeFSM2 = new ForgeStateMachineComponent(Enums.ForgeTypes.BasicForge);
        ForgeStateMachineComponent forgeFSM3 = new ForgeStateMachineComponent(Enums.ForgeTypes.BombForge);
        ForgeStateMachineComponent forgeFSM4 = new ForgeStateMachineComponent(Enums.ForgeTypes.BombForge);

        // Create forge entities
        var entityForge1 = _world.CreateEntity();
        entityForge1.Attach(transformComponentForge1);
        entityForge1.Attach(renderInstanceComponentForge);
        entityForge1.Attach(forgeComponent1);
        entityForge1.Attach(forgeFSM1);

        var entityForge2 = _world.CreateEntity();
        entityForge2.Attach(transformComponentForge2);
        entityForge2.Attach(renderInstanceComponentForge);
        entityForge2.Attach(forgeComponent2);
        entityForge2.Attach(forgeFSM2);

        var entityForge3 = _world.CreateEntity();
        entityForge3.Attach(transformComponentForge3);
        entityForge3.Attach(renderInstanceComponentForge);
        entityForge3.Attach(forgeComponent3);
        entityForge3.Attach(forgeFSM3);

        var entityForge4 = _world.CreateEntity();
        entityForge4.Attach(transformComponentForge4);
        entityForge4.Attach(renderInstanceComponentForge);
        entityForge4.Attach(forgeComponent4);
        entityForge4.Attach(forgeFSM4);


        _physicsSimulation.AddShape("character", characterCapsule);
        _physicsSimulation.AddShape("groundBox", groundBox);
        _physicsSimulation.AddShape("wall", wall);
        _physicsSimulation.AddShape("forgeBox", forgeBox);

        _physicsSimulation.AddStaticEntity(plane, "groundBox", new Vector3(0, -2, 0), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

        _physicsSimulation.AddStaticEntity(entityForge1, "forgeBox", new Vector3(5.0f, 0.5f, 0.0f), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(entityForge2, "forgeBox", new Vector3(-5.0f, 0.5f, 0.0f), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(entityForge3, "forgeBox", new Vector3(0.0f, 0.5f, 5.0f), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(entityForge4, "forgeBox", new Vector3(0.0f, 0.5f, -5.0f), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

        // _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(0.5f, .5f, 0.0f), Quaternion.Identity, true);
        //_physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(-0.5f, .5f, .0f));
        _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(-2f, 0.25f, 1.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);
        _physicsSimulation.AddKinematicEntity(newItem2, "wall", new Vector3(-4f, 0.25f, 1.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);
        _physicsSimulation.AddKinematicEntity(newItem3, "wall", new Vector3(-4f, 0.25f, 3.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);
        _physicsSimulation.AddKinematicEntity(newItem4, "wall", new Vector3(-2f, 0.25f, 3.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);
        _physicsSimulation.AddKinematicEntity(newItem5, "wall", new Vector3(0f, 0.25f, 3.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);
        _physicsSimulation.AddKinematicEntity(newItem6, "wall", new Vector3(2f, 0.25f, 3.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);

        _physicsSimulation.AddDynamicEntity(entity1, "character", new Vector3(-0.5f, .5f, 0.0f), CollisionLayerMask.Character | CollisionLayerMask.Environment, PhysicsObjectType.Character);
        _physicsSimulation.AddDynamicEntity(entity2, "character", new Vector3(0.5f, .5f, 0.0f), CollisionLayerMask.Character | CollisionLayerMask.Environment, PhysicsObjectType.Character);

        entity1.Attach(stateMachinePlayer1);
        entity2.Attach(stateMachinePlayer2);
    }
    private void InitializeBruce(){
        Logger.SetActiveUser("Bruce");
        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;

        _graphics.ApplyChanges();


        WorldBuilder worldBuilder = new WorldBuilder();
        InitializeSingletons(worldBuilder);

        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);
        _renderSystem = new FullPassRenderer( worldBuilder, _camera);
        _movementSystem = new MovementSystemManager(worldBuilder);

        _world = worldBuilder.Build();


        EntityFactory.Initialize(_world);
       
        // Create shared render component
        RenderComponent renderComponent = new RenderComponent(
                        "cube",
                        "MatBlinn"
        );

        RenderComponent planeRenderComponent = new RenderComponent(
                "plane",
                "MatBlinn"
        );


        TransformComponent planeTransformComponent = new TransformComponent(
                       new Vector3(0f, .0f, 0.0f),
                       Matrix.Identity,
                       new Vector3(7f)
        );

        RenderInstanceComponent planeRenderInstanceComponent = new RenderInstanceComponent
        (
            planeRenderComponent,
            "Blue"
        );

        var plane = _world.CreateEntity();
        plane.Attach(planeTransformComponent);
        plane.Attach(planeRenderInstanceComponent);

        PointLightComponent pl2 = new PointLightComponent(
                        new Vector3(0.0f, 2.0f, 1.0f),
                        new Vector3(1.0f, 1.0f, 1.0f),
                        1.0f,
                        9.0f);

        var entity4 = _world.CreateEntity();
        entity4.Attach(pl2);




        Capsule characterCapsule = new Capsule(.5f, 1.0f); // Height 2, radius 1
        Box groundBox = new Box(14, 1, 14);
        Box wall = new Box(0.5f, 0.5f, 0.5f);
        Box wallTest = new Box(4, 4, 2);

        _physicsSimulation.AddShape("wallTest", wallTest);
        _physicsSimulation.AddShape("character", characterCapsule);
        _physicsSimulation.AddShape("groundBox", groundBox);
        _physicsSimulation.AddShape("wall", wall);

        _physicsSimulation.AddStaticEntity(plane, "groundBox", new Vector3(0, -1, 0), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        // _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(0.5f, .5f, 0.0f), Quaternion.Identity, true);

        EntityFactory.CreateItem(   
                        new Vector3(-2f, 0.25f, 1.0f),
                        Matrix.Identity,
                        new Vector3(0.25f),
                        new Vector3(-0.5f, .5f, 1.0f),
                        "wall",
                        "Red",
                        Enums.ItemTypes.Coal,
                        renderComponent
                        );


        EntityFactory.CreateCharacterEntity(
                        new Vector3(-0.5f, .5f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.5f),
                        "Fi'ya",
                        Enums.Players.Player1,
                        "Green",
                        renderComponent
                        );
        
        
        EntityFactory.CreateCharacterEntity(
                        new Vector3(0.5f, .5f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.5f),
                        "Woo'a",
                        Enums.Players.Player2,
                        "Red",
                        renderComponent,
                        true
                        );



        EntityFactory.CreateWall(    new Vector3(0f, 0, -2f),
                        Matrix.Identity,
                        new Vector3(2, 2, 1),
                        new Vector3(0, -2, -2),
                        "wallTest",
                        "Blue",
                        renderComponent
                        );
    }

    private void InitializeMaddie()
    {
        Logger.SetActiveUser("Maddie");

        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 900;

        _graphics.ApplyChanges();
        // base.Initialize();

        
        WorldBuilder worldBuilder = new WorldBuilder();
        InitializeSingletons(worldBuilder);

        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);
        _renderSystem = new FullPassRenderer( worldBuilder, _camera);


        _movementSystem = new MovementSystemManager(worldBuilder);
        _world = worldBuilder.Build();

        EntityFactory.Initialize(_world);
        // Create shared render component

        RenderComponent renderComponent = new RenderComponent(
                 "cube",
                 "MatBlinn"
         );

        RenderComponent mapRenderComponent = new RenderComponent(
                "plane",
                "MatBlinn"
        );


        RenderInstanceComponent coalRenderInstanceComponent = new RenderInstanceComponent
        (
            renderComponent,
            "DarkGray"
        );

        RenderInstanceComponent ironRenderInstanceComponent = new RenderInstanceComponent
        (
            renderComponent,
            "Silver"
        );

        RenderInstanceComponent itemsRenderInstanceComponent = new RenderInstanceComponent
        (
            renderComponent,
            "GreenDark"
        );

        RenderInstanceComponent mapRenderInstanceComponent = new RenderInstanceComponent
       (
           mapRenderComponent,
           "Green"
       );

        RenderInstanceComponent renderForgeInstanceComponent = new RenderInstanceComponent
       (
          renderComponent,
           "BluePlastic"
       );

        RenderInstanceComponent renderBombForgeInstanceComponent = new RenderInstanceComponent
        (
           renderComponent,
            "RedMetal"
        );

        RenderInstanceComponent renderInstanceWaterComponent = new RenderInstanceComponent
        (
           renderComponent,
            "Blue"
        );

        RenderInstanceComponent renderInstanceFireComponent = new RenderInstanceComponent
       (
          renderComponent,
           "Red"
       );

        // ----------------------------------- Create map -----------------------------------
        MapStateMachineComponent mapStateMachine = new MapStateMachineComponent();


        MapComponent mapComponent = new MapComponent(
            _world,
            _physicsSimulation,
            itemsRenderInstanceComponent,
            coalRenderInstanceComponent,
            ironRenderInstanceComponent,
            AssetLoader.Singleton
        );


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
        //upperWall.Attach(renderInstanceComponent);

        var lowerWall = _world.CreateEntity();
        lowerWall.Attach(lowerWallTransformComponent);
        //lowerWall.Attach(renderInstanceComponent);

        var leftWall = _world.CreateEntity();
        leftWall.Attach(leftWallTransformComponent);
        //leftWall.Attach(renderInstance2Component);

        var rightWall = _world.CreateEntity();
        rightWall.Attach(rightWallTransformComponent);
        //rightWall.Attach(renderInstance2Component);

        var waterRiver = _world.CreateEntity();
        waterRiver.Attach(waterRiverTransformComponent);
        waterRiver.Attach(renderInstanceWaterComponent);

        var lavaRiver = _world.CreateEntity();
        lavaRiver.Attach(lavaRiverTranformComponent);
        lavaRiver.Attach(renderInstanceFireComponent);

        AreaComponent fireArea = new AreaComponent(Enums.Areas.Fire, _world, _physicsSimulation, false);
        AreaComponent waterArea = new AreaComponent(Enums.Areas.Water, _world, _physicsSimulation, false);
        AreaComponent middleArea = new AreaComponent(Enums.Areas.Middle, _world, _physicsSimulation, false);

        var fire = _world.CreateEntity();
        fire.Attach(fireArea);

        var water = _world.CreateEntity();
        water.Attach(waterArea);

        var middle = _world.CreateEntity();
        middle.Attach(middleArea);


        var map = _world.CreateEntity();
        map.Attach(mapRenderInstanceComponent);
        map.Attach(mapComponent);
        map.Attach(mapStateMachine);
        map.Attach(mapTransformComponent);
        map.Attach(mapRenderInstanceComponent);

        // ----------------------------------- Create players -----------------------------------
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

       

        CharacterComponent characterComponent1 = new CharacterComponent(
            Enums.Players.Player1,
            Enums.Teams.FireTeam,
            "Fi'ya",
            1
        );

        CharacterComponent characterComponent2 = new CharacterComponent(
            Enums.Players.Player2,
            Enums.Teams.WaterTeam,
            "Woo'a",
            1
        );



        MovementComponent movementComponent1 = new MovementComponent(5f);
        MovementComponent movementComponent2 = new MovementComponent(5f);
        KeyboardControllerComponent keyboardControllerComponent = new KeyboardControllerComponent();
        GamepadControllerComponent gamepadControllerComponent1 = new GamepadControllerComponent(PlayerIndex.One);
        GamepadControllerComponent gamepadControllerComponent2 = new GamepadControllerComponent(PlayerIndex.Three);

        // Create entities
        var playerStateMachine1 = new PlayerStateMachineComponent(characterComponent1);
        var playerStateMachine2 = new PlayerStateMachineComponent(characterComponent2);

        // Create entities
        var player1 = _world.CreateEntity();
        player1.Attach(characterComponent1);
        player1.Attach(playerTransformComponent1);
        player1.Attach(renderInstanceFireComponent);
        player1.Attach(movementComponent1);
        player1.Attach(gamepadControllerComponent1);
        player1.Attach(playerStateMachine1);


        var player2 = _world.CreateEntity();
        player2.Attach(characterComponent2);
        player2.Attach(playerTransformComponent2);
        player2.Attach(renderInstanceWaterComponent);
        player2.Attach(movementComponent2);
        player2.Attach(keyboardControllerComponent);
        player2.Attach(playerStateMachine2);


        Capsule characterCapsule1 = new Capsule(1 * playerTransformComponent1.Scale.X, 2 * playerTransformComponent1.Scale.Y);
        Capsule characterCapsule2 = new Capsule(1 * playerTransformComponent2.Scale.X, 2 * playerTransformComponent2.Scale.Y);
       
        // ----------------------------------- Place Bombs -------------------------------------
        TransformComponent bombTransformComponent1 = new TransformComponent(
                        new Vector3(-2f, 0.25f, 1.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );
        TransformComponent bombTransformComponent2 = new TransformComponent(
                        new Vector3(2f, 0.25f, 1.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );
        TransformComponent bombTransformComponent3 = new TransformComponent(
                        new Vector3(-2f, 0.25f, -1.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );
        TransformComponent bombTransformComponent4 = new TransformComponent(
                        new Vector3(2f, 0.25f, -1.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );

        BombStateMachineComponent bombFSM1 = new BombStateMachineComponent();
        BombStateMachineComponent bombFSM2 = new BombStateMachineComponent();
        BombStateMachineComponent bombFSM3 = new BombStateMachineComponent();
        BombStateMachineComponent bombFSM4 = new BombStateMachineComponent();

        BombComponent bombComponent1 = new BombComponent(Enums.BombTypes.StandardBomb);
        BombComponent bombComponent2 = new BombComponent(Enums.BombTypes.StandardBomb);
        BombComponent bombComponent3 = new BombComponent(Enums.BombTypes.StandardBomb);
        BombComponent bombComponent4 = new BombComponent(Enums.BombTypes.StandardBomb);

        RenderInstanceComponent bombRenderInstanceComponent1 = new RenderInstanceComponent(renderComponent, "Green");
        RenderInstanceComponent bombRenderInstanceComponent2 = new RenderInstanceComponent(renderComponent, "Green");
        RenderInstanceComponent bombRenderInstanceComponent3 = new RenderInstanceComponent(renderComponent, "Green");
        RenderInstanceComponent bombRenderInstanceComponent4 = new RenderInstanceComponent(renderComponent, "Green");


        MovementComponent bombMovementComponent1 = new MovementComponent(0f);
        MovementComponent bombMovementComponent2 = new MovementComponent(0f);
        MovementComponent bombMovementComponent3 = new MovementComponent(0f);
        MovementComponent bombMovementComponent4 = new MovementComponent(0f);

        Entity newBomb1 = _world.CreateEntity();
        newBomb1.Attach(bombTransformComponent1);
        newBomb1.Attach(bombComponent1);
        newBomb1.Attach(bombFSM1);
        newBomb1.Attach(bombRenderInstanceComponent1);
        newBomb1.Attach(bombMovementComponent1);

        Entity newBomb2 = _world.CreateEntity();
        newBomb2.Attach(bombTransformComponent2);
        newBomb2.Attach(bombComponent2);
        newBomb2.Attach(bombFSM2);
        newBomb2.Attach(bombRenderInstanceComponent2);
        newBomb2.Attach(bombMovementComponent2);

        Entity newBomb3 = _world.CreateEntity();
        newBomb3.Attach(bombTransformComponent3);
        newBomb3.Attach(bombComponent3);
        newBomb3.Attach(bombFSM3);
        newBomb3.Attach(bombRenderInstanceComponent3);
        newBomb3.Attach(bombMovementComponent3);

        Entity newBomb4 = _world.CreateEntity();
        newBomb4.Attach(bombTransformComponent4);
        newBomb4.Attach(bombComponent4);
        newBomb4.Attach(bombFSM4);
        newBomb4.Attach(bombRenderInstanceComponent4);
        newBomb4.Attach(bombMovementComponent4);

        Box bomb = new Box(0.5f, 0.5f, 0.5f);
        _physicsSimulation.AddShape("bomb", bomb);
        _physicsSimulation.AddKinematicEntity(newBomb1, "bomb", new Vector3(-0.5f, .5f, 1.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor , PhysicsObjectType.Item);
        _physicsSimulation.AddKinematicEntity(newBomb2, "bomb", new Vector3(-0.5f, .5f, 1.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor , PhysicsObjectType.Item);
        _physicsSimulation.AddKinematicEntity(newBomb3, "bomb", new Vector3(-0.5f, .5f, 1.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor , PhysicsObjectType.Item);
        _physicsSimulation.AddKinematicEntity(newBomb4, "bomb", new Vector3(-0.5f, .5f, 1.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor , PhysicsObjectType.Item);


        // ----------------------------------- Create Physics -----------------------------------
        Box groundBox = new Box(2 * mapTransformComponent.Scale.X, mapTransformComponent.Scale.Y, 2 * mapTransformComponent.Scale.Z);

        Box upperWallBox = new Box(2 * upperWallTransformComponent.Scale.X, 2 * upperWallTransformComponent.Scale.Y, 2 * upperWallTransformComponent.Scale.Z);
        Box lowerWallBox = new Box(2 * lowerWallTransformComponent.Scale.X, 2 * lowerWallTransformComponent.Scale.Y, 2 * lowerWallTransformComponent.Scale.Z);
        Box leftWallBox = new Box(2 * leftWallTransformComponent.Scale.X, 2 * leftWallTransformComponent.Scale.Y, 2 * leftWallTransformComponent.Scale.Z);
        Box rightWallBox = new Box(2 * rightWallTransformComponent.Scale.X, 2 * rightWallTransformComponent.Scale.Y, 2 * rightWallTransformComponent.Scale.Z);

        Box waterRiverBox = new Box(2 * waterRiverTransformComponent.Scale.X, 5f, 2 * waterRiverTransformComponent.Scale.Z);
        Box lavaRiverBox = new Box(2 * lavaRiverTranformComponent.Scale.X, 5f, 2 * lavaRiverTranformComponent.Scale.Z);

        _physicsSimulation.AddShape("character1", characterCapsule1);
        _physicsSimulation.AddShape("character2", characterCapsule2);
        _physicsSimulation.AddShape("groundBox", groundBox);

        _physicsSimulation.AddShape("upperWallBox", upperWallBox);
        _physicsSimulation.AddShape("lowerWallBox", lowerWallBox);
        _physicsSimulation.AddShape("leftWallBox", leftWallBox);
        _physicsSimulation.AddShape("rightWallBox", rightWallBox);
        _physicsSimulation.AddShape("waterRiverBox", waterRiverBox);
        _physicsSimulation.AddShape("lavaRiverBox", lavaRiverBox);


        _physicsSimulation.AddDynamicEntity(player1, "character1", new Vector3(playerTransformComponent1.Position.X, playerTransformComponent1.Position.Y, playerTransformComponent1.Position.Z), CollisionLayerMask.FireTeam | CollisionLayerMask.Character | CollisionLayerMask.Environment, PhysicsObjectType.Character);
        _physicsSimulation.AddDynamicEntity(player2, "character2", new Vector3(playerTransformComponent2.Position.X, playerTransformComponent2.Position.Y, playerTransformComponent2.Position.Z), CollisionLayerMask.WaterTeam | CollisionLayerMask.Character | CollisionLayerMask.Environment, PhysicsObjectType.Character);
        _physicsSimulation.AddStaticEntity(map, "groundBox", new Vector3(mapTransformComponent.Position.X, mapTransformComponent.Position.Y, mapTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

        _physicsSimulation.AddStaticEntity(upperWall, "upperWallBox", new Vector3(upperWallTransformComponent.Position.X, upperWallTransformComponent.Position.Y, upperWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(lowerWall, "lowerWallBox", new Vector3(lowerWallTransformComponent.Position.X, lowerWallTransformComponent.Position.Y, lowerWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(leftWall, "leftWallBox", new Vector3(leftWallTransformComponent.Position.X, leftWallTransformComponent.Position.Y, leftWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(rightWall, "rightWallBox", new Vector3(rightWallTransformComponent.Position.X, rightWallTransformComponent.Position.Y, rightWallTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(waterRiver, "waterRiverBox", new Vector3(waterRiverTransformComponent.Position.X, waterRiverTransformComponent.Position.Y, waterRiverTransformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.FireTeam, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(lavaRiver, "lavaRiverBox", new Vector3(lavaRiverTranformComponent.Position.X, lavaRiverTranformComponent.Position.Y, lavaRiverTranformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.WaterTeam, PhysicsObjectType.Environment);

        // ----------------------------------- Create Lights -----------------------------------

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


        // ----------------------------------- Create Forges -----------------------------------
        ForgeComponent forgeComponent1 = new ForgeComponent(Enums.ForgeTypes.BasicForge);
        ForgeComponent forgeComponent2 = new ForgeComponent(Enums.ForgeTypes.BasicForge);
        ForgeComponent forgeComponent3 = new ForgeComponent(Enums.ForgeTypes.BombForge);
        ForgeComponent forgeComponent4 = new ForgeComponent(Enums.ForgeTypes.BombForge);

        // Create forge fsm
        ForgeStateMachineComponent forgeFSM1 = new ForgeStateMachineComponent(Enums.ForgeTypes.BasicForge);
        ForgeStateMachineComponent forgeFSM2 = new ForgeStateMachineComponent(Enums.ForgeTypes.BasicForge);
        ForgeStateMachineComponent forgeFSM3 = new ForgeStateMachineComponent(Enums.ForgeTypes.BombForge);
        ForgeStateMachineComponent forgeFSM4 = new ForgeStateMachineComponent(Enums.ForgeTypes.BombForge);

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

        var entityForge1 = _world.CreateEntity();
        entityForge1.Attach(transformComponentForge1);
        entityForge1.Attach(renderForgeInstanceComponent);
        entityForge1.Attach(forgeComponent1);
        entityForge1.Attach(forgeFSM1);

        var entityForge2 = _world.CreateEntity();
        entityForge2.Attach(transformComponentForge2);
        entityForge2.Attach(renderForgeInstanceComponent);
        entityForge2.Attach(forgeComponent2);
        entityForge2.Attach(forgeFSM2);

        var entityForge3 = _world.CreateEntity();
        entityForge3.Attach(transformComponentForge3);
        entityForge3.Attach(renderBombForgeInstanceComponent);
        entityForge3.Attach(forgeComponent3);
        entityForge3.Attach(forgeFSM3);

        var entityForge4 = _world.CreateEntity();
        entityForge4.Attach(transformComponentForge4);
        entityForge4.Attach(renderBombForgeInstanceComponent);
        entityForge4.Attach(forgeComponent4);
        entityForge4.Attach(forgeFSM4);

        Box forgeBox_1 = new Box(2 * transformComponentForge1.Scale.X, 2 * transformComponentForge1.Scale.Y, 2 * transformComponentForge1.Scale.Z);
        Box forgeBox_2 = new Box(2 * transformComponentForge2.Scale.X, 2 * transformComponentForge2.Scale.Y, 2 * transformComponentForge2.Scale.Z);
        Box forgeBox_3 = new Box(2 * transformComponentForge3.Scale.X, 2 * transformComponentForge3.Scale.Y, 2 * transformComponentForge3.Scale.Z);
        Box forgeBox_4 = new Box(2 * transformComponentForge4.Scale.X, 2 * transformComponentForge4.Scale.Y, 2 * transformComponentForge4.Scale.Z);

        _physicsSimulation.AddShape("forgeBox_1", forgeBox_1);
        _physicsSimulation.AddShape("forgeBox_2", forgeBox_2);
        _physicsSimulation.AddShape("forgeBox_3", forgeBox_3);
        _physicsSimulation.AddShape("forgeBox_4", forgeBox_4);

        _physicsSimulation.AddStaticEntity(entityForge1, "forgeBox_1", new Vector3(transformComponentForge1.Position.X, transformComponentForge1.Position.Y, transformComponentForge1.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(entityForge2, "forgeBox_2", new Vector3(transformComponentForge2.Position.X, transformComponentForge2.Position.Y, transformComponentForge2.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(entityForge3, "forgeBox_3", new Vector3(transformComponentForge3.Position.X, transformComponentForge3.Position.Y, transformComponentForge3.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        _physicsSimulation.AddStaticEntity(entityForge4, "forgeBox_4", new Vector3(transformComponentForge4.Position.X, transformComponentForge4.Position.Y, transformComponentForge4.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

        // ----------------------------------- Create Altar -----------------------------------

        TransformComponent transformComponentAltar = new TransformComponent(
                        new Vector3(0f, 0f, 0f),
                        Matrix.Identity,
                        new Vector3(2f, 0.1f, 2f)
        );

        AltarComponent altarComponent = new AltarComponent();
        AltarStateMachineComponent altarFSM = new AltarStateMachineComponent();

        var entityAltar = _world.CreateEntity();
        entityAltar.Attach(coalRenderInstanceComponent);
        entityAltar.Attach(transformComponentAltar);
        entityAltar.Attach(altarComponent);
        entityAltar.Attach(altarFSM);

        Box altarBox = new Box(0.5f * transformComponentAltar.Scale.X, 0.5f * transformComponentAltar.Scale.Y, 0.5f * transformComponentAltar.Scale.Z);
        _physicsSimulation.AddShape("altarBox", altarBox);

        _physicsSimulation.AddStaticEntity(entityAltar, "altarBox", new Vector3(transformComponentAltar.Position.X, transformComponentAltar.Position.Y, transformComponentAltar.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);


        Box wall = new Box(0.5f, 0.5f, 0.5f);
        _physicsSimulation.AddShape("wall", wall);

        TransformComponent itemTransformComponent = new TransformComponent(
                        new Vector3(GameConfig.Map.WIDTH - 5f, 1f, -(GameConfig.Map.RIVERS + 8f)),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );
        ItemStateMachineComponent itemFSM = new ItemStateMachineComponent();
        ItemComponent itemComponent = new ItemComponent(Enums.ItemTypes.OrbLarge, _physicsSimulation);
        RenderInstanceComponent renderInstanceComponentCoal1 = new RenderInstanceComponent(renderComponent, "DarkGray");
        MovementComponent itemMovementComponent = new MovementComponent(0f);


        Entity newItem = _world.CreateEntity();
        newItem.Attach(itemTransformComponent);
        newItem.Attach(itemComponent);
        newItem.Attach(itemFSM);
        newItem.Attach(renderInstanceComponentCoal1);
        newItem.Attach(itemMovementComponent);


        _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(-2f, 0.25f, 1.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);

    }
}
