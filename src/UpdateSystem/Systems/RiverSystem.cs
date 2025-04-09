using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Rift.Components.Render;
using System;
using SharpDX;

using Rift.Config;
using BepuPhysics.Collidables;
using Rift.Components.FiniteStateMachines;
namespace Rift.UpdateSystem.Systems
{
    public class RiverSystem : EntityUpdateSystem
    {

        private ComponentMapper<RiverStateMachineComponent> _stateMachineMapper;
        private ComponentMapper<RiverComponent> _riverMapper;

        public RiverSystem()
                    : base(Aspect.All(typeof(RiverComponent), typeof(RiverStateMachineComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _stateMachineMapper = mapperService.GetMapper<RiverStateMachineComponent>();
            _riverMapper = mapperService.GetMapper<RiverComponent>();
        }

        public override void Update(GameTime gameTime)
        {
            foreach (var entity in ActiveEntities)
            {
                var river = _riverMapper.Get(entity);
                var stateMachine = _stateMachineMapper.Get(entity);

                // Update the state machine for each river
                // to count down time until the area is unblocked
                stateMachine.UpdateState(gameTime);

                // Only perform actions on state change
                if (stateMachine.CurrentState == stateMachine.LastState) continue;

                var physicsSimulation = PhysicsSimulation.Singleton;
                // Add or remove the collision layer based on the area type
                // The fire time is temporarily blocked from crossing the fire river
                // The water team is temporarily blocked from crossing the water river.
                switch(stateMachine.CurrentState)
                {
                    case RiverState.Crossable:
                        physicsSimulation.RemoveCollisionLayer(river.PhysicsHandle, river.TeamMask);
                        break;

                    case RiverState.Blocked:
                        physicsSimulation.AddCollisionLayer(river.PhysicsHandle, river.TeamMask);
                        break;
                }
            }

        }
        
    }
}