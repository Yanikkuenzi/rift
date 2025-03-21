using System;
using System.CodeDom;
using System.ComponentModel;
using System.Numerics;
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
        private ComponentMapper<PlayerStateMachineComponent> _stateMachineMapper;
        

        public PlayerFSMUpdateSystem() 
            : base(Aspect.All(typeof(MovementComponent), typeof(PlayerStateMachineComponent)).One(typeof(KeyboardControllerComponent), typeof(GamepadControllerComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _movementMapper = mapperService.GetMapper<MovementComponent>();
            _stateMachineMapper = mapperService.GetMapper<PlayerStateMachineComponent>();
            _keyboardControllerMapper = mapperService.GetMapper<KeyboardControllerComponent>();
            _gamepadControllerMapper = mapperService.GetMapper<GamepadControllerComponent>();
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
                // update the velocity 

                controller.Update();
                controller.Update(movement);
                controller.Update(stateMachine);
                stateMachine.UpdateState(controller, gameTime);
                stateMachine.Update(movement);
        }
    }
}