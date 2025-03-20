using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;

namespace Rift.Components.FiniteStateMachines
{
    public enum AreaState { Default, Blocked }
    public enum AreaTrigger { BombDetonated, BlockExpire }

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