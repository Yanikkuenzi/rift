using System.Collections.Generic;
using System;
using Microsoft.Xna.Framework;



public class AnimationInformation{
    public string Name;
    public string AnimationStructuredBufferKey;
    public double TicksPerSecond;
    public double DurationInTicks;
    public double TickResolution = 24;
    public int frames;
    public int bones; 
}

public class SkeletalAnimationRuntime
{
    public int currentAnimationIndex = -1;
    public int AnimationFrameLeft;
    public int AnimationFrameRight;
    public float blendFactor;
    public List<AnimationInformation> Animations = new();

    private bool isPlaying;
    private bool isLooping;
    private double currentTimeInTicks;

    public void PlayAnimationLoop()
    {
        isPlaying = true;
        isLooping = true;
        currentTimeInTicks = 0;
    }

    public void PlayAnimationOnce()
    {
        isPlaying = true;
        isLooping = false;
        currentTimeInTicks = 0;
    }

    public void PauseAnimation()
    {
        isPlaying = false;
    }

    public void ChangeAnimation(int newIndex)
    {
        if (newIndex < 0 || newIndex >= Animations.Count)
            throw new ArgumentOutOfRangeException(nameof(newIndex), "Invalid animation index");

        currentAnimationIndex = newIndex;
        AnimationInformation anim = Animations[currentAnimationIndex];
        currentTimeInTicks = 0;
        AnimationFrameLeft = 0;
        AnimationFrameRight = 1;
        blendFactor = 0;
    }

    public void Update(GameTime gameTime)
    {
        if (!isPlaying || currentAnimationIndex == -1)
            return;

        var anim = Animations[currentAnimationIndex];
        double ticksPerSecond = anim.TicksPerSecond > 0 ? anim.TicksPerSecond : 24.0;
        double deltaTicks = gameTime.ElapsedGameTime.TotalSeconds * ticksPerSecond;

        currentTimeInTicks += deltaTicks;

        if (currentTimeInTicks >= anim.DurationInTicks)
        {
            if (isLooping)
            {
                currentTimeInTicks %= anim.DurationInTicks;
            }
            else
            {
                currentTimeInTicks = anim.DurationInTicks;
                isPlaying = false;
                AnimationFrameLeft = anim.frames - 1;
                AnimationFrameRight = anim.frames - 1;
                blendFactor = 0;
                return;
            }
        }

        double frameTime = anim.DurationInTicks / anim.frames;
        int currentFrame = (int)(currentTimeInTicks / frameTime);
        AnimationFrameLeft = currentFrame;
        AnimationFrameRight = (currentFrame + 1) % anim.frames;

        double localTime = currentTimeInTicks - (frameTime * currentFrame);
        blendFactor = (float)(localTime / frameTime);
    }

    public void Draw(GameTime gameTime){
        // setup constant buffers
        // set correct structured buffer
        // bla bla bla
    }

    public AnimationInformation GetAnimationInformation(){
        return null;
    }
}
