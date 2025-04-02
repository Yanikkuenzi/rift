using Vortice.Direct3D11;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using System.Numerics;
using Assimp;
using System.Collections.Generic;
using System.Security.Permissions;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Xna.Framework.Graphics;
using System.Runtime.Serialization;

namespace Rift.Components.Render;


// Important Assimp Conventions

// Channel: Affects a SINGLE NODE
// Node: Affects Zero or More Meshes
// A mesh cannot be referenced more than once by a node.
public class SceneComponent{
    public string SceneName;

    public int AnimationIndex = 0;

    public string AnimationName;

    public NodeAnimation Animation;

    public List<string> MeshNames = new();

    public bool IsSkeletal = false;

    public SceneComponent(string sceneName, int animationIndex){
        SceneName = sceneName;
        AnimationIndex = animationIndex;
        AnimationName = AssetLoader.GetSceneAnimationKey(sceneName, animationIndex);
        Animation = AssetLoader.Singleton.GetNodeAnimation(sceneName, animationIndex);
        foreach (var (meshName, nodeName) in Animation.MeshToNode){
            MeshNames.Add(meshName);
        }
    }
}

public class NodeAnimation{
    public string SceneName;
    public string AnimationName;

    public double DurationInTicks;
    public double TicksPerSecond;

    // Root Node of Animation
    public string RootNode;
    private static int nodeCounter = 0;

    public Dictionary<string, AnimationNode> AnimationNodes = new();  
    public Dictionary<string, NodeAnimationChannel> AnimationChannels = new(); 

    // given the name of animationChannel, Get the Node that is are influenced by it
    public Dictionary<string, string> ChannelsToNodes = new(); 

    public Dictionary<string, string> NodesToChannels = new(); 
    
    // in asset loader have a dictionary <(string, uint), string> <(sceneName, meshIdx), meshbufferName> so that I can get mesh name
    public Dictionary<string, List<String>> nodeToMesh = new();

    public Dictionary<string, string> MeshToNode = new();
    public Dictionary<string, List<BoneInfo>> MeshToBones = new(); // meshKey → bone list



    public NodeAnimation(Scene scene, string sceneName, int animationIndex){
        AnimationName = AssetLoader.GetSceneAnimationKey(sceneName, animationIndex);
        SceneName = sceneName;

        var animation = scene.Animations[animationIndex];

        DurationInTicks = animation.DurationInTicks;
        TicksPerSecond = animation.TicksPerSecond;

        if (TicksPerSecond == 0){
            TicksPerSecond = 25.0;
        }

        if (animation.MeshAnimationChannelCount > 0){
            Logger.Bruce("Animation").Warning("Mesh Animations are not supported");
        }
        // Add Animation Channels
        for (int i = 0; i < animation.NodeAnimationChannelCount; i ++){
            string channelName = GetAnimationChannelKey(AnimationName, i);
            var channel = animation.NodeAnimationChannels[i];
            AnimationChannels.Add(channelName, channel);
        }

        RootNode = BuildNodeAnimation(scene, scene.RootNode);

        nodeCounter = 0;
    }

    public static string GetAnimationNodeKey(string animationName, int nodeIndex){
        return $"{animationName}_N{nodeIndex}";
    }

    public static string GetAnimationChannelKey(string animationName,  int channelIndex){
        return $"{animationName}_C{channelIndex}";
    }

    private string BuildNodeAnimation(Scene scene, Node node){
        string nodeName = GetAnimationNodeKey(AnimationName, nodeCounter);
        nodeCounter += 1;

        // Add Channels that affect this node
        foreach (var (channelName, channel) in AnimationChannels){
            if (channel.NodeName == node.Name){
                ChannelsToNodes.Add(channelName, nodeName);
                NodesToChannels.Add(nodeName, channelName);
            }
        }

        // Add Meshes that this node affects
        foreach(var meshIndex in node.MeshIndices){
            string meshKey = AssetLoader.GetSceneMeshKey(SceneName, meshIndex);
            MeshToNode.Add(meshKey, nodeName);
        }

        for (int i = 0; i < scene.MeshCount; i ++){
            Mesh mesh = scene.Meshes[i];
            string meshKey = AssetLoader.GetSceneMeshKey(SceneName, i);
            for (int j = 0; j < mesh.BoneCount; j ++){
                Bone bone = mesh.Bones[i];
                if (bone.Name == node.Name){
                    string boneName = $"{meshKey}_B{j}";

                    BoneInfo info = new BoneInfo
                        {
                            BoneName = boneName,
                            OffsetMatrix = bone.OffsetMatrix,
                            NodeName = nodeName
                        };
                    List<BoneInfo> boneList;
                    if (MeshToBones.TryGetValue(meshKey, out boneList)){
                        boneList.Add(info);
                    }else{
                        boneList = [info];
                        MeshToBones.Add(meshKey, boneList);
                    }
                }
            }
        }
        

        List<string> children = [];

        // Create Child Nodes
        foreach(var child in node.Children){
           children.Add(BuildNodeAnimation(scene, child));
        }

        var Node = new AnimationNode(nodeName, node.Transform, children);

        AnimationNodes.Add(nodeName, Node);

        return nodeName;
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


    private Quaternion InterpolateQuaternionKey(List<QuaternionKey> keys, float time)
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


    // time is within the intervale 0 - TimeDurationInTicks
    public void UpdateAnimation(float time){
       foreach (var (channelName, channel) in AnimationChannels){
            if (ChannelsToNodes.TryGetValue(channelName, out string nodeName)){
                if (!AnimationNodes.TryGetValue(nodeName, out AnimationNode node)){
                    throw new Exception($"No node with key '{nodeName}' found");
                }

                Vector3 position = InterpolateVectorKey(channel.PositionKeys, time);
                Vector3 scale = InterpolateVectorKey(channel.ScalingKeys, time);
                Quaternion rotation = InterpolateQuaternionKey(channel.RotationKeys, time);

                Matrix4x4 localTransform =
                    Matrix4x4.CreateScale(scale) *
                    Matrix4x4.CreateFromQuaternion(rotation) *
                    Matrix4x4.CreateTranslation(position);

                node.LocalTransform = localTransform;
            }
       }
    }



    public void UpdateWorldTransforms(Matrix4x4 world){
        UpdateWorldTransforms(RootNode, world);
    }


    private void UpdateWorldTransforms(string nodeName, Matrix4x4 parentWorld)
    {
        if(!AnimationNodes.TryGetValue(nodeName, out AnimationNode node)){
            throw new Exception($"No Animation node with key '{nodeName}' found");
        }
        
        node.WorldTransform = node.LocalTransform * parentWorld;

        foreach (string childName in node.Children){
            UpdateWorldTransforms(childName, node.WorldTransform);
        }
    }

    public Matrix4x4 GetMeshTransform(string MeshKey){
        if(MeshToNode.TryGetValue(MeshKey, out string nodeName)){
            if (!AnimationNodes.TryGetValue(nodeName, out AnimationNode node)){
                throw new Exception("Node not found");
            }
            return node.WorldTransform;
        }else{
            Logger.Bruce("Animation").Error("Node not found");
            return Matrix4x4.Identity;
        }
    }

    public List<Matrix4x4> GetFinalBoneMatrices(string meshKey)
    {
        if (!MeshToBones.TryGetValue(meshKey, out var bones))
            return [];

        var matrices = new List<Matrix4x4>(bones.Count);

        foreach (var bone in bones)
        {
            if (!AnimationNodes.TryGetValue(bone.NodeName, out var node))
            {
                Logger.Bruce("Animation").Warning($"Node '{bone.NodeName}' not found for bone '{bone.BoneName}'");
                matrices.Add(Matrix4x4.Identity);
                continue;
            }

            Matrix4x4 finalMatrix = bone.OffsetMatrix * node.WorldTransform; // NOTE: could be reversed depending on matrix conventions
            matrices.Add(finalMatrix);
        }

        return matrices;
    }

}

public class AnimationNode{
    string Name; // Name of node
    public Matrix4x4 BaseTransform;     // The base pose (used when there is no channel that has this node)
    public Matrix4x4 LocalTransform;    // updated by animation (must first apply transformations of parent nodes)
    public Matrix4x4 WorldTransform;    // final transform to be applied to mesh

    public List<string> Children;
    public AnimationNode(string name, Matrix4x4 baseTransform, List<string> children){
        Name = name;
        BaseTransform = baseTransform;
        LocalTransform = Matrix4x4.Identity;
        WorldTransform = Matrix4x4.Identity;
        Children = children;
    }
}

public class BoneInfo
{
    public string BoneName;
    public Matrix4x4 OffsetMatrix;
    public string NodeName; // name of the animation node that controls this bone
}

public class AnimationComponent
{
    public float currentTimeTicks;      // current time in ticks
    public float DurationInTicks;       // total animation duration in ticks
    public float TicksPerSecond;        // how many ticks per second
    public bool IsPlaying = true;
    public float speed = 1.0f;          // playback speed multiplier
    public bool Loop = true;

    public AnimationComponent(string SceneName, int animationIndex, bool loop = true){
        NodeAnimation animation = AssetLoader.Singleton.GetNodeAnimation(SceneName, animationIndex);
        currentTimeTicks = 0.0f;
        DurationInTicks = (float) animation.DurationInTicks;
        TicksPerSecond = (float) animation.TicksPerSecond;
        Loop = loop;
    }

    // deltaTime is in seconds
    public void Update(float deltaTime)
    {
        if (!IsPlaying || DurationInTicks <= 0f)
            return;

        // Fallback if TicksPerSecond is 0
        float tps = TicksPerSecond > 0 ? TicksPerSecond : 25.0f;

        // Convert deltaTime to ticks and apply speed
        float deltaTicks = deltaTime * tps * speed;
        currentTimeTicks += deltaTicks;

        // Handle looping
        if (Loop)
        {
            currentTimeTicks %= DurationInTicks;
        }
        else
        {
            if (currentTimeTicks > DurationInTicks)
                currentTimeTicks = DurationInTicks;
        }
    }
}

