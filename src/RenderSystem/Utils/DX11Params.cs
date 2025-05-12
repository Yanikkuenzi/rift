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
                factory = DXGI.CreateDXGIFactory2<IDXGIFactory6>(debug: true);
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
        // Release all render targets before changing display mode
        Context.OMSetRenderTargets(Array.Empty<ID3D11RenderTargetView>(), null);
        Context.Flush();
        
        if (!isFullScreen)
        {
            // Store window position for later
            lastPosition = _window.Position;
            
            // First set the resolution for fullscreen
            Width = 3840;
            Height = 2400;
            AspectRatio = (float)Width / (float)Height;
            
            // Configure for fullscreen
            _window.IsBorderless = true;
            _window.Position = Point.Zero;
            MonogameDeviceManager.PreferredBackBufferWidth = (int)Width;
            MonogameDeviceManager.PreferredBackBufferHeight = (int)Height;
            MonogameDeviceManager.HardwareModeSwitch = false;
            MonogameDeviceManager.IsFullScreen = true;
            MonogameDeviceManager.ApplyChanges();
            
            // Wait for window update
            System.Threading.Thread.Sleep(100);
            
            // Set fullscreen state
            SwapChain.SetFullscreenState(true);
            isFullScreen = true;
            
            // Now reset resolution with proper viewport
            ResetResolution((int)Width, (int)Height);
        }
        else
        {
            // Exit fullscreen first
            SwapChain.SetFullscreenState(false);
            isFullScreen = false;
            
            // Wait for mode switch
            System.Threading.Thread.Sleep(100);
            
            // Set windowed resolution
            Width = 1920;
            Height = 1080;
            AspectRatio = (float)Width / (float)Height;
            
            // Restore window settings
            _window.IsBorderless = false;
            _window.Position = lastPosition;
            MonogameDeviceManager.PreferredBackBufferWidth = (int)Width;
            MonogameDeviceManager.PreferredBackBufferHeight = (int)Height;
            MonogameDeviceManager.IsFullScreen = false;
            MonogameDeviceManager.ApplyChanges();
            
            // Reset resolution
            ResetResolution((int)Width, (int)Height);
        }
    }
    catch (Exception ex)
    {
        Logger.Maddie("DirectX").Error($"Error toggling fullscreen: {ex.Message}");
        
        // Force windowed mode on error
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
        // Log current state
        Logger.Maddie("DirectX").Information($"Resetting resolution to {newWidth}x{newHeight}");
        Logger.Maddie("DirectX").Information($"Current fullscreen state: {isFullScreen}");
        
        // Get actual window/display info
        if (windowHandle != IntPtr.Zero)
        {
            GetClientRect(windowHandle, out RECT rect);
            Logger.Maddie("DirectX").Information($"Client rect: {rect.Left},{rect.Top} to {rect.Right},{rect.Bottom}");
            Logger.Maddie("DirectX").Information($"Client size: {rect.Right - rect.Left}x{rect.Bottom - rect.Top}");
        }
        
        // Get DPI scale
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
            0,           // Use existing buffer count
            Width,       // New width
            Height,      // New height
            Format.Unknown,  // Preserve existing format
            SwapChainFlags.AllowModeSwitch
        );

        if (result.Failure)
        {
            Logger.Maddie("DirectX").Error($"Failed to resize buffers: {result}");
        }

        // Recreate render target view
        BackBufferTexture = SwapChain.GetBuffer<ID3D11Texture2D>(0);
        BackBufferRTV = Device.CreateRenderTargetView(BackBufferTexture);
        
        // Get actual back buffer dimensions
        var textureDesc = BackBufferTexture.Description;
        Logger.Maddie("DirectX").Information($"Back buffer actual size: {textureDesc.Width}x{textureDesc.Height}");
        
        // Update viewport with actual dimensions
        var viewport = new Viewport(0, 0, (int)textureDesc.Width, (int)textureDesc.Height, 0.0f, 1.0f);
        Context.RSSetViewport(viewport);
        Logger.Maddie("DirectX").Information($"Viewport set to: 0,0,{textureDesc.Width},{textureDesc.Height}");
        
        // Set the render target
        Context.OMSetRenderTargets(new[] { BackBufferRTV }, null);
        
        // Clear to ensure we see something (use a different color for debugging)
        Context.ClearRenderTargetView(BackBufferRTV, new Vortice.Mathematics.Color4(0.2f, 0.1f, 0.1f, 1.0f));
        
        // Force immediate present to verify it's working
        SwapChain.Present(0, PresentFlags.None);

        // Reset render target manager
        RenderTargetManager.Singleton?.Reset();

        // Update ImGui
        var io = ImGui.GetIO();
        io.DisplaySize = new System.Numerics.Vector2(Width, Height);
        
        // Force a frame update
        Context.Flush();
        
        // Update resolution tracking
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

    }


}