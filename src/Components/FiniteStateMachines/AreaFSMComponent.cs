using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;
using System.Drawing.Text;

namespace Rift.Components.FiniteStateMachines
{
    public enum AreaState { Accessible, Blocked }
    public enum AreaTrigger { Block, Unblock }

    public class AreaStateMachineComponent : StateMachineComponent<AreaState, AreaTrigger>
    {

        private double _blockTimer;
        public AreaStateMachineComponent() : base(AreaState.Accessible)
        {
            SetLastState(AreaState.Accessible);
            // all state transitions
            _stateMachine.Configure(AreaState.Accessible)
                .Permit(AreaTrigger.Block, AreaState.Blocked) // River bomb detonated
                .OnEntry(() => Logger.Yanik("Area").Information("Entered Accessible State"));
            _stateMachine.Configure(AreaState.Blocked)
                .Permit(AreaTrigger.Unblock, AreaState.Accessible) // Timer expired
                .OnEntry(() => Logger.Yanik("Area").Information("Entered Blocked State"));

            _blockTimer = 0;

        }

        public void UpdateState(GameTime gameTime)
        {
            switch (CurrentState)
            {
                case AreaState.Blocked:
                    _blockTimer += gameTime.ElapsedGameTime.TotalSeconds;
                    if (_blockTimer >= GameConfig.Bomb.RiverBombEffectDuration)
                    {
                        Fire(AreaTrigger.Unblock);
                        _blockTimer = 0;
                    }
                    break;
                case AreaState.Accessible:
                    break;
            }
        }
    }
}