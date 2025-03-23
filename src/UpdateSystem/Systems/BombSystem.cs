using System;
using System.Collections.Generic;
using System.Numerics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Config;
using Vector3 = System.Numerics.Vector3;

namespace Rift.UpdateSystem.Systems
{
    public class BombSystem : EntityUpdateSystem
    {
        private ComponentMapper<BombComponent> _bombMapper;
        private ComponentMapper<BombStateMachineComponent> _bombFsmMapper;
        private ComponentMapper<TransformComponent> _transformMapper;
        private ComponentMapper<PlayerStateMachineComponent> _playerFsmMapper;
        private ComponentMapper<CharacterComponent> _characterMapper;
        //Gonna need also kinematic physics component

        public BombSystem(PlayerSystem playerSystem) : base(Aspect.All(typeof(BombComponent), typeof(TransformComponent), typeof(BombStateMachineComponent))) {}
        
        public override void Initialize(IComponentMapperService mapperService) {
            _bombMapper = mapperService.GetMapper<BombComponent>();
            _bombFsmMapper = mapperService.GetMapper<BombStateMachineComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _characterMapper = mapperService.GetMapper<CharacterComponent>();
        }

        public override void Update(GameTime gameTime) {

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            foreach (var entity in ActiveEntities) {
                var bomb = _bombMapper.Get(entity);
                var bombFsm = _bombFsmMapper.Get(entity);
                var transform = _transformMapper.Get(entity);

                bombFsm.CountdownDuration = bomb.CountdownDuration;
                bombFsm.ExplosionDuration = bomb.ExplosionDuration;
                bombFsm.UpdateState(gameTime);

                switch (bombFsm.CurrentState) {
                    case (BombState.Thrown):
                        throwMovement(transform, bombFsm, dt);
                        break;
                    case (BombState.Exploding):
                        if (bombFsm.ExplosionTimer < dt) {
                            triggerExplodingEffects(entity, bomb, transform);
                        }
                        break;
                    case (BombState.Expired):
                        DestroyEntity(entity);
                        break;
                    default:
                        break;
                }

                _bombFsmMapper.Put(entity, bombFsm); // this is not a thing to use
                _transformMapper.Put(entity, transform); // if you use put you are adding an extra entity
            }
        }

        public void throwMovement(TransformComponent transform, BombStateMachineComponent bombFsm, float dt) {}

        public void triggerExplodingEffects(int bombEntity, BombComponent bomb, TransformComponent transform) {}

        //Drop Bomb
        public void DropBomb(Entity bombEntity, Vector3 position)
        {
            if (_bombFsmMapper.Has(bombEntity.Id) && _transformMapper.Has(bombEntity.Id))
            {
                var bombFsm = _bombFsmMapper.Get(bombEntity);
                var transform = _transformMapper.Get(bombEntity);
                
                if (bombFsm.CurrentState == BombState.Armed)
                {
                    // TODO :fix transform to current position -- create a set position method in transform ?
                    
                    _transformMapper.Put(bombEntity.Id, transform); // CHANGE
                    
                    bombFsm.Fire(BombTrigger.Drop);
                    _bombFsmMapper.Put(bombEntity.Id, bombFsm); // CHANGE 
                }
            }
        }

        //ThrowBomb
        public void ThrowBomb(Entity bombEntity, Vector3 position, Vector3 direction, float force)
        {
            if (_bombFsmMapper.Has(bombEntity.Id) && _transformMapper.Has(bombEntity.Id))
            {
                var bombFsm = _bombFsmMapper.Get(bombEntity);
                var transform = _transformMapper.Get(bombEntity);
                
                if (bombFsm.CurrentState == BombState.Armed)
                {
                
                    _transformMapper.Put(bombEntity.Id, transform); // CHANGE 
                    
                    // Set throw parameters
                    bombFsm.ThrowDirection = Vector3.Normalize(direction);
                    bombFsm.ThrowForce = force;
                    
                    // Change state
                    bombFsm.Fire(BombTrigger.Throw);
                    _bombFsmMapper.Put(bombEntity.Id, bombFsm); // CAHNGE
                }
            }
        }

        //Arm Bomb
        public void ArmBomb(Entity bombEntity)
        {
            if (_bombFsmMapper.Has(bombEntity.Id))
            {
                var bombFsm = _bombFsmMapper.Get(bombEntity);
                if (bombFsm.CurrentState == BombState.Inactive || bombFsm.CurrentState == BombState.Dropped)
                {
                    bombFsm.Fire(BombTrigger.Arm);
                    _bombFsmMapper.Put(bombEntity.Id, bombFsm); // CHANGE 
                }
            }
        }

        //Create bomb
        public Entity CreateBomb(World world, Enums.BombTypes bombType, Vector3 position)
        {
            // Create bomb entity
            Entity bombEntity = world.CreateEntity();
            
            // Create components
            BombComponent bombComponent = new BombComponent(bombType);
            BombStateMachineComponent bombFsm = new BombStateMachineComponent();
            TransformComponent transform = new TransformComponent(
                position,
                Matrix4x4.Identity,
                new Vector3(0.2f) // Small bomb size
            );
            
            // Attach components
            bombEntity.Attach(bombComponent);
            bombEntity.Attach(bombFsm);
            bombEntity.Attach(transform);
            
            return bombEntity;
        }

        //Also gonna want to add a method that attached the bomb position to the character movement when it is in armed state
        //Check with Yannik how he is doing these updates 

        
    }
}