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

