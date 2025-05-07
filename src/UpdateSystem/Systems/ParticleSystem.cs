using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using DefaultEcs;
using DefaultEcs.System;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using MonoGame.Extended.Particles;
using Vector2 = System.Numerics.Vector2;

// Yanik
namespace Rift.UpdateSystem.Systems
{
    public class ParticleSystem : AEntitySetSystem<GameTime>
    {

        private PhysicsSimulation _physicsSimulation;

        public ParticleSystem(World world)
            : base(world.GetEntities().With<ParticleComponent>()
                                    .With<TransformComponent>()
                                    .With<ParticleStateMachineComponent>().AsSet())
        {
            Logger.Yanik("Particle").Information("ParticleSystem created");
            _physicsSimulation = PhysicsSimulation.Singleton;
        }

        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            foreach (Entity entity in entities)
            {
                if (!entity.IsAlive) continue;
                var stateMachine = entity.Get<ParticleStateMachineComponent>();
                stateMachine.UpdateState(gameTime);
                // UpdateSprite(entity);

                if (stateMachine.CurrentState == ParticleState.Expired)
                {
                    var dynamicComponent = entity.Get<DynamicPhysicsComponent>();
                    _physicsSimulation.PhysicsSim.Bodies.Remove(dynamicComponent.Body.Handle);
                    _physicsSimulation.RemoveDynamicPhysicsEntity(entity);
                    entity.Dispose();
                }
            }
        }

        private void UpdateSprite(Entity entity)
        {
            const int max_idx = 7;
            StatusBarComponent statusBar = entity.Get<StatusBarComponent>();
            ParticleStateMachineComponent particleFSM = entity.Get<ParticleStateMachineComponent>();
            float lifeLeftFraction = 1f - Math.Clamp(particleFSM.Timer / particleFSM.Lifetime, 0, 1);

            int cur_idx = (int)(max_idx * lifeLeftFraction);
            statusBar.StatusBars[0].SpriteIndex = new Vector2(0, cur_idx);
            statusBar.StatusBars[0].SetLocalTransform();
        }
    }
}