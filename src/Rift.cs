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
using System.Threading;
namespace Rift;

public class Rift : Game
{
    private GraphicsDeviceManager _graphics;
    // private GBuffer _gBuffer;
    private DX11Params _dx11Params;
    private CameraBuffer _camera;
    public static World World;

    private MovementSystemManager _movementSystem;

    private FullPassRenderer _renderSystem;


    private PhysicsSimulation _physicsSimulation;

    private CameraController _cameraController;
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
        InitializeAimen();
    }


    protected override void Update(GameTime gameTime)
    {
        KeyboardExtended.Update();

        GameState.GetGameStateFSM().UpdateState(gameTime);

        GameState.GetTutorialStateFSM().UpdateState(gameTime);

        if (GameState.GetGameStateFSM().CurrentState == EGameState.Playing ||
           (GameState.GetGameStateFSM().CurrentState == EGameState.Tutorial &&
           GameState.GetTutorialStateFSM().CurrentState != TutorialState.RestartMenu))
        {
            _cameraController.Update(gameTime);
            _movementSystem.MovementUpdateSystem.Update(gameTime);
        }

        _renderSystem.Update(gameTime);
        //_musicSystem.Update(gameTime);
        FMODManager.Instance.Update(gameTime);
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
        if (GameConfig.Graphics.skyBoxEnabled)
        {
            CubeMapLoader.Initialize();
        }

       
        GameState.Initialize(World);

        //DebugScreen.Initialize(_world); // must be done before all other render systems
        ItemServices.Initialize(World);
        ForgeServices.Initialize(World);
        MapServices.Initialize(World);
        DecorationComponent.Initialize();
        FMODManager.Initialize(World);
        PlayerServices.Initialize();

        _dx11Params = DX11Params.Singleton;
        _physicsSimulation = PhysicsSimulation.Singleton;

        CameraBuffer.Initialize(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);
         TextureLoader.Initialize();
        MaterialLoaderNew.Initialize();

        MaterialLoader.Initialize();
        AssetLoader.Initialize();
    }

    private void InitializeAimen()
    {
        Logger.SetActiveUser("Leroy");

        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = (int)GameConfig.Graphics.screenWidthDefault;
        _graphics.PreferredBackBufferHeight = (int)GameConfig.Graphics.screenHeightDefault;

        _graphics.ApplyChanges();

        World = new World();
        InitializeSingletons();

        _camera = CameraBuffer.Singleton;
        _cameraController = new CameraController(_camera, PlayerIndex.One);
        _renderSystem = new FullPassRenderer(World, _camera);
        _movementSystem = new MovementSystemManager(World);


        EntityFactory.Initialize(World);
        MapServices.InitializeWorld(World);

    }

    private void InitializeBruceSphereGrid()
    {
        Logger.SetActiveUser("Bruce");
        _graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;

        _graphics.ApplyChanges();

        World = new World();
        InitializeSingletons();



        _camera = new CameraBuffer(_dx11Params.Device, GraphicsDevice.Viewport.AspectRatio);


        _renderSystem = new FullPassRenderer(World, _camera);
        _movementSystem = new MovementSystemManager(World);


        EntityFactory.Initialize(World);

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

        var entity1 = World.CreateEntity();
        entity1.Set(pl1);

        PointLightComponent pl2 = new PointLightComponent(
            new Vector3(10f, 10.0f, -10f),
            new Vector3(1, 1, 1) * 30,
            1.0f,
            9.0f);

        var entity2 = World.CreateEntity();
        entity2.Set(pl2);

        PointLightComponent pl3 = new PointLightComponent(
            new Vector3(-10f, 10.0f, -10f),
            new Vector3(1, 1, 1) * 30,
            1.0f,
            9.0f);

        var entity3 = World.CreateEntity();
        entity3.Set(pl3);


        PointLightComponent pl4 = new PointLightComponent(
            new Vector3(10f, 10.0f, 10f),
            new Vector3(1, 1, 1) * 30,
            1.0f,
            9.0f);

        var entity4 = World.CreateEntity();
        entity4.Set(pl4);


        int rows = 7;
        int cols = 7;
        float spacing = 2.5f;
        Vector3 albedo = new Vector3(0.5f, 0.0f, 0.0f);
        float ao = 1.0f;


        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Vector3 Position = new Vector3(
                    (j - (cols / 2)) * spacing,
                    0.0f,
                    (i - (rows / 2)) * spacing
                );
                TransformComponent transform = new TransformComponent(Position, Matrix4x4.Identity, Vector3.One);

                string MaterialName = $"DebugMat_{i}_{j}";

                float metallic = (float)i / (float)rows;
                float roughness = (float)j / (float)cols;
                roughness = Math.Clamp(roughness, 0.05f, 1.0f);

                MaterialData data = new MaterialData
                {
                    Albedo = albedo,
                    AmbientOcclusion = ao,
                    Metallic = metallic,
                    Roughness = roughness,
                };

                AssetLoader.Singleton.AddMaterial(MaterialName, data);


                RenderInstanceComponent renderInstance = new RenderInstanceComponent(renderComponent, MaterialName);

                Entity entity = World.CreateEntity();
                entity.Set(renderKey);
                entity.Set(transform);
                entity.Set(renderInstance);
            }
        }
    }
}
