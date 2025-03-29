using System;
using ImGuiNET;
using Microsoft.Xna.Framework;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;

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

        private DX11Params(IntPtr hwnd, uint height, uint width, GameWindow window){
            windowHandle = hwnd;
            Height = height;
            Width = width;
            _window = window;
        }
        public static void Initialize(IntPtr hwnd, uint height, uint width, GameWindow window){
            if (_instance != null){
                throw new InvalidOperationException("DX11 Params Is already Initialized");
            }
            _instance = new DX11Params(hwnd, height, width, window);
            _instance.InitalizeInternal();

        }

        private void InitalizeInternal(){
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

        public uint Height;
        public uint Width;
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

            Logger.Bruce("DirectX").Information("Enumerating Adapters:");
          

            for (uint i = 0; factory.EnumAdapters1(i, out var tempAdapter) != Vortice.DXGI.ResultCode.NotFound; i++)
            {
                var desc = tempAdapter.Description1;
                Logger.Bruce("DirectX").Information($"Adapter {i}: {desc.Description}");
                adapter = tempAdapter;
                break;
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
                DeviceCreationFlags.BgraSupport, 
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

            Context = device.ImmediateContext;
        }
          }catch (Exception ex)
        {

            Logger.Bruce("DirectX").Error($"Ignored external exception: {ex.Message}");
        }

        BackBufferTexture = SwapChain.GetBuffer<ID3D11Texture2D>(0);
        BackBufferRTV = Device.CreateRenderTargetView(BackBufferTexture);
    }
    }
}
