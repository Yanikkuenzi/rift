using System;
using System.Collections.Generic;
using System.Net;
using System.Numerics;
using DefaultEcs;
using Rift.Components.FiniteStateMachines;
using Rift.Components.Render;
using BepuPhysics.Collidables;
using Matrix = System.Numerics.Matrix4x4;
using Rift.AudioSystem;
using Rift.Config;
using Microsoft.Xna.Framework;
namespace Rift.Components;
using Vector3 = System.Numerics.Vector3;

public abstract class BaseControllerComponent
{

    public Vector3 Direction = Vector3.Zero;
    public Vector3 Aim = Vector3.One;
    public float InvertDirectionTimer = 0f;
    public bool IsDashPressed { get; set; } = false;
    public bool IsInteractPressed { get; set; } = false;
    public bool IsForgeInteractPressed { get; set; } = false;
    public bool WasInteractPressed { get; set; } = false;

    public bool WasDashPressed { get; set; } = false;
    public bool WasForgeInteractPressed { get; set; } = false;

    public bool WasThrowPressed { get; protected set; } = false;
    public bool WasThrowReleased { get; protected set; } = false;

    public bool IsPausePressed { get; set; } = false;

    public bool WasPausePressed { get; set; } = false;
    public bool WasCheatBombsPressed { get; set; } = false;
    public float ThrowChargeAmount { get; protected set; } = 0f;
    public bool IsCharging { get; protected set; } = false;
    public abstract void Update();
    public BaseControllerComponent() { }

    public void UpdateAim(MovementComponent movementComponent)
    {
        if (movementComponent is null)
        {
            Logger.Yanik($"Movement").Warning("No movement component detected");
            return;
        }
        movementComponent.Velocity = Aim * movementComponent.Speed;
    }

    public void UpdateDirection(MovementComponent movementComponent, TransformComponent transform, GameTime gameTime)
    {

        if (movementComponent == null)
        {
            Logger.Bruce($"Movement").Warning("No movement component detected");
            return;
        }

        // Invert direction if effect is applied
        if (InvertDirectionTimer > 0)
        {
            InvertDirectionTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            Direction *= -1;
        }

        if (movementComponent.isDashing)
        {
            movementComponent.Velocity = transform.Forward * movementComponent.Speed;
        }
        else
        {
            movementComponent.Velocity = Direction * movementComponent.Speed;
        }


        // Cheat bombs debugging. Remove later
        if (false)
        {
            RenderComponent renderComponent = new RenderComponent("orb1", "MatBlinn");
            Vector3 pos = new Vector3(0f, 2f, 23f);

            Box itemBox = new Box(pos.X, pos.Y, pos.Z);
            var physicsSimulation = PhysicsSimulation.Singleton;
            physicsSimulation.AddShape("item", itemBox);

            EntityFactory.CreateItem(
                pos,
                Matrix.Identity,
                new Vector3(0.5f),
                pos,
                "item",
                "DarkGreenGlow",
                Enums.ItemTypes.OrbLarge,
                renderComponent
            );

            Logger.Yanik("Cheat").Information("Cheated an orb");

            /* RenderComponent renderComponent = new RenderComponent(
                "bomb",
                "MatBlinn");

            Vector3 pos = new Vector3(15f, 2f, 0f);

            EntityFactory.CreateBomb(
                pos,
                Matrix.Identity,
                new Vector3(0.5f),
                Enums.BombTypes.StandardBomb,
                renderComponent,
                Enums.Teams.FireTeam
                ); */

            Logger.Yanik("Cheat").Information("Cheated a bomb");
        }
    }

    public void Update(PlayerStateMachineComponent stateMachine, ItemStateMachineComponent itemState, Entity itemId, Vector3 position)
    {
        if (WasInteractPressed)
        {
            itemState.Update(stateMachine, itemId);
            if (stateMachine.IsCarrying) FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.PickUp, position);
        }

    }

    public void Update(PlayerStateMachineComponent stateMachine, BombStateMachineComponent bombState, Entity bombId, Vector3 position)
    {

        if (WasInteractPressed)
        {
            Logger.Yanik("Bomb").Information($"Trying to pick up bomb {bombId}");
            bombState.Update(stateMachine, bombId);
            if (stateMachine.IsCarrying) FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.PickUp, position);
        }

        // Let the player aim/fire the bomb if they're carrying one
        if (stateMachine.IsCarrying && stateMachine.IsBomb)
        {
            if (WasThrowPressed)
            {
                Logger.Yanik("Bomb").Information($"Throw pressed current state armed = {bombState.CurrentState == BombState.Armed}");
                switch (bombState.CurrentState)
                {
                    case BombState.Armed:
                        bombState.Fire(BombTrigger.Aim);
                        break;
                    case BombState.Aiming:
                        bombState.Fire(BombTrigger.Throw);
                        bombState.StartThrow = true;
                        stateMachine.DropItem();
                        HUDDataCollector.Singleton.TrackBombsThrown(stateMachine.Player);
                        break;
                }
            }
        }
    }

    public void UpdateForge(CharacterComponent characterComponent, PlayerStateMachineComponent stateMachine, in Entity character, ForgeComponent forgeComponent, ForgeStateMachineComponent forgeFSM, Entity? forge)
    {
        if (WasForgeInteractPressed && stateMachine.CurrentState != PlayerState.Stunned)
        {
            Entity? characterItem = characterComponent.Item;
            Entity? characterBomb = characterComponent.Bomb;

            if (characterItem.HasValue && !characterBomb.HasValue)
            {
                forgeFSM.updateForgeInputInteraction(character, characterComponent, stateMachine, forge.Value, forgeComponent);
                stateMachine.PlayerEntity.Get<VibrationStateMachineComponent>().Vibrate(.1);
                if (characterItem.Value.Get<ItemStateMachineComponent>().lockedForge) FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.PlaceInForge, forge.Value.Get<TransformComponent>().Position);
            }
        }
    }

    public void UpdateDeposit(CharacterComponent characterComponent, PlayerStateMachineComponent stateMachine, in Entity character, ForgeComponent forgeComponent, ForgeStateMachineComponent forgeFSM, Entity? deposit)
    {
        if (WasForgeInteractPressed && stateMachine.CurrentState != PlayerState.Stunned)
        {
            Entity? characterItem = characterComponent.Item;
            Entity? characterBomb = characterComponent.Bomb;
            DepositComponent depositComponent = deposit.Value.Get<DepositComponent>();

            if (!characterItem.HasValue && !characterBomb.HasValue)
            {
                if (!forgeComponent.IsOutputBufferEmpty(0) || !forgeComponent.IsOutputBufferEmpty(1))
                {
                    stateMachine.PlayerEntity.Get<VibrationStateMachineComponent>().Vibrate(.1);
                    forgeFSM.updateForgeOutputInteraction(character, forgeComponent, stateMachine, forgeFSM, deposit);
                }
            }
        }
    }

    public void Reset()
    {
        Direction = Vector3.Zero;
        Aim = Vector3.Zero;
        IsDashPressed = false;
        IsInteractPressed = false;
        WasInteractPressed = false;
        WasDashPressed = false;
        IsPausePressed = false;
        WasPausePressed = false;
    }
}