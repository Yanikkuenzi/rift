using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Input;

// Yanik
namespace Rift.UpdateSystem.Systems
{
    public class ParticleSystem : EntityUpdateSystem
    {

        private ComponentMapper<ParticleComponent> _particleMapper;
        private ComponentMapper<ParticleStateMachineComponent> _stateMachineMapper;
        private ComponentMapper<TransformComponent> _transformMapper;
        private PhysicsSimulation _physicsSimulation;

        public ParticleSystem() :
         base(Aspect.All(typeof(ParticleComponent), typeof(TransformComponent), typeof(ParticleStateMachineComponent)))
        {
            Logger.Yanik("Particle").Information("ParticleSystem created");
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            Logger.Yanik("Particle").Information("ParticleSystem Initialized");
            _particleMapper = mapperService.GetMapper<ParticleComponent>();
            _stateMachineMapper = mapperService.GetMapper<ParticleStateMachineComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _physicsSimulation = PhysicsSimulation.Singleton;
        }

        public override void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            foreach (var entity in ActiveEntities) {
                var stateMachine = _stateMachineMapper.Get(entity);

                stateMachine.UpdateState(gameTime);

                if (stateMachine.CurrentState == ParticleState.Expired) {
                    Logger.Yanik("Particle").Information("Removing Particle");

                    var entityObject = GetEntity(entity);
                    entityObject.Detach<DynamicPhysicsComponent>();
                    entityObject.Detach<ParticleComponent>();
                    entityObject.Detach<ParticleStateMachineComponent>();
                    entityObject.Detach<TransformComponent>();
                    _physicsSimulation.RemoveDynamicPhysicsEntity(entity);
                    DestroyEntity(entity);

                    Logger.Yanik("Particle").Information("Removed particle");
                }
            }
        }

    }
}