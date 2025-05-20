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



public class Skeleton{
    public Dictionary<string, bool> NecessityMap = new();
    private Dictionary<string, int> boneNameToIndex = new();
    public VertexBoneData[] VertexBoneData ;
    public List<BoneNode> boneList; // Core Data 

    public Skeleton(aiScene scene, aiNode meshNode, aiMesh mesh){

        InitializeNecessityMap(scene.RootNode);
        MarkNecessaryNodes(scene, meshNode, mesh);
        BuildSkeletonTree(scene.RootNode);
        BuildSkeletonBones(mesh);

        VertexBoneData = CreateBoneVertexData(mesh);
    }
    
    void InitializeNecessityMap(aiNode node)
    {
        NecessityMap[node.Name] = false;
        foreach (var child in node.Children)
            InitializeNecessityMap(child);
    }

    void MarkNecessaryNodes(aiScene scene, aiNode meshNode, aiMesh mesh)
    {
        foreach (var bone in mesh.Bones)
        {
            aiNode node = FindNodeByName(scene.RootNode, bone.Name);
            while (node != null && node != meshNode.Parent)
            {
                NecessityMap[node.Name] = true;
                node = node.Parent;
            }
        }
    }



    private BoneNode BuildSkeletonTree(aiNode current)
    {
        if (!NecessityMap.TryGetValue(current.Name, out bool necessary) || !necessary)
            return null;

        var boneNode = new BoneNode
        {
            Name = current.Name,
            LocalTransform = current.Transform,
            Index = boneList.Count
        };

        boneList.Add(boneNode);
        boneNameToIndex.Add(boneNode.Name, boneNode.Index);

        // Recurse through children
        foreach (var child in current.Children)
        {
            var childBone = BuildSkeletonTree(child);
            if (childBone != null)
            {
                childBone.Parent = boneNode.Index;
                boneNode.Children.Add(childBone.Index);
            }
        }

        return boneNode;
    }

    private void BuildSkeletonBones(aiMesh mesh){

        foreach (var bone in mesh.Bones)
        {
            if (boneNameToIndex.TryGetValue(bone.Name, out var boneIndex))
            {
                BoneNode boneNode = boneList[boneIndex];
                boneNode.BoneOffset = bone.OffsetMatrix;
            }
        }
    }

    private VertexBoneData[] CreateBoneVertexData(aiMesh mesh){
        var vertexCount = mesh.VertexCount;
        var boneData = new VertexBoneData[vertexCount];

        // Temp lists to build influence list per vertex
        var vertexInfluences = new List<(int boneIndex, float weight)>[vertexCount];
        for (int i = 0; i < vertexCount; i++){
            vertexInfluences[i] = new();
        }


        // Add weights 
        for(int boneIdx = 0; boneIdx < mesh.BoneCount; boneIdx++){
            aiBone bone = mesh.Bones[boneIdx];

            if (!boneNameToIndex.TryGetValue(bone.Name, out int index))
            {
                throw new Exception($"Bone '{bone.Name}' not found in global bone index map.");
            }

            foreach(var vw in bone.VertexWeights){
                vertexInfluences[vw.VertexID].Add((index, vw.Weight));
            }
        }

        for (int i = 0; i < vertexCount; i++)
        {
            var influences = vertexInfluences[i];

            // Sort by weight descending
            influences.Sort((a, b) => b.weight.CompareTo(a.weight));

            // Pad to 4 entries
            while (influences.Count < 4)
                influences.Add((0, 0f));

            // Truncate if more than 4 (optionally normalize)
            if (influences.Count > 4)
            {
                influences = influences.Take(4).ToList();
                float totalWeight = influences.Sum(x => x.weight);
                if (totalWeight > 0)
                    influences = influences.Select(x => (x.boneIndex, x.weight / totalWeight)).ToList();
            }

            boneData[i] = new VertexBoneData
            {
                Indices = new Int4(influences[0].boneIndex, influences[1].boneIndex, influences[2].boneIndex, influences[3].boneIndex),
                Weights = new Vector4(influences[0].weight, influences[1].weight, influences[2].weight, influences[3].weight)
            };
        }

        return boneData;

    }

    static aiNode FindNodeByName(aiNode node, string name)
    {
        if (node.Name == name) return node;

        foreach (var child in node.Children)
        {
            var found = FindNodeByName(child, name);
            if (found != null) return found;
        }
        return null;
    }
}