using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Stateless;
using Rift.Config;

namespace Rift.Components.FiniteStateMachines
{
    public enum VibrationState { On, Off }
    public enum VibrationTrigger { Start, Stop }

    public class VibrationStateMachineComponent : StateMachineComponent<VibrationState, VibrationTrigger>
    {

        private double _timer;
        private PlayerIndex _playerIndex;
        public VibrationStateMachineComponent(PlayerIndex playerIndex) : base(VibrationState.Off)
        {
            _playerIndex = playerIndex;
            // all state transitions
            _stateMachine.Configure(VibrationState.Off)
                .Permit(VibrationTrigger.Start, VibrationState.On)
                .OnEntry(() =>
                {
                    Logger.Yanik("Vibration").Information("Stopped vibration");
                    GamePad.SetVibration(_playerIndex, 0, 0);
                    _timer = 0;
                });
            _stateMachine.Configure(VibrationState.On)
                .Permit(VibrationTrigger.Stop, VibrationState.Off)
                .OnEntry(() =>
                {
                    float intensity = GameConfig.Input.ControllerVibrationIntensity;
                    Logger.Yanik("Vibration").Information("Started vibration");
                    GamePad.SetVibration(_playerIndex, intensity, intensity);
                });

        }

        public void UpdateState(GameTime gameTime)
        {
            if (CurrentState == VibrationState.Off) return;

            _timer -= Math.Min(gameTime.ElapsedGameTime.TotalSeconds, _timer);
            if (_timer == 0) Fire(VibrationTrigger.Stop);
        }

        public void Vibrate(double time)
        {
            _timer = time;
            if (CurrentState == VibrationState.Off) Fire(VibrationTrigger.Start);
        }
    }
}