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

            if (stateMachine.ItemToDelete != -1)
            {
                var itemFSM = _itemFSMMapper.Get(stateMachine.ItemToDelete);
                itemFSM.Fire(ItemTrigger.DestroyItem);
                Logger.Maddie("Bomb").Information("item delete state: {state}", _itemFSMMapper.Get(stateMachine.ItemToDelete).CurrentState);
                stateMachine.ItemToDelete = -1;
                Logger.Maddie("Bomb").Information("Bomb destroyed carried item");
            }
            else if (stateMachine.BombToDelete != -1)
            {
                _bombFSMMapper.Get(stateMachine.BombToDelete).Fire(BombTrigger.Expire);
                stateMachine.BombToDelete = -1;
                Logger.Maddie("Bomb").Information("Bomb destroyed carried bomb");
            }

            // Store indices of closest entities (i.e., item, bomb, forge)
            int closeItem = -1;
            int closeBomb = -1;
            int closeForge = -1;


            // Compute closest item that can be picked up
            var items = physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 2f, PhysicsObjectType.Item);
            foreach (var nearbyEntity in items)
            {
                if (_itemMapper.Has(nearbyEntity.entityId) && closeItem == -1)
                {
                    closeItem = nearbyEntity.entityId;
                    break;
                }
            }

            // Compute closest bomb that can be picked up
            var bombs = physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 2f, PhysicsObjectType.Bomb);
            foreach (var nearbyEntity in bombs)
            {
                if (_bombMapper.Has(nearbyEntity.entityId) && closeBomb == -1)
                {
                    closeBomb = nearbyEntity.entityId;
                    break;
                }
            }

            // Compute closest forge that can be interacted with
            var forges = physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 2f, PhysicsObjectType.Forge);
            foreach (var nearbyEntity in forges)
            {
                if (_forgeMapper.Has(nearbyEntity.entityId) && closeForge == -1)
                {
                    closeForge = nearbyEntity.entityId;
                    break;
                }
            }

            // Update Controller State
            controller.Update();
            // Update direction of movement component
            controller.UpdateDirection(movement);

            if (closeItem != -1)
            {
                // Handle item stealing
                if (controller.WasInteractPressed)
                {
                    foreach (var player in ActiveEntities)
                    {
                        if (!_characterMapper.Has(player) || player == entity) continue;
                        CharacterComponent victim = _characterMapper.Get(player);
                        if (victim.Item == closeItem)
                        {
                            victim.Item = -1;
                            Logger.Yanik("Item").Information($"Item removed from player {victim.Name}");
                        }
                    }
                }
                // Give the item to the player picking it up
                controller.Update(stateMachine, _itemFSMMapper.Get(closeItem), closeItem, transform.Position);


            }

            if (closeBomb != -1)
            {
                if (controller.WasInteractPressed)
                {
                    // Handle bomb stealing
                    foreach (var player in ActiveEntities)
                    {
                        if (!_characterMapper.Has(player) || player == entity) continue;
                        CharacterComponent victim = _characterMapper.Get(player);
                        if (victim.Bomb == closeBomb)
                        {
                            victim.Bomb = -1;
                            Logger.Yanik("Item").Information($"Item removed from player {victim.Name}");
                        }
                    }
                }
                controller.Update(stateMachine, _bombFSMMapper.Get(closeBomb), closeBomb, transform.Position);
            }

            if (closeForge != -1)
            {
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
        public void AimBomb(BaseControllerComponent controller, CharacterComponent character)
        {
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