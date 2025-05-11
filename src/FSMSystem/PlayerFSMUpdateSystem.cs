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
using Vector3 = System.Numerics.Vector3;
using Rift.Components.Render;
using Quaternion = System.Numerics.Quaternion;
using Matrix = System.Numerics.Matrix4x4;

// Yanik - Update
namespace Rift.UpdateSystem.Systems
{
    public class PlayerFSMUpdateSystem : AEntitySetSystem<GameTime>
    {
        public PlayerFSMUpdateSystem(World world) : base(
            world.GetEntities()
            .With<MovementComponent>()
            .With<PlayerStateMachineComponent>()
            .With<PlayerSpeedStateMachineComponent>()
            .With<PlayerFallingStateMachineComponent>()
            .WithEither<KeyboardControllerComponent>()
            .Or<GamepadControllerComponent>()
            .Or<ForgeComponent>()
            .AsSet()
            )
        {
        }



        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {

            foreach (ref readonly Entity entity in entities)
            {
                if (!entity.IsAlive) continue;
                bool isKeyboard = entity.Has<KeyboardControllerComponent>();
                bool isGamePad = entity.Has<GamepadControllerComponent>();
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

            if (stateMachine.ItemToDelete.HasValue)
            {
                Entity itemToDelete = stateMachine.ItemToDelete.Value;
                var itemFSM = itemToDelete.Get<ItemStateMachineComponent>();
                itemFSM.Fire(ItemTrigger.DestroyItem);
                stateMachine.ItemToDelete = null;


                Logger.Maddie("Bomb").Information("item delete state: {state}", itemFSM.CurrentState);
                Logger.Maddie("Bomb").Information("Bomb destroyed carried item");
            }
            else if (stateMachine.BombToDelete.HasValue)
            {

                Entity BombToDelete = stateMachine.BombToDelete.Value;
                var bombFSM = BombToDelete.Get<BombStateMachineComponent>();
                bombFSM.Fire(BombTrigger.Expire);
                stateMachine.BombToDelete = null;


                Logger.Maddie("Bomb").Information("Bomb destroyed carried bomb");
            }

            Entity? closeItem = null;

            Entity? closeBomb = null;

            Entity? closeForge = null;

            Entity? closeDeposit = null;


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

            var deposits = physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 2f, PhysicsObjectType.Deposit);
            foreach (var nearbyEntity in deposits)
            {
                if (nearbyEntity.entity.Has<DepositComponent>() && !closeDeposit.HasValue)
                {
                    closeDeposit = nearbyEntity.entity;
                    break;
                }
            }


            // Update Controller State
            controller.Update();
            // Update vibration state
            if (entity.Has<VibrationStateMachineComponent>())
                entity.Get<VibrationStateMachineComponent>().UpdateState(gameTime);
            // Update direction of movement component. Here the movement of player is updated
            controller.UpdateDirection(movement, transform, gameTime);

            if (closeItem.HasValue)
            {
                // Handle item stealing

                if (controller.WasInteractPressed)
                {
                    foreach (Entity player in activeEntities)
                    {
                        if (!player.Has<CharacterComponent>() || player == entity) continue;
                        CharacterComponent victim = player.Get<CharacterComponent>();

                        if (victim.Item.HasValue)
                        {
                            if (victim.Item.Value == closeItem.Value)
                            {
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
                if (controller.WasInteractPressed)
                {
                    foreach (Entity player in activeEntities)
                    {
                        if (!player.Has<CharacterComponent>() || player == entity) continue;
                        CharacterComponent victim = player.Get<CharacterComponent>();

                        if (victim.Bomb.HasValue)
                        {
                            if (victim.Bomb.Value == closeBomb.Value)
                            {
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

            if (closeDeposit.HasValue)
            {
                var depositComponent = closeDeposit.Value.Get<DepositComponent>();
                var forge = depositComponent.ForgeEntity;
                // grab the real ForgeComponent + FSM from forgeE
                var forgeComp = forge.Get<ForgeComponent>();
                var forgeFsm = forge.Get<ForgeStateMachineComponent>();

                controller.UpdateDeposit(
                    character,
                    stateMachine,
                    entity,
                    forgeComp,
                    forgeFsm,
                    closeDeposit
                    );
            }

            bool isStunned = stateMachine.CurrentState == PlayerState.Stunned;
            bool hasStunnedIndicator = character.StunnedIndicator.HasValue;

            if (isStunned && !hasStunnedIndicator)
            {
                EntityFactory.CreateStunnedIndicator(character, transform, entity);
            }
            else if (!isStunned && hasStunnedIndicator)
            {
                if (character.StunnedIndicator.Value.IsAlive)
                {
                    character.StunnedIndicator.Value.Dispose();
                }
                character.StunnedIndicator = null;
            }


            // Update statemachine depending on controller
            stateMachine.UpdateState(controller, gameTime, entity);
            // Update statemachine depending on movementcomponent
            stateMachine.Update(movement);

            // Update speed statemachine
            entity.Get<PlayerSpeedStateMachineComponent>().UpdateState(gameTime);
            entity.Get<PlayerFallingStateMachineComponent>().UpdateState(gameTime);

            PlayerFallingStateMachineComponent fallingState = entity.Get<PlayerFallingStateMachineComponent>();
            if (fallingState.spawn)
            {
                handleFallingOffMap(entity, transform, movement, character);
                fallingState.spawn = false;
            }

            AimBomb(controller, character);
        }

        // Updates the target position of the bomb if the 
        // player is carrying one and currently aiming
        public void AimBomb(BaseControllerComponent controller, CharacterComponent character)
        {
            if (!character.Bomb.HasValue) return;
            if (!character.Bomb.Value.Has<BombStateMachineComponent>()) return;

            BombStateMachineComponent bombFSM = character.Bomb.Value.Get<BombStateMachineComponent>();
            // Don't need to do anything if the player is not aiming at the moment
            if (bombFSM.CurrentState != BombState.Aiming) return;

            BombComponent bomb = character.Bomb.Value.Get<BombComponent>();
            MovementComponent movement = bomb.TargetEntity.Get<MovementComponent>();
            controller.UpdateAim(movement);

        }

        protected void handleFallingOffMap(Entity entity, TransformComponent transform, MovementComponent movement, CharacterComponent characterComponent)
        {
            Logger.Aimen("handleFallingOff").Information($"Character {entity} fell off the map. Resetting position.");



            DynamicPhysicsComponent physics = entity.Get<DynamicPhysicsComponent>();
            var bodyHandle = physics.Body.Handle;
            var physicsSimulation = PhysicsSimulation.Singleton;
            var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);

            Vector3 newPosition = new Vector3(0, 20, 0);

            if (characterComponent.Team == Enums.Teams.FireTeam)
            {
                var tempNewPosition = AreaComponent.FireAreaInstance._itemGrid.GetCoordinates(20, 15);
                newPosition = new Vector3(tempNewPosition.X + AreaComponent.FireAreaInstance._position_offset.X, 10, tempNewPosition.Z + AreaComponent.FireAreaInstance._position_offset.Z);
            }
            else if (characterComponent.Team == Enums.Teams.WaterTeam)
            {
                var tempNewPosition = AreaComponent.WaterAreaInstance._itemGrid.GetCoordinates(20, 15);
                newPosition = new Vector3(tempNewPosition.X + AreaComponent.WaterAreaInstance._position_offset.X, 10, tempNewPosition.Z + AreaComponent.WaterAreaInstance._position_offset.Z);
            }
            else
            {
                Logger.Aimen("handleFallingOff").Error($"Character {entity} has no team. Cannot reset position.");
            }

            entity.Enable<HaloComponent>();

            transform.Update(newPosition); // Reset position to a safe location
            bodyReference.Pose.Position = transform.Position; // Update physics body position
            movement.Velocity = Vector3.Zero; // Reset velocity
            bodyReference.Velocity.Linear = Vector3.Zero; // Reset physics body velocity
        }
    }

}