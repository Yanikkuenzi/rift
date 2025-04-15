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
        Logger.Bruce("DirectX").Information("Initializing DirectX");

        // **1. SwapChain Description (1:1 with SharpDX)**
        var swapChainDesc = new SwapChainDescription1
        {
            Width = Width,
            Height = Height,
            Format = Format.R8G8B8A8_UNorm,
            Stereo = false,
            SampleDescription = new SampleDescription(1, 0), // No MSAA
            BufferUsage = Usage.RenderTargetOutput,
            BufferCount =3, 
            Scaling = Scaling.None,
            SwapEffect = SwapEffect.FlipDiscard,
            AlphaMode = AlphaMode.Ignore,
            Flags = SwapChainFlags.AllowModeSwitch,
        };


 try{
        using (IDXGIFactory6 factory = DXGI.CreateDXGIFactory2<IDXGIFactory6>(debug: true))
        {
            IDXGIAdapter1 adapter = null;

            Logger.Bruce("DirectX").Information("Enumerating Adapters:");
          
            
            for (uint i = 0; factory.EnumAdapterByGpuPreference<IDXGIAdapter1>(i, GpuPreference.HighPerformance, out var tempAdapter) != Vortice.DXGI.ResultCode.NotFound; i++)
            {
            var desc = tempAdapter.Description1;

                if ((desc.Flags & AdapterFlags.Software) == 0) // ignore software adapters
                {
                    Logger.Bruce("DirectX").Information($"Selected adapter: {desc.Description}");
                    adapter = tempAdapter;
                    break;
                }
            }

            if (adapter == null)
            {
                Logger.Bruce("DirectX").Warning("No adapter found, falling back to default.");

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
                DeviceCreationFlags.BgraSupport | DeviceCreationFlags.Debug, 
                featureLevels,
                out device
            );


            Device = device;

            if (result.Failure || Device == null)
            {
                throw new InvalidOperationException("Could not create Direct3D11 device");
            }

            Logger.Bruce("DirectX").Information($"Device created successfully with feature level: {device.FeatureLevel}");

                
            SwapChain = factory.CreateSwapChainForHwnd(Device, windowHandle, swapChainDesc);
        
            var fact = SwapChain.GetParent<IDXGIFactory2>();
            // fact.MakeWindowAssociation(windowHandle,     WindowAssociationFlags.IgnoreAltEnter | WindowAssociationFlags.IgnoreAll);

            Context = device.ImmediateContext;
        }
          }catch (Exception ex)
        {

            Logger.Bruce("DirectX").Error($"Ignored external exception: {ex.Message}");
        }

        BackBufferTexture = SwapChain.GetBuffer<ID3D11Texture2D>(0);
        BackBufferRTV = Device.CreateRenderTargetView(BackBufferTexture);

        var availableModes = GraphicsAdapter.DefaultAdapter.SupportedDisplayModes;
        List<string> resolutions = availableModes
            .Select(mode => $"{mode.Width}x{mode.Height}")
            .Distinct()
            .ToList();

        foreach (var res in resolutions){
            Logger.Bruce("DirectX11").Information($"Resolution: {res}");
        }

    }
    public void ResetResolution(int newWidth, int NewHeigt){
        MonogameDeviceManager.PreferredBackBufferWidth = newWidth;
        MonogameDeviceManager.PreferredBackBufferHeight = NewHeigt;
        
        // Apply the changes
        MonogameDeviceManager.ApplyChanges();

        Width =  (uint) MonogameDeviceManager.PreferredBackBufferWidth;
        Height =  (uint) MonogameDeviceManager.PreferredBackBufferHeight;
        AspectRatio = (float) Width /(float) Height;
        

        // IMPORTANT WHEN RESIZING SWAPCHAIN
        BackBufferTexture?.Dispose();
        BackBufferRTV?.Dispose();

        var Result = SwapChain.ResizeBuffers(3, 0, 0, Format.Unknown, 0);

        if (Result.Failure){
            Logger.Bruce("Viewport").Information($"{Result.ToString()}");
        }

        BackBufferTexture = SwapChain.GetBuffer<ID3D11Texture2D>(0);
        BackBufferRTV = Device.CreateRenderTargetView(BackBufferTexture);


        RenderTargetManager.Singleton.Reset();

        var viewport = new Viewport(0, 0, (int)Width, (int)Height, 0.0f, 1.0f);
        Context.RSSetViewport(viewport);

        var io = ImGui.GetIO();
        io.DisplaySize = new System.Numerics.Vector2(Width, Height);
        Context.RSSetViewport(0, 0, Width,Height, 0.0f, 1.0f);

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
