using Stateless;

namespace Rift.Components.FiniteStateMachines
{
    // component wrapping a state machine
    public class StateMachineComponent<TState, TTrigger> 
        where TState : struct
        where TTrigger : struct
     {
        // state machine attribute
        protected StateMachine<TState, TTrigger> _stateMachine { get; }
        
        //getter
        public TState CurrentState => _stateMachine.State;
        
        //constructor
        public StateMachineComponent(TState initialState)
        {
            _stateMachine = new StateMachine<TState, TTrigger>(initialState);
        }
        
        // method to trigger state transition
        public void Fire(TTrigger trigger)
        {
            if (_stateMachine.CanFire(trigger))
            {
                _stateMachine.Fire(trigger);
            }
        }
        
        public virtual void Update(Microsoft.Xna.Framework.GameTime gameTime) {}
    }
}