using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;
using System.Drawing.Text;

namespace Rift.Components.FiniteStateMachines
{
    public enum RiverState { Crossable, Blocked }
    public enum RiverTrigger { Block, Unblock }

    public class RiverStateMachineComponent : StateMachineComponent<RiverState, RiverTrigger>
    {

        private double _blockTimer;
        public RiverStateMachineComponent() : base(RiverState.Crossable)
        {
            SetLastState(RiverState.Crossable);
            // all state transitions
            _stateMachine.Configure(RiverState.Crossable)
                .Permit(RiverTrigger.Block, RiverState.Blocked) // River bomb detonated
                .OnEntry(() => Logger.Yanik("River").Information("Entered Crossable State"));
            _stateMachine.Configure(RiverState.Blocked)
                .Permit(RiverTrigger.Unblock, RiverState.Crossable) // Timer expired
                .OnEntry(() => Logger.Yanik("River").Information("Entered Blocked State"));

            _blockTimer = 0;

        }

        public void UpdateState(GameTime gameTime)
        {
            switch (CurrentState)
            {
                case RiverState.Blocked:
                    _blockTimer += gameTime.ElapsedGameTime.TotalSeconds;
                    if (_blockTimer >= GameConfig.Bomb.RiverBombEffectDuration)
                    {
                        Fire(RiverTrigger.Unblock);
                        _blockTimer = 0;
                    }
                    break;
                case RiverState.Crossable:
                    break;
            }
        }
    }
}