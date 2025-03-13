using System;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Rift.RenderSystem.Utils
{
    public class DX11Params : IDisposable
    {
        public ID3D11Device Device { get; private set; }
        public ID3D11DeviceContext Context { get; private set; }
        public IDXGISwapChain SwapChain { get; private set; }
        public ID3D11Texture2D BackBufferTexture { get; private set; }
        public ID3D11RenderTargetView BackBufferRTV { get; private set; }

        public uint Height;
        public uint Width;
        public DX11Params(ID3D11Device device, IDXGISwapChain swapChain, uint height, uint width)
        {
            Device = device;
            Context = device.ImmediateContext;
            SwapChain = swapChain;
            Height = height;
            Width = width;
            // Retrieve BackBuffer
            BackBufferTexture = SwapChain.GetBuffer<ID3D11Texture2D>(0);
            BackBufferRTV = Device.CreateRenderTargetView(BackBufferTexture);
        }

        public void Dispose()
        {
            BackBufferRTV?.Dispose();
            BackBufferTexture?.Dispose();
            SwapChain?.Dispose();
            Context?.Dispose();
            Device?.Dispose();
        }
    }
}
