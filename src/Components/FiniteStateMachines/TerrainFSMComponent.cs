using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Config;
using System.Drawing.Text;

namespace Rift.Components.FiniteStateMachines
{
    public enum TerrainState { Walkable, Blocked, Destroyed };
    public enum TerrainTrigger { Block, Unblock, Destroy }

    public class TerrainStateMachineComponent : StateMachineComponent<TerrainState, TerrainTrigger>
    {
        public TerrainStateMachineComponent() : base(TerrainState.Blocked)
        {
            _stateMachine.Configure(TerrainState.Walkable)
                .Permit(TerrainTrigger.Block, TerrainState.Blocked) // on block
                .Permit(TerrainTrigger.Destroy, TerrainState.Destroyed); // on destroy

            _stateMachine.Configure(TerrainState.Blocked)
                .Permit(TerrainTrigger.Unblock, TerrainState.Walkable) // on unblock
                .Permit(TerrainTrigger.Destroy, TerrainState.Destroyed); // on destroy
        }

        public void UpdateState(GameTime gameTime, TerrainComponent terrainComponent)
        { }
    }
}

