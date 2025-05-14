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
using Rift.RenderSystem.Buffers;

namespace Rift.RenderSystem.Utils
{
    public class DX11Params : IDisposable
    {
        private static DX11Params _instance;

        public static DX11Params Singleton
        {
            get
            {
                if (_instance == null)
                {
                    throw new System.Exception("DX11 Params not Initialized");
                }
                return _instance;
            }
        }

        private DX11Params(IntPtr hwnd, uint height, uint width, GameWindow window, GraphicsDeviceManager monogameDeviceManager)
        {
            windowHandle = hwnd;
            Height = height;
            Width = width;
            _window = window;
            MonogameDeviceManager = monogameDeviceManager;
            isFullScreen = window.IsBorderless || monogameDeviceManager.IsFullScreen;
            // oldWindowWidth = width;
            // oldWindowHeight = height;
        }
        public static void Initialize(IntPtr hwnd, uint height, uint width, GameWindow window, GraphicsDeviceManager monogameDeviceManager)
        {
            if (_instance != null)
            {
                throw new InvalidOperationException("DX11 Params Is already Initialized");
            }
            _instance = new DX11Params(hwnd, height, width, window, monogameDeviceManager);
            _instance.InitalizeInternal();

        }

        private void InitalizeInternal()
        {
            AspectRatio = (float)Width / (float)Height;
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
        public IntPtr windowHandle { get; private set; }
        public ID3D11Device Device { get; private set; }
        public ID3D11DeviceContext Context { get; private set; }
        public IDXGISwapChain SwapChain { get; private set; }
        public ID3D11Texture2D BackBufferTexture { get; private set; }
        public ID3D11RenderTargetView BackBufferRTV { get; private set; }

        public GraphicsDeviceManager MonogameDeviceManager { get; private set; }
        public uint Height;
        public uint Width;

        public List<(int, int)> CurrentResolutions;
        public int CurrentResolutionIndex;
        private IDXGIAdapter4 currentAdapter;

        private IDXGIFactory6 factory;

        bool isFullScreen;
        private Point lastPosition;
        public float AspectRatio;

        // private uint oldWindowWidth;
        // private uint oldWindowHeight;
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

            try
            {
                factory = DXGI.CreateDXGIFactory2<IDXGIFactory6>(debug: false);
            }
            catch (Exception ex)
            {
                Logger.Maddie("DirectX").Error($"Couldn't create DXGI Factory 2: {ex.Message}");
            }

            try
            {
                factory = DXGI.CreateDXGIFactory1<IDXGIFactory6>();
            }
            catch (Exception ex)
            {
                Logger.Maddie("DirectX").Error($"Couldn't create DXGI Factory: {ex.Message}");
            }

            var swapChainDesc = new SwapChainDescription1
            {
                Width = Width,
                Height = Height,
                Format = Format.R8G8B8A8_UNorm,
                Stereo = false,
                SampleDescription = new SampleDescription(1, 0), // No MSAA
                BufferUsage = Usage.RenderTargetOutput,
                BufferCount = 3,
                Scaling = Scaling.None,
                SwapEffect = SwapEffect.FlipDiscard,
                AlphaMode = AlphaMode.Ignore,
                Flags = SwapChainFlags.AllowModeSwitch,
            };


            try
            {

                currentAdapter = null;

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

                FeatureLevel[] featureLevels = new[]
                {
                FeatureLevel.Level_11_1,
                FeatureLevel.Level_11_0,
                FeatureLevel.Level_10_1,
                FeatureLevel.Level_10_0
            };

                ID3D11Device device = null;

                var result = D3D11.D3D11CreateDevice(
                    currentAdapter,
                    currentAdapter == null ? DriverType.Hardware : DriverType.Unknown,
                    DeviceCreationFlags.BgraSupport,
                    featureLevels,
                    out device
                );


                Device = device;

                if (result.Failure || Device == null)
                {
                    throw new InvalidOperationException("Could not create Direct3D11 device");
                }

                Logger.Maddie("DirectX").Information($"Device created successfully with feature level: {device.FeatureLevel}");


                SwapChain = factory.CreateSwapChainForHwnd(Device, windowHandle, swapChainDesc);

                Context = device.ImmediateContext;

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

            result.Add((3440, 1440));
            result.Add((2560, 1440));
            result.Add((3840, 2160));
            result.Add((3840, 2400));
            (int, int) resolution = GetCurrentScreenResolution();

            if (!result.Contains(resolution)){
               result.Add(resolution);
            }
            CurrentResolutions = result.ToList();




        }

        public bool IsFullScreen
        {
            get { return isFullScreen; }
        }



        public void ToggleFullScreen()
        {
            try
            {
                Context.OMSetRenderTargets(Array.Empty<ID3D11RenderTargetView>(), null);
                Context.Flush();

                if (!isFullScreen)
                {


                    lastPosition = _window.Position;

                    (int newWidth, int newHeight) = GetCurrentScreenResolution();
                    Logger.Bruce("Resolution").Information($"width {newWidth} height {newHeight}");

                    if (CurrentResolutions.Contains((newWidth, newHeight))){
                        CurrentResolutionIndex = CurrentResolutions.IndexOf((newWidth, newHeight));
                    }else{
                        CurrentResolutions.Add((newWidth, newHeight));
                        CurrentResolutionIndex = CurrentResolutions.Count - 1;
                    }

                    int currentWidth = newWidth;
                    int currentHeight = newHeight;


                    _window.IsBorderless = true;
                    _window.Position = Point.Zero;
                    MonogameDeviceManager.PreferredBackBufferWidth = currentWidth;
                    MonogameDeviceManager.PreferredBackBufferHeight = currentHeight;
                    MonogameDeviceManager.ApplyChanges();

                    System.Threading.Thread.Sleep(100);
                    isFullScreen = true;


                    ResetResolution(currentWidth, currentHeight);


                 
                }
                else
                {
                    int currentFullscreenWidth = (int)Width;
                    int currentFullscreenHeight = (int)Height;

                    if (CurrentResolutions.Contains((currentFullscreenWidth, currentFullscreenHeight))){
                        CurrentResolutionIndex = CurrentResolutions.Count-1;
                    }else{
                        CurrentResolutions.Add((currentFullscreenWidth, currentFullscreenHeight));
                        CurrentResolutionIndex = CurrentResolutions.Count - 1;
                    }



                    isFullScreen = false;

                    System.Threading.Thread.Sleep(100);


                    AspectRatio = (float)Width / (float)Height;
                    _window.IsBorderless = false;
                    _window.Position = lastPosition;
                    MonogameDeviceManager.PreferredBackBufferWidth = (int)Width;
                    MonogameDeviceManager.PreferredBackBufferHeight = (int)Height;
                    MonogameDeviceManager.ApplyChanges();

                    ResetResolution((int)Width, (int)Height);


                }
            }
            catch (Exception ex)
            {
                Logger.Maddie("DirectX").Error($"Error toggling fullscreen: {ex.Message}");

                try
                {
                    SwapChain.SetFullscreenState(false);
                    isFullScreen = false;
                    MonogameDeviceManager.IsFullScreen = false;
                    MonogameDeviceManager.ApplyChanges();
                }
                catch { }
            }
        }

        public void ResetResolution(int newWidth, int newHeight)
        {
            try
            {
                Logger.Maddie("DirectX").Information($"Resetting resolution to {newWidth}x{newHeight}");
                Logger.Maddie("DirectX").Information($"Current fullscreen state: {isFullScreen}");

                if (windowHandle != IntPtr.Zero)
                {
                    GetClientRect(windowHandle, out RECT rect);
                    Logger.Maddie("DirectX").Information($"Client rect: {rect.Left},{rect.Top} to {rect.Right},{rect.Bottom}");
                    Logger.Maddie("DirectX").Information($"Client size: {rect.Right - rect.Left}x{rect.Bottom - rect.Top}");
                }

                var dpiScale = GetCurrentDpiScale();
                Logger.Maddie("DirectX").Information($"DPI Scale: {dpiScale.X}, {dpiScale.Y}");

                MonogameDeviceManager.PreferredBackBufferWidth = newWidth;
                MonogameDeviceManager.PreferredBackBufferHeight = newHeight;
                MonogameDeviceManager.ApplyChanges();

                Width = (uint)newWidth;
                Height = (uint)newHeight;
                AspectRatio = (float)Width / (float)Height;
                CameraBuffer.Singleton.OnResolutionChanged();

                Context.OMSetRenderTargets(Array.Empty<ID3D11RenderTargetView>(), null);

                BackBufferRTV?.Dispose();
                BackBufferTexture?.Dispose();

                Context.Flush();

                var result = SwapChain.ResizeBuffers(
                0,
                Width,
                Height,
                Format.Unknown,
                SwapChainFlags.AllowModeSwitch
                );

                if (result.Failure)
                {
                    Logger.Maddie("DirectX").Error($"Failed to resize buffers: {result}");
                }

                BackBufferTexture = SwapChain.GetBuffer<ID3D11Texture2D>(0);
                BackBufferRTV = Device.CreateRenderTargetView(BackBufferTexture);

                var textureDesc = BackBufferTexture.Description;
                Logger.Maddie("DirectX").Information($"Back buffer actual size: {textureDesc.Width}x{textureDesc.Height}");

                var viewport = new Viewport(0, 0, (int)textureDesc.Width, (int)textureDesc.Height, 0.0f, 1.0f);
                Context.RSSetViewport(viewport);
                Logger.Maddie("DirectX").Information($"Viewport set to: 0,0,{textureDesc.Width},{textureDesc.Height}");

                Context.OMSetRenderTargets(new[] { BackBufferRTV }, null);

                Context.ClearRenderTargetView(BackBufferRTV, new Vortice.Mathematics.Color4(0.2f, 0.1f, 0.1f, 1.0f));

                SwapChain.Present(0, PresentFlags.None);

                RenderTargetManager.Singleton?.Reset();

                var io = ImGui.GetIO();
                io.DisplaySize = new System.Numerics.Vector2(Width, Height);

                // Context.Flush();

                for (int i = 0; i < CurrentResolutions.Count; i++)
                {
                    if (CurrentResolutions[i].Item1 == newWidth && CurrentResolutions[i].Item2 == newHeight)
                    {
                        CurrentResolutionIndex = i;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Maddie("DirectX").Error($"Error resetting resolution: {ex.Message}");
            }
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetActiveWindow();

        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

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

        private (int width, int height) GetCurrentScreenResolution()
        {
            const uint MONITOR_DEFAULTTONEAREST = 2;
            IntPtr hMonitor = MonitorFromWindow(windowHandle, MONITOR_DEFAULTTONEAREST);

            MONITORINFO mi = new MONITORINFO();
            mi.cbSize = Marshal.SizeOf(typeof(MONITORINFO));
            if (GetMonitorInfo(hMonitor, ref mi))
            {
                int width = mi.rcMonitor.Right - mi.rcMonitor.Left;
                int height = mi.rcMonitor.Bottom - mi.rcMonitor.Top;
                return (width, height);
            }

            // Fallback if it fails
            return ((int)Width, (int)Height);
        }

    }


}