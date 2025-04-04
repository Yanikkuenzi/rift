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
using Assimp;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography.Xml;

namespace Rift.RenderSystem.Systems.DeferredRenderSystem.MaterialPass
{
    public class AnimationRenderSystem : EntityDrawSystem
    {


        private ComponentMapper<RenderInstanceComponent> _instanceMapper;
        private ComponentMapper<TransformComponent> _transformMapper;

        private ComponentMapper<SceneComponent> _sceneMapper;

        private CameraBuffer _camera;



        public AnimationRenderSystem(
            CameraBuffer cameraBuffer
        ) : base(Aspect.All(typeof(SceneComponent)))
        {
            _camera = cameraBuffer;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _instanceMapper = mapperService.GetMapper<RenderInstanceComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _sceneMapper = mapperService.GetMapper<SceneComponent>();
            InitializeInstanceBuffer();
            InitializeRenderComponentBuffer();
        }

        public override void Draw(GameTime gameTime)
        {

            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            AssetLoader assetLoader = AssetLoader.Singleton;


            // try
            // {
            foreach(var entity in ActiveEntities){
                SceneComponent scene = _sceneMapper.Get(entity);

                if (!scene.IsSkeletal){
                    DrawNodeAnimation(gameTime, entity);
                }else{
                    DrawSkeletalNodeAnimation(gameTime, entity);
                }
            }
            // }
            // catch (Exception ex)
            // {
            //     Logger.Bruce("Render").Error($"Draw() failed: {ex.Message}");
            // }
        }

        private void DrawNodeAnimation(GameTime gameTime, int entity){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            AssetLoader assetLoader = AssetLoader.Singleton;

            SceneComponent scene = _sceneMapper.Get(entity);

            foreach (string meshName in scene.MeshNames){
                Matrix4x4 animationTransform = Matrix4x4.Transpose(scene.AnimationInstance.GetMeshTransform(meshName));

                BufferManager.Singleton.UpdateConstantBuffer(context, "meshTransform", animationTransform);
                BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);
                BufferManager.Singleton.VSSetConstantBuffer(context, "meshTransform", 1);

                context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

                assetLoader.SetVertexBuffer(context, meshName, 0);
                assetLoader.SetIndexBuffer(context, meshName);
            
                assetLoader.SetVertexShader(context, "animTest");
                assetLoader.SetPixelShader(context, "animTest");
                assetLoader.SetInputLayout(context, "animTest");

                context.DrawIndexed(assetLoader.GetIndexCount(meshName), 0, 0);
            }
        }

         private void DrawSkeletalNodeAnimation(GameTime gameTime, int entity){
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            AssetLoader assetLoader = AssetLoader.Singleton;

            SceneComponent scene = _sceneMapper.Get(entity);
            TransformComponent transfrom = _transformMapper.Get(entity);
            foreach (string meshName in scene.MeshNames){
                Matrix4x4 animationTransform = Matrix4x4.Transpose(scene.AnimationInstance.GetMeshTransform(meshName));
                Matrix4x4 [] boneTransforms = scene.AnimationInstance.GetFinalBoneMatrices(meshName);
                Matrix4x4 [] boneOffsetMatrices = scene.AnimationInstance.GetBoneOffsets();

                BufferManager.Singleton.UpdateConstantBuffer(context, "meshTransform", animationTransform);
                BufferManager.Singleton.UpdateConstantBuffer(context, "worldTransform", transfrom.WorldMatrix);

                BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);
                BufferManager.Singleton.VSSetConstantBuffer(context, "meshTransform", 1);
                BufferManager.Singleton.VSSetConstantBuffer(context, "worldTransform", 2);


                BufferManager.Singleton.UpdateStructuredBuffer(context, "nodeWorldMatrices", boneTransforms);
                BufferManager.Singleton.UpdateStructuredBuffer(context, "boneOffsetMatrices", boneOffsetMatrices);
                
                BufferManager.Singleton.VSSetStructuredBuffer(context, "nodeWorldMatrices", 0);
                BufferManager.Singleton.VSSetStructuredBuffer(context, "boneOffsetMatrices", 1);

                context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

                assetLoader.SetVertexBuffer(context, meshName, 0);
                assetLoader.SetBoneWeightVertexBuffer(context, meshName, 1);
                assetLoader.SetIndexBuffer(context, meshName);
            
                assetLoader.SetVertexShader(context, "animSkeletalTest");
                assetLoader.SetPixelShader(context, "animTest");
                assetLoader.SetInputLayout(context, "animSkeletalTest");

                context.DrawIndexed(assetLoader.GetIndexCount(meshName), 0, 0);
            }
        }


        private void InitializeInstanceBuffer()
        {
             uint maxInstances = 50;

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
            BufferManager.Singleton.createStructuredBuffer<Matrix4x4>(device, "boneOffsetMatrices", instanceBufferDesc, srvDesc, maxInstances);
            BufferManager.Singleton.createStructuredBuffer<Matrix4x4>(device, "nodeWorldMatrices", instanceBufferDesc, srvDesc, maxInstances);

        }

        private void InitializeRenderComponentBuffer(){
            BufferDescription BufferDesc = new BufferDescription
            {
                Usage = ResourceUsage.Dynamic,                
                BindFlags = BindFlags.ConstantBuffer,         
                CPUAccessFlags = CpuAccessFlags.Write,        
                MiscFlags = ResourceOptionFlags.None,
                ByteWidth = (uint) Marshal.SizeOf<Matrix4x4>(), 
                StructureByteStride = 0
            };
            ID3D11Device device = DX11Params.Singleton.Device;
            BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "meshTransform", BufferDesc);
            BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "worldTransform", BufferDesc);

        }
    }
}
