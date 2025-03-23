﻿﻿using Microsoft.Xna.Framework;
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

namespace Rift;

public class Rift : Game
{
    private GraphicsDeviceManager _graphics;
    private GBuffer _gBuffer;
    private DX11Params _dx11Params;
    private CameraBuffer _camera;
    private World _world;

    private MovementSystemManager _movementSystem;
    private ItemSystem _itemSystem;
    private FullPassRenderer _renderSystem;

    private AltarSystem _altarSystem;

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
        InitializeLeroy();
    }
    

    protected override void Update(GameTime gameTime)
    {
        KeyboardExtended.Update();

        _movementSystem.Update(gameTime);
        // _itemSystem.Update(gameTime);
        _renderSystem.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {   
        SuppressDraw();
        _renderSystem.Draw(gameTime);
    }

    private void InitializeDirectX()
    {
        Console.WriteLine("Initializing DirectX...");



        uint width = (uint)GraphicsDevice.PresentationParameters.BackBufferWidth;
        uint height = (uint)GraphicsDevice.PresentationParameters.BackBufferHeight;

        // **1. SwapChain Description (1:1 with SharpDX)**
        var swapChainDesc = new SwapChainDescription1
        {
            Width = width,
            Height = height,
            Format = Format.R8G8B8A8_UNorm,
            Stereo = false,
            SampleDescription = new SampleDescription(1, 0), // No MSAA
            BufferUsage = Usage.RenderTargetOutput,
            BufferCount = 5, // Same as SharpDX
            Scaling = Scaling.Stretch,
            SwapEffect = SwapEffect.FlipDiscard,
            AlphaMode = AlphaMode.Ignore,
            Flags = SwapChainFlags.None
        };


 try{
        using (IDXGIFactory2 factory = DXGI.CreateDXGIFactory2<IDXGIFactory2>(false))
        {
            IDXGIAdapter1 adapter = null;
            Console.WriteLine("Enumerating adapters:");

            for (uint i = 0; factory.EnumAdapters1(i, out var tempAdapter) != Vortice.DXGI.ResultCode.NotFound; i++)
            {
                var desc = tempAdapter.Description1;
                Console.WriteLine($"Adapter {i}: {desc.Description}");
                adapter = tempAdapter;
                break;
            }

            if (adapter == null)
            {
                Console.WriteLine("No hardware adapter found, falling back to default");
            }

            FeatureLevel[] featureLevels = new[] 
            {
                FeatureLevel.Level_11_1,
                FeatureLevel.Level_11_0,
                FeatureLevel.Level_10_1,
                FeatureLevel.Level_10_0
            };

            ID3D11Device device = null;

            var result = D3D11.D3D11CreateDevice(
                adapter,
                adapter == null ? DriverType.Hardware : DriverType.Unknown,
                DeviceCreationFlags.BgraSupport, 
                featureLevels,
                out device
            );

            if (result.Failure || device == null)
            {
                throw new InvalidOperationException("Could not create Direct3D11 device");
            }

            Console.WriteLine($"Device created successfully with feature level: {device.FeatureLevel}");
                
            IDXGISwapChain1 swapChain = factory.CreateSwapChainForHwnd(device, Window.Handle, swapChainDesc);

            ID3D11DeviceContext context = device.ImmediateContext;

            _dx11Params = new DX11Params(device, swapChain, height, width);

            // **5. Create GBuffer**
            _gBuffer = new GBuffer(device,
                width,
                height);

      
        }
          }catch (Exception ex)
        {
            Console.WriteLine($"Ignored external exception: {ex.Message}");
        }
    }
    protected void InitializeYanik()
    {
        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;

        _graphics.ApplyChanges();
        // base.Initialize();
        InitializeDirectX();

        string projectDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;

        AssetLoader assetLoader = new AssetLoader(_dx11Params, projectDirectory);

        _physicsSimulation = new PhysicsSimulation();

        WorldBuilder worldBuilder = new WorldBuilder();

        _gBuffer = new GBuffer(_dx11Params.Device,
                        (uint)GraphicsDevice.PresentationParameters.BackBufferWidth,
                        (uint)GraphicsDevice.PresentationParameters.BackBufferHeight);
        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);

        _renderSystem = new FullPassRenderer(_dx11Params, worldBuilder, _gBuffer, _camera, assetLoader);

        _movementSystem = new MovementSystemManager(worldBuilder, _physicsSimulation);
        _itemSystem = new ItemSystem();
        worldBuilder.AddSystem(_itemSystem);

        _world = worldBuilder.Build();

        Components.Add(_world);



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
                        "MatBlinn",
                        assetLoader
        );

        renderComponent.setMaterial(debugBlueMaterial);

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
                "MatBlinn",
                assetLoader
        );

        planeRenderComponent.setMaterial(planeBlueMaterial);

        TransformComponent planeTransformComponent = new TransformComponent(
                       new Vector3(0f, .0f, 0.0f),
                       Matrix.Identity,
                       new Vector3(7f)
        );

        RenderInstanceComponent planeRenderInstanceComponent = new RenderInstanceComponent
        (
            planeRenderComponent,
            assetLoader.GetMaterialIndex("Blue")
        );

        var plane = _world.CreateEntity();
        plane.Attach(planeTransformComponent);
        plane.Attach(planeRenderInstanceComponent);

        // Create shared render instance component
        RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent
        (
           renderComponent,
            assetLoader.GetMaterialIndex("Green")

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

        RenderInstanceComponent renderInstanceComponent2 = new RenderInstanceComponent(renderComponent, assetLoader.GetMaterialIndex("Red"));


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
        ItemStateMachineComponent itemFSM = new ItemStateMachineComponent();
        ItemComponent itemComponent = new ItemComponent(Enums.ItemTypes.Coal);

        RenderInstanceComponent itemsRenderInstanceComponent = new RenderInstanceComponent
        {
            RenderData = renderComponent
        };

        MovementComponent itemMovementComponent = new MovementComponent(0f);

        Entity newItem = _world.CreateEntity();
        newItem.Attach(itemTransformComponent);
        newItem.Attach(itemComponent);
        newItem.Attach(itemFSM);
        newItem.Attach(itemsRenderInstanceComponent);
        newItem.Attach(itemMovementComponent);

        var stateMachinePlayer1 = new PlayerStateMachineComponent(characterComponent1);
        var stateMachinePlayer2 = new PlayerStateMachineComponent(characterComponent2);

        Capsule characterCapsule = new Capsule(1.0f, 2.0f); // Height 2, radius 1
        Box groundBox = new Box(14, 1, 14);
        Box wall = new Box(0.5f, 0.5f, 0.5f);

        _physicsSimulation.AddShape("character", characterCapsule);
        _physicsSimulation.AddShape("groundBox", groundBox);
        _physicsSimulation.AddShape("wall", wall);

        // _physicsSimulation.AddStaticEntity(plane, "groundBox", new Vector3(0, -2, 0), Quaternion.Identity, false);
        // // _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(0.5f, .5f, 0.0f), Quaternion.Identity, true);
        // _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(-0.5f, .5f, .0f), true);

        // _physicsSimulation.AddDynamicEntity(entity1, "character", new Vector3(-0.5f, .5f, 0.0f), false);
        // _physicsSimulation.AddDynamicEntity(entity2, "character", new Vector3(0.5f, .5f, 0.0f), false);

        entity1.Attach(stateMachinePlayer1);
        entity2.Attach(stateMachinePlayer2);
    }

    private void InitializeAimen()
    {
        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;

        _graphics.ApplyChanges();
        // base.Initialize();
        InitializeDirectX();

        string projectDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;

        AssetLoader assetLoader = new AssetLoader(_dx11Params, projectDirectory);
        _physicsSimulation = new PhysicsSimulation();

        WorldBuilder worldBuilder = new WorldBuilder();

        _gBuffer = new GBuffer(_dx11Params.Device,
                        (uint)GraphicsDevice.PresentationParameters.BackBufferWidth,
                        (uint)GraphicsDevice.PresentationParameters.BackBufferHeight);
        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);

        _renderSystem = new FullPassRenderer(_dx11Params, worldBuilder, _gBuffer, _camera, assetLoader);


        worldBuilder.AddSystem(new MapSystem());
        worldBuilder.AddSystem(new AreaSystem());
        worldBuilder.AddSystem(new ItemSystem());

        _movementSystem = new MovementSystemManager(worldBuilder, _physicsSimulation);


        _world = worldBuilder.Build();

        Components.Add(_world);


        // Create shared render component

        RenderComponent renderDonutComponent = new RenderComponent(
                        "donut",
                        "basicMat",
                        assetLoader
        );

        RenderComponent mapRenderComponent = new RenderComponent(
                "map",
                "basicMat",
                assetLoader
        );

        RenderComponent renderMonkeyComponent = new RenderComponent(
                        "monkey",
                        "basicMat",
                        assetLoader
                );

        RenderComponent renderIcoComponent = new RenderComponent(
                        "ico",
                        "basicMat",
                        assetLoader
        );

        RenderComponent renderComponent = new RenderComponent(
                 "cube",
                 "MatBlinn",
                 assetLoader
         );

        RenderComponent planeRenderComponent = new RenderComponent(
                "plane",
                "MatBlinn",
                assetLoader
        );

        // Create map 
        MapStateMachineComponent mapStateMachine = new MapStateMachineComponent();

        RenderInstanceComponent itemsRenderInstanceComponent = new RenderInstanceComponent
        {
            RenderData = renderDonutComponent
        };

        RenderInstanceComponent monkeyRenderInstanceComponent = new RenderInstanceComponent
        {
            RenderData = renderMonkeyComponent
        };

        RenderInstanceComponent icoRenderInstanceComponent = new RenderInstanceComponent
        {
            RenderData = renderIcoComponent
        };

        MapComponent mapComponent = new MapComponent(
            _world,
            itemsRenderInstanceComponent,
            monkeyRenderInstanceComponent,
            icoRenderInstanceComponent
        );

        TransformComponent mapTransformComponent = new TransformComponent(
                       new Vector3(0f, .0f, 0.0f),
                       Matrix.Identity,
                       new Vector3(1f)
        );

        RenderInstanceComponent mapRenderInstanceComponent = new RenderInstanceComponent();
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

        AreaComponent fireArea = new AreaComponent(Enums.Areas.Fire, _world);
        AreaComponent waterArea = new AreaComponent(Enums.Areas.Water, _world);
        AreaComponent middleArea = new AreaComponent(Enums.Areas.Middle, _world);


        var fire = _world.CreateEntity();
        fire.Attach(fireArea);

        var water = _world.CreateEntity();
        water.Attach(waterArea);

        var middle = _world.CreateEntity();
        middle.Attach(middleArea);


        // Create shared render component


        renderComponent.setMaterial(debugBlueMaterial);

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



        planeRenderComponent.setMaterial(planeBlueMaterial);


        TransformComponent planeTransformComponent = new TransformComponent(
                       new Vector3(0f, .0f, 0.0f),
                       Matrix.Identity,
                       new Vector3(7f)
        );

        RenderInstanceComponent planeRenderInstanceComponent = new RenderInstanceComponent
        (
            planeRenderComponent,
            assetLoader.GetMaterialIndex("Blue")
        );

        var plane = _world.CreateEntity();
        plane.Attach(mapTransformComponent);
        plane.Attach(mapRenderInstanceComponent);
        plane.Attach(mapComponent);
        plane.Attach(mapStateMachine);
        plane.Attach(planeTransformComponent);
        plane.Attach(planeRenderInstanceComponent);

        // Create shared render instance component
        RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent
        (
           renderComponent,
            assetLoader.GetMaterialIndex("Green")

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

        TransformComponent transformComponent3 = new TransformComponent(
                        new Vector3(2.0f, 0.25f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );

        TransformComponent transformComponent4 = new TransformComponent(
                        new Vector3(2.0f, 0.25f, 2.0f),
                        Matrix.Identity,
                        new Vector3(0.25f)
        );

        CharacterComponent characterComponent1 = new CharacterComponent(
            Enums.Players.Player1,
            Enums.Teams.FireTeam,
            "igor",
            1
        );

        CharacterComponent characterComponent2 = new CharacterComponent(
            Enums.Players.Player2,
            Enums.Teams.WaterTeam,
            "agua",
            1
        );

        // Create player state machines
        PlayerStateMachineComponent stateMachine1 = new PlayerStateMachineComponent(characterComponent1);
        PlayerStateMachineComponent stateMachine2 = new PlayerStateMachineComponent(characterComponent2);

        // Create player 1 entity with state machine
        var entity_player_1 = _world.CreateEntity();
        entity_player_1.Attach(transformComponent3);
        entity_player_1.Attach(renderInstanceComponent);
        entity_player_1.Attach(characterComponent1);
        entity_player_1.Attach(stateMachine1);
        MovementComponent movementComponent = new MovementComponent(5f);
        KeyboardControllerComponent keyboardControllerComponent = new KeyboardControllerComponent();
        // Create entities
        var entity1 = _world.CreateEntity();
        entity1.Attach(transformComponent1);
        entity1.Attach(renderInstanceComponent);
        entity1.Attach(movementComponent);
        entity1.Attach(keyboardControllerComponent);

        RenderInstanceComponent renderInstanceComponent2 = new RenderInstanceComponent(renderComponent, assetLoader.GetMaterialIndex("Red"));


        MovementComponent movementComponent2 = new MovementComponent(5f);
        GamepadControllerComponent gamepadControllerComponent = new GamepadControllerComponent();
        // Create entities

        var entity2 = _world.CreateEntity();
        entity2.Attach(transformComponent2);
        entity2.Attach(renderInstanceComponent2);
        entity2.Attach(movementComponent2);
        entity2.Attach(gamepadControllerComponent);



        PointLightComponent pl2 = new PointLightComponent(
                        new Vector3(0.0f, 2.0f, 1.0f),
                        new Vector3(1.0f, 1.0f, 1.0f),
                        1.0f,
                        9.0f);

        var entity4 = _world.CreateEntity();
        entity4.Attach(pl2);

        // SpotLightComponent sp = new SpotLightComponent(
        //     new Vector3(0.0f, 5.0f, 0.0f),
        //      new Vector3(0.0f, -1.0f, 0.0f),
        //       new Vector3(0.0f, 1.0f, 0.0f),
        //       0.866f,
        //       6,
        //       1.0f
        //     );

        // var entity5 = _world.CreateEntity();
        // entity5.Attach(sp);

        var stateMachine = new PlayerStateMachineComponent(characterComponent1);

        //var entity5 = _world.CreateEntity();
        //entity5.Attach(sp);

        // Create an item
        ItemStateMachineComponent itemFSM = new ItemStateMachineComponent();
        TransformComponent itemTransform = new TransformComponent(
                        new Vector3(0.0f, 0.25f, 1.0f),
                        Matrix.Identity,
                        new Vector3(0.1f)
        );
        ItemComponent itemComponent = new ItemComponent(Enums.ItemTypes.Coal);

        Entity item = _world.CreateEntity();
        item.Attach(itemTransform);
        item.Attach(itemComponent);
        item.Attach(itemFSM);
        item.Attach(renderInstanceComponent);

        Capsule characterCapsule = new Capsule(1.0f, 2.0f); // Height 2, radius 1
        Box groundBox = new Box(14, 1, 14);
        Box wall = new Box(0.5f, 0.5f, 0.5f);

        _physicsSimulation.AddShape("character", characterCapsule);
        _physicsSimulation.AddShape("groundBox", groundBox);
        _physicsSimulation.AddShape("wall", wall);

        // _physicsSimulation.AddStaticEntity(plane, "groundBox", new Vector3(0, -2, 0), Quaternion.Identity, false);
        // _physicsSimulation.AddStaticEntity(entity2, "wall", new Vector3(0.5f, .5f, 0.0f), Quaternion.Identity, true);

        // _physicsSimulation.AddDynamicEntity(entity1, "character", new Vector3(-0.5f, .5f, 0.0f), false);
        // entity1.Attach(stateMachine);
    }

    private void InitializeLeroy()
    { _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;

        _graphics.ApplyChanges();
        // base.Initialize();
        InitializeDirectX();

        string projectDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;

        AssetLoader assetLoader = new AssetLoader(_dx11Params, projectDirectory);

        _physicsSimulation = new PhysicsSimulation();

        WorldBuilder worldBuilder = new WorldBuilder();

        _gBuffer = new GBuffer(_dx11Params.Device,
                        (uint)GraphicsDevice.PresentationParameters.BackBufferWidth,
                        (uint)GraphicsDevice.PresentationParameters.BackBufferHeight);
        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);

        _renderSystem = new FullPassRenderer(_dx11Params, worldBuilder, _gBuffer, _camera, assetLoader);

        _movementSystem = new MovementSystemManager(worldBuilder, _physicsSimulation);
        _itemSystem = new ItemSystem();
        worldBuilder.AddSystem(_itemSystem);

        _altarSystem = new AltarSystem(_physicsSimulation);

        worldBuilder.AddSystem(_altarSystem);

        _world = worldBuilder.Build();

        Components.Add(_world);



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
                        "MatBlinn",
                        assetLoader
        );

        renderComponent.setMaterial(debugBlueMaterial);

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
                "MatBlinn",
                assetLoader
        );

        planeRenderComponent.setMaterial(planeBlueMaterial);

        TransformComponent planeTransformComponent = new TransformComponent(
                       new Vector3(0f, .0f, 0.0f),
                       Matrix.Identity,
                       new Vector3(7f)
        );

        RenderInstanceComponent planeRenderInstanceComponent = new RenderInstanceComponent
        (
            planeRenderComponent,
            assetLoader.GetMaterialIndex("Blue")
        );

        var plane = _world.CreateEntity();
        plane.Attach(planeTransformComponent);
        plane.Attach(planeRenderInstanceComponent);

        // Create shared render instance component
        RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent
        (
           renderComponent,
            assetLoader.GetMaterialIndex("Green")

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

        RenderInstanceComponent renderInstanceComponent2 = new RenderInstanceComponent(renderComponent, assetLoader.GetMaterialIndex("Red"));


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
        ItemComponent itemComponent = new ItemComponent(Enums.ItemTypes.CrystalWeak);


        RenderInstanceComponent itemsRenderInstanceComponent = new RenderInstanceComponent(renderComponent, assetLoader.GetMaterialIndex("Green"));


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
        ItemComponent itemComponent2 = new ItemComponent(Enums.ItemTypes.CrystalStrong);
        
        MovementComponent itemMovementComponent2 = new MovementComponent(0f);
        RenderInstanceComponent itemsRenderInstanceComponent2 = new RenderInstanceComponent(renderComponent, assetLoader.GetMaterialIndex("Green"));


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
ItemComponent itemComponent3 = new ItemComponent(Enums.ItemTypes.CrystalStrong);
MovementComponent itemMovementComponent3 = new MovementComponent(0f);
RenderInstanceComponent itemsRenderInstanceComponent3 = new RenderInstanceComponent(renderComponent, assetLoader.GetMaterialIndex("Blue")); // Changed to blue to differentiate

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

        //_physicsSimulation.AddDynamicEntity(entity1, "character", new Vector3(-0.5f, .5f, 0.0f), CollisionLayerMask.Character| CollisionLayerMask.Environment, PhysicsObjectType.Character);
        _physicsSimulation.AddDynamicEntity(entity2, "character", new Vector3(0.5f, .5f, 0.0f), CollisionLayerMask.Character| CollisionLayerMask.Environment, PhysicsObjectType.Character);

        //entity1.Attach(stateMachinePlayer1);
        entity2.Attach(stateMachinePlayer2);

        

    }

    private void InitializeSamuel() 
    {
        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;

        _graphics.ApplyChanges();
        // base.Initialize();
        InitializeDirectX();

        string projectDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;

        AssetLoader assetLoader = new AssetLoader(_dx11Params, projectDirectory);

        _physicsSimulation = new PhysicsSimulation();

        WorldBuilder worldBuilder = new WorldBuilder();

        _gBuffer = new GBuffer(_dx11Params.Device,
                        (uint)GraphicsDevice.PresentationParameters.BackBufferWidth,
                        (uint)GraphicsDevice.PresentationParameters.BackBufferHeight);
        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);

        _renderSystem = new FullPassRenderer(_dx11Params, worldBuilder, _gBuffer, _camera, assetLoader);

        _movementSystem = new MovementSystemManager(worldBuilder, _physicsSimulation);
        _itemSystem = new ItemSystem();
        worldBuilder.AddSystem(_itemSystem);

        // Add forge system
        worldBuilder.AddSystem(new ForgeSystem());

        _world = worldBuilder.Build();

        Components.Add(_world);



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
                        "MatBlinn",
                        assetLoader
        );

        renderComponent.setMaterial(debugBlueMaterial);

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
                "MatBlinn",
                assetLoader
        );

        planeRenderComponent.setMaterial(planeBlueMaterial);

        TransformComponent planeTransformComponent = new TransformComponent(
                       new Vector3(0f, .0f, 0.0f),
                       Matrix.Identity,
                       new Vector3(7f)
        );

        RenderInstanceComponent planeRenderInstanceComponent = new RenderInstanceComponent
        (
            planeRenderComponent,
            assetLoader.GetMaterialIndex("Blue")
        );

        var plane = _world.CreateEntity();
        plane.Attach(planeTransformComponent);
        plane.Attach(planeRenderInstanceComponent);

        // Create shared render instance component
        RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent
        (
           renderComponent,
            assetLoader.GetMaterialIndex("Green")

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

        RenderInstanceComponent renderInstanceComponent2 = new RenderInstanceComponent(renderComponent, assetLoader.GetMaterialIndex("Red"));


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
        ItemStateMachineComponent itemFSM = new ItemStateMachineComponent();
        ItemComponent itemComponent = new ItemComponent(Enums.ItemTypes.Coal);

        RenderInstanceComponent itemsRenderInstanceComponent = new RenderInstanceComponent
        {
            RenderData = renderComponent
        };

        MovementComponent itemMovementComponent = new MovementComponent(0f);

        Entity newItem = _world.CreateEntity();
        newItem.Attach(itemTransformComponent);
        newItem.Attach(itemComponent);
        newItem.Attach(itemFSM);
        newItem.Attach(itemsRenderInstanceComponent);
        newItem.Attach(itemMovementComponent);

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
                        new Vector3(-10.0f, 0.5f, 0.0f),
                        Matrix.Identity,
                        new Vector3(0.75f)
        );


        RenderInstanceComponent renderInstanceComponentForge = new RenderInstanceComponent(renderComponent, assetLoader.GetMaterialIndex("Purple"));

        // Create forge components
        ForgeComponent forgeComponent1 = new ForgeComponent(Enums.ForgeTypes.BasicForge);
      


        // Create forge fsm
        ForgeStateMachineComponent forgeFSM1 = new ForgeStateMachineComponent(Enums.ForgeTypes.BasicForge);
 
    

        // Create forge entities
        var entityForge1 = _world.CreateEntity();
        entityForge1.Attach(transformComponentForge1);
        entityForge1.Attach(renderInstanceComponentForge);
        entityForge1.Attach(forgeComponent1);
        entity1.Attach(forgeFSM1);

      


        _physicsSimulation.AddShape("character", characterCapsule);
        _physicsSimulation.AddShape("groundBox", groundBox);
        _physicsSimulation.AddShape("wall", wall);
        _physicsSimulation.AddShape("forgeBox", forgeBox);

        _physicsSimulation.AddStaticEntity(plane, "groundBox", new Vector3(0, -2, 0), Quaternion.Identity);

        _physicsSimulation.AddStaticEntity(entityForge1, "forgeBox", new Vector3(5.0f, 0.5f, 0.0f), Quaternion.Identity);
        
  

        // _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(0.5f, .5f, 0.0f), Quaternion.Identity, true);
        _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(-0.5f, .5f, .0f));

        _physicsSimulation.AddDynamicEntity(entity1, "character", new Vector3(-0.5f, .5f, 0.0f));
        _physicsSimulation.AddDynamicEntity(entity2, "character", new Vector3(0.5f, .5f, 0.0f));

        entity1.Attach(stateMachinePlayer1);
        entity2.Attach(stateMachinePlayer2);
    }

    private void InitializeBruce(){
        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;

        _graphics.ApplyChanges();
        // base.Initialize();
        InitializeDirectX();

        string projectDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;

        AssetLoader assetLoader = new AssetLoader(_dx11Params, projectDirectory);

        _physicsSimulation = new PhysicsSimulation();

        WorldBuilder worldBuilder = new WorldBuilder();

        _gBuffer = new GBuffer(_dx11Params.Device,
                        (uint)GraphicsDevice.PresentationParameters.BackBufferWidth,
                        (uint)GraphicsDevice.PresentationParameters.BackBufferHeight);
        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);

        _renderSystem = new FullPassRenderer(_dx11Params, worldBuilder, _gBuffer, _camera, assetLoader);

        _movementSystem = new MovementSystemManager(worldBuilder, _physicsSimulation);
        _itemSystem = new ItemSystem();
        worldBuilder.AddSystem(_itemSystem);

        _world = worldBuilder.Build();

        Components.Add(_world);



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
                        "MatBlinn",
                        assetLoader
        );

        renderComponent.setMaterial(debugBlueMaterial);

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
                "MatBlinn",
                assetLoader
        );

        planeRenderComponent.setMaterial(planeBlueMaterial);

        TransformComponent planeTransformComponent = new TransformComponent(
                       new Vector3(0f, .0f, 0.0f),
                       Matrix.Identity,
                       new Vector3(7f)
        );

        RenderInstanceComponent planeRenderInstanceComponent = new RenderInstanceComponent
        (
            planeRenderComponent,
            assetLoader.GetMaterialIndex("Blue")
        );

        var plane = _world.CreateEntity();
        plane.Attach(planeTransformComponent);
        plane.Attach(planeRenderInstanceComponent);

        // Create shared render instance component
        RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent
        (
           renderComponent,
            assetLoader.GetMaterialIndex("Green")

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

        RenderInstanceComponent renderInstanceComponent2 = new RenderInstanceComponent(renderComponent, assetLoader.GetMaterialIndex("Red"));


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
        ItemStateMachineComponent itemFSM = new ItemStateMachineComponent();
        ItemComponent itemComponent = new ItemComponent(Enums.ItemTypes.Coal);


        RenderInstanceComponent itemsRenderInstanceComponent = new RenderInstanceComponent(renderComponent, assetLoader.GetMaterialIndex("Green"));


        MovementComponent itemMovementComponent = new MovementComponent(0f);

        Entity newItem = _world.CreateEntity();
        newItem.Attach(itemTransformComponent);
        newItem.Attach(itemComponent);
        newItem.Attach(itemFSM);
        newItem.Attach(itemsRenderInstanceComponent);
        newItem.Attach(itemMovementComponent);

        var stateMachinePlayer1 = new PlayerStateMachineComponent(characterComponent1);
        var stateMachinePlayer2 = new PlayerStateMachineComponent(characterComponent2);

        Capsule characterCapsule = new Capsule(.5f, 1.0f); // Height 2, radius 1
        Box groundBox = new Box(14, 1, 14);
        Box wall = new Box(0.5f, 0.5f, 0.5f);

        _physicsSimulation.AddShape("character", characterCapsule);
        _physicsSimulation.AddShape("groundBox", groundBox);
        _physicsSimulation.AddShape("wall", wall);

        _physicsSimulation.AddStaticEntity(plane, "groundBox", new Vector3(0, -1, 0), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);
        // _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(0.5f, .5f, 0.0f), Quaternion.Identity, true);
        _physicsSimulation.AddKinematicEntity(newItem, "wall", new Vector3(-0.5f, .5f, 1.0f), CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);

        _physicsSimulation.AddDynamicEntity(entity1, "character", new Vector3(-0.5f, .5f, 0.0f), CollisionLayerMask.Character| CollisionLayerMask.Environment, PhysicsObjectType.Character);
        _physicsSimulation.AddDynamicEntity(entity2, "character", new Vector3(0.5f, .5f, 0.0f), CollisionLayerMask.Character| CollisionLayerMask.Environment, PhysicsObjectType.Character);

        entity1.Attach(stateMachinePlayer1);
        entity2.Attach(stateMachinePlayer2);

        var wallEntity = _world.CreateEntity();

         RenderInstanceComponent wallRenderInsttanceComponent = new RenderInstanceComponent(renderComponent, assetLoader.GetMaterialIndex("Green"));
        TransformComponent wallTransformComponent = new TransformComponent(
                        new Vector3(0f, 0, -2f),
                        Matrix.Identity,
                        new Vector3(2, 2, 1)
        );
        wallEntity.Attach(wallRenderInsttanceComponent);
        wallEntity.Attach(wallTransformComponent);
        Box wallTest = new Box(4, 4, 2);
        _physicsSimulation.AddShape("wallTest", wallTest);
         _physicsSimulation.AddStaticEntity(wallEntity, "wallTest", new Vector3(0, -2, -2), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);


    }
}
