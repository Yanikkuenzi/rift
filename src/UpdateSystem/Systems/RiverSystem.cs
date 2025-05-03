using Microsoft.Xna.Framework;

using Rift.Components;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Rift.Components.Render;
using System;
using SharpDX;

using Rift.Config;
using BepuPhysics.Collidables;
using Rift.Components.FiniteStateMachines;
using DefaultEcs.System;
using DefaultEcs;
using Rift.Enums;
namespace Rift.UpdateSystem.Systems
{
    public class RiverSystem : AEntitySetSystem<GameTime>
    {

        public RiverSystem(World world)
                    : base(world.GetEntities().With<RiverComponent>().With<RiverStateMachineComponent>().AsSet())
        {
        }


        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {
            foreach (var entity in entities)
            {
                if (!entity.IsAlive) continue;
                var river = entity.Get<RiverComponent>();
                var stateMachine = entity.Get<RiverStateMachineComponent>();

                // Update the state machine for each river
                // to count down time until the area is unblocked
                stateMachine.UpdateState(gameTime);

                // Only perform actions on state change
                if (stateMachine.CurrentState == stateMachine.LastState) continue;

                var physicsSimulation = PhysicsSimulation.Singleton;
                // Add or remove the collision layer based on the area type
                // The fire time is temporarily blocked from crossing the fire river
                // The water team is temporarily blocked from crossing the water river.
                CollisionLayerMask teamMask = river.Team == Teams.WaterTeam ? 
                                                CollisionLayerMask.WaterTeam :
                                                CollisionLayerMask.FireTeam;
                switch(stateMachine.CurrentState)
                {
                    case RiverState.Crossable:
                        physicsSimulation.RemoveCollisionLayer(river.PhysicsHandle, teamMask);
                        break;

                    case RiverState.Blocked:
                        physicsSimulation.AddCollisionLayer(river.PhysicsHandle, teamMask);
                        break;
                }
            }

        }
        
    }
}