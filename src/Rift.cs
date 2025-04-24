﻿using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.ECS;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using Rift.Components.Render;

using Rift.RenderSystem;
using MonoGame.Extended.Input;
using Rift.Components.FiniteStateMachines;
using Rift.UpdateSystem.Systems;
using Rift.AudioSystem;
using Microsoft.VisualBasic.Devices;
using Microsoft.Xna.Framework.Media;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;



namespace Rift;

public class Rift : Game
{
    private GraphicsDeviceManager _graphics;
    // private GBuffer _gBuffer;
    private DX11Params _dx11Params;
    private CameraBuffer _camera;
    private World _world;

    private MovementSystemManager _movementSystem;

    private FullPassRenderer _renderSystem;


    private PhysicsSimulation _physicsSimulation;

    private MusicSystem _musicSystem;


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
        //InitializeAimen();
        InitializeMaddie();
        // In your Game class (or wherever you construct ImGuiInputManager)


    }


    protected override void Update(GameTime gameTime)
    {
        KeyboardExtended.Update();

        GameState.GetGameStateFSM().UpdateState(gameTime);

        GameState.GetTutorialStateFSM().UpdateState(gameTime);

        if (GameState.GetGameStateFSM().CurrentState == EGameState.Playing)
        {
            _movementSystem.Update(gameTime);
        }

        _renderSystem.Update(gameTime);
        _musicSystem.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        SuppressDraw();
        _renderSystem.Draw(gameTime);
    }

    private void InitializeSingletons(WorldBuilder worldBuilder)
    {
        uint width = (uint)GraphicsDevice.PresentationParameters.BackBufferWidth;
        uint height = (uint)GraphicsDevice.PresentationParameters.BackBufferHeight;

        DX11Params.Initialize(Window.Handle, height, width, Window, _graphics);

        BufferManager.Initialize();
        RenderTargetManager.Initialize();
        ImGuiManager.Initialize();
        PhysicsSimulation.Initialize();
        TextureLoader.Initialize();
        MaterialLoader.Initialize();
        ModelLoader.Initialize();
        Logger.Bruce("Shader").Information("hello");
        ShaderLoader.Initialize();
        AssetLoader.Initialize();
        AudioLoader.Initialize();
        GameState.Initialize();
        DebugScreen.Initialize(worldBuilder); // must be done before all other render systems
        ItemServices.Initialize(worldBuilder);
        ForgeServices.Initialize(worldBuilder);
        MapServices.Initialize(worldBuilder);
        DecorationComponent.Initialize();


        _dx11Params = DX11Params.Singleton;
        // _gBuffer = GBuffer.Singleton;
        _physicsSimulation = PhysicsSimulation.Singleton;

    }

   

    private void InitializeAimen()
    {
        Logger.SetActiveUser("Samuel");

        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;

        _graphics.ApplyChanges();

        WorldBuilder worldBuilder = new WorldBuilder();
        InitializeSingletons(worldBuilder);

        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);
        _renderSystem = new FullPassRenderer(worldBuilder, _camera);


        _movementSystem = new MovementSystemManager(worldBuilder);
        _world = worldBuilder.Build();
        _musicSystem = new MusicSystem(_world);

        EntityFactory.Initialize(_world);
        MapServices.InitializeWorld(_world);
        // Create shared render component

        var map = MapServices.Singleton;

        map.BuildMap();
    }

    private void InitializeMaddie()
    {
        Logger.SetActiveUser("Maddie");

        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 2500;
        _graphics.PreferredBackBufferHeight = 1000;

        _graphics.ApplyChanges();

        WorldBuilder worldBuilder = new WorldBuilder();
        InitializeSingletons(worldBuilder);

        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);
        _renderSystem = new FullPassRenderer(worldBuilder, _camera);


        _movementSystem = new MovementSystemManager(worldBuilder);
        _world = worldBuilder.Build();
        _musicSystem = new MusicSystem(_world);
        SoundEffectsSystem.Initialize(_world);
        EntityFactory.Initialize(_world);
        MapServices.InitializeWorld(_world);
        FMODExample.InitializeFMOD();
        // Create shared render component

        var map = MapServices.Singleton;

        map.BuildMap();

    }

   
}
