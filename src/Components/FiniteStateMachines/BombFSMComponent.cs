using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Config;
using DefaultEcs;
using Rift.AudioSystem;

namespace Rift.Components.FiniteStateMachines
{
    public enum BombState { Inactive, Armed, Dropped, Thrown, Exploding, Expired, Aiming }
    public enum BombTrigger { Arm, Drop, Throw, Explode, Expire, Aim }

    public class BombStateMachineComponent : StateMachineComponent<BombState, BombTrigger>
    {
        public float CountdownTimer { get; set; } = 0f;
        public float CountdownDuration { get; set; } = 5f;
        public bool IsCountdownActive { get; set; } = false;
        public float ExplosionTimer { get; set; } = 0f;
        public float ExplosionDuration { get; set; } = 0.5f;
        public bool IsHeld { get; set; } = false;
        public bool StartThrow { get; set; } = false;

        public bool Explode { get; set; } = false;

        public System.Numerics.Vector3 ThrowDirection { get; set; }
        public float ThrowForce { get; set; }

        public bool lockedForge = false;

        public BombStateMachineComponent(float CountdownDuration, float ExplosionDuration) : base(BombState.Inactive)
        {
            this.CountdownDuration = CountdownDuration;
            this.ExplosionDuration = ExplosionDuration;

            _stateMachine.Configure(BombState.Inactive)
                .Permit(BombTrigger.Arm, BombState.Armed)
                .OnEntry(() =>
                {
                    Logger.Yanik("Bomb").Information("Bomb is inactive (in deposit station)");
                    CountdownTimer = 0f;
                    IsCountdownActive = false;
                    ExplosionTimer = 0f;
                });

            _stateMachine.Configure(BombState.Aiming)
                .Permit(BombTrigger.Throw, BombState.Thrown)
                .Permit(BombTrigger.Drop, BombState.Dropped)
                .OnEntry(() =>
                {
                    Logger.Yanik("Bomb").Information("Bomb is aiming (in hand)");
                });

            _stateMachine.Configure(BombState.Armed)
                .Permit(BombTrigger.Drop, BombState.Dropped)
                .Permit(BombTrigger.Throw, BombState.Thrown)
                .Permit(BombTrigger.Aim, BombState.Aiming)
                .OnEntry(() =>
                {
                    Logger.Yanik("Bomb").Information("Bomb armed (picked up)");
                    IsHeld = true;
                    IsCountdownActive = false;
                    CountdownTimer = 0f;
                });

            _stateMachine.Configure(BombState.Dropped)
                .Permit(BombTrigger.Arm, BombState.Armed)
                .Permit(BombTrigger.Explode, BombState.Exploding)
                .OnEntry(() =>
                {
                    Logger.Yanik("Bomb").Information("Bomb dropped");
                    IsHeld = false;
                    IsCountdownActive = true;
                });

            _stateMachine.Configure(BombState.Thrown)
                .Permit(BombTrigger.Explode, BombState.Exploding)
                .OnEntry(() =>
                {
                    Logger.Yanik("Bomb").Information("Bomb thrown");
                    IsHeld = false;
                    IsCountdownActive = true;
                });

            _stateMachine.Configure(BombState.Exploding)
                .Permit(BombTrigger.Expire, BombState.Expired)
                .OnEntry(() =>
                {
                    Logger.Yanik("Bomb").Information("Bomb exploding");
                    CountdownTimer = 0f;
                    IsCountdownActive = false;
                    ExplosionTimer = 0f;
                    Explode = true;
                });

            _stateMachine.Configure(BombState.Expired)
                .OnEntry(() =>
                {
                    Logger.Yanik("Bomb").Information("Bomb expired");
                });
        }

        public void UpdateState(GameTime gameTime, TransformComponent transform)
        {

            switch (CurrentState)
            {
                case BombState.Inactive:
                    break;

                case BombState.Armed:
                    // TODO : implement with player interaction trigger to next state
                    break;

                case BombState.Dropped:
                    CountdownTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (CountdownTimer >= CountdownDuration)
                    {
                        Fire(BombTrigger.Explode);
                    }
                    break;

                case BombState.Thrown:
                    CountdownTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if ((CountdownTimer >= CountdownDuration && transform.Position.Y <= 3f) || transform.Position.Y < 0.75f)
                    {
                        if (transform.Position.Y < 0.7f)
                        {
                            Logger.Aimen("Bomb").Information("Bomb fell off the world, exploding");
                        }
                        Fire(BombTrigger.Explode);
                    }
                    break;

                case BombState.Exploding:
                    ExplosionTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (ExplosionTimer >= ExplosionDuration)
                    {
                        Fire(BombTrigger.Expire);
                    }
                    break;

                case BombState.Expired:
                    break;
            }
        }

        public void Update(PlayerStateMachineComponent playerStateMachineComponent, in Entity bomb)
        {
            bool isCarrying = playerStateMachineComponent.IsCarrying;
            if (lockedForge) return;
            if (isCarrying)
            {
                Fire(BombTrigger.Drop);
                playerStateMachineComponent.DropItem();
            }
            else
            {
                Fire(BombTrigger.Arm);
                playerStateMachineComponent.PickupItem(bomb, true);
            }
        }


    }


}