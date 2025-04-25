using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using ImGuiNET;
using Microsoft.VisualBasic.Devices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Win32;
using Viewport = Vortice.Mathematics.Viewport;
using ResultCode = Vortice.DXGI.ResultCode;
using Rift.Config;

namespace Rift.RenderSystem.Utils
{
    public class DX11Params : IDisposable
    {
        private static DX11Params _instance;

        public static DX11Params Singleton{
            get{
                if (_instance == null){
                    throw new System.Exception("DX11 Params not Initialized");
                }
                return _instance;
            }
        }

        private DX11Params(IntPtr hwnd, uint height, uint width, GameWindow window, GraphicsDeviceManager monogameDeviceManager){
            windowHandle = hwnd;
            Height = height;
            Width = width;
            _window = window;
            MonogameDeviceManager = monogameDeviceManager;
            isFullScreen = window.IsBorderless || monogameDeviceManager.IsFullScreen;
        }
        public static void Initialize(IntPtr hwnd, uint height, uint width, GameWindow window, GraphicsDeviceManager monogameDeviceManager){
            if (_instance != null){
                throw new InvalidOperationException("DX11 Params Is already Initialized");
            }
            _instance = new DX11Params(hwnd, height, width, window, monogameDeviceManager);
            _instance.InitalizeInternal();

        }

        private void InitalizeInternal(){
            AspectRatio = (float) Width / (float) Height;
            InitializeDirectX();
            BlendStates.Initialize(Singleton.Device);
            SamplerStates.Initialize(Singleton.Device);
            RasterizerStates.Initialize(Singleton.Device);
            DepthStencilStates.Initialize(Singleton.Device);

            _window.TextInput += (sender, args) =>
            {
                if (!char.IsControl(args.Character))
                    ImGui.GetIO().AddInputCharacter(args.Character);
            };
        }

        private GameWindow _window; 
        public IntPtr windowHandle {get; private set;}
        public ID3D11Device Device { get; private set; }
        public ID3D11DeviceContext Context { get; private set; }
        public IDXGISwapChain SwapChain { get; private set; }
        public ID3D11Texture2D BackBufferTexture { get; private set; }
        public ID3D11RenderTargetView BackBufferRTV { get; private set; }

        public GraphicsDeviceManager MonogameDeviceManager {get; private set;}
        public uint Height;
        public uint Width;

        public List<(int, int)> CurrentResolutions;
        public int CurrentResolutionIndex;
        private IDXGIAdapter4 currentAdapter;

        private IDXGIFactory6 factory;

        bool isFullScreen;
        private Point lastPosition;
        public float AspectRatio;
        public void Dispose()
        {
            BackBufferRTV?.Dispose();
            BackBufferTexture?.Dispose();
            SwapChain?.Dispose();
            Context?.Dispose();
            Device?.Dispose();
        }

        private void InitializeDirectX()
    {
        Logger.Maddie("DirectX").Information("Initializing DirectX");

            // **1. SwapChain Description (1:1 with SharpDX)**
            var swapChainDesc = new SwapChainDescription1
            {
                Width = Width,
                Height = Height,
                Format = Format.R8G8B8A8_UNorm,
                Stereo = false,
                SampleDescription = new SampleDescription(1, 0), // No MSAA
                BufferUsage = Usage.RenderTargetOutput,
                BufferCount = 3,
                Scaling = Scaling.Stretch,
                SwapEffect = SwapEffect.FlipDiscard,
                AlphaMode = AlphaMode.Ignore,
                Flags = SwapChainFlags.None
            };
            // **1. SwapChain Description (1:1 with SharpDX)**
            var swapChainDesc = new SwapChainDescription1
            {
                Width = Width,
                Height = Height,
                Format = Format.R8G8B8A8_UNorm,
                Stereo = false,
                SampleDescription = new SampleDescription(1, 0), // No MSAA
                BufferUsage = Usage.RenderTargetOutput,
                BufferCount = 3,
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
            try
            {
                using (IDXGIFactory2 factory = DXGI.CreateDXGIFactory2<IDXGIFactory2>(false))
                {
                    IDXGIAdapter1 adapter = null;

            Logger.Maddie("DirectX").Information("Enumerating Adapters:");
          
            
            for (uint i = 0; factory.EnumAdapterByGpuPreference<IDXGIAdapter4>(i, GpuPreference.HighPerformance, out var tempAdapter) != ResultCode.NotFound; i++)
            {
                var desc = tempAdapter.Description1;

                    if ((desc.Flags & AdapterFlags.Software) == 0) // ignore software adapters
                    {
                        Logger.Maddie("DirectX").Information($"Selected adapter: {desc.Description}");
                        currentAdapter = tempAdapter;
                        break;
                    }
                    }

            if (currentAdapter == null)
            {
                Logger.Maddie("DirectX").Warning("No adapter found, falling back to default.");

                    }
                    }

                    FeatureLevel[] featureLevels = new[]
                    {
                        FeatureLevel.Level_11_1,
                        FeatureLevel.Level_11_0,
                        FeatureLevel.Level_10_1,
                        FeatureLevel.Level_10_0
                    };
                    FeatureLevel[] featureLevels = new[]
                    {
                        FeatureLevel.Level_11_1,
                        FeatureLevel.Level_11_0,
                        FeatureLevel.Level_10_1,
                        FeatureLevel.Level_10_0
                    };

                    ID3D11Device device = null;
                    ID3D11Device device = null;

                    var result = D3D11.D3D11CreateDevice(
                        adapter,
                        adapter == null ? DriverType.Hardware : DriverType.Unknown,
                        DeviceCreationFlags.BgraSupport,
                        featureLevels,
                        out device
                    );
                    var result = D3D11.D3D11CreateDevice(
                        adapter,
                        adapter == null ? DriverType.Hardware : DriverType.Unknown,
                        DeviceCreationFlags.BgraSupport,
                        featureLevels,
                        out device
                    );

                    Device = device;
                    Device = device;

                    if (result.Failure || Device == null)
                    {
                        throw new InvalidOperationException("Could not create Direct3D11 device");
                    }
                    if (result.Failure || Device == null)
                    {
                        throw new InvalidOperationException("Could not create Direct3D11 device");
                    }

            Logger.Maddie("DirectX").Information($"Device created successfully with feature level: {device.FeatureLevel}");


                    SwapChain = factory.CreateSwapChainForHwnd(Device, windowHandle, swapChainDesc);

                    SwapChain = factory.CreateSwapChainForHwnd(Device, windowHandle, swapChainDesc);

                    Context = device.ImmediateContext;
                }
            }
            catch (Exception ex)
            {
                    Context = device.ImmediateContext;
                }
            }
            catch (Exception ex)
            {

            Logger.Maddie("DirectX").Error($"Ignored external exception: {ex.Message}");
        }

        BackBufferTexture = SwapChain.GetBuffer<ID3D11Texture2D>(0);
        BackBufferRTV = Device.CreateRenderTargetView(BackBufferTexture);
        UpdateCurrentAdapterResolutions();
        
        bool supported = Device.CheckFormatSupport(Format.R16G16B16A16_Float).HasFlag(FormatSupport.Texture2D);
        bool supported3 = Device.CheckFormatSupport(Format.R16G16_Float).HasFlag(FormatSupport.Texture2D);
        bool supported2 = Device.CheckFormatSupport(Format.D24_UNorm_S8_UInt).HasFlag(FormatSupport.DepthStencil);
        bool supporte4 = Device.CheckFormatSupport(Format.D32_Float_S8X24_UInt).HasFlag(FormatSupport.DepthStencil);
        bool supporte5 = Device.CheckFormatSupport(Format.D32_Float).HasFlag(FormatSupport.DepthStencil);
        bool supporte6 = Device.CheckFormatSupport(Format.D16_UNorm).HasFlag(FormatSupport.DepthStencil);

        

    }

        private void UpdateCurrentAdapterResolutions()
        {
            var result = new List<(int Width, int Height)>();
            result.Add(((int)GameConfig.Graphics.screenWidthDefault, (int)GameConfig.Graphics.screenHeightDefault));
        private void UpdateCurrentAdapterResolutions()
        {
            var result = new List<(int Width, int Height)>();
            result.Add(((int)GameConfig.Graphics.screenWidthDefault, (int)GameConfig.Graphics.screenHeightDefault));

            result.Add((3440, 1440));
            result.Add((2560, 1440));
            result.Add((3840, 2160));
            result.Add((3840, 2400));
            result.Add((3440, 1440));
            result.Add((2560, 1440));
            result.Add((3840, 2160));
            result.Add((3840, 2400));


            CurrentResolutions = result.ToList();
            CurrentResolutions = result.ToList();

        }
        }

        public void ToggleFullScreen()
        {
            if (!isFullScreen)
            {
                lastPosition = _window.Position;
                _window.IsBorderless = true;
                _window.Position = Point.Zero;
                MonogameDeviceManager.ApplyChanges();
                ResetResolution(3840, 2400);
                SwapChain.SetFullscreenState(true);
                isFullScreen = true;
            }
            else
            {
                _window.Position = lastPosition;
                _window.IsBorderless = false;
                MonogameDeviceManager.ApplyChanges();
                SwapChain.SetFullscreenState(false);
                ResetResolution(1920, 1080);
                isFullScreen = false;
            }

        }
        public void ToggleFullScreen()
        {
            if (!isFullScreen)
            {
                lastPosition = _window.Position;
                _window.IsBorderless = true;
                _window.Position = Point.Zero;
                MonogameDeviceManager.ApplyChanges();
                ResetResolution(3840, 2400);
                SwapChain.SetFullscreenState(true);
                isFullScreen = true;
            }
            else
            {
                _window.Position = lastPosition;
                _window.IsBorderless = false;
                MonogameDeviceManager.ApplyChanges();
                SwapChain.SetFullscreenState(false);
                ResetResolution(1920, 1080);
                isFullScreen = false;
            }

        }


        public void ResetResolution(int newWidth, int NewHeigt)
        {
            MonogameDeviceManager.PreferredBackBufferWidth = newWidth;
            MonogameDeviceManager.PreferredBackBufferHeight = NewHeigt;

            // Apply the changes
            MonogameDeviceManager.ApplyChanges();
        public void ResetResolution(int newWidth, int NewHeigt)
        {
            MonogameDeviceManager.PreferredBackBufferWidth = newWidth;
            MonogameDeviceManager.PreferredBackBufferHeight = NewHeigt;

            // Apply the changes
            MonogameDeviceManager.ApplyChanges();

            Width = (uint)MonogameDeviceManager.PreferredBackBufferWidth;
            Height = (uint)MonogameDeviceManager.PreferredBackBufferHeight;
            AspectRatio = (float)Width / (float)Height;

            Width = (uint)MonogameDeviceManager.PreferredBackBufferWidth;
            Height = (uint)MonogameDeviceManager.PreferredBackBufferHeight;
            AspectRatio = (float)Width / (float)Height;


            // IMPORTANT WHEN RESIZING SWAPCHAIN
            BackBufferTexture?.Dispose();
            BackBufferRTV?.Dispose();
            // IMPORTANT WHEN RESIZING SWAPCHAIN
            BackBufferTexture?.Dispose();
            BackBufferRTV?.Dispose();

            var Result = SwapChain.ResizeBuffers(3, 0, 0, Format.Unknown, SwapChainFlags.AllowModeSwitch);
            var Result = SwapChain.ResizeBuffers(3, 0, 0, Format.Unknown, SwapChainFlags.AllowModeSwitch);

        if (Result.Failure){
            Logger.Maddie("Viewport").Information($"{Result.ToString()}");
        }

            BackBufferTexture = SwapChain.GetBuffer<ID3D11Texture2D>(0);
            BackBufferRTV = Device.CreateRenderTargetView(BackBufferTexture);
            BackBufferTexture = SwapChain.GetBuffer<ID3D11Texture2D>(0);
            BackBufferRTV = Device.CreateRenderTargetView(BackBufferTexture);


            RenderTargetManager.Singleton.Reset();
            RenderTargetManager.Singleton.Reset();

            var viewport = new Viewport(0, 0, (int)Width, (int)Height, 0.0f, 1.0f);
            Context.RSSetViewport(viewport);
            var viewport = new Viewport(0, 0, (int)Width, (int)Height, 0.0f, 1.0f);
            Context.RSSetViewport(viewport);

            var io = ImGui.GetIO();
            io.DisplaySize = new System.Numerics.Vector2(Width, Height);
            // io.FontGlobalScale *= 2.5f;
            // ImGui.GetStyle().ScaleAllSizes(5);
            Context.RSSetViewport(0, 0, Width, Height, 0.0f, 1.0f);
        }

            var io = ImGui.GetIO();
            io.DisplaySize = new System.Numerics.Vector2(Width, Height);
            // io.FontGlobalScale *= 2.5f;
            // ImGui.GetStyle().ScaleAllSizes(5);
            Context.RSSetViewport(0, 0, Width, Height, 0.0f, 1.0f);
        }


        [DllImport("user32.dll")]
        private static extern IntPtr GetActiveWindow();
        [DllImport("user32.dll")]
        private static extern IntPtr GetActiveWindow();

        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);
        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);


        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll", SetLastError = true)]
        static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);



        public Vector2 GetCurrentDpiScale()
        {
            IntPtr hwnd = GetActiveWindow();
            if (hwnd == IntPtr.Zero)
                return Vector2.One;
        public Vector2 GetCurrentDpiScale()
        {
            IntPtr hwnd = GetActiveWindow();
            if (hwnd == IntPtr.Zero)
                return Vector2.One;

            try
            {
                uint dpi = GetDpiForWindow(hwnd);
                float scale = dpi / 96.0f;
                return new Vector2(scale, scale);
            }
            catch
            {
                return Vector2.One;
            }
        }

            try
            {
                uint dpi = GetDpiForWindow(hwnd);
                float scale = dpi / 96.0f;
                return new Vector2(scale, scale);
            }
            catch
            {
                return Vector2.One;
            }
        }

    }


}
