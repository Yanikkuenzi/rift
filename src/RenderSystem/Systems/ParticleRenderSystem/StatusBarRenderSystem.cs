using System;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;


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
using DefaultEcs.System;
using DefaultEcs;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.MaterialPass;
    public sealed class StatusBarRenderSystem : AEntitySetSystem<GameTime>
    {
        public StatusBarRenderSystem(World world):  base(world.GetEntities()
            .With<StatusBarComponent>()
            .With<TransformComponent>() // Required for skeletal
            .AsSet()){
            InitializeInstanceBuffer();
            InitializeRenderComponentBuffer();
            InitializeUVScaleCB();
            }

    protected override void PreUpdate(GameTime state)
    {
        BeforeDraw();
    }

    private void InitializeUVScaleCB()
    {
        var device = DX11Params.Singleton.Device;

        // Describe a small CB the size of Vector2 (float2)
        var cbDesc = new BufferDescription
        {
            Usage          = ResourceUsage.Dynamic,
            BindFlags      = BindFlags.ConstantBuffer,
            CPUAccessFlags = CpuAccessFlags.Write,
            MiscFlags      = ResourceOptionFlags.None,
            ByteWidth      = (uint) (sizeof(float) * 2) // sizeof(Vector2)
        };

        // This assumes your BufferManager has an API like createConstantBuffer<T>(…)
        BufferManager.Singleton.createConstantBuffer<Vector2>(
            device,
            "UVScaleCB",   // the _exact_ key you later Update/PSSet
            cbDesc
        );
    }

    protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
    {
       
    

       
            // List<Matrix4x4> localStatusBarTransforms = new List<Matrix4x4>();
            // List<Matrix4x4> worldStatusBarTransforms = new List<Matrix4x4>();
            // List<Vector2> statusFrames = new List<Vector2>();
            // List<int> statusBarTextures = new List<int>();
            //     foreach (ref readonly Entity entity in entities){
            //         ref StatusBarComponent  statusBarComponent = ref entity.Get<StatusBarComponent>();
            //         foreach (StatusBar statusBar in statusBarComponent.StatusBars){
            //             if (statusBar.IsActive){
            //                 ref TransformComponent transform = ref entity.Get<TransformComponent>();
            //                 localStatusBarTransforms.Add(statusBar.LocalTransform);
            //                 worldStatusBarTransforms.Add(transform.WorldMatrix);
            //                 statusFrames.Add(statusBar.SpriteIndex);
            //                 statusBarTextures.Add(statusBar.SpriteSheetIndex);
            //             }
            //     }
               
            // }

            // ID3D11DeviceContext context = DX11Params.Singleton.Context;
            // AssetLoader assetLoader = AssetLoader.Singleton;

            // BufferManager.Singleton.UpdateStructuredBuffer(context, "worldMatrices", worldStatusBarTransforms.ToArray());
            // BufferManager.Singleton.UpdateStructuredBuffer(context, "statusLocalMatrices", localStatusBarTransforms.ToArray());
            // BufferManager.Singleton.UpdateStructuredBuffer(context, "statusTextureIndices", statusBarTextures.ToArray());
            // BufferManager.Singleton.UpdateStructuredBuffer(context, "statusFrameIndices", statusFrames.ToArray());

            // BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);
            // BufferManager.Singleton.VSSetConstantBuffer(context, "cameraWorld", 1);

            // BufferManager.Singleton.VSSetStructuredBuffer(context, "worldMatrices", 0);
            // BufferManager.Singleton.VSSetStructuredBuffer(context, "statusLocalMatrices", 1);

            // // AssetLoader.Singleton.PSSetTextureArray(context, 0);
            // assetLoader.PSSetSpriteSheetArray(context, 0);
            // assetLoader.PSSetSpriteSheetDataBuffer(context, 1);
            // BufferManager.Singleton.PSSetStructuredBuffer(context, "statusTextureIndices", 2);
            // BufferManager.Singleton.PSSetStructuredBuffer(context, "statusFrameIndices", 3);

            


            // context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

            // assetLoader.SetVertexBuffer(context, "StatusBar", 0);
            // assetLoader.SetIndexBuffer(context, "StatusBar");
        
            // assetLoader.SetVertexShader(context, "statusBar");
            // assetLoader.SetPixelShader(context, "statusBar");
            // assetLoader.SetInputLayout(context, "statusBar");

            // context.DrawIndexedInstanced(assetLoader.GetIndexCount("StatusBar"), (uint) worldStatusBarTransforms.Count, 0, 0, 0);

        var context     = DX11Params.Singleton.Context;
        var assetLoader = AssetLoader.Singleton;

        // 1) collect all active bars
        var draws = new List<(Matrix4x4 local, Matrix4x4 world, Vector2 frame, string key)>();
        foreach (ref readonly Entity e in entities)
        {
            ref var statusComp = ref e.Get<StatusBarComponent>();
            ref var xf         = ref e.Get<TransformComponent>();

            foreach (var sb in statusComp.StatusBars)
                if (sb.IsActive)
                    draws.Add((sb.LocalTransform, xf.WorldMatrix, sb.SpriteIndex, sb.SpriteSheetKey));
        }

        // 2) batch by sheet key
        foreach (var batch in draws.GroupBy(x => x.key))
        {
            string sheetKey = batch.Key;
            uint   count    = (uint)batch.Count();

            // gather arrays
            var locals = batch.Select(x => x.local).ToArray();
            var worlds = batch.Select(x => x.world).ToArray();
            var frames = batch.Select(x => x.frame).ToArray();

            // upload transforms & frames
            BufferManager.Singleton.UpdateStructuredBuffer(context, "LocalTransforms", locals);
            BufferManager.Singleton.UpdateStructuredBuffer(context, "WorldTransforms", worlds);
            BufferManager.Singleton.UpdateStructuredBuffer(context, "SpriteFrames",      frames);

            // VS bindings
            BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);
            BufferManager.Singleton.VSSetConstantBuffer(context, "cameraWorld",      1);
            BufferManager.Singleton.VSSetStructuredBuffer(context, "WorldTransforms", 0);
            BufferManager.Singleton.VSSetStructuredBuffer(context, "LocalTransforms", 1);

            // PS: UV‐scale CB at b2
            var uvScale = assetLoader.GetSpriteSheetUVScale(sheetKey);
            BufferManager.Singleton.UpdateConstantBuffer(context, "UVScaleCB", uvScale);
            BufferManager.Singleton.PSSetConstantBuffer(context, "UVScaleCB", 2);

            // PS: bind this sheet’s Texture2D at t0
            context.PSSetShaderResource(0, assetLoader.GetSpriteSheetSRV(sheetKey));
            // PS: bind frame indices at t1
            BufferManager.Singleton.PSSetStructuredBuffer(context, "SpriteFrames", 1);

            // IA + shaders
            context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
            assetLoader.SetVertexBuffer(context, "StatusBar", 0);
            assetLoader.SetIndexBuffer(context,  "StatusBar");
            assetLoader.SetVertexShader(context,  "statusBar");
            assetLoader.SetPixelShader(context,   "statusBar");
            assetLoader.SetInputLayout(context,   "statusBar");

            // draw
            context.DrawIndexedInstanced(
                assetLoader.GetIndexCount("StatusBar"),
                count, 0, 0, 0
            );
        }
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

            // uint maxInstances = 100;

            // BufferDescription instanceBufferDesc = new BufferDescription
            // {
            //     Usage = ResourceUsage.Dynamic,  // Allows CPU writes
            //     BindFlags = BindFlags.ShaderResource,  // Use it in shaders
            //     CPUAccessFlags = CpuAccessFlags.Write, // Allows CPU modification
            //     MiscFlags = ResourceOptionFlags.BufferStructured
            // };

            // ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
            // {
            //     Format = Format.Unknown, // For structured buffers, use "Unknown"
            //     ViewDimension = ShaderResourceViewDimension.Buffer,
            //     Buffer = new BufferShaderResourceView
            //     {
            //         FirstElement = 0
            //     }
            // };

            // ID3D11Device device = DX11Params.Singleton.Device;
            // BufferManager.Singleton.createStructuredBuffer<Matrix4x4>(device, "statusLocalMatrices", instanceBufferDesc, srvDesc, maxInstances);
            // BufferManager.Singleton.createStructuredBuffer<int>(device, "statusTextureIndices", instanceBufferDesc, srvDesc, maxInstances);
            // BufferManager.Singleton.createStructuredBuffer<Vector2>(device, "statusFrameIndices", instanceBufferDesc, srvDesc, maxInstances);

            uint maxInstances = 100;

            // matches ResourceOptionFlags.BufferStructured
            BufferDescription desc = new BufferDescription
            {
                Usage            = ResourceUsage.Dynamic,
                BindFlags        = BindFlags.ShaderResource,
                CPUAccessFlags   = CpuAccessFlags.Write,
                MiscFlags        = ResourceOptionFlags.BufferStructured
            };

            ShaderResourceViewDescription srvDesc = new ShaderResourceViewDescription
            {
                Format        = Format.Unknown,                   // structured buffers use Unknown
                ViewDimension = ShaderResourceViewDimension.Buffer,
                Buffer        = new BufferShaderResourceView { FirstElement = 0 }
            };

            ID3D11Device device = DX11Params.Singleton.Device;

            // Register the three buffers your HLSL expects:
            BufferManager.Singleton.createStructuredBuffer<Matrix4x4>(
                device, "WorldTransforms", desc, srvDesc, maxInstances);

            BufferManager.Singleton.createStructuredBuffer<Matrix4x4>(
                device, "LocalTransforms", desc, srvDesc, maxInstances);

            BufferManager.Singleton.createStructuredBuffer<Vector2>(
                device, "SpriteFrames", desc, srvDesc, maxInstances);

        }

        private void InitializeRenderComponentBuffer(){


        }

    }

