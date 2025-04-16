using System;
using System.Collections.Generic;
using System.Net;
using System.Numerics;
using MonoGame.Extended.ECS;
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
    public BaseControllerComponent(){}

    public void UpdateAim(MovementComponent movementComponent) {
        if (movementComponent is null)
        {
            Logger.Yanik($"Movement").Warning("No movement component detected");
            return;
        }
        movementComponent.Velocity = Aim * movementComponent.Speed;
    }

    public void UpdateDirection(MovementComponent movementComponent)
    {

        if (movementComponent == null)
        {
            Logger.Bruce($"Movement").Warning("No movement component detected");
            return;
        }
        movementComponent.Velocity = Direction * movementComponent.Speed;

        // Cheat bombs debugging. Remove later
        if (WasCheatBombsPressed) {
            RenderComponent renderComponent = new RenderComponent(
                "bomb",
                "MatBlinn");

            var physicsSimulation = PhysicsSimulation.Singleton;
            
            Vector3 pos = new Vector3(15f, 2f, 0f);
            // Vector3 pos = new Vector3(1f, 5f, 1f);

            EntityFactory.CreateBomb(
                pos,
                Matrix.Identity,
                new Vector3(0.5f),
                "bomb",
                "BombMaterial",
                Enums.BombTypes.StandardBomb,
                renderComponent
                );

            Logger.Yanik("Cheat").Information("Cheated a bomb");
        }

    }

    public void Update(PlayerStateMachineComponent stateMachine, ItemStateMachineComponent itemState, int itemId, Vector3 position)
    {
        if (WasInteractPressed)
        {
            itemState.Update(stateMachine, itemId);
            if (stateMachine.IsCarrying) FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.PickUp, position);
        }
        
    }

    public void Update(PlayerStateMachineComponent stateMachine, BombStateMachineComponent bombState, int bombId, Vector3 position)
    {

        if (WasInteractPressed)
        {
            Logger.Yanik("Bomb").Information($"Trying to pick up bomb {bombId}");
            bombState.Update(stateMachine, bombId);
            if (stateMachine.IsCarrying) FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.PickUp, position);
        }

        // Let the player aim/fire the bomb if they're carrying one
        if (stateMachine.IsCarrying && stateMachine.IsBomb) {
            if (WasThrowPressed) {
                Logger.Yanik("Bomb").Information($"Throw pressed current state armed = {bombState.CurrentState == BombState.Armed}");
                switch (bombState.CurrentState) {
                    case BombState.Armed:
                        bombState.Fire(BombTrigger.Aim);
                        break;
                    case BombState.Aiming:
                        bombState.Fire(BombTrigger.Throw);
                        bombState.StartThrow = true;
                        stateMachine.DropItem();
                        break;
                }
        }

            // }

            // if (WasThrowPressed && !IsCharging)
            // {
            //     IsCharging = true;
            //     ThrowChargeAmount = 0f;
            //     Logger.Maddie("Bomb").Information("Charging throw..");
            // }
            // if (IsCharging && WasThrowPressed)
            // {
            //     ThrowChargeAmount += 0.05f; 
            //     if (ThrowChargeAmount > 1.0f) ThrowChargeAmount = 1.0f;
            //     if (ThrowChargeAmount * 100 % 20 == 0) Logger.Maddie("Bomb").Information("Charge amount.. {amount}", ThrowChargeAmount);
            // }
            // if (IsCharging && WasThrowReleased)
            // {
            //     float minForce = 1.0f;
            //     float maxForce = 6.0f;
            //     float throwForce = minForce + (maxForce - minForce) * ThrowChargeAmount;

            //     bombState.Fire(BombTrigger.Throw);
            //     stateMachine.DropItem();
            //     bombState.ThrowForce = throwForce;
            //     bombState.ThrowDirection = Aim;
            //     bombState.StartThrow = true;

            //     Logger.Maddie("Bomb").Information("Bomb released");

            //     IsCharging = false;
            //     ThrowChargeAmount = 0f;

            // }

        }
    }

    public void UpdateForge(CharacterComponent character, PlayerStateMachineComponent stateMachine, int characterId, ForgeComponent forge, ForgeStateMachineComponent forgeFSM, int forgeId, 
    ComponentMapper<ItemComponent> itemMapper, ComponentMapper<ItemStateMachineComponent> itemStateMapper, ComponentMapper<TransformComponent> transformMapper, ComponentMapper<BombStateMachineComponent> bombStateMapper) {
        if (WasForgeInteractPressed) {
            if (forgeId != -1 && character.Item == -1 && character.Bomb == -1) {
                if (!forge.IsOutputBufferEmpty()) {
                    forgeFSM.updateForgeOutputInteraction(characterId, forgeId, forge, itemStateMapper, stateMachine, bombStateMapper);
                }
            } else if (forgeId != -1 && character.Item != -1 && character.Bomb == -1) {
                forgeFSM.updateForgeInputInteraction(characterId, character, stateMachine, forgeId, forge, itemMapper, itemStateMapper, transformMapper);
                if (!forge.IsItemBufferFull())FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.PlaceInForge, transformMapper.Get(forgeId).Position);
            }
        }

    }

    public void Reset(){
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