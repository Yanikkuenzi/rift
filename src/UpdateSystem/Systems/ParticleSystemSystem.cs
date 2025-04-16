using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using System;
using Rift.Components.FiniteStateMachines;
namespace Rift.UpdateSystem.Systems
{
    public class ParticleSystemSystem : EntityUpdateSystem
    {

        private ComponentMapper<ParticleSystemStateMachineComponent> _stateMachineMapper;
        private ComponentMapper<ParticleSystemComponent> _particleSystemMapper;
        private ComponentMapper<TransformComponent> _transformMapper;
        private GameTime _lastSpawned;
        private Random _random = new Random();
        private const float _minScale = 0.01f; // Minimum particle size
        public ParticleSystemSystem()
                    : base(Aspect.All(typeof(ParticleSystemComponent),
                        typeof(TransformComponent), typeof(ParticleSystemStateMachineComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _stateMachineMapper = mapperService.GetMapper<ParticleSystemStateMachineComponent>();
            _particleSystemMapper = mapperService.GetMapper<ParticleSystemComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
        }

        public override void Update(GameTime gameTime)
        {
            foreach (var entity in ActiveEntities) {
                var ps = _particleSystemMapper.Get(entity);
                var stateMachine = _stateMachineMapper.Get(entity);
                var transform = _transformMapper.Get(entity);
                // Don't spawn new particles if the system is inactive
                if (stateMachine.CurrentState == ParticleSystemState.Idle) continue;
                // System just became active again, set last spawn time to current game time
                if (stateMachine.LastState == ParticleSystemState.Idle) _lastSpawned = gameTime;

                // Model the spawning process using an exponential distribution.
                // The mean time between spawns is 1 / spawnRate.
                // We have a random varible T ~ Exp(spawnRate). For each call
                // compute the probability that a new particle is spawned.

                // Time since last spawned particle
                float dt = (float)(gameTime.ElapsedGameTime.TotalSeconds - 
                                    _lastSpawned.ElapsedGameTime.TotalSeconds);
                float prob_spawned = 1 - MathF.Exp(-ps.SpawnRate * dt);
                // Spawn a new particle with probability prob_spawned
                if (_random.NextSingle() <= prob_spawned) {
                    // Choose lifetime in [Lifetime - LifetimeSpread, Lifetime + LifetimeSpread], lifetime >= 0
                    float lifetime = Math.Max(ps.Lifetime + (2*_random.NextSingle() - 1f) * ps.LifetimeSpread, 0);
                    // Choose lifetime in [Lifetime - LifetimeSpread, Lifetime + LifetimeSpread], lifetime >= 0
                    float scale = Math.Max(ps.Scale + (2*_random.NextSingle() - 1f) * ps.LifetimeSpread, _minScale);
                    EntityFactory.CreateParticle(transform.Position, Vector3.One * scale, ps.Direction, lifetime);
                }
                
            }

        }
        
    }
}