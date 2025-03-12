using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.ECS;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Systems;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using System;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Direct3D;
using ImGuiNET;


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
using Rift.RenderSystem;

namespace Rift;

public class Rift : Game
{
    private GraphicsDeviceManager _graphics;
    private GBuffer _gBuffer;
    private DX11Params _dx11Params;
    private CameraBuffer _camera;
    private World _world;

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
        // base.Initialize();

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

        RenderComponent planeRenderComponent = new RenderComponent(
                modelLoader,
                "plane",
                shaderLoader,
                "basicMat",
                _dx11Params.Device
        );


        TransformComponent planeTransformComponent = new TransformComponent(
                       new Vector3(0f, .0f, 0.0f),
                       Matrix.Identity,
                       new Vector3(7f)
        );

        RenderInstanceComponent planeRenderInstanceComponent = new RenderInstanceComponent
        {
            RenderData = planeRenderComponent
        };

        var plane = _world.CreateEntity();
        plane.Attach(planeTransformComponent);
        plane.Attach(planeRenderInstanceComponent);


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

        // Create entities
        var entity1 = _world.CreateEntity();
        entity1.Attach(transformComponent1);
        entity1.Attach(renderInstanceComponent);

        var entity2 = _world.CreateEntity();
        entity2.Attach(transformComponent2);
        entity2.Attach(renderInstanceComponent);

        //PointLightComponent pl = new PointLightComponent(
        //                new Vector3(0.0f, 2.0f, 0.0f),
        //                new Vector3(1.0f, 1.0f, 1.0f),
        //        1.0f,
        //                4.0f);
        //var entity3 = _world.CreateEntity();
        //entity3.Attach(pl);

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


    }

    protected override void Update(GameTime gameTime)
    {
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
            Flags = SwapChainFlags.AllowModeSwitch
        };




        // **2. Create Device & SwapChain (1:1 with SharpDX)**
        using (IDXGIFactory2 factory = DXGI.CreateDXGIFactory2<IDXGIFactory2>(false))
        {
            D3D11.D3D11CreateDevice(
                null, // Default adapter
                DriverType.Hardware,
                DeviceCreationFlags.BgraSupport | DeviceCreationFlags.Debug,
                new[] { FeatureLevel.Level_11_1 },
                out ID3D11Device device
            );

            IDXGISwapChain1 swapChain = factory.CreateSwapChainForHwnd(device, Window.Handle, swapChainDesc);

            // **3. Retrieve Device Context**
            ID3D11DeviceContext context = device.ImmediateContext;



            // **5. Create GBuffer**
            _gBuffer = new GBuffer(device,
                width,
                height);

            // **6. Store references**
            _dx11Params = new DX11Params(device, swapChain, height, width);

            // **7. Set Viewport**
            _dx11Params.Context.RSSetViewport(0, 0, swapChainDesc.Width, swapChainDesc.Height, 0.0f, 1.0f);

            // **8. Create Rasterizer State (1:1 with SharpDX)**
            RasterizerDescription rasterDesc = new RasterizerDescription
            {
                CullMode = CullMode.Back,  // Back-face culling (like SharpDX)
                FillMode = FillMode.Solid, // Normal rendering mode (not wireframe)
            };

            ID3D11RasterizerState rasterizerState = _dx11Params.Device.CreateRasterizerState(rasterDesc);
            _dx11Params.Context.RSSetState(rasterizerState);


            {
                Console.WriteLine("Failed to switch to fullscreen mode.");
            }

        }
    }
}
