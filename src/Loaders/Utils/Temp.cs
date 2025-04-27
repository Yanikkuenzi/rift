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

public class SceneNodssse{
    public List<MeshNode> meshes;
}

public class MeshNode{
    public int MeshIndex;
    public Matrix4x4 GlobalTransform = Matrix4x4.Identity;
    public Skeleton? skeleton;
    public List<SkeletalAnimation>? skeletalAnimations;
}

public class SkeletalAnimationInstance{
    public int currentAnimationIndex;   // index of current running animation
    public int AnimationFrameLeft;  // left lerp
    public int AnimationFrameRight; // right lerp
    public float blendFactor; // beetween 0 and 1
}

public class BoneNode{
    public string Name;
    public int Index;
    public int Parent = -1;
    public Matrix4x4 LocalTransform = Matrix4x4.Identity;
    public Matrix4x4 BoneOffset = Matrix4x4.Identity;
    public List<int> Children = new();
}

public class SkeletalAnimation{
    public string Name;
    public int AnimationIndex;
    public double TicksPerSecond;
    public double DurationInTicks;
    public double TickResolution = 24;
    public int frames;
    public int bones; 
    public Matrix4x4[,] finalBoneTransformsPerFrame; // [frame, bone]
    private SkeletalAnimation(aiScene scene, int animationIndex, Skeleton skeleton)
    {
        AnimationIndex = animationIndex;
        aiAnimation animation = scene.Animations[AnimationIndex];
        var boneList = skeleton.boneList; 

        TicksPerSecond = animation.TicksPerSecond != 0 ? animation.TicksPerSecond : 25.0;
        DurationInTicks = animation.DurationInTicks;
        frames = (int)(DurationInTicks / TicksPerSecond * TickResolution); 
        bones = boneList.Count;

        finalBoneTransformsPerFrame = new Matrix4x4[frames, bones];

        // Build a map from NodeName to Animation Channel
        Dictionary<string, aiNodeAnim> nodeAnimMap = new();
        foreach (var channel in animation.NodeAnimationChannels)
        {
            nodeAnimMap[channel.NodeName] = channel;
        }

        // For each frame
        for (int frame = 0; frame < frames; frame++)
        {
            float timeInTicks = (float)frame / (float)TickResolution * (float)TicksPerSecond;
            Dictionary<int, Matrix4x4> boneLocalTransforms = new();

            // For each bone
            for (int boneIndex = 0; boneIndex < bones; boneIndex++)
            {
                BoneNode bone = boneList[boneIndex];
                Matrix4x4 localMatrix;

                if (nodeAnimMap.TryGetValue(bone.Name, out aiNodeAnim channel))
                {
                    // Interpolate position, rotation, scale
                    var interpolatedTranslation = InterpolateVectorKey(channel.PositionKeys, timeInTicks);
                    var interpolatedRotation = InterpolateQuaternionKey(channel.RotationKeys, timeInTicks);
                    var interpolatedScale = InterpolateVectorKey(channel.ScalingKeys, timeInTicks);

                    localMatrix =
                        Matrix4x4.CreateScale(interpolatedScale) *
                        Matrix4x4.CreateFromQuaternion(interpolatedRotation) *
                        Matrix4x4.CreateTranslation(interpolatedTranslation);
                }
                else
                {
                    // No animation channel — use default pose
                    localMatrix = bone.LocalTransform;
                }

                boneLocalTransforms[boneIndex] = localMatrix;
            }

            // Compute global transforms
            Dictionary<int, Matrix4x4> boneGlobalTransforms = new();

            // Only works because parentIndex < childIndex 
            for (int boneIndex = 0; boneIndex < bones; boneIndex++)
            {
                var bone = boneList[boneIndex];

                if (bone.Parent == -1)
                    boneGlobalTransforms[boneIndex] = boneLocalTransforms[boneIndex];
                else
                    boneGlobalTransforms[boneIndex] = boneLocalTransforms[boneIndex] * boneGlobalTransforms[bone.Parent];
            }

            // Apply Bone Offsets
            for (int boneIndex = 0; boneIndex < bones; boneIndex++)
            {
                finalBoneTransformsPerFrame[frame, boneIndex] = boneGlobalTransforms[boneIndex] * boneList[boneIndex].BoneOffset;
            }
        }
    }

    private static Quaternion InterpolateQuaternionKey(List<QuaternionKey> keys, float time)
    {
        if (keys.Count == 1)
            return keys[0].Value;

        if (time <= keys[0].Time)
            return keys[0].Value;
        if (time >= keys[^1].Time)
            return keys[^1].Value;

        int index = 0;
        while (index < keys.Count - 1 && time >= keys[index + 1].Time)
            index++;

        var start = keys[index];
        var end = keys[index + 1];

        float dt = (float)(end.Time - start.Time);
        float t = dt == 0 ? 0f : (float)((time - start.Time) / dt);

        return start.Interpolation switch
        {
            AnimationInterpolation.Step => start.Value,
            AnimationInterpolation.Linear => Quaternion.Lerp(start.Value, end.Value, t),
            AnimationInterpolation.SphericalLinear => Quaternion.Slerp(start.Value, end.Value, t),
            AnimationInterpolation.CubicSpline => throw new NotSupportedException("CubicSpline not supported."),
            _ => throw new NotSupportedException($"Unknown interpolation type: {start.Interpolation}")
        };
    }

    private Vector3 InterpolateVectorKey(List<VectorKey> keys, float time)
    {
        if (keys.Count == 1)
            return keys[0].Value;

        // Clamp time to within the channel's keyframe range
        if (time <= keys[0].Time)
            return keys[0].Value;
        if (time >= keys[^1].Time) // ^1 = last element
            return keys[^1].Value;

        // Find keyframe interval
        int index = 0;
        while (index < keys.Count - 1 && time >= keys[index + 1].Time)
            index++;

        var start = keys[index];
        var end = keys[index + 1];

        float dt = (float)(end.Time - start.Time);
        float t = dt == 0 ? 0f : (float)((time - start.Time) / dt);

        return start.Interpolation switch
        {
            AnimationInterpolation.Step => start.Value,
            AnimationInterpolation.Linear => Vector3.Lerp(start.Value, end.Value, t),
            AnimationInterpolation.CubicSpline => throw new NotSupportedException("CubicSpline not supported."),
            AnimationInterpolation.SphericalLinear => throw new InvalidOperationException("Slerp is not valid for VectorKey."),
            _ => throw new NotSupportedException($"Unknown interpolation type: {start.Interpolation}")
        };
    }
}

public class Skeleton{
    public Dictionary<string, bool> NecessityMap = new();
    private Dictionary<string, int> boneNameToIndex = new();
    public List<BoneNode> boneList;
    public VertexBoneData[] VertexBoneData {get; private set;}
    public int MeshIndex {get; private set;}

    public Skeleton(aiScene scene, aiNode meshNode, int meshIndex){
        MeshIndex = meshIndex;

        InitializeNecessityMap(scene.RootNode);

        if(!meshNode.MeshIndices.Contains(meshIndex)){
            throw new System.Exception("The meshNode must contain the mesh");
        }

        MarkNecessaryNodes(scene, meshNode);

        aiMesh mesh = scene.Meshes[MeshIndex];
        aiBone bone;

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

    void MarkNecessaryNodes(aiScene scene, aiNode meshNode)
    {

        aiMesh mesh = scene.Meshes[MeshIndex];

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





