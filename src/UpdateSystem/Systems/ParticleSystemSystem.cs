using Microsoft.Xna.Framework;
// using MonoGame.Extended.ECS;
// using MonoGame.Extended.ECS.Systems;
using DefaultEcs;
using DefaultEcs.System;
using Rift.Components;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using System;
using Rift.Components.FiniteStateMachines;
namespace Rift.UpdateSystem.Systems
{
    public class ParticleSystemSystem : AEntitySetSystem<GameTime>
    {
        private float _timeSinceLastSpawn = 0f;
        private Random _random = new Random();
        private const float _minScale = 0.001f; // Minimum particle size
        public ParticleSystemSystem(World world)
            : base(world.GetEntities().With<ParticleSystemComponent>()
                                    .With<TransformComponent>()
                                    .With<ParticleSystemStateMachineComponent>().AsSet()) {

        }

        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities) {
            foreach (Entity entity in entities) {
                var ps = entity.Get<ParticleSystemComponent>();
                var stateMachine = entity.Get<ParticleSystemStateMachineComponent>();
                var transform = entity.Get<TransformComponent>();

                stateMachine.UpdateState(gameTime);
                switch (stateMachine.CurrentState) {
                    case ParticleSystemState.Idle:
                        // Don't spawn new particles if the system is inactive
                        continue;

                    case ParticleSystemState.Active:
                        // Reset the time since last spawn if after returning to active state
                        if (stateMachine.LastState == ParticleSystemState.Idle) _timeSinceLastSpawn = 0f;
                        // Update the time since last spawn
                        _timeSinceLastSpawn += (float)gameTime.ElapsedGameTime.TotalSeconds;

                        // Model the spawning process using an exponential distribution.
                        // The mean time between spawns is 1 / spawnRate.
                        // We have a random varible T ~ Exp(spawnRate). For each call
                        // compute the probability that a new particle is spawned.

                        // Time since last spawned particle
                        float prob_spawned = 1f - MathF.Exp(-ps.SpawnRate * _timeSinceLastSpawn);
                        // Spawn a new particle with probability prob_spawned
                        if (_random.NextSingle() <= prob_spawned) {
                            // Choose lifetime in [Lifetime - LifetimeSpread, Lifetime + LifetimeSpread], lifetime >= 0
                            float lifetime = Math.Max(ps.ParticleLifetime + (2*_random.NextSingle() - 1f) * ps.ParticleLifetimeSpread, 0f);
                            // Choose scale in [Scale - ScaleSpread, Scale + ScaleSpread], scale >= _minScale
                            float scale = Math.Max(ps.Scale + (2*_random.NextSingle() - 1f) * ps.ScaleSpread, _minScale);
                            // Choose speed in [Speed - SpeedSpread, Speed + SpeedSpread], speed >= 0
                            float speed = Math.Max(ps.Speed + (2*_random.NextSingle() - 1f) * ps.SpeedSpread, 0f);
                            
                            // Choose a random vector `rand` and perturb the direction a bit using
                            // the cross product of the direction and a `rand`
                            Vector3 rand = Vector3.Normalize(
                                            new Vector3(_random.NextSingle() - 0.5f,
                                                        _random.NextSingle() - 0.5f,
                                                        _random.NextSingle() - 0.5f));
                            // Pick an angle in [0, directionSpread] uniformly, make sure its strictly less than pi/2 (90 degrees)
                            float phi = MathF.Min(_random.NextSingle() * ps.DirectionSpread, (float)Math.PI / 2f - 0.01f);
                            // Actually perturb the direction using the angle and the cross product
                            Vector3 perturbationDirection = Vector3.Normalize(Vector3.Cross(ps.Direction, rand))
                                                            * MathF.Tan(phi);

                            Vector3 velocity = Vector3.Normalize(ps.Direction + perturbationDirection) * speed;
                            EntityFactory.CreateParticle(transform.Position, Vector3.One * scale, velocity, lifetime);
                        }
                        break;

                    case ParticleSystemState.Expired:
                        entity.Dispose();
                        entity.Disable();
                        continue;
                }
            }
        }
    }
}