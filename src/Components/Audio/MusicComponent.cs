using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Components.FiniteStateMachines;

namespace Rift.Components.Audio
{
    public class MusicComponent
    {
        private MusicStateMachineComponent _musicStateMachine;
        
        public MusicComponent(MusicStateMachineComponent musicStateMachine)
        {
            _musicStateMachine = musicStateMachine;
        }
        
        public void TriggerMusic(MusicTrigger trigger)
        {
            _musicStateMachine.Fire(trigger);
            
        }
        
        public MusicState GetCurrentState()
        {
            return _musicStateMachine.CurrentState;
        }
    }
}