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
    public enum PlayerSpeedState {Slow, Normal, Fast}
    public enum PlayerSpeedTrigger { StartSlow, StartNormal, StartFast}

    public class PlayerSpeedStateMachineComponent :
            StateMachineComponent<PlayerSpeedState, PlayerSpeedTrigger>
    {
        public AnimationRuntimeComponent animationRuntime;
        private float _timer = 0f;
        public PlayerSpeedStateMachineComponent() : base(PlayerSpeedState.Normal)
        {
            // all state transitions
            _stateMachine.Configure(PlayerSpeedState.Normal)
                .Permit(PlayerSpeedTrigger.StartSlow, PlayerSpeedState.Slow)
                .Permit(PlayerSpeedTrigger.StartFast, PlayerSpeedState.Fast)
                .OnEntry(() => {
                    Logger.Bruce($"Player speed").Information("Player speed set to normal");
                    animationRuntime.SetSpeed(1.0f);
                });

            _stateMachine.Configure(PlayerSpeedState.Slow)
                .Permit(PlayerSpeedTrigger.StartNormal, PlayerSpeedState.Normal)
                .Permit(PlayerSpeedTrigger.StartFast, PlayerSpeedState.Fast)
                .OnEntry(() => {
                    Logger.Bruce($"Player speed").Information("Player speed set to slow");
                    animationRuntime.SetSpeed(0.5f);
                    _timer = 0f;
                });

            _stateMachine.Configure(PlayerSpeedState.Fast)
                .Permit(PlayerSpeedTrigger.StartNormal, PlayerSpeedState.Normal)
                .Permit(PlayerSpeedTrigger.StartSlow, PlayerSpeedState.Slow)
                .OnEntry(() => {
                    Logger.Bruce($"Player speed").Information("Player speed set to fast");
                    animationRuntime.SetSpeed(2f);
                    _timer = 0f;
                });
        }

        public float GetMovementSpeed()
        {
            switch (CurrentState) {
                case PlayerSpeedState.Normal:
                    return GameConfig.Player.BaseMovementSpeed;
                case PlayerSpeedState.Slow:
                    return GameConfig.Player.BaseMovementSpeed * GameConfig.Player.SlowSpeedMultiplier;
                case PlayerSpeedState.Fast:
                    return GameConfig.Player.BaseMovementSpeed * GameConfig.Player.FastSpeedMultiplier;
            }

            // Default case, should not happen
            return 0f;
        }

        public void UpdateState(GameTime gameTime) {
            switch (CurrentState) {
                case PlayerSpeedState.Slow:
                case PlayerSpeedState.Fast:
                    _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (_timer >= GameConfig.Player.SpeedChangeDuration)
                    {
                        Fire(PlayerSpeedTrigger.StartNormal);
                    }
                    break; 
            }
        }

        public void DecreaseSpeed() {
            // If the player already is slow, extend the duration
            // of the effect. Otherwise, decrease the speed
            // by going down one step in the hierarchy of speeds.
            switch (CurrentState) {
                case PlayerSpeedState.Slow:
                    _timer -= GameConfig.Player.SpeedChangeDuration;
                    break;
                case PlayerSpeedState.Normal:
                    Fire(PlayerSpeedTrigger.StartSlow);
                    break;
                case PlayerSpeedState.Fast:
                    Fire(PlayerSpeedTrigger.StartNormal);
                    break;
            }
        }

        public void IncreaseSpeed() {
            // If the player already is fast, extend the duration
            // of the effect. Otherwise, increase the speed
            // by going up one step in the hierarchy of speeds.
            switch (CurrentState) {
                case PlayerSpeedState.Fast:
                    _timer -= GameConfig.Player.SpeedChangeDuration;
                    break;
                case PlayerSpeedState.Normal:
                    Fire(PlayerSpeedTrigger.StartFast);
                    break;
                case PlayerSpeedState.Slow:
                    Fire(PlayerSpeedTrigger.StartNormal);
                    break;
            }
        }
    }
}