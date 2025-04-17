using System;
using System.CodeDom;
using System.ComponentModel;
using System.Numerics;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks.Dataflow;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using SharpDX.MediaFoundation;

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


            // Compute close item that can be picked up
            // TODO: pick closest item instead of arbitrary one in the sphere
            var entities = physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 2f);
            foreach (var nearbyEntity in entities)
            {

                if (nearbyEntity.entity.Has<ItemComponent>())
                {
                    closeItem = nearbyEntity.entity;
                }

                if (nearbyEntity.entity.Has<BombComponent>())
                {
                    closeBomb = nearbyEntity.entity;
                }
            }

            var entitiesForge = physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 2f, PhysicsObjectType.Environment);
            foreach (var nearbyEntity in entitiesForge)
            {

                if (nearbyEntity.entity.Has<ForgeComponent>())
                {
                    closeForge = nearbyEntity.entity;
                    break;
                }
            }

            // Update Controller State
            controller.Update();
            // Update direction of movement component
            controller.Update(movement);
            // Update add item if interact to character

            if (closeItem.HasValue)
            {
                // Remove item from other player, if exists.
                // This probably should be done somewhere else,
                // but here is the last point where we have access to the character mapper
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
                controller.Update(stateMachine, closeItem.Value.Get<ItemStateMachineComponent>(), closeItem.Value);

            }

            if (closeBomb.HasValue)
            {
                controller.Update(stateMachine, closeBomb.Value.Get<BombStateMachineComponent>(), closeBomb.Value);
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
            // Update movementcomponent depending on controller
            stateMachine.Update(movement);
        }
    }
}