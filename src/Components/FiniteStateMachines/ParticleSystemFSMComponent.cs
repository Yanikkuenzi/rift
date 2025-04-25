using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;
using System.Drawing.Text;

namespace Rift.Components.FiniteStateMachines
{
    public enum ParticleSystemState { Idle, Active }
    public enum ParticleSystemTrigger { Activate, Deactivate }

    public class ParticleSystemStateMachineComponent : StateMachineComponent<ParticleSystemState, ParticleSystemTrigger>
    {
        public ParticleSystemStateMachineComponent() : base(ParticleSystemState.Idle)
        {
            SetLastState(ParticleSystemState.Idle);
            // all state transitions
            _stateMachine.Configure(ParticleSystemState.Idle)
                .Permit(ParticleSystemTrigger.Activate, ParticleSystemState.Active) // Activate particle system
                .OnEntry(() => Logger.Yanik("Particle System").Information("Entered Idle State"));
            _stateMachine.Configure(ParticleSystemState.Active)
                .Permit(ParticleSystemTrigger.Deactivate, ParticleSystemState.Idle) // Deactivate particle system
                .OnEntry(() => Logger.Yanik("Particle System").Information("Entered Active State"));
        }
    }
    
}