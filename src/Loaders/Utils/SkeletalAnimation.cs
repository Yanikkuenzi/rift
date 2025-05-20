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


public class SkeletalAnimation{
    public string Name;
    public string StructuredBufferKey; 
    public int AnimationIndex;
    public double TicksPerSecond;
    public double DurationInTicks;
    public double TickResolution = 24;
    public int frames;
    public int bones; 
    public Matrix4x4[,] finalBoneTransformsPerFrame; // [frame, bone]
    public SkeletalAnimation(aiScene scene, int animationIndex, Skeleton skeleton)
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

        StructuredBufferKey = generateStructuredBufferKey();
    }

    private static string generateStructuredBufferKey(){
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));

    }

    private void UploadAnimationFrames(){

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