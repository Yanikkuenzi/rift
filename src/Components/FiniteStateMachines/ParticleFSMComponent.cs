using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;
using System.Drawing.Text;

namespace Rift.Components.FiniteStateMachines
{
    public enum ParticleState { Expired, Active }
    public enum ParticleTrigger { Destroy }
    public class ParticleStateMachineComponent : StateMachineComponent<ParticleState, ParticleTrigger>
    {
        private float _timer = 0f;
        private float _lifetime;
        public float Lifetime => _lifetime;
        public float Timer => _timer;

        public ParticleStateMachineComponent(float lifetime) : base(ParticleState.Active)
        {
            _lifetime = lifetime;
            // all state transitions
            _stateMachine.Configure(ParticleState.Active)
                .Permit(ParticleTrigger.Destroy, ParticleState.Expired); // Activate particle system
                // .OnEntry(() => Logger.Yanik("Particle").Information("Entered Active State"));
            _stateMachine.Configure(ParticleState.Expired);
                // .OnEntry(() => Logger.Yanik("Particle ").Information("Entered Expired State"));
        }

        public void UpdateState(GameTime gameTime)
        {
            switch (CurrentState) {
                case ParticleState.Active:
                    _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (_timer >= _lifetime)
                    {
                        _stateMachine.Fire(ParticleTrigger.Destroy);
                        // Logger.Yanik("Particle").Information("Particle expired");
                    }
                    break;
            }
        }
    }
    
}