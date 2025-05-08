using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Config;
using Rift.Enums;
using Vector3 = System.Numerics.Vector3;

using Rift.Components.Render;
using DefaultEcs;
using Rift.AudioSystem;


// There are many bugs here, I will fix them once merged probabily 
namespace Rift.Components.FiniteStateMachines
{
    public enum PlayerFallingState { Normal, Falling }
    public enum PlayerFallingTrigger { Fall, Respawn }

    public class PlayerFallingStateMachineComponent :
            StateMachineComponent<PlayerFallingState, PlayerFallingTrigger>
    {
        public float CountdownTimer { get; set; } = 0f;

        public bool spawn { get; set; } = false;
        public PlayerFallingStateMachineComponent() : base(PlayerFallingState.Normal)
        {
            // all state transitions
            _stateMachine.Configure(PlayerFallingState.Normal)
                .Permit(PlayerFallingTrigger.Fall, PlayerFallingState.Falling)
                .OnEntry(() =>
                {
                    CountdownTimer = 0f;
                    Logger.Aimen($"Player spawn").Information("Player spawn set to true");
                    spawn = true;
                });

            _stateMachine.Configure(PlayerFallingState.Falling)
                .Permit(PlayerFallingTrigger.Respawn, PlayerFallingState.Normal)
                .OnEntry(() =>
                {
                    CountdownTimer = 0f;
                    Logger.Aimen($"Player spawn").Information("Player falling");
                });

        }

        public void UpdateState(GameTime gameTime)
        {
            if (CurrentState == PlayerFallingState.Falling)
            {
                // Update the countdown timer
                CountdownTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (CountdownTimer > GameConfig.Player.RespawnDuration)
                {
                    _stateMachine.Fire(PlayerFallingTrigger.Respawn);
                    CountdownTimer = 0f;
                }
            }
        }
    }
}