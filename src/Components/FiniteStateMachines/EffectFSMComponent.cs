using System;
using Microsoft.Xna.Framework;
using Rift.Components;
using Rift.Config;
using Rift.AudioSystem;

namespace Rift.Components.FiniteStateMachines
{
     public enum EffectState { Active, Inactive }
     public enum EffectTrigger { Activate, Deactivate }

     public class EffectStateMachineComponent : StateMachineComponent<EffectState, EffectTrigger>
     {

        public EffectStateMachineComponent() : base(EffectState.Inactive)
        {
        }

        public void UpdateState()
        {   
        }

    }
}