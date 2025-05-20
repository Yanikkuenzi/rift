using System.Collections.Generic;
using System.Numerics;

using aiMesh = Assimp.Mesh;
using aiScene = Assimp.Scene;
using aiBone = Assimp.Bone;
using aiNode = Assimp.Node;
using aiAnimation = Assimp.Animation;
using aiNodeAnim = Assimp.NodeAnimationChannel;
using System.Windows.Forms.Design;
using System;
using Vortice.Mathematics;
using System.Linq;
using BepuPhysics.Trees;
using Assimp;
using System.Security.Cryptography.X509Certificates;
using System.Drawing.Drawing2D;
using Microsoft.Xna.Framework;
using Quaternion = System.Numerics.Quaternion;
using Vector3 = System.Numerics.Vector3;
using Vector4 = System.Numerics.Vector4;
using Vortice.Direct3D11;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

public class MeshInstance{
    private MeshNode _meshNode;
    public bool HasNormals = false;
    public bool HasTangentBasis = false;
    public bool HasTexCoords = false;
    public bool HasAnimation = false;
    public int MeshInstanceIndex = 0;
    public int MeshIndex = -1;
    public SkeletalAnimationRuntime runtime;

    public MeshInstance(int meshIndex, int meshInstanceIndex){
        MeshIndex = meshIndex;
        MeshInstanceIndex = meshInstanceIndex;
        // Todo Create runtime
    }

    public void SetPostionVertexBuffer(ID3D11DeviceContext context, uint slot){
        context.IASetVertexBuffer(slot, _meshNode.PositionBuffer, 4);
    }

    public void SetIndexBuffer(ID3D11DeviceContext context, uint offset = 0){
        context.IASetIndexBuffer(_meshNode.IndexBuffer, Vortice.DXGI.Format.R32_UInt, offset);
    }

    public uint GetIndexCount(){
        return _meshNode.IndexCount;
    }

    public void SetNormalVertexBuffer(ID3D11DeviceContext context, uint slot){
        if (!HasNormals){
            throw new Exception("No normals for this mesh");
        }
        context.IASetVertexBuffer(slot, _meshNode.NormalBuffer, 4);
    }

    public void SetTexCoordVertexBuffer(ID3D11DeviceContext context, uint slot){
        if (!HasTexCoords){
            throw new Exception("No normals for this mesh");
        }
        context.IASetVertexBuffer(slot, _meshNode.TexCoordBuffer, 4);
    }

    public void SetTangentBasisVertexBuffer(ID3D11DeviceContext context, uint slot){
        if (!HasTangentBasis){

        }
        context.IASetVertexBuffer(slot, _meshNode.TangentBasisBuffer, 4);
    }

    public void SetBoneWeightVertexBuffer(ID3D11DeviceContext context, uint slot){
        if (!HasAnimation){

        }
        context.IASetVertexBuffer(slot, _meshNode.WeightBuffer[MeshInstanceIndex], 8);
    }
}

public class MeshNode{
    public int MeshIndex;

    // The number of times this mesh appears in the scene
    public int MeshInstances = 1; 
    public Skeleton[] Skeletons = null;
    public uint IndexCount = 0;
    public ID3D11Buffer IndexBuffer = null;
    public ID3D11Buffer PositionBuffer = null;
    public ID3D11Buffer NormalBuffer = null;
    public ID3D11Buffer TangentBasisBuffer = null;
    public ID3D11Buffer TexCoordBuffer = null;
    public ID3D11Buffer[] WeightBuffer = null;
    public Matrix4x4[] globalTransforms = null;
    public int AnimationCount = 0;
    public Dictionary<string, int> skeletalAnimationNames;
    // [mesh instance index, node animation index]
    public SkeletalAnimation[,] skeletalAnimations;

    public MeshNode(ID3D11Device device, aiScene scene, int meshIndex){

        MeshIndex = meshIndex;
        aiMesh mesh = scene.Meshes[meshIndex];


        AlignedVector3[] alignedPositions = [.. mesh.Vertices.Select(v => new AlignedVector3(v))];
        uint [] indices = mesh.GetUnsignedIndices().ToArray();

        PositionBuffer = CreateVertexBuffer(device, ref alignedPositions);
        IndexBuffer = CreateIndexBuffer(device, ref indices);
        IndexCount = (uint) indices.Length;

        if (!mesh.HasNormals){
            Logger.Bruce("Models").Warning("Model doesn't have normals please add precomputation flags");
        }else{
             AlignedVector3[] alignedNormals =  [.. mesh.Normals.Select(v => new AlignedVector3(v))];
             NormalBuffer = CreateVertexBuffer(device, ref alignedNormals);
        }

        if (!mesh.HasTangentBasis){
            Logger.Bruce("Models").Warning("Model doesn't have tangent basis please add precomputation flags");
        }else{

            int vertexCount = mesh.VertexCount;
            var tangents = mesh.Tangents;
            var bitangents = mesh.BiTangents;

            AlignedVector6[] alignedTangentBasis = new AlignedVector6[vertexCount];

            for (int i = 0; i < vertexCount; i++)
            {
                alignedTangentBasis[i] = new AlignedVector6(tangents[i], bitangents[i]);
            }

            TangentBasisBuffer = CreateVertexBuffer(device, ref alignedTangentBasis);
        }

        if (mesh.TextureCoordinateChannelCount <= 0){
            Logger.Bruce("Models").Warning("Model doesn't have texture coordinates basis add precomputation flags");
        }else if (mesh.TextureCoordinateChannelCount == 1){
            AlignedVector3[] alignedTexCoords =  [.. mesh.TextureCoordinateChannels[0].Select(v => new AlignedVector3(v))];
            TexCoordBuffer = CreateVertexBuffer(device, ref alignedTexCoords);
        }else{
            Logger.Bruce("Models").Warning("Model has more than 1 texture coordinate channels");
        }

        List<aiNode> meshNodes = new();
        FindMeshNodes(scene.RootNode, meshIndex, meshNodes);
        MeshInstances = meshNodes.Count;

        globalTransforms = new Matrix4x4[MeshInstances];
        for (int i = 0; i < MeshInstances; i ++){
            globalTransforms[i] = GetGlobalTransform(meshNodes[i]);
        }

        if (scene.HasAnimations){
            AnimationCount = scene.AnimationCount;
            skeletalAnimationNames = new();
            WeightBuffer = new ID3D11Buffer[MeshInstances];
            Skeletons = new Skeleton[MeshInstances];
            skeletalAnimations = new SkeletalAnimation[MeshInstances, AnimationCount];
            for (int i = 0; i < MeshInstances; i ++){
                aiNode meshNode = meshNodes[i];

                var skeleton = new Skeleton(scene, meshNode, mesh);
                Skeletons[i] = skeleton;
                WeightBuffer[i] = CreateVertexBuffer(device, ref skeleton.VertexBoneData);

                for (int j = 0; j < AnimationCount; j ++){
                    var animation = scene.Animations[j];
                    if (i == 0){
                        skeletalAnimationNames.Add(animation.Name, j);
                    }
                    skeletalAnimations[i,j] = new SkeletalAnimation(scene, j, skeleton);
                }
            }
        }
    }

    public string GetAnimationStructuredBufferKey(int instance, int animationIndex){
        return skeletalAnimations[instance, animationIndex].StructuredBufferKey;
    }

    public MeshInstance GetMeshInformation(){
        return null;
    }

    private static Matrix4x4 GetGlobalTransform(aiNode node)
    {
        Matrix4x4 transform = node.Transform;

        aiNode current = node.Parent;
        while (current != null)
        {
            transform = current.Transform * transform;
            current = current.Parent;
        }

        return transform;
    }


    private static void FindMeshNodes(aiNode node, int meshIndex, List<aiNode> result)
    {
        if (node.MeshIndices != null && node.MeshIndices.Contains(meshIndex))
        {
            result.Add(node);
        }

        foreach (var child in node.Children)
        {
            FindMeshNodes(child, meshIndex, result);
        }
    }

    private static ID3D11Buffer CreateVertexBuffer<T>(ID3D11Device device, ref T[] vertices) where T : unmanaged
    {
        if (vertices == null || vertices.Length == 0)
            throw new ArgumentException("Vertex buffer cannot be null or empty.");

        return device.CreateBuffer(vertices, BindFlags.VertexBuffer, ResourceUsage.Immutable);
    }

    private static ID3D11Buffer CreateIndexBuffer(ID3D11Device device, ref uint[] indices) 
    {
        if (indices == null || indices.Length == 0)
            throw new ArgumentException("Index buffer cannot be null or empty.");

        return device.CreateBuffer(indices, BindFlags.IndexBuffer, ResourceUsage.Immutable);
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private struct AlignedVector3
    {
        public Vector3 Value;
        private float Padding; // To align to 16 bytes

        public AlignedVector3(Vector3 value)
        {
            Value = value;
            Padding = 0f; // Not used, but required for alignment
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private struct AlignedVector6
    {
        public Vector3 Value1;
        private float Padding1; // To align to 16 bytes

        public Vector3 Value2;
        private float Padding2; // To align to 16 bytes

        public AlignedVector6(Vector3 value1, Vector3 value2)
        {
            Value1 = value1;
            Padding1 = 0f; // Not used, but required for alignment
            Value2 = value2;
            Padding2 = 0f;
        }
    }


}