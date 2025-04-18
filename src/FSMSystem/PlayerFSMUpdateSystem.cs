using System;
using System.CodeDom;
using System.ComponentModel;
using System.Numerics;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks.Dataflow;
using DefaultEcs;
using DefaultEcs.System;
using System.Windows.Forms;
using Microsoft.Xna.Framework;
using Rift.AudioSystem;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Config;

// Yanik - Update
namespace Rift.UpdateSystem.Systems
{
    public class PlayerFSMUpdateSystem : AEntitySetSystem<GameTime>
    {
        // private ComponentMapper<KeyboardControllerComponent> _keyboardControllerMapper;
        // private ComponentMapper<GamepadControllerComponent> _gamepadControllerMapper;
        // private ComponentMapper<MovementComponent> _movementMapper;
        // private ComponentMapper<TransformComponent> _transformMapper;
        // private ComponentMapper<PlayerStateMachineComponent> _stateMachineMapper;
        // private ComponentMapper<CharacterComponent> _characterMapper;
        // private ComponentMapper<ItemComponent> _itemMapper;
        // private ComponentMapper<ItemStateMachineComponent> _itemFSMMapper;
        // private ComponentMapper<BombComponent> _bombMapper;
        // private ComponentMapper<BombStateMachineComponent> _bombFSMMapper;
        // private ComponentMapper<ForgeComponent> _forgeMapper;
        // private ComponentMapper<ForgeStateMachineComponent> _forgeFSMMapper;


    public PlayerFSMUpdateSystem(World world): base(
        world.GetEntities()
        .With<MovementComponent>()
        .With<PlayerStateMachineComponent>()
        .WithEither<KeyboardControllerComponent>()
        .Or<GamepadControllerComponent>()
        .Or<ForgeComponent>()
        .AsSet()
        ){
    }



    protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities) 
    {

        foreach(ref readonly Entity entity in entities){
            bool isKeyboard = entity.Has<KeyboardControllerComponent>();
            bool isGamePad =  entity.Has<GamepadControllerComponent>();

            if (!isKeyboard && !isGamePad)
                throw new NullReferenceException("No keyboard or gamepad found");

            if (isKeyboard && isGamePad)
                throw new Exception("A character may not have both a gamepad and a keyboard controller");

            if (isKeyboard)
            {
                UpdateStates(gameTime, entity, entity.Get<KeyboardControllerComponent>(), ref entities);
            }
            else
            {
                UpdateStates(gameTime, entity, entity.Get<GamepadControllerComponent>(), ref entities);
            }
        }
        
    }

        private void UpdateStates(GameTime gameTime, in Entity entity, BaseControllerComponent controller, ref readonly ReadOnlySpan<Entity> activeEntities)
        {
            var physicsSimulation = PhysicsSimulation.Singleton;
            PlayerStateMachineComponent stateMachine = entity.Get<PlayerStateMachineComponent>();
            CharacterComponent character = entity.Get<CharacterComponent>();
            MovementComponent movement = entity.Get<MovementComponent>();
            TransformComponent transform = entity.Get<TransformComponent>();

            if (stateMachine.ItemToDelete.HasValue) {

                Entity itemToDelete = stateMachine.ItemToDelete.Value;
                var itemFSM = itemToDelete.Get<ItemStateMachineComponent>();
                itemFSM.Fire(ItemTrigger.DestroyItem);
                stateMachine.ItemToDelete = null;


                Logger.Maddie("Bomb").Information("item delete state: {state}", itemFSM.CurrentState);
                Logger.Maddie("Bomb").Information("Bomb destroyed carried item"); 
            } else if (stateMachine.BombToDelete.HasValue) {
                
                Entity BombToDelete = stateMachine.BombToDelete.Value;
                var bombFSM = BombToDelete.Get<BombStateMachineComponent>();
                bombFSM.Fire(BombTrigger.Expire);
                stateMachine.BombToDelete = null;


                Logger.Maddie("Bomb").Information("Bomb destroyed carried bomb"); 
            }

            Entity? closeItem = null;

            Entity? closeBomb = null;

            Entity? closeForge = null;


            // Compute closest item that can be picked up
            var items = physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 2f, PhysicsObjectType.Item);
            foreach (var nearbyEntity in items)
            {

                if (nearbyEntity.entity.Has<ItemComponent>() && !closeItem.HasValue)
                {
                    closeItem = nearbyEntity.entity;
                    break;
                }
            }
            
            var bombs = physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 2f, PhysicsObjectType.Bomb);
            foreach (var nearbyEntity in bombs)
            {

                if (nearbyEntity.entity.Has<BombComponent>() && !closeBomb.HasValue)
                {
                    closeBomb = nearbyEntity.entity;
                    break;
                }
            }

            // Compute closest forge that can be interacted with
            var forges = physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 2f, PhysicsObjectType.Forge);
            foreach (var nearbyEntity in forges)
            {

                if (nearbyEntity.entity.Has<ForgeComponent>() && !closeForge.HasValue)
                {
                    closeForge = nearbyEntity.entity;
                    break;
                }
            }

            // Update Controller State
            controller.Update();
            // Update direction of movement component
            controller.UpdateDirection(movement);

            if (closeItem.HasValue)
            {
                // Handle item stealing

                if (controller.WasInteractPressed) {
                    foreach (Entity player in activeEntities)
                    {
                        if (!player.Has<CharacterComponent>() || player == entity) continue;
                        CharacterComponent victim = player.Get<CharacterComponent>();

                        if (victim.Item.HasValue){
                            if (victim.Item.Value == closeItem.Value) {
                                victim.Item = null;
                                Logger.Yanik("Item").Information($"Item removed from player {victim.Name}");
                            } 
                        }
                    }
                }
                // Give the item to the player picking it up
                controller.Update(stateMachine, closeItem.Value.Get<ItemStateMachineComponent>(), closeItem.Value, transform.Position);

            }

            if (closeBomb.HasValue)
            {
                if (controller.WasInteractPressed) {
                    foreach (Entity player in activeEntities)
                    {
                        if (!player.Has<CharacterComponent>() || player == entity) continue;
                        CharacterComponent victim = player.Get<CharacterComponent>();

                        if (victim.Bomb.HasValue){
                            if (victim.Bomb.Value == closeBomb.Value) {
                                victim.Item = null;
                                Logger.Yanik("Item").Information($"Item removed from player {victim.Name}");
                            } 
                        }
                    }
                }
                controller.Update(stateMachine, closeBomb.Value.Get<BombStateMachineComponent>(), closeBomb.Value, transform.Position);
            }

            if (closeForge.HasValue)
            {
                controller.UpdateForge(
                    character, 
                    stateMachine, 
                    entity, 
                    closeForge.Value.Get<ForgeComponent>(), 
                    closeForge.Value.Get<ForgeStateMachineComponent>(), 
                    closeForge
                    );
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
            if (!character.Bomb.HasValue) return;

            BombStateMachineComponent bombFSM = character.Bomb.Value.Get<BombStateMachineComponent>();
            // Don't need to do anything if the player is not aiming at the moment
            if (bombFSM.CurrentState != BombState.Aiming) return;

            BombComponent bomb = character.Bomb.Value.Get<BombComponent>();
            MovementComponent movement = bomb.TargetEntity.Get<MovementComponent>();
            controller.UpdateAim(movement);
        }
    }

}