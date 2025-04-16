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
using Vector3 = System.Numerics.Vector3;
using Vector4 = System.Numerics.Vector4;

using Assimp;
using Rift.Config;
using Microsoft.Xna.Framework.Graphics;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.MaterialPass;



    public class ShadowMapComputeSystem : EntityDrawSystem
    {


        private ComponentMapper<RenderInstanceComponent> _instanceMapper;
        private ComponentMapper<TransformComponent> _transformMapper;


        public ShadowMapComputeSystem(
        ) : base(Aspect.All(typeof(RenderInstanceComponent), typeof(TransformComponent)))
        {


        
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _instanceMapper = mapperService.GetMapper<RenderInstanceComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();

        }

       
        public override void Draw(GameTime gameTime)
        {

            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            AssetLoader assetLoader = AssetLoader.Singleton;
            BeginDraw();


            try
            {

                // **Step 2: Render Scene into Albedo Buffer**
                var renderGroups = ActiveEntities.GroupBy(e => _instanceMapper.Get(e).RenderData);
                BufferManager.Singleton.VSSetConstantBuffer(context, "LightModelViewMatrix", 0);
                foreach (var renderGroup in renderGroups)
                {
                    RenderComponent renderData = renderGroup.Key;
                    
                    var offset =  Matrix4x4.Transpose(renderData.MeshOffset);
                    var instances = renderGroup.Select(e => _transformMapper.Get(e).WorldMatrix).ToArray();
                   
                    // reset the colors
                    renderGroup.Select(entity =>
                                {
                                    var instance = _instanceMapper.Get(entity);
                                    instance.reset(); // Custom method
                                    return true; // dummy return to satisfy Select
                                }).ToArray();


                    int instanceCount = instances.Length;

                    if (instanceCount == 0)
                        continue; // No instances, skip

                    BufferManager.Singleton.UpdateConstantBuffer(context, "meshOffset", offset);

                    BufferManager.Singleton.UpdateStructuredBuffer(context, "worldMatrices", instances);

                    BufferManager.Singleton.VSSetStructuredBuffer(context, "worldMatrices", 0);

                    BufferManager.Singleton.VSSetConstantBuffer(context, "meshOffset", 1);


                    context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

                    context.IASetVertexBuffer(0, renderData.VertexBuffer,  (uint)Marshal.SizeOf<VertexData>());
                    context.IASetIndexBuffer(renderData.IndexBuffer, Format.R32_UInt, 0);

                    // **Set shaders**
                    assetLoader.SetInputLayout(context, "ShadowMapBasic");
                    assetLoader.SetVertexShader(context, "ShadowMapBasic");
                    // assetLoader.SetPixelShader(context, "ShadowMapBasic");
                    context.PSSetShader(null);
                 
                    context.DrawIndexedInstanced(renderData.IndexCount, (uint)instanceCount, 0, 0, 0);
                }
            }
            catch (Exception ex)
            {
                Logger.Bruce("Render").Error($"Draw() failed: {ex.Message}");
            }

           



        }



private void BeginDraw()
{
    ID3D11DeviceContext context = DX11Params.Singleton.Context;

    // Clear and bind the DSV and dummy RTV

    ID3D11DepthStencilView dsv = RenderTargetManager.Singleton.GetDepthStencil("shadowMap");
    ID3D11RenderTargetView dummyRTV = RenderTargetManager.Singleton.GetRenderTargetView("shadowMapDebug");

    // Bind both dummy RTV and the actual depth stencil
    context.OMSetRenderTargets(renderTargetView: null, dsv);

    // // Set viewport to shadow map resolution
    // context.RSSetViewport(new Viewport(
    //     0,
    //     0,
    //     (int)GameConfig.Graphics.shadowMapResolution,
    //     (int)GameConfig.Graphics.shadowMapResolution
    // ));



    // Clear dummy RTV if needed (visual debugging / no-op otherwise)
    context.ClearRenderTargetView(dummyRTV, new Vortice.Mathematics.Color4(0, 0, 0, 0));
    RenderTargetManager.Singleton.ClearDepthStencil(context, "shadowMap");

    // Render states
    context.OMSetBlendState(BlendStates.BlendDisabled);
    context.OMSetDepthStencilState(DepthStencilStates.DepthWriteEnabled);
    context.RSSetState(RasterizerStates.BackFaceCull);


}

    }

