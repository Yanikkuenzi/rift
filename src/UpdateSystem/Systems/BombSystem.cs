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
        private ComponentMapper<PlayerStateMachineComponent> _playerFSMMapper;
        private ComponentMapper<TransformComponent> _transformMapper;

        private PhysicsSimulation _physicsSimulation;
        //Gonna need also kinematic and dynamic physics component

        public BombSystem(PhysicsSimulation physicsSimulation) : base(Aspect.All(typeof(BombComponent), typeof(BombStateMachineComponent))) {
            _physicsSimulation = physicsSimulation;
            Logger.Maddie("Bomb").Information("BombSystem created");
        }
        
        public override void Initialize(IComponentMapperService mapperService) {
            Logger.Maddie("Bomb").Information("BombSystem initialized");
            _bombMapper = mapperService.GetMapper<BombComponent>();
            _bombFsmMapper = mapperService.GetMapper<BombStateMachineComponent>();
            _playerFSMMapper = mapperService.GetMapper<PlayerStateMachineComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
        }

        public override void Update(GameTime gameTime) {

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            

            if (ActiveEntities == null)
            {
                Logger.Maddie("Bomb").Information("No active Entities in Bomb System");

                return;
            }

            foreach (var entity in ActiveEntities) {
                var bomb = _bombMapper.Get(entity);
                var bombFsm = _bombFsmMapper.Get(entity);

                bombFsm.UpdateState(gameTime);

                switch (bombFsm.CurrentState) {
                    case BombState.Thrown:
                        break;
                    case BombState.Dropped:

                    case BombState.Exploding:
                        if (bombFsm.Explode) {
                            if (bomb.BombType == Enums.BombTypes.StandardBomb) 
                            {
                                triggerStandardExplodingEffects(entity, bomb);
                            }
                            bombFsm.Explode = false;
                        }
                    
                        break;
                    case BombState.Expired:
                        DestroyEntity(entity);
                        break;
                    default:
                        break;
                }

                _bombFsmMapper.Put(entity, bombFsm); // this is not a thing to use -- need to change this 
            }
        }

        public void triggerStandardExplodingEffects(int entityId, BombComponent bomb) 
        {
            Logger.Maddie("Bomb").Information("Bomb effectes are triggering");

            var transform = _transformMapper.Get(entityId);
            if (transform == null)
            {
                Logger.Maddie("Bomb").Warning($"No transform found for entity {entityId}!");
                return;
            }
            
            var bombPosition = transform.Position;
            var entities = _physicsSimulation.GetAllNearbyEntitiesSphere(bombPosition, bomb.ExplosionRadius);

            foreach (var nearbyEntity in entities)
            {
                if (_playerFSMMapper.Has(nearbyEntity.entityId))
                {
                    var playerFsm = _playerFSMMapper.Get(nearbyEntity.entityId);
                    playerFsm.Stun();
                    Logger.Maddie("Bomb").Information($"Player stunned!");
                }
                /**
                if (_itemFSMMapper.Has(nearbyEntity.entityId))
                {
                    DestroyEntity(nearbyEntity);
                    //break; -- commented out for now cause we could have close item and close bomb ?
                }**/

            }

    
        }

        public void throwMovement(PhysicsSimulation physicsSimulation) {}


       

        //Drop Bomb
        public void DropBomb()
        {
            
        }

        //ThrowBomb
        public void ThrowBomb()
        {
            
        }

        //Arm Bomb
        public void ArmBomb()
        {
            
        }

        
    }
}