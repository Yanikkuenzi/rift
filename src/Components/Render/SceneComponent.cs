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


    public AnimationInstance AnimationInstance;

    public List<string> MeshNames = new();

    public bool IsSkeletal = false;

    public SceneComponent(string sceneName, int animationIndex){
        SceneName = sceneName;
        AnimationIndex = animationIndex;
        AnimationName = AssetLoader.GetSceneAnimationKey(sceneName, animationIndex);
        
        AnimationInstance = AssetLoader.Singleton.CreateAnimationInstance(sceneName, animationIndex);
        foreach (var (meshName, nodeName) in AnimationInstance.MeshToNode){
            MeshNames.Add(meshName);
        }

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

public class AnimationRuntimeComponent
{   

    private class AnimationState
    {
        public float CurrentTimeTicks;
        public float DurationInTicks;       // total animation duration in ticks
        public float TicksPerSecond; 
        public bool IsPlaying;
        public float Speed;
        public bool Loop;

        public AnimationInstance Instance;
    }

    private string SceneName;
    private Dictionary<string, int> _animationIndexes = new();

    public List<string> MeshNames = new();

    private readonly List<AnimationState> _animations = new();

    private string CurrentAnimationName; 

    public int MaterialIndex = 1;


    public bool IsSkeletal;
    public AnimationRuntimeComponent(string sceneName, bool isSkeletal = false, int startIndex = 0){
        SceneName = sceneName;
        IsSkeletal = isSkeletal;
        var animationInstances = AssetLoader.Singleton.CreateAnimationInstances(SceneName);

        for (int i = 0; i < animationInstances.Count; i ++){

            var (name, durationInTicks, ticksPerSecond, instance) = animationInstances[i];
            if (i == startIndex){
                CurrentAnimationName = name;
                foreach (var (meshName, nodeName) in instance.MeshToNode){
                    MeshNames.Add(meshName);
                }
            }

            _animationIndexes.Add(name, i);

            AnimationState animationState = new AnimationState{
                CurrentTimeTicks = 0,
                DurationInTicks = (float) durationInTicks,
                TicksPerSecond = (float) ticksPerSecond,
                IsPlaying = false,
                Speed = 1.0f,
                Loop = true,
                Instance = instance
            };
            _animations.Add(animationState);
        }

        SetAnimation(CurrentAnimationName);

    }

    public void SetAnimation(string name, bool restart = true)
    {
        _animationIndexes.TryGetValue(CurrentAnimationName, out int currentAnimationIndex);
        var CurrentAnimation = _animations[currentAnimationIndex];

        _animationIndexes.TryGetValue(name, out int animationIndex);
        var Animation = _animations[animationIndex];

        CurrentAnimationName = name;
        CurrentAnimation.IsPlaying = false;
        Animation.IsPlaying = true;
        if (!restart){
            Animation.CurrentTimeTicks = CurrentAnimation.CurrentTimeTicks % Animation.DurationInTicks;
        }else{
            Animation.CurrentTimeTicks = 0;
        }
        CurrentAnimation.CurrentTimeTicks = 0;
    }

    public void SetSpeed(float speed = 1.0f){
        _animationIndexes.TryGetValue(CurrentAnimationName, out int currentAnimationIndex);
        var CurrentAnimation = _animations[currentAnimationIndex];
        CurrentAnimation.Speed = speed;
    }

    private void UpdateCurrentAnimationTime(float deltaTime){
        _animationIndexes.TryGetValue(CurrentAnimationName, out int currentAnimationIndex);
        var CurrentAnimation = _animations[currentAnimationIndex];

        if (!CurrentAnimation.IsPlaying || CurrentAnimation.DurationInTicks <= 0f)
            return;

          // Fallback if TicksPerSecond is 0
        float tps = CurrentAnimation.TicksPerSecond > 0 ? CurrentAnimation.TicksPerSecond : 25.0f;

        // Convert deltaTime to ticks and apply speed
        float deltaTicks = deltaTime * tps * CurrentAnimation.Speed;
        CurrentAnimation.CurrentTimeTicks += deltaTicks;

        // Handle looping
        if (CurrentAnimation.Loop)
        {
            CurrentAnimation.CurrentTimeTicks %= CurrentAnimation.DurationInTicks;
        }
        else
        {
            if (CurrentAnimation.CurrentTimeTicks > CurrentAnimation.DurationInTicks)
                CurrentAnimation.CurrentTimeTicks = CurrentAnimation.DurationInTicks;
        }
    }

    private void UpdateCurrentAnimationTransforms(Matrix4x4 worldMatrix){
         _animationIndexes.TryGetValue(CurrentAnimationName, out int currentAnimationIndex);
        var CurrentAnimation = _animations[currentAnimationIndex];

        CurrentAnimation.Instance.UpdateAnimation(CurrentAnimation.CurrentTimeTicks);
        CurrentAnimation.Instance.UpdateWorldTransforms(Matrix4x4.Transpose(worldMatrix));
    }

    public void UpdateCurrentAnimationInstance(float deltaTime, Matrix4x4 worldMatrix){
        UpdateCurrentAnimationTime(deltaTime);
        UpdateCurrentAnimationTransforms(worldMatrix);
    }

    public Matrix4x4 [] GetCurrentAnimationInstanceBoneOffsets(){
        _animationIndexes.TryGetValue(CurrentAnimationName, out int currentAnimationIndex);
        var CurrentAnimation = _animations[currentAnimationIndex];
        return CurrentAnimation.Instance.GetBoneOffsets();
    }

    public Matrix4x4 [] GetCurrentAnimationInstanceBoneTransforms(string meshName){
        _animationIndexes.TryGetValue(CurrentAnimationName, out int currentAnimationIndex);
        var CurrentAnimation = _animations[currentAnimationIndex];
        return CurrentAnimation.Instance.GetFinalBoneMatrices(meshName);
    }

    public Matrix4x4 GetCurrentAnimationInstanceMeshTransform(string meshName){
        _animationIndexes.TryGetValue(CurrentAnimationName, out int currentAnimationIndex);
        var CurrentAnimation = _animations[currentAnimationIndex];
        return Matrix4x4.Transpose(CurrentAnimation.Instance.GetMeshTransform(meshName));
    }

}


public class AnimationComponent
{
    public float CurrentTimeTicks;      // current time in ticks
    public float DurationInTicks;       // total animation duration in ticks
    public float TicksPerSecond;        // how many ticks per second
    public bool IsPlaying = true;
    public float speed = 1.0f;          // playback speed multiplier
    public bool Loop = true;

    public AnimationComponent(string SceneName, int animationIndex, bool loop = true){
        var (duration, tps) =  AssetLoader.Singleton.GetAnimationTickData(SceneName, animationIndex);
        CurrentTimeTicks = 0.0f;
        DurationInTicks = (float) duration;
        TicksPerSecond = (float) tps;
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
        CurrentTimeTicks += deltaTicks;

        // Handle looping
        if (Loop)
        {
            CurrentTimeTicks %= DurationInTicks;
        }
        else
        {
            if (CurrentTimeTicks > DurationInTicks)
                CurrentTimeTicks = DurationInTicks;
        }
    }
}

