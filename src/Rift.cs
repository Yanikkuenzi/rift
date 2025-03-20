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
using Rift.Input;

using CullMode = Vortice.Direct3D11.CullMode;
using FillMode = Vortice.Direct3D11.FillMode;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using System.IO;
using Rift.RenderSystem.Systems.DeferredRenderSystem.LightPass;
using Rift.Components;
using Rift.Components.Render;
using Rift.RenderSystem.Systems.UI;
using Rift.RenderSystem.Systems.DeferredRenderSystem;
using Rift.UpdateSystem.Systems;
using Rift.RenderSystem;
using Rift.Components.FiniteStateMachines;

namespace Rift;

public class Rift : Game
{
    private GraphicsDeviceManager _graphics;
    private GBuffer _gBuffer;
    private DX11Params _dx11Params;
    private CameraBuffer _camera;
    private World _world;
    private InputManager _inputManager;

    private FullPassRenderer _renderSystem;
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
        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;

        _graphics.ApplyChanges();

        // Initialize input manager
        _inputManager = new InputManager();

        InitializeDirectX();

        string projectDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;
        ShaderLoader shaderLoader = new ShaderLoader(_dx11Params.Device, projectDirectory);

        ModelLoader modelLoader = new ModelLoader(projectDirectory);

        WorldBuilder worldBuilder = new WorldBuilder();

        _gBuffer = new GBuffer(_dx11Params.Device,
                        (uint)GraphicsDevice.PresentationParameters.BackBufferWidth,
                        (uint)GraphicsDevice.PresentationParameters.BackBufferHeight);
        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);

        _renderSystem = new FullPassRenderer(_dx11Params, shaderLoader, worldBuilder, _gBuffer, _camera);


        // Add the player system with input manager
        worldBuilder.AddSystem(new PlayerSystem(_inputManager));
        worldBuilder.AddSystem(new MapSystem());
        worldBuilder.AddSystem(new AreaSystem());
        worldBuilder.AddSystem(new ItemSystem());

        _world = worldBuilder.Build();

        Components.Add(_world);


        // Create shared render component
        RenderComponent renderComponent = new RenderComponent(
                        modelLoader,
                        "cube",
                        shaderLoader,
                        "basicMat",
                        _dx11Params.Device
        );

        RenderComponent renderDonutComponent = new RenderComponent(
                        modelLoader,
                        "donut",
                        shaderLoader,
                        "basicMat",
                        _dx11Params.Device
        );

        RenderComponent mapRenderComponent = new RenderComponent(
                modelLoader,
                "map",
                shaderLoader,
                "basicMat",
                _dx11Params.Device
        );

        RenderComponent renderMonkeyComponent = new RenderComponent(
                        modelLoader,
                        "monkey",
                        shaderLoader,
                        "basicMat",
                        _dx11Params.Device
        );

        RenderComponent renderIcoComponent = new RenderComponent(
                        modelLoader,
                        "ico",
                        shaderLoader,
                        "basicMat",
                        _dx11Params.Device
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

        RenderInstanceComponent mapRenderInstanceComponent = new RenderInstanceComponent
        {
            RenderData = mapRenderComponent
        };

        var plane = _world.CreateEntity();
        plane.Attach(mapTransformComponent);
        plane.Attach(mapRenderInstanceComponent);
        plane.Attach(mapComponent);
        plane.Attach(mapStateMachine);


        AreaComponent fireArea = new AreaComponent(Enums.Areas.Fire, _world);
        AreaComponent waterArea = new AreaComponent(Enums.Areas.Water, _world);
        AreaComponent middleArea = new AreaComponent(Enums.Areas.Middle, _world);


        var fire = _world.CreateEntity();
        fire.Attach(fireArea);

        var water = _world.CreateEntity();
        water.Attach(waterArea);

        var middle = _world.CreateEntity();
        middle.Attach(middleArea);


        // Create shared render instance component
        RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent
        {
            RenderData = renderComponent
        };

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
            "igor",
            1
        );

        CharacterComponent characterComponent2 = new CharacterComponent(
            Enums.Players.Player2,
            "agua",
            1
        );

        // Create player state machines
        PlayerStateMachineComponent stateMachine1 = new PlayerStateMachineComponent(Enums.Players.Player1);
        PlayerStateMachineComponent stateMachine2 = new PlayerStateMachineComponent(Enums.Players.Player2);

        // Create player 1 entity with state machine
        var entity_player_1 = _world.CreateEntity();
        entity_player_1.Attach(transformComponent3);
        entity_player_1.Attach(renderInstanceComponent);
        entity_player_1.Attach(characterComponent1);
        entity_player_1.Attach(stateMachine1);

        // Create player 2 entity with state machine
        var entity_player_2 = _world.CreateEntity();
        entity_player_2.Attach(transformComponent4);
        entity_player_2.Attach(renderInstanceComponent);
        entity_player_2.Attach(characterComponent2);
        entity_player_2.Attach(stateMachine2);

        PointLightComponent pl2 = new PointLightComponent(
                        new Vector3(0.0f, 1.0f, 1.0f),
                        new Vector3(1.0f, 1.0f, 1.0f),
                        1.0f,
                        4.0f);

        var entity4 = _world.CreateEntity();
        entity4.Attach(pl2);


        SpotLightComponent sp = new SpotLightComponent(
            new Vector3(0.0f, 5.0f, 0.0f),
             new Vector3(0.0f, -1.0f, 0.0f),
              new Vector3(0.0f, 1.0f, 0.0f),
              0.866f,
              6,
              1.0f
            );

        var entity5 = _world.CreateEntity();
        entity5.Attach(sp);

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

    }

    protected override void Update(GameTime gameTime)
    {
        // Update input manager first
        _inputManager.Update(gameTime);

        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        _camera.UpdateCamera(deltaTime); // Update camera position based on input
        _renderSystem.Update(gameTime);
        _world.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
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

        try
        {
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
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ignored external exception: {ex.Message}");
        }
    }
}