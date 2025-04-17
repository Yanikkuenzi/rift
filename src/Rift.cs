﻿using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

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
using BepuPhysics.Collidables;
using Rift.Components;
using Matrix4x4 = System.Numerics.Matrix4x4;
using Vector3 = System.Numerics.Vector3;
using Quaternion = System.Numerics.Quaternion;
using System;
using System.Data;

using SharpDX.DirectWrite;
using Rift.Config;
using DefaultEcs;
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
        InitializeBruceSphereGrid();
    }


    protected override void Update(GameTime gameTime)
    {
        KeyboardExtended.Update();

        // GameState.GetGameStateFSM().UpdateState(gameTime);

        // if (GameState.GetGameStateFSM().CurrentState == EGameState.Playing)
        // {
        //     _movementSystem.Update(gameTime);
        // }

        _renderSystem.Update(gameTime);
        // _musicSystem.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _renderSystem.Draw(gameTime);
    }

    private void InitializeSingletons()
    {
        uint width = (uint)GraphicsDevice.PresentationParameters.BackBufferWidth;
        uint height = (uint)GraphicsDevice.PresentationParameters.BackBufferHeight;

        DX11Params.Initialize(Window.Handle, height, width, Window, _graphics);
        BufferManager.Initialize(); // Must be before Texture Loader & CubeMapLoader
        RenderTargetManager.Initialize();
        PhysicsSimulation.Initialize();
        ImGuiManager.Initialize();

        ShaderLoader.Initialize(); // Must be before Texture Loader & CubeMapLoader
        ModelLoader.Initialize();// Must be before Texture Loader & CubeMapLoader
        if (GameConfig.Graphics.skyBoxEnabled){
            CubeMapLoader.Initialize();
        }
        TextureLoader.Initialize();
        MaterialLoaderNew.Initialize();

        MaterialLoader.Initialize();
        AssetLoader.Initialize();
        // AudioLoader.Initialize();
        // GameState.Initialize();
        // DebugScreen.Initialize(worldBuilder); // must be done before all other render systems
        // ItemServices.Initialize(worldBuilder);
        // ForgeServices.Initialize(worldBuilder);
        // MapServices.Initialize(worldBuilder);
        // DecorationComponent.Initialize();


        _dx11Params = DX11Params.Singleton;
        // _gBuffer = GBuffer.Singleton;
        _physicsSimulation = PhysicsSimulation.Singleton;
    }



    // private void InitializeAimen()
    // {
    //     Logger.SetActiveUser("Aimen");

    //     _graphics.IsFullScreen = false;
    //     _graphics.PreferredBackBufferWidth = 2500;
    //     _graphics.PreferredBackBufferHeight = 1000;

    //     _graphics.ApplyChanges();

    //     WorldBuilder worldBuilder = new WorldBuilder();
    //     InitializeSingletons(worldBuilder);

    //     _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);
    //     _renderSystem = new FullPassRenderer(worldBuilder, _camera);


    //     _movementSystem = new MovementSystemManager(worldBuilder);
    //     _world = worldBuilder.Build();
    //     _musicSystem = new MusicSystem(_world);

    //     EntityFactory.Initialize(_world);
    //     MapServices.InitializeWorld(_world);
    //     // Create shared render component

    //     var map = MapServices.Singleton;

    //     map.BuildMap();
    // }

    // private void InitializeMaddie()
    // {
    //     Logger.SetActiveUser("Maddie");

    //     _graphics.IsFullScreen = false;
    //     _graphics.PreferredBackBufferWidth = 2320;
    //     _graphics.PreferredBackBufferHeight = 1300;

    //     _graphics.ApplyChanges();

    //     WorldBuilder worldBuilder = new WorldBuilder();
    //     InitializeSingletons(worldBuilder);

    //     _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);
    //     _renderSystem = new FullPassRenderer(worldBuilder, _camera);


    //     _movementSystem = new MovementSystemManager(worldBuilder);
    //     _world = worldBuilder.Build();
    //     _musicSystem = new MusicSystem(_world);
    //     //MediaPlayer.Play(AudioLoader.Singleton.GetSong("MainTheme"));
    //     //MediaPlayer.IsRepeating = true;

    //     EntityFactory.Initialize(_world);
    //     MapServices.InitializeWorld(_world);

    //     // Create shared render component

    //     var map = MapServices.Singleton;

    //     map.BuildMap();
    //     //map.AddLightening();
    // }

    private void InitializeBruceSphereGrid()
        {
            Logger.SetActiveUser("Bruce");
            _graphics.IsFullScreen = false;
            _graphics.PreferredBackBufferWidth = 1920;
            _graphics.PreferredBackBufferHeight = 1080;

            _graphics.ApplyChanges();


            InitializeSingletons();

            _world = new World();

            _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);


            _renderSystem = new FullPassRenderer(_world, _camera);
            // _movementSystem = new MovementSystemManager(worldBuilder);

            // _world = worldBuilder.Build();
            // _musicSystem = new MusicSystem(_world);


            // EntityFactory.Initialize(_world);

            // Create shared render component
            RenderComponent renderComponent = new RenderComponent(
                            "Sphere",
                            "MatBlinn"
            );

            RenderKeyComponent renderKey = new RenderKeyComponent();
            renderKey.renderComponent = renderComponent;

            RenderComponent planeRenderComponent = new RenderComponent(
                    "plane",
                    "MatBlinn"
            );


            TransformComponent planeTransformComponent = new TransformComponent(
                           new Vector3(0f, .0f, 0.0f),
                           Matrix4x4.Identity,
                           new Vector3(7f)
            );

            RenderInstanceComponent planeRenderInstanceComponent = new RenderInstanceComponent
            (
                planeRenderComponent,
                "Blue"
            );

            PointLightComponent pl1 = new PointLightComponent(
                new Vector3(-10f, 10, 10f),
                new Vector3(1, 1, 1) * 30,
                1.0f,
                9.0f);

            var entity1 = _world.CreateEntity();
            entity1.Set(pl1);

            PointLightComponent pl2 = new PointLightComponent(
                new Vector3(10f, 10.0f, -10f),
                new Vector3(1, 1, 1) * 30,
                1.0f,
                9.0f);

            var entity2 = _world.CreateEntity();
            entity2.Set(pl2);

            PointLightComponent pl3 = new PointLightComponent(
                new Vector3(-10f, 10.0f, -10f),
                new Vector3(1, 1, 1) * 30,
                1.0f,
                9.0f);

            var entity3 = _world.CreateEntity();
            entity3.Set(pl3);


            PointLightComponent pl4 = new PointLightComponent(
                new Vector3(10f, 10.0f, 10f),
                new Vector3(1, 1, 1) * 30,
                1.0f,
                9.0f);

            var entity4 = _world.CreateEntity();
            entity4.Set(pl4);


            int rows = 7;
            int cols = 7;
            float spacing = 2.5f;
            Vector3 albedo = new Vector3(0.5f, 0.0f, 0.0f);
            float ao = 1.0f;


            for (int i = 0; i < rows; i ++){
                for (int j = 0; j < cols; j ++){
                    Vector3 Position = new Vector3(
                        (j - (cols / 2)) * spacing,
                        0.0f,
                        (i - (rows / 2)) * spacing
                    );
                    TransformComponent transform = new TransformComponent(Position, Matrix4x4.Identity, Vector3.One);

                    string MaterialName = $"DebugMat_{i}_{j}";

                    float metallic = (float) i / (float) rows;
                    float roughness = (float) j / (float) cols;
                    roughness = Math.Clamp(roughness, 0.05f, 1.0f);

                    MaterialData data = new MaterialData{
                        Albedo = albedo,
                        AmbientOcclusion = ao,
                        Metallic = metallic,
                        Roughness = roughness,
                    };

                    AssetLoader.Singleton.AddMaterial(MaterialName, data);


                    RenderInstanceComponent renderInstance = new RenderInstanceComponent(renderComponent, MaterialName);

                    Entity entity = _world.CreateEntity();
                    entity.Set(renderKey);
                    entity.Set(transform);
                    entity.Set(renderInstance);
                }
            }
        }

        // private void InitializeBruceBoxes()
        // {
        //     Logger.SetActiveUser("Bruce");
        //     _graphics.IsFullScreen = false;
        //     _graphics.PreferredBackBufferWidth = (int)GameConfig.Graphics.screenWidthDefault;
        //     _graphics.PreferredBackBufferHeight = (int) GameConfig.Graphics.screenHeightDefault;

        //     _graphics.ApplyChanges();


        //     WorldBuilder worldBuilder = new WorldBuilder();
        //     InitializeSingletons(worldBuilder);

        //     _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);
        //     _renderSystem = new FullPassRenderer(worldBuilder, _camera);
        //     _movementSystem = new MovementSystemManager(worldBuilder);

        //     _world = worldBuilder.Build();
        //     _musicSystem = new MusicSystem(_world);


        //     EntityFactory.Initialize(_world);

        //     // Create shared render component
        //     RenderComponent renderComponent = new RenderComponent(
        //                     "cube",
        //                     "MatBlinn"
        //     );

        //     RenderComponent planeRenderComponent = new RenderComponent(
        //             "PlaneGeometry",
        //             "MatBlinn"
        //     );


        //     TransformComponent planeTransformComponent = new TransformComponent(
        //                    new Vector3(0f, -0.5f, 0.0f),
        //                    Matrix4x4.Identity,
        //                    new Vector3(25f)
        //     );

        //     RenderInstanceComponent planeRenderInstanceComponent = new RenderInstanceComponent
        //     (
        //         planeRenderComponent,
        //         "Blue"
        //     );


        //     var plane = _world.CreateEntity();
        //     plane.Attach(planeRenderInstanceComponent);
        //     plane.Attach(planeTransformComponent);

        //     PointLightComponent pl1 = new PointLightComponent(
        //         new Vector3(-10f, 10, 10f),
        //         new Vector3(1, 1, 1) * 30,
        //         1.0f,
        //         9.0f);

        //     var entity1 = _world.CreateEntity();
        //     entity1.Attach(pl1);

        //     PointLightComponent pl2 = new PointLightComponent(
        //         new Vector3(10f, 10.0f, -10f),
        //         new Vector3(1, 1, 1) * 30,
        //         1.0f,
        //         9.0f);

        //     var entity2 = _world.CreateEntity();
        //     entity2.Attach(pl2);

        //     PointLightComponent pl3 = new PointLightComponent(
        //         new Vector3(-10f, 10.0f, -10f),
        //         new Vector3(1, 1, 1) * 30,
        //         1.0f,
        //         25.0f);

        //     var entity3 = _world.CreateEntity();
        //     entity3.Attach(pl3);


        //     PointLightComponent pl4 = new PointLightComponent(
        //         new Vector3(10f, 10.0f, 10f),
        //         new Vector3(1, 1, 1) * 30,
        //         1.0f,
        //         9.0f);

        //     var entity4 = _world.CreateEntity();
        //     entity4.Attach(pl4);


        //     int rows = 7;
        //     int cols = 7;
        //     float spacing = 4f;
        //     Vector3 albedo = new Vector3(0.5f, 0.0f, 0.0f);
        //     float ao = 1.0f;

        //     TransformComponent transformComponent1 = new TransformComponent( new Vector3(0, 1.5f, 0), Matrix4x4.Identity, new Vector3(0.5f));
        //     RenderInstanceComponent renderInstance1 = new RenderInstanceComponent(renderComponent, "Red");

        //     Entity block1 = _world.CreateEntity();
        //     block1.Attach(transformComponent1);
        //     block1.Attach(renderInstance1);

        //     TransformComponent transformComponent2 = new TransformComponent( new Vector3(2.0f, 0.0f, 1.0f), Matrix4x4.Identity, new Vector3(0.5f));
        //     RenderInstanceComponent renderInstance2 = new RenderInstanceComponent(renderComponent, "Yellow");
        //     Entity block2 = _world.CreateEntity();
        //     block2.Attach(transformComponent2);
        //     block2.Attach(renderInstance2);

        //     TransformComponent transformComponent3 = new TransformComponent( new Vector3(-1.0f, 0.0f, 2.0f), Matrix4x4.CreateRotationX(1.0472f) * Matrix4x4.CreateRotationZ(1.0472f), new Vector3(0.5f));
        //     RenderInstanceComponent renderInstance3 = new RenderInstanceComponent(renderComponent, "Green");
        //     Entity block3 = _world.CreateEntity();
        //     block3.Attach(transformComponent3);
        //     block3.Attach(renderInstance3);
        // }

   

    
}
