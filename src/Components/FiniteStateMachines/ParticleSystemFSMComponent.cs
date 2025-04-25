using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;
using System.Drawing.Text;

namespace Rift.Components.FiniteStateMachines
{
    public enum ParticleSystemState { Idle, Active, Expired }
    public enum ParticleSystemTrigger { Activate, Deactivate, Destroy}

    public class ParticleSystemStateMachineComponent : StateMachineComponent<ParticleSystemState, ParticleSystemTrigger>
    {
        private float _timer = 0f;
        private float _lifetime;

        public ParticleSystemStateMachineComponent(float lifetime = Single.MaxValue) : base(ParticleSystemState.Active)
        {
            _lifetime = lifetime;
            SetLastState(ParticleSystemState.Idle);
            // all state transitions
            _stateMachine.Configure(ParticleSystemState.Idle)
                .Permit(ParticleSystemTrigger.Activate, ParticleSystemState.Active) // Activate particle system
                .Permit(ParticleSystemTrigger.Destroy, ParticleSystemState.Expired) 
                .OnEntry(() => Logger.Yanik("Particle System").Information("Entered Idle State"));
            _stateMachine.Configure(ParticleSystemState.Active)
                .Permit(ParticleSystemTrigger.Deactivate, ParticleSystemState.Idle) // Deactivate particle system
                .Permit(ParticleSystemTrigger.Destroy, ParticleSystemState.Expired) 
                .OnEntry(() => Logger.Yanik("Particle System").Information("Entered Active State"));
            _stateMachine.Configure(ParticleSystemState.Expired)
                .OnEntry(() => Logger.Yanik("Particle System").Information("Entered Expired State"));
        }

        public void UpdateState(GameTime gameTime)
        {
            switch (CurrentState) {
                case ParticleSystemState.Active:
                    _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                    Logger.Yanik("Particle System").Information($"Timer: {_timer} Lifetime: {_lifetime}");
                    if (_timer >= _lifetime)
                    {
                        _stateMachine.Fire(ParticleSystemTrigger.Destroy);
                    }
                    break;
            }
        }

    }

    
}