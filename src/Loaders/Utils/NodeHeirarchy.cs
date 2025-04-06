using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Assimp;
using Rift.Components.Render;
using Vortice.DXGI;


public class MyScene {
    public string SceneName;

    public string RootNode; 

    public Dictionary<string, SceneNode> sceneNodes = new();

    public Dictionary<string, NodeAnimationChannel> AnimationChannels = new();

    public Dictionary<string, (double, double)> AnimationTickData = new();

    
    public Dictionary<string, string> ChannelsToNodes = []; 

    public Dictionary<string, string> NodesToChannels = []; 

    public Dictionary<string, List<string>> meshToBones = new();

    public Dictionary<string, string> BoneToNode = new();
    public Dictionary<string, string> NodeToBone = new();
    public Dictionary<string, int> BoneIndex = new();

    public Dictionary<string, string> MeshToNode = new();

    public Dictionary<string, Matrix4x4> BoneOffsets = new();

    public Dictionary<string, int> BoneIdToIndex = new();

    public List<(string, int)> OriginalAnimationNames = new();

    private int _nodeCounter = 0;

    public int BoneCount = 0;

    public  MyScene(Scene scene, string sceneName){
        SceneName = sceneName;

        for(int i = 0; i < scene.AnimationCount; i++){
            var animation = scene.Animations[i];
            
            string animationName = GetAnimationName(SceneName, i);

            if (animation.Name == null ){
                OriginalAnimationNames.Add((animationName, i));
            }else{
                OriginalAnimationNames.Add((animation.Name, i));
            }

            double durationInTicks = animation.DurationInTicks;
            double ticksPerSecond = animation.TicksPerSecond > 0 ? animation.TicksPerSecond : 25.0;
            
            AnimationTickData.Add(animationName,(durationInTicks, ticksPerSecond)); 
            
            if (animation.MeshAnimationChannelCount > 0){
                Logger.Bruce("Animation").Warning("Mesh Animations are not supported");
            }

            if (animation.MeshMorphAnimationChannelCount > 0){
                Logger.Bruce("Animation").Warning("Mesh Morph Animations are not supported");
            }

            for (int j = 0; j < animation.NodeAnimationChannelCount; j ++){
                string channelName = GetAnimationChannelName(SceneName, i, j);
                var channel = animation.NodeAnimationChannels[j];
                AnimationChannels.Add(channelName, channel);
            }
        }

        Dictionary<int, string> boneIndexToName = new();

        for(int i = 0; i < scene.MeshCount; i ++){
            var mesh = scene.Meshes[i];
            string meshName = GetSceneMeshName(SceneName, i);

            for(int j = 0; j < mesh.BoneCount; j ++){
                var bone = mesh.Bones[j];
                if(!BoneIdToIndex.TryGetValue(bone.Name, out int boneIdx)){

                    // Add Bone to global Index
                    string boneName = GetSceneBoneName(SceneName, BoneCount);
                    BoneIdToIndex.Add(bone.Name, BoneCount);
                    boneIndexToName.Add(BoneCount, boneName);
                    BoneIndex.Add(boneName, BoneCount);
                    BoneOffsets.Add(boneName, bone.OffsetMatrix);
                    AddToMap(meshToBones, meshName, boneName);

                    BoneCount ++;
                    // Add Bone To Mesh Index
                }else{
                    if (boneIndexToName.TryGetValue(boneIdx, out string boneName)){
                        // Add Bone To Mesh Index
                        AddToMap(meshToBones, meshName, boneName);
                    }

                }

            }
        }

        RootNode = ConstructNodes(scene.RootNode, BoneIdToIndex, boneIndexToName);
        
    }


    public (double, double) GetAnimationTickData(int animationIndex){
        string animationName = GetAnimationName(SceneName, animationIndex);
        if(!AnimationTickData.TryGetValue(animationName, out var tickData)){
            throw new KeyNotFoundException($"No tick data for animation {animationName}");
        }
        return tickData;
    }
    public string ConstructNodes(Node node, Dictionary<string, int> boneIdToIndex, Dictionary<int, string> boneIndexToName){
        string nodeName = GetSceneNodeName(SceneName, _nodeCounter);
        _nodeCounter += 1;


        foreach (var (boneId, boneIndex) in boneIdToIndex){
            if (node.Name == boneId){
                string boneName = boneIndexToName[boneIndex];
                NodeToBone.Add(nodeName, boneName);
                BoneToNode.Add(boneName, nodeName);
            
            }
        }

        foreach (var (channelName, channel) in AnimationChannels){
            if (channel.NodeName == node.Name){
                ChannelsToNodes.Add(channelName, nodeName);
                // NodesToChannels.Add(nodeName, channelName);
            }
        }

        foreach(var meshIndex in node.MeshIndices){
            string meshKey = GetSceneMeshName(SceneName, meshIndex);
            MeshToNode.Add(meshKey, nodeName);
        }

        List<string> children = new();
        foreach (Node child in node.Children){
            children.Add(ConstructNodes(child, boneIdToIndex, boneIndexToName));
        }
        var sceneNode = new SceneNode(nodeName, node.Transform, children);
        sceneNodes.Add(nodeName, sceneNode);
        return nodeName;
    }

    public static string GetSceneNodeName(string sceneName, int nodeIndex){
        return $"{sceneName}_N{nodeIndex}";
    }

    public static string GetSceneBoneName(string sceneName, int boneIndex){
        return $"{sceneName}_B{boneIndex}";
    }

    public static string GetSceneMeshName(string sceneName, int meshIndex){
        return $"{sceneName}_M{meshIndex}";
    }

    public static string GetAnimationName(string sceneName, int animationIndex){
        return $"{sceneName}_A{animationIndex}";
    }
    public static string GetAnimationChannelName(string sceneName, int animationIndex,  int channelIndex){
        return $"{sceneName}_A{animationIndex}_C{channelIndex}";
    }

    private static void AddToMap<A, T>(Dictionary<A, List<T>> map, A mapKey, T mapVal)
    {
        if (!map.TryGetValue(mapKey, out List<T> list))
        {
            list = new List<T>();
            map[mapKey] = list;
        }

        list.Add(mapVal);
    }

    public AnimationInstance CreateAnimationInstance(int animationIndex){
        return new AnimationInstance(this, animationIndex);
    }

}

public class SceneNode{

    public string Name;
    public Matrix4x4 BaseTransform;

    public List<string> Children;

    public SceneNode(string name, Matrix4x4 baseTransform, List<string> children){
        Name = name;
        BaseTransform = baseTransform;
        Children = children;
    }

}

public class AnimationInstance{

    public string SceneName;
    public string AnimationName;
    public double DurationInTicks;
    public double TicksPerSecond;
    public string RootNode;

    public int BoneCount;
    public Dictionary<string, AnimationNode> AnimationNodes = new();  

    public Dictionary<string, NodeAnimationChannel> AnimationChannels;

    public Dictionary<string, string> ChannelsToNodes;

    public Dictionary<string, string> MeshToNode;

    public Dictionary<string, List<string>> MeshToBones;

    public Dictionary<string, string> BoneToNode;

    public Dictionary<string, int> BoneIndex;

    public Dictionary<string, Matrix4x4> BoneOffsets;


    public AnimationInstance(MyScene scene, int animationIndex){
        SceneName = scene.SceneName;
        AnimationName = MyScene.GetAnimationName(scene.SceneName, animationIndex);

        BoneCount = scene.BoneCount;

        RootNode = scene.RootNode;
        AnimationChannels = scene.AnimationChannels;
        ChannelsToNodes = scene.ChannelsToNodes;
        MeshToNode = scene.MeshToNode;
        MeshToBones = scene.meshToBones;
        BoneToNode = scene.BoneToNode;
        BoneIndex = scene.BoneIndex;
        BoneOffsets = scene.BoneOffsets;

        foreach(var (name, sceneNode) in scene.sceneNodes){
            AnimationNode animationNode = new AnimationNode(sceneNode.Name, sceneNode.BaseTransform, sceneNode.Children);
            AnimationNodes.Add(name, animationNode);
        }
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

    public void UpdataAnimationChannel(float time, int channelIndex){

        string channelName = GetAnimationChannelKey(AnimationName, channelIndex);
        if(!AnimationChannels.TryGetValue(channelName, out var channel)){
            throw new Exception($"No channel with index '{channelIndex}' found");
        }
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
    public void UpdateAnimation(float time){
       foreach (var (channelName, channel) in AnimationChannels){
            if (!channelName.StartsWith(AnimationName)) continue;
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

    public static string GetAnimationChannelKey(string animationName,  int channelIndex){
        return $"{animationName}_C{channelIndex}";
    }

    public Matrix4x4[] GetBoneOffsets(){
        var matrices = Enumerable.Repeat(Matrix4x4.Identity, BoneCount).ToArray();

        foreach(var (boneName, boneIdx) in BoneIndex){
            if(BoneOffsets.TryGetValue(boneName, out Matrix4x4 boneOffset)){
                matrices.SetValue(boneOffset, boneIdx);
            }
        }
        return matrices;
    }


    public Matrix4x4 [] GetFinalBoneMatrices(string meshKey){
        if (!MeshToBones.TryGetValue(meshKey, out List<string> boneList)){
            throw new KeyNotFoundException("no bone list found for ");
        }

        var matrices = Enumerable.Repeat(Matrix4x4.Identity, BoneCount).ToArray();

        foreach (string boneName in boneList){
            if(BoneToNode.TryGetValue(boneName, out string nodeName)){
                if(BoneIndex.TryGetValue(boneName, out int boneIndex)){
                    if (BoneOffsets.TryGetValue(boneName, out Matrix4x4 boneOffset)){
                        if (AnimationNodes.TryGetValue(nodeName, out AnimationNode node)){
                            Matrix4x4.Invert( node.WorldTransform , out Matrix4x4 Inverted) ;
                            Matrix4x4 finalMatrix =      node.WorldTransform  ;
                            matrices.SetValue(finalMatrix, boneIndex);
                        }else{
                            Logger.Bruce("Animation").Information("Here1");
                        }
                    }else{
                        Logger.Bruce("Animation").Information("Here2");
                    }
                }else{
                    Logger.Bruce("Animation").Information("Here3");
                }
            }else{
                Logger.Bruce("Animation").Information("Here4");

            }
        }
        return matrices;
    }

}