using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.MaterialPass
{
    public class MaterialPassRenderSystem
    {

        private GBuffer _gBuffer;
        private DX11Params _dx11Params;
        private AssetLoader _assetLoader;
        private CameraBuffer _cameraBuffer;
        private  DynamicInstancedRenderSystem _instancedRenderSystem;
        private MaterialInstanceRenderSystem _materialInstanceRenderSystem;
        private ID3D11BlendState _blendState;
        private ID3D11RasterizerState _rasterState;
        private ID3D11DepthStencilState _depthStencilState;
        private ID3D11SamplerState _samplerState;

        public MaterialPassRenderSystem(
            GBuffer gBuffer, CameraBuffer cameraBuffer, DX11Params dx11Params,  WorldBuilder worldBuilder, AssetLoader assetLoader)
        {
            _gBuffer = gBuffer;
            _dx11Params = dx11Params;
            _assetLoader = assetLoader;
            _cameraBuffer = cameraBuffer;
            
            InitRenderStates();

            _instancedRenderSystem = new DynamicInstancedRenderSystem(dx11Params, _cameraBuffer, gBuffer);
            _materialInstanceRenderSystem = new MaterialInstanceRenderSystem(dx11Params,_cameraBuffer, gBuffer);
            worldBuilder.AddSystem(_instancedRenderSystem);
            worldBuilder.AddSystem(_materialInstanceRenderSystem);

        }

        public void Draw(GameTime gameTime)
        {
           
            BeginDraw();

            // _instancedRenderSystem.Draw(gameTime);
            _materialInstanceRenderSystem.Draw(gameTime);

        }

         private void BeginDraw(){
            _dx11Params.Context.ClearRenderTargetView(_dx11Params.BackBufferRTV, new Color4(0.0f, 0, 0, 0.0f));
            _dx11Params.Context.ClearRenderTargetView(_gBuffer.AlbedoRTV, new Color4(0, 0, 0, 0));
            _dx11Params.Context.ClearRenderTargetView(_gBuffer.NormalRoughnessMetallicRTV, new Color4(0, 0, 0, 0));
            _dx11Params.Context.ClearRenderTargetView(_gBuffer.EmissiveAORTV, new Color4(0, 0, 0, 0));
            _dx11Params.Context.ClearRenderTargetView(_gBuffer.SpecularRTV, new Color4(0, 0, 0, 0));
            _dx11Params.Context.ClearRenderTargetView(_gBuffer.PositionRTV, new Color4(0, 0, 0, 0));
            _dx11Params.Context.ClearDepthStencilView(_gBuffer.DepthStencil, DepthStencilClearFlags.Depth, 1.0f, 0);


            _dx11Params.Context.RSSetViewport(0, 0, _dx11Params.Width, _dx11Params.Height, 0.0f, 1.0f);

              _dx11Params.Context.OMSetRenderTargets(new ID3D11RenderTargetView[]
            {
                        _gBuffer.AlbedoRTV,
                        _gBuffer.NormalRoughnessMetallicRTV,
                        _gBuffer.SpecularRTV,
                        _gBuffer.EmissiveAORTV,
                        _gBuffer.PositionRTV
            }, _gBuffer.DepthStencil);


           _dx11Params.Context.OMSetBlendState(_blendState);
            _dx11Params.Context.OMSetDepthStencilState(_depthStencilState);
            _dx11Params.Context.RSSetState(_rasterState);
            _dx11Params.Context.PSSetSamplers(0, new[] { _samplerState });
            _dx11Params.Context.PSSetShaderResource(1, _assetLoader.GetMaterialBuffer());
        }

        private void InitRenderStates(){
            InitBlendState();
            InitRasterizerState();
            InitDepthStencilState();
            InitSamplerState();
        }


        private void InitBlendState(){
            
          BlendDescription blendDesc = new BlendDescription
            {
                AlphaToCoverageEnable = false,  
                IndependentBlendEnable = false 
            };


            for (int i = 0; i < 5; i++)  
            {
                blendDesc.RenderTarget[i] = new RenderTargetBlendDescription
                {
                    BlendEnable = false,
                    SourceBlend = Blend.One,
                    DestinationBlend = Blend.Zero,
                    BlendOperation = BlendOperation.Add,
                    SourceBlendAlpha = Blend.One,
                    DestinationBlendAlpha = Blend.Zero,
                    BlendOperationAlpha = BlendOperation.Add,
                    RenderTargetWriteMask = ColorWriteEnable.All
                };
            }

            _blendState = _dx11Params.Device.CreateBlendState(blendDesc);

        }

        private void InitRasterizerState(){
            RasterizerDescription rasterDesc = new RasterizerDescription
                {
                    FillMode = FillMode.Solid,  
                    CullMode = CullMode.Back,   
                    DepthClipEnable = true,     
                    ScissorEnable = false,     
                    MultisampleEnable = false, 
                    AntialiasedLineEnable = false
                };

            _rasterState = _dx11Params.Device.CreateRasterizerState(rasterDesc);

        }

        private void InitDepthStencilState(){
       
       DepthStencilDescription depthDesc = new DepthStencilDescription
        {
            DepthEnable = true,                    
            DepthWriteMask = DepthWriteMask.All,     
            DepthFunc = ComparisonFunction.LessEqual, 
            StencilEnable = false                    
        };

            _depthStencilState = _dx11Params.Device.CreateDepthStencilState(depthDesc);


        }

        private void InitSamplerState() {

           SamplerDescription samplerDesc = new SamplerDescription
                {
                    Filter = Filter.MinMagMipLinear,  
                    AddressU = TextureAddressMode.Clamp,  
                    AddressV = TextureAddressMode.Clamp,
                    AddressW = TextureAddressMode.Clamp,
                    MipLODBias = 0f,  
                    ComparisonFunc = ComparisonFunction.Never, 
                    MinLOD = 0f,
                    MaxLOD = float.MaxValue
                };
            _samplerState = _dx11Params.Device.CreateSamplerState(samplerDesc);

        }
    }
}
