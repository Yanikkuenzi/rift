using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;

namespace Rift.Components.FiniteStateMachines
{
    public enum MapState { Default }
    public enum MapTrigger { }

    public class MapStateMachineComponent : StateMachineComponent<MapState, MapTrigger>
    {

        public MapStateMachineComponent() : base(MapState.Default)
        {
        }

        public void UpdateState()
        {
        }
    }
}