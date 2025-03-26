using Stateless;

namespace Rift.Components.FiniteStateMachines;

    // component wrapping a state machine
using Stateless;

public class StateMachineComponent<TState, TTrigger>
    where TState : struct
    where TTrigger : struct
{
    protected StateMachine<TState, TTrigger> _stateMachine { get; }

    private TState _lastState;

    public TState CurrentState => _stateMachine.State;
    public TState LastState => _lastState;

    public void SetLastState(TState lastState){
        _lastState = lastState;
    }
    public StateMachineComponent(TState initialState)
    {
        _lastState = initialState;
        _stateMachine = new StateMachine<TState, TTrigger>(initialState);

        // Track last state before transition
        _stateMachine.OnTransitioned(t =>
        {
            _lastState = t.Source;
        });
    }

    public void Fire(TTrigger trigger)
    {
        if (_stateMachine.CanFire(trigger))
        {
            _stateMachine.Fire(trigger);
        }
    }

    public virtual void Update(Microsoft.Xna.Framework.GameTime gameTime) {}
}

