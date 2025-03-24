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
        //Gonna need also kinematic and dynamic physics component

        public BombSystem() : base(Aspect.All(typeof(BombComponent), typeof(BombStateMachineComponent))) {
            Logger.Maddie("Bomb").Information("BombSystem created");
        }
        
        public override void Initialize(IComponentMapperService mapperService) {
            Logger.Maddie("Bomb").Information("BombSystem initialized");
            _bombMapper = mapperService.GetMapper<BombComponent>();
            _bombFsmMapper = mapperService.GetMapper<BombStateMachineComponent>();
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
                        throwMovement(bomb._physicsSimulation);
                        break;
                    case BombState.Exploding:
                        if (bombFsm.ExplosionTimer < dt) {
                            triggerExplodingEffects(entity, bomb);
                        }
                        break;
                    case BombState.Expired:
                        DestroyEntity(entity);
                        bomb._physicsSimulation?.RemoveKinematicPhysicsEntity(entity);
                        break;
                    default:
                        break;
                }

                _bombFsmMapper.Put(entity, bombFsm); // this is not a thing to use -- need to change this 
            }
        }

        public void throwMovement(PhysicsSimulation physicsSimulation) {}

        public void triggerExplodingEffects(int bombEntity, BombComponent bomb) {}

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