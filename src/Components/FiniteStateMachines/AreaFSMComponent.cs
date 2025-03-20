using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;

namespace Rift.Components.FiniteStateMachines
{
    public enum AreaState { Default }
    public enum AreaTrigger { }

    public class AreaStateMachineComponent : StateMachineComponent<AreaState, AreaTrigger>
    {


        public AreaStateMachineComponent() : base(AreaState.Default)
        {

        }


        public void UpdateState()
        {

        }
    }
}