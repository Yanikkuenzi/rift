using System;
using System.CodeDom;
using System.ComponentModel;
using System.Numerics;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks.Dataflow;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;

// Yanik - Update
namespace Rift.UpdateSystem.Systems
{
    public class PlayerFSMUpdateSystem : EntityUpdateSystem
    {
        private ComponentMapper<KeyboardControllerComponent> _keyboardControllerMapper;
        private ComponentMapper<GamepadControllerComponent> _gamepadControllerMapper;
        private ComponentMapper<MovementComponent> _movementMapper;
        private ComponentMapper<TransformComponent> _transformMapper;
        private ComponentMapper<PlayerStateMachineComponent> _stateMachineMapper;
        private ComponentMapper<ItemComponent> _itemMapper;
        private ComponentMapper<ItemStateMachineComponent> _itemFSMMapper;
        private PhysicsSimulation _physicsSimulation;
        

        public PlayerFSMUpdateSystem(PhysicsSimulation physicsSimulation) 
            : base(Aspect.All(typeof(MovementComponent), typeof(PlayerStateMachineComponent)).One(typeof(KeyboardControllerComponent), typeof(GamepadControllerComponent)))
        {
            _physicsSimulation = physicsSimulation;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _movementMapper = mapperService.GetMapper<MovementComponent>();
            _stateMachineMapper = mapperService.GetMapper<PlayerStateMachineComponent>();
            _keyboardControllerMapper = mapperService.GetMapper<KeyboardControllerComponent>();
            _gamepadControllerMapper = mapperService.GetMapper<GamepadControllerComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _itemMapper = mapperService.GetMapper<ItemComponent>();
            _itemFSMMapper = mapperService.GetMapper<ItemStateMachineComponent>();
        }

        public override void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;


            foreach (var entity in ActiveEntities){
                

                bool isKeyboard = _keyboardControllerMapper.Has(entity);
                bool isGamePad = _gamepadControllerMapper.Has(entity);

                if (!isKeyboard && !isGamePad)
                    throw new NullReferenceException("No keyboard or gamepad found");

                if (isKeyboard && isGamePad)
                    throw new Exception("A character may not have both a gamepad and a keyboard controller");

                if (isKeyboard){
                    UpdateStates(gameTime, entity, _keyboardControllerMapper.Get(entity));
                }else{
                    UpdateStates(gameTime, entity, _gamepadControllerMapper.Get(entity));
                }

            }
        }

        private void UpdateStates(GameTime gameTime, int entity, BaseControllerComponent controller){
                var stateMachine = _stateMachineMapper.Get(entity);
                var movement = _movementMapper.Get(entity);
                var transform = _transformMapper.Get(entity);
                
                int closeItem = -1;
                
                // Compute close item that can be picked up
                // TODO: pick closest item instead of arbitrary one in the sphere
                var entities = _physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 4f);
                foreach (var nearbyEntity in entities){
                    

                    if(_itemMapper.Has(nearbyEntity.entityId)){
                        closeItem = nearbyEntity.entityId;
                        break;
                     }
                }

                // Update Controller State
                controller.Update();
                // Update direction of movement component
                controller.Update(movement);
                // Update add item if interact to character

                if (closeItem != -1){
                    controller.Update(stateMachine, _itemFSMMapper.Get(closeItem), closeItem);
                }
                // Update statemachine depending on controller
                stateMachine.UpdateState(controller, gameTime);
                // Update movementcomponent depending on controller
                stateMachine.Update(movement);
        }
    }
}