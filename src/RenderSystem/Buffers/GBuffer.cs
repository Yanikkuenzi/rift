using System;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Rift.RenderSystem.Buffers
{
    public class GBuffer : IDisposable
    {

        private static GBuffer _instance;

        public static GBuffer Singleton{
            get{
                if (_instance == null){
                    throw new System.Exception("GBuffer not Initialized");
                }
                return _instance;
            }
        }

        private GBuffer(){
        }

        public static void Initialize(){
            if (_instance != null){
                throw new InvalidOperationException("AssetLoader Is already Initialized");
            }
            _instance = new GBuffer();
            _instance.InitalizeInternal();
        }

        private void InitalizeInternal(){
            ID3D11Device device = DX11Params.Singleton.Device;
            uint width = DX11Params.Singleton.Width;
            uint height = DX11Params.Singleton.Height; 

            var albedoDesc = new Texture2DDescription
            {
                Width = width,
                Height = height,
                MipLevels = 1,
                ArraySize = 1,
                Format = Format.R8G8B8A8_UNorm, // Albedo needs only 8-bit color
                SampleDescription = new SampleDescription(1, 0),
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.RenderTarget | BindFlags.ShaderResource,
                CPUAccessFlags = CpuAccessFlags.None,
            };

            _albedoTexture = device.CreateTexture2D(albedoDesc);
            AlbedoRTV = device.CreateRenderTargetView(_albedoTexture);
            AlbedoSRV = device.CreateShaderResourceView(_albedoTexture);

            var normalRoughnessMetallicDesc = albedoDesc;
            normalRoughnessMetallicDesc.Format = Format.R16G16B16A16_Float; // 16-bit for precision
            _normalRoughnessMetallicTexture = device.CreateTexture2D(normalRoughnessMetallicDesc);
            NormalRoughnessMetallicRTV = device.CreateRenderTargetView(_normalRoughnessMetallicTexture);
            NormalRoughnessMetallicSRV = device.CreateShaderResourceView(_normalRoughnessMetallicTexture);

            var emissiveAODesc = normalRoughnessMetallicDesc;
            _emissiveAOTexture = device.CreateTexture2D(emissiveAODesc);
            EmissiveAORTV = device.CreateRenderTargetView(_emissiveAOTexture);
            EmissiveAOSRV = device.CreateShaderResourceView(_emissiveAOTexture);

            var positionDesc = normalRoughnessMetallicDesc;
            _positionTexture = device.CreateTexture2D(positionDesc);
            PositionRTV = device.CreateRenderTargetView(_positionTexture);
            PositionSRV = device.CreateShaderResourceView(_positionTexture);

             var specularDesc = normalRoughnessMetallicDesc;
            _specularTexture = device.CreateTexture2D(specularDesc);
            SpecularRTV = device.CreateRenderTargetView(_specularTexture);
            SpecularSRV = device.CreateShaderResourceView(_specularTexture);

            var depthDesc = new Texture2DDescription
            {
                Width = width,
                Height = height,
                MipLevels = 1,
                ArraySize = 1,
                Format = Format.D32_Float, // 32-bit precision for depth
                SampleDescription = new SampleDescription(1, 0),
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.DepthStencil,
                CPUAccessFlags = CpuAccessFlags.None,
            };

            _depthStencilBuffer = device.CreateTexture2D(depthDesc);
            DepthStencil = device.CreateDepthStencilView(_depthStencilBuffer);
        }

        public ID3D11RenderTargetView AlbedoRTV { get; private set; }
        public ID3D11ShaderResourceView AlbedoSRV { get; private set; }

        public ID3D11RenderTargetView NormalRoughnessMetallicRTV { get; private set; }
        public ID3D11ShaderResourceView NormalRoughnessMetallicSRV { get; private set; }

        public ID3D11RenderTargetView EmissiveAORTV { get; private set; }
        public ID3D11ShaderResourceView EmissiveAOSRV { get; private set; }

        public ID3D11RenderTargetView PositionRTV { get; private set; }
        public ID3D11ShaderResourceView PositionSRV { get; private set; }


        public ID3D11RenderTargetView SpecularRTV { get; private set; }
        public ID3D11ShaderResourceView SpecularSRV { get; private set; }

        public ID3D11DepthStencilView DepthStencil { get; private set; }

        private ID3D11Texture2D _albedoTexture;
        private ID3D11Texture2D _normalRoughnessMetallicTexture;
        private ID3D11Texture2D _emissiveAOTexture;

        private ID3D11Texture2D _specularTexture;


        private ID3D11Texture2D _positionTexture;
        private ID3D11Texture2D _depthStencilBuffer;


        public void Dispose()
        {
            AlbedoRTV?.Dispose();
            NormalRoughnessMetallicRTV?.Dispose();
            EmissiveAORTV?.Dispose();
            PositionRTV?.Dispose();
            DepthStencil?.Dispose();

            AlbedoSRV?.Dispose();
            NormalRoughnessMetallicSRV?.Dispose();
            EmissiveAOSRV?.Dispose();
            PositionSRV?.Dispose();

            _albedoTexture?.Dispose();
            _normalRoughnessMetallicTexture?.Dispose();
            _emissiveAOTexture?.Dispose();
            _positionTexture?.Dispose();
            _depthStencilBuffer?.Dispose();
        }
    }
}
