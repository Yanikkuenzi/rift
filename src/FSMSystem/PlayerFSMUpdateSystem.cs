using System;
using System.CodeDom;
using System.ComponentModel;
using System.Numerics;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks.Dataflow;
using System.Windows.Forms;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.AudioSystem;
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
        private ComponentMapper<CharacterComponent> _characterMapper;
        private ComponentMapper<ItemComponent> _itemMapper;
        private ComponentMapper<ItemStateMachineComponent> _itemFSMMapper;
        private ComponentMapper<BombComponent> _bombMapper;
        private ComponentMapper<BombStateMachineComponent> _bombFSMMapper;
        private ComponentMapper<ForgeComponent> _forgeMapper;
        private ComponentMapper<ForgeStateMachineComponent> _forgeFSMMapper;


        public PlayerFSMUpdateSystem()
            : base(Aspect.All(typeof(MovementComponent), typeof(PlayerStateMachineComponent)).One(typeof(KeyboardControllerComponent), typeof(GamepadControllerComponent), typeof(ForgeComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _movementMapper = mapperService.GetMapper<MovementComponent>();
            _stateMachineMapper = mapperService.GetMapper<PlayerStateMachineComponent>();
            _characterMapper = mapperService.GetMapper<CharacterComponent>();
            _keyboardControllerMapper = mapperService.GetMapper<KeyboardControllerComponent>();
            _gamepadControllerMapper = mapperService.GetMapper<GamepadControllerComponent>();
            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _itemMapper = mapperService.GetMapper<ItemComponent>();
            _itemFSMMapper = mapperService.GetMapper<ItemStateMachineComponent>();
            _bombMapper = mapperService.GetMapper<BombComponent>();
            _bombFSMMapper = mapperService.GetMapper<BombStateMachineComponent>();
            _forgeMapper = mapperService.GetMapper<ForgeComponent>();
            _forgeFSMMapper = mapperService.GetMapper<ForgeStateMachineComponent>();
        }

        public override void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;



            foreach (var entity in ActiveEntities)
            {


                bool isKeyboard = _keyboardControllerMapper.Has(entity);
                bool isGamePad = _gamepadControllerMapper.Has(entity);

                if (!isKeyboard && !isGamePad)
                    throw new NullReferenceException("No keyboard or gamepad found");

                if (isKeyboard && isGamePad)
                    throw new Exception("A character may not have both a gamepad and a keyboard controller");

                if (isKeyboard)
                {
                    UpdateStates(gameTime, entity, _keyboardControllerMapper.Get(entity));
                }
                else
                {
                    UpdateStates(gameTime, entity, _gamepadControllerMapper.Get(entity));
                }

            }
        }

        // Todo: might want to refactor, this is a bit nasty
        private void UpdateStates(GameTime gameTime, int entity, BaseControllerComponent controller)
        {
            var physicsSimulation = PhysicsSimulation.Singleton;

            // Player components
            var stateMachine = _stateMachineMapper.Get(entity);
            var character = _characterMapper.Get(entity);
            var movement = _movementMapper.Get(entity);
            var transform = _transformMapper.Get(entity);

            if (stateMachine.ItemToDelete != -1) {
                var itemFSM = _itemFSMMapper.Get(stateMachine.ItemToDelete);
                itemFSM.Fire(ItemTrigger.DestroyItem);
                Logger.Maddie("Bomb").Information("item delete state: {state}", _itemFSMMapper.Get(stateMachine.ItemToDelete).CurrentState);
                stateMachine.ItemToDelete = -1;
                Logger.Maddie("Bomb").Information("Bomb destroyed carried item"); 
            } else if (stateMachine.BombToDelete != -1) {
                _bombFSMMapper.Get(stateMachine.BombToDelete).Fire(BombTrigger.Expire);
                stateMachine.BombToDelete = -1;
                Logger.Maddie("Bomb").Information("Bomb destroyed carried bomb"); 
            }

            // Store indices of closest entities (i.e., item, bomb, forge)
            int closeItem = -1;
            int closeBomb = -1;
            int closeForge = -1;


            // Compute close item that can be picked up
            // TODO: Might be clearer if we split this into three loops where each loop
            // only checks for one type of entity (item, bomb, forge) using the
            // corresponding argument for GetAllNearbyEntitiesSphere
            var entities = physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 2f);
            foreach (var nearbyEntity in entities)
            {
                if (_itemMapper.Has(nearbyEntity.entityId) && closeItem == -1) {
                    closeItem = nearbyEntity.entityId;
                    //break; -- commented out for now cause we could have close item and close bomb ?
                }

                if (_bombMapper.Has(nearbyEntity.entityId) && closeBomb == -1) {
                    closeBomb = nearbyEntity.entityId;
                    //break;
                }

                if (_forgeMapper.Has(nearbyEntity.entityId) && closeForge == -1) {
                    closeForge = nearbyEntity.entityId;
                    //break;
                }
            }

            // Update Controller State
            controller.Update();
            // Update direction of movement component
            controller.UpdateDirection(movement);

            // Update add item if interact to character
            if (closeItem != -1)
            {
                // Remove item from other player, if exists.
                // This probably should be done somewhere else,
                // but here is the last point where we have access to the character mapper
                if (controller.WasInteractPressed) {
                    foreach (var player in ActiveEntities)
                    {
                        if (!_characterMapper.Has(player) || player == entity) continue;
                        CharacterComponent victim = _characterMapper.Get(player);
                        if (victim.Item == closeItem) {
                            victim.Item = -1;
                            Logger.Yanik("Item").Information($"Item removed from player {victim.Name}");
                        } 
                    }
                }
                // Give the item to the player picking it up
                controller.Update(stateMachine, _itemFSMMapper.Get(closeItem), closeItem, transform.Position);
                

            }

            if (closeBomb != -1) {
                // TODO: uncomment, just for debugging
                controller.Update(stateMachine, _bombFSMMapper.Get(closeBomb), closeBomb, transform.Position);
                // if (controller.WasInteractPressed) {
                //     _bombFSMMapper.Get(closeBomb).Fire(BombTrigger.Arm);
                //     stateMachine.PickupItem(closeBomb, true);
                //     Logger.Yanik("Bomb").Information($"Bomb picked up, {stateMachine.IsBomb}, {stateMachine.IsCarrying}");
                // }

            }

            if (closeForge != -1) {
                controller.UpdateForge(character, stateMachine, entity, _forgeMapper.Get(closeForge), _forgeFSMMapper.Get(closeForge), closeForge, _itemMapper, _itemFSMMapper, _transformMapper, _bombFSMMapper);
            }

            // Update statemachine depending on controller
            stateMachine.UpdateState(controller, gameTime);
            // Update statemachine depending on movementcomponent
            stateMachine.Update(movement);

            AimBomb(controller, character);
        }

        // Updates the target position of the bomb if the 
        // player is carrying one and currently aiming
        public void AimBomb(BaseControllerComponent controller, CharacterComponent character) {
            if (character.Bomb == -1) return;

            BombStateMachineComponent bombFSM = _bombFSMMapper.Get(character.Bomb);
            // Don't need to do anything if the player is not aiming at the moment
            if (bombFSM.CurrentState != BombState.Aiming) return;

            BombComponent bomb = _bombMapper.Get(character.Bomb);
            MovementComponent movement = _movementMapper.Get(bomb.TargetEntity.Id);
            controller.UpdateAim(movement);
        }
    }

}