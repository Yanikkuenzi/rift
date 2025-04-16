using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using DefaultEcs;
using DefaultEcs.System;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Input;

// Yanik
namespace Rift.UpdateSystem.Systems
{
    public class ParticleSystem : AEntitySetSystem<GameTime>
    {

        private PhysicsSimulation _physicsSimulation;

        public ParticleSystem(World world)
            : base(world.GetEntities().With<ParticleComponent>()
                                    .With<TransformComponent>()
                                    .With<ParticleStateMachineComponent>().AsSet()) {
            Logger.Yanik("Particle").Information("ParticleSystem created");
            _physicsSimulation = PhysicsSimulation.Singleton;
        }

        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            foreach (Entity entity in entities) {
                var stateMachine = entity.Get<ParticleStateMachineComponent>();
                stateMachine.UpdateState(gameTime);

                if (stateMachine.CurrentState == ParticleState.Expired) {
                    Logger.Yanik("Particle").Information("Removing Particle");

                    var dynamicComponent = entity.Get<DynamicPhysicsComponent>();
                    _physicsSimulation.PhysicsSim.Bodies.Remove(dynamicComponent.Body.Handle);
                    entity.Remove<DynamicPhysicsComponent>();
                    entity.Remove<TransformComponent>();
                    entity.Remove<ParticleComponent>();
                    entity.Remove<ParticleStateMachineComponent>();
                    entity.Dispose();

                    Logger.Yanik("Particle").Information("Removed particle");
                }
            }
        }

    }
}