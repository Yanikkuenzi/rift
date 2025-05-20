using System;
using System.Net;
using MathNet.Numerics.Optimization.ObjectiveFunctions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Rift.RenderSystem.Buffers;
using SharpDX.MediaFoundation;
using Vector3 = System.Numerics.Vector3;
namespace Rift.Components;


public class CameraController 
{
    public PlayerIndex PlayerIndex;
    private GamePadState _previousState;

    private CameraBuffer _cameraBuffer;

    private float _yaw;
    private float _pitch;
    private float sensitivity = 2.0f;

    private float cameraSpeedMultiplier = 2.5f;

    
    private bool _rtWasPressed = false;
    private bool _ltWasPressed = false;

    private bool targetLocked = false;

    private bool creativeMode = false;

    private bool wasTargetLockedPressed = false;
    private bool wasToggleCreativePressed = false;


    public CameraController(CameraBuffer cameraBuffer, PlayerIndex playerIndex = PlayerIndex.One)
    {
        PlayerIndex = playerIndex;
        _previousState = GamePad.GetState(PlayerIndex);
        _cameraBuffer = cameraBuffer;
    }

    public void Update(GameTime gameTime)
    {

        GamePadState pad = GamePad.GetState(PlayerIndex.One);

        if (!pad.IsConnected)
            return;

           bool rtPressed = pad.Triggers.Right > 0.5f;
        if (rtPressed && !_rtWasPressed)
            _cameraBuffer.toggleBreathing();
        _rtWasPressed = rtPressed;

        // === Toggle shaking with LT ===
        bool ltPressed = pad.Triggers.Left > 0.5f;
        if (ltPressed && !_ltWasPressed)
            _cameraBuffer.toggleShake();
        _ltWasPressed = ltPressed;

        bool targetLockedPressed = pad.IsButtonDown(Buttons.B);
        if(targetLockedPressed && !wasTargetLockedPressed){
            targetLocked = !targetLocked;
        }
        wasTargetLockedPressed = targetLockedPressed;

        bool toggleCreativePressed = pad.IsButtonDown(Buttons.Y);
        if(toggleCreativePressed && !wasToggleCreativePressed){
            creativeMode = !creativeMode;
        }
        wasToggleCreativePressed = toggleCreativePressed;


        if (creativeMode){
            UpdateCreativeMode(gameTime);
        }else{
            UpdateSurvivalMode(gameTime);

        }

        
     

    }

    public void UpdateSurvivalMode(GameTime gameTime){
        GamePadState pad = GamePad.GetState(PlayerIndex.One);

        if (!pad.IsConnected)
            return;

        // _cameraBuffer.UpdateMovement(gameTime, pad);

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
          // === Rotation via Right Stick ===
        float lookX = pad.ThumbSticks.Right.X;
        float lookY = -pad.ThumbSticks.Right.Y;

        _yaw -= lookX * sensitivity * dt;
        _pitch -= lookY * sensitivity * dt;
        _pitch = Math.Clamp(_pitch, -MathF.PI / 2f + 0.01f, MathF.PI / 2f - 0.01f);

        // === Forward/Right vectors ===

        Vector3 forward = new(
            MathF.Cos(_pitch) * MathF.Sin(_yaw),
            MathF.Sin(_pitch),
            MathF.Cos(_pitch) * MathF.Cos(_yaw)
        );

        // Flattened forward vector for XZ plane movement only
        Vector3 forwardXZ = Vector3.Normalize(new Vector3(forward.X, 0, forward.Z));
        Vector3 right = Vector3.Normalize(Vector3.Cross( forwardXZ, Vector3.UnitY));
        Vector3 up = Vector3.Normalize(Vector3.Cross(right, forward));
        _cameraBuffer.SetCameraUp(ref up);

        Vector2 moveStick = new Vector2(pad.ThumbSticks.Left.X, pad.ThumbSticks.Left.Y);
        Vector3 move = Vector3.Zero;
        move += forwardXZ * moveStick.Y;
        move += right * moveStick.X;

if (pad.IsButtonDown(Buttons.RightShoulder))
    move += Vector3.UnitY;
if (pad.IsButtonDown(Buttons.LeftShoulder))
    move -= Vector3.UnitY;

        // === Up/Down movement via Shoulders ===
        if (pad.IsButtonDown(Buttons.RightShoulder))
            move += Vector3.UnitY;
        if (pad.IsButtonDown(Buttons.LeftShoulder))
            move -= Vector3.UnitY;

        float speed = _cameraBuffer._cameraSpeed;
        if (pad.IsButtonDown(Buttons.A))
            speed *= cameraSpeedMultiplier;


        if (move != Vector3.Zero)
        {
            move = Vector3.Normalize(move);
            Vector3 newPosition = _cameraBuffer.CameraPosition + move * speed * dt;
            _cameraBuffer.SetCameraPosition(ref newPosition);
        }

            Vector3 newTarget = _cameraBuffer.CameraPosition + forward;
            _cameraBuffer.SetCameraTarget(ref newTarget);
        
       
    }

    public void UpdateCreativeMode(GameTime gameTime){
        GamePadState pad = GamePad.GetState(PlayerIndex.One);

        if (!pad.IsConnected)
            return;

        // _cameraBuffer.UpdateMovement(gameTime, pad);

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // === Rotation via Right Stick ===
        float lookX = pad.ThumbSticks.Right.X;
        float lookY = -pad.ThumbSticks.Right.Y;

        _yaw -= lookX * sensitivity * dt;
        _pitch -= lookY * sensitivity * dt;
        _pitch = Math.Clamp(_pitch, -MathF.PI / 2f + 0.01f, MathF.PI / 2f - 0.01f);

        // === Forward/Right vectors ===

        Vector3 forward = new(
            MathF.Cos(_pitch) * MathF.Sin(_yaw),
            MathF.Sin(_pitch),
            MathF.Cos(_pitch) * MathF.Cos(_yaw)
        );
        forward = Vector3.Normalize(forward);
        Vector3 right = Vector3.Normalize(Vector3.Cross(forward, Vector3.UnitY));
        Vector3 up = Vector3.Normalize(Vector3.Cross(right, forward));
        _cameraBuffer.SetCameraUp(ref up);

         // === Movement ===
        Vector2 moveStick = new Vector2(pad.ThumbSticks.Left.X, pad.ThumbSticks.Left.Y);
        Vector3 move = Vector3.Zero;
        move += forward * moveStick.Y;
        move += right * moveStick.X;

         // === Up/Down movement via Shoulders ===
        if (pad.IsButtonDown(Buttons.RightShoulder))
            move += Vector3.UnitY;
        if (pad.IsButtonDown(Buttons.LeftShoulder))
            move -= Vector3.UnitY;

        float speed = _cameraBuffer._cameraSpeed;
        if (pad.IsButtonDown(Buttons.A))
            speed *= cameraSpeedMultiplier;

        if (move != Vector3.Zero)
        {
            move = Vector3.Normalize(move);
            Vector3 newPosition = _cameraBuffer.CameraPosition + move * speed * dt;
            _cameraBuffer.SetCameraPosition(ref newPosition);
        }

        Vector3 newTarget = _cameraBuffer.CameraPosition + forward;

        _cameraBuffer.SetCameraTarget(ref newTarget);


    }
}

