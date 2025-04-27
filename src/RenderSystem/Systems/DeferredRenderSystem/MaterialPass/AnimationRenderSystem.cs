using System;
using System.Numerics;
using System.Runtime.InteropServices;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;
using Rift.Components;
using Rift.Components.Render;
using Rift.Loaders;
using Rift.RenderSystem.Buffers;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;

using Vector4 = System.Numerics.Vector4;
public sealed class AnimationRenderSystem : AEntitySetSystem<GameTime>
{

    public AnimationRenderSystem(World world) : base(world.GetEntities()
            .With<AnimationRuntimeComponent>()
            .With<TransformComponent>() // Required for skeletal
            .AsSet())
       
    {
        InitializeInstanceBuffer();
        InitializeRenderComponentBuffer();
    }

    protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
    {
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        foreach (ref readonly Entity entity in entities)
        {
            if (!entity.IsAlive) continue;
            ref AnimationRuntimeComponent anim = ref entity.Get<AnimationRuntimeComponent>();

            if (!anim.IsSkeletal)
                DrawNodeAnimation(gameTime, anim);
            else
                DrawSkeletalNodeAnimation(gameTime, anim, entity.Get<TransformComponent>());
        }
    }

    private void DrawNodeAnimation(GameTime gameTime, in AnimationRuntimeComponent anim)
    {
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        foreach (string meshName in anim.MeshNames)
        {
            Matrix4x4 animationTransform = anim.GetCurrentAnimationInstanceMeshTransform(meshName);
            
            BufferManager.Singleton.UpdateConstantBuffer(context, "animMat", new Vector4(anim.MaterialIndex));
            BufferManager.Singleton.UpdateConstantBuffer(context, "meshTransform", animationTransform);
            BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);
            BufferManager.Singleton.VSSetConstantBuffer(context, "meshTransform", 1);
            BufferManager.Singleton.PSSetConstantBuffer(context, "animMat",0);

            context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
            assetLoader.SetVertexBuffer(context, meshName, 0);
            assetLoader.SetIndexBuffer(context, meshName);

            assetLoader.SetInputLayout(context, "animTest");
            assetLoader.SetVertexShader(context, "animTest");
            assetLoader.SetPixelShader(context, "animTest");

            context.DrawIndexed(assetLoader.GetIndexCount(meshName), 0, 0);
        }
    }

    private void DrawSkeletalNodeAnimation(GameTime gameTime, in AnimationRuntimeComponent anim, in TransformComponent transform)
    {
        ID3D11DeviceContext context = DX11Params.Singleton.Context;
        AssetLoader assetLoader = AssetLoader.Singleton;

        foreach (string meshName in anim.MeshNames)
        {
            Matrix4x4 animationTransform = anim.GetCurrentAnimationInstanceMeshTransform(meshName);
            Matrix4x4[] boneTransforms = anim.GetCurrentAnimationInstanceBoneTransforms(meshName);
            Matrix4x4[] boneOffsets = anim.GetCurrentAnimationInstanceBoneOffsets();

            BufferManager.Singleton.UpdateConstantBuffer(context, "meshTransform", animationTransform);
            BufferManager.Singleton.UpdateConstantBuffer(context, "worldTransform", transform.WorldMatrix);
            BufferManager.Singleton.UpdateConstantBuffer(context, "animMat", new Vector4(anim.MaterialIndex));


            BufferManager.Singleton.VSSetConstantBuffer(context, "cameraProjection", 0);
            BufferManager.Singleton.VSSetConstantBuffer(context, "meshTransform", 1);
            BufferManager.Singleton.VSSetConstantBuffer(context, "worldTransform", 2);
            BufferManager.Singleton.PSSetConstantBuffer(context, "animMat",0);


            BufferManager.Singleton.UpdateStructuredBuffer(context, "nodeWorldMatrices", boneTransforms);
            BufferManager.Singleton.UpdateStructuredBuffer(context, "boneOffsetMatrices", boneOffsets);
            BufferManager.Singleton.VSSetStructuredBuffer(context, "nodeWorldMatrices", 0);
            BufferManager.Singleton.VSSetStructuredBuffer(context, "boneOffsetMatrices", 1);

            context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);

            assetLoader.SetVertexBuffer(context, meshName, 0);
            assetLoader.SetBoneWeightVertexBuffer(context, meshName, 1);
            assetLoader.SetIndexBuffer(context, meshName);

            assetLoader.SetInputLayout(context, "animSkeletalTest");
            assetLoader.SetVertexShader(context, "animSkeletalTest");
            assetLoader.SetPixelShader(context, "animTest");

            context.DrawIndexed(assetLoader.GetIndexCount(meshName), 0, 0);
        }
    }

    private void InitializeInstanceBuffer()
    {
        uint maxInstances = 50;

        BufferDescription desc = new BufferDescription
        {
            Usage = ResourceUsage.Dynamic,
            BindFlags = BindFlags.ShaderResource,
            CPUAccessFlags = CpuAccessFlags.Write,
            MiscFlags = ResourceOptionFlags.BufferStructured
        };

        ShaderResourceViewDescription srv = new ShaderResourceViewDescription
        {
            Format = Format.Unknown,
            ViewDimension = ShaderResourceViewDimension.Buffer,
            Buffer = new BufferShaderResourceView { FirstElement = 0, NumElements = maxInstances }
        };

        ID3D11Device device = DX11Params.Singleton.Device;
        BufferManager.Singleton.createStructuredBuffer<Matrix4x4>(device, "boneOffsetMatrices", desc, srv, maxInstances);
        BufferManager.Singleton.createStructuredBuffer<Matrix4x4>(device, "nodeWorldMatrices", desc, srv, maxInstances);
    }

    private void InitializeRenderComponentBuffer()
    {
        BufferDescription desc = new BufferDescription
        {
            Usage = ResourceUsage.Dynamic,
            BindFlags = BindFlags.ConstantBuffer,
            CPUAccessFlags = CpuAccessFlags.Write,
            MiscFlags = ResourceOptionFlags.None,
            ByteWidth = (uint)Marshal.SizeOf<Matrix4x4>()
        };

        ID3D11Device device = DX11Params.Singleton.Device;
        BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "meshTransform", desc);
        BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "worldTransform", desc);
        BufferManager.Singleton.createConstantBuffer<Vector4>(device, "animMat", desc);

    }
}
