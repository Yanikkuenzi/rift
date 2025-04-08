using System;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;

using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;

using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;

using MapFlags = Vortice.Direct3D11.MapFlags;
using Rift.Loaders;
using Rift.Components;
using Rift.Components.Render;
using System.Collections.Generic;

using Vector2 = System.Numerics.Vector2;
using Vector3 = System.Numerics.Vector3;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.MaterialPass
{
    public class StatusBarRenderSystem : EntityDrawSystem
    {


        private ComponentMapper<StatusBarComponent> _statusBarMapper;
        private ComponentMapper<TransformComponent> _transformMapper;
        private CameraBuffer _camera;



        public StatusBarRenderSystem(
            CameraBuffer cameraBuffer
        ) : base(Aspect.All(typeof(StatusBarComponent), typeof(TransformComponent)))
        {
            _camera = cameraBuffer;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _statusBarMapper = mapperService.GetMapper<StatusBarComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            InitializeInstanceBuffer();
            InitializeRenderComponentBuffer();
        }

        public override void Draw(GameTime gameTime)
        {
            BeforeDraw();
            List<Matrix4x4> localStatusBarTransforms = new List<Matrix4x4>();
            List<Matrix4x4> worldStatusBarTransforms = new List<Matrix4x4>();
            List<Vector2> statusFrames = new List<Vector2>();
            List<int> statusBarTextures = new List<int>();
            foreach (var Entity in ActiveEntities){
                StatusBarComponent statusBarComponent = _statusBarMapper.Get(Entity);

                foreach (StatusBar statusBar in statusBarComponent.StatusBars){
                    if (statusBar.IsActive){
                        TransformComponent transform = _transformMapper.Get(Entity);
                        localStatusBarTransforms.Add(statusBar.LocalTransform);
                        worldStatusBarTransforms.Add(transform.WorldMatrix);
                        statusFrames.Add(statusBar.SpriteIndex);
                        statusBarTextures.Add(statusBar.SpriteSheetIndex);
                    }
                }
               
            }

            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            AssetLoader assetLoader = AssetLoader.Singleton;

            BufferManager.Singleton.UpdateStructuredBuffer(context, "worldMatrices", worldStatusBarTransforms.ToArray());
            BufferManager.Singleton.UpdateStructuredBuffer(context, "statusLocalMatrices", localStatusBarTransforms.ToArray());
            BufferManager.Singleton.UpdateStructuredBuffer(context, "statusTextureIndices", statusBarTextures.ToArray());
            BufferManager.Singleton.UpdateStructuredBuffer(context, "statusFrameIndices", statusFrames.ToArray());

            BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);
            BufferManager.Singleton.VSSetConstantBuffer(context, "cameraWorld", 1);

            BufferManager.Singleton.VSSetStructuredBuffer(context, "worldMatrices", 0);
            BufferManager.Singleton.VSSetStructuredBuffer(context, "statusLocalMatrices", 1);

            // AssetLoader.Singleton.PSSetTextureArray(context, 0);
            assetLoader.PSSetSpriteSheetArray(context, 0);
            assetLoader.PSSetSpriteSheetDataBuffer(context, 1);
            BufferManager.Singleton.PSSetStructuredBuffer(context, "statusTextureIndices", 2);
            BufferManager.Singleton.PSSetStructuredBuffer(context, "statusFrameIndices", 3);

            


            context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

            assetLoader.SetVertexBuffer(context, "StatusBar", 0);
            assetLoader.SetIndexBuffer(context, "StatusBar");
        
            assetLoader.SetVertexShader(context, "statusBar");
            assetLoader.SetPixelShader(context, "statusBar");
            assetLoader.SetInputLayout(context, "statusBar");

            context.DrawIndexedInstanced(assetLoader.GetIndexCount("StatusBar"), (uint) worldStatusBarTransforms.Count, 0, 0, 0);
            

        }

        private void BeforeDraw(){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            context.OMSetRenderTargets(DX11Params.Singleton.BackBufferRTV,  RenderTargetManager.Singleton.gBuffer.GetDepthStencil());
            context.OMSetBlendState(BlendStates.AlphaBlend);
            context.OMSetDepthStencilState(DepthStencilStates.DepthEnabled, 0); // or DepthDisabled
            context.RSSetState(RasterizerStates.NoCull);
            context.PSSetSampler(0, SamplerStates.LinearClamp);
        }


        private void InitializeInstanceBuffer()
        {

            uint maxInstances = 100;

            BufferDescription instanceBufferDesc = new BufferDescription
            {
                Usage = ResourceUsage.Dynamic,  // Allows CPU writes
                BindFlags = BindFlags.ShaderResource,  // Use it in shaders
                CPUAccessFlags = CpuAccessFlags.Write, // Allows CPU modification
                MiscFlags = ResourceOptionFlags.BufferStructured
            };

            ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
            {
                Format = Format.Unknown, // For structured buffers, use "Unknown"
                ViewDimension = ShaderResourceViewDimension.Buffer,
                Buffer = new BufferShaderResourceView
                {
                    FirstElement = 0
                }
            };

            ID3D11Device device = DX11Params.Singleton.Device;
            BufferManager.Singleton.createStructuredBuffer<Matrix4x4>(device, "statusLocalMatrices", instanceBufferDesc, srvDesc, maxInstances);
            BufferManager.Singleton.createStructuredBuffer<int>(device, "statusTextureIndices", instanceBufferDesc, srvDesc, maxInstances);
            BufferManager.Singleton.createStructuredBuffer<Vector2>(device, "statusFrameIndices", instanceBufferDesc, srvDesc, maxInstances);

        }

        private void InitializeRenderComponentBuffer(){


        }


    }
}
