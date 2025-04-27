using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Config;
using Rift.Enums;
using Vector3 = System.Numerics.Vector3;

using Rift.Components.Render;
using DefaultEcs;
using Rift.AudioSystem;


// There are many bugs here, I will fix them once merged probabily 
namespace Rift.Components.FiniteStateMachines
{
    public enum PlayerState { Idle, Walking, Dashing, Stunned }
    public enum PlayerTrigger { StartWalk, StopWalk, StartDash, StopDash, StopDashIdle, StartStunn, StopStunn }

    public class PlayerStateMachineComponent : StateMachineComponent<PlayerState, PlayerTrigger>
    {
        // is player carrying flag
        private bool _isBomb;

        public AnimationRuntimeComponent animationRuntime;
        private bool _canDash = true;
        private double dashCoolDownTimer;

        // getter
        public bool IsBomb => _isBomb;

        private event Action<bool> _onCarryingChanged;
        public event Action<bool> OnCarryingChanged
        {
            add { _onCarryingChanged += value; }
            remove { _onCarryingChanged -= value; }
        }

        private double _dashTimer;
        private double _stunTimer;

        // player reference
        // public Enums.Players Player { get; private set; }
        public CharacterComponent Player { get; private set; }

        public Entity? ItemToDelete { get; set; } = null;
        public Entity? BombToDelete { get; set; } = null;

        public Entity? Item => Player.Item;
        public Entity? Bomb => Player.Bomb;

        public bool IsCarrying => Item.HasValue || Bomb.HasValue;

        public PlayerStateMachineComponent(CharacterComponent player) : base(PlayerState.Idle)
        {
            Player = player;

            // all state transitions
            _stateMachine.Configure(PlayerState.Idle)
                .Permit(PlayerTrigger.StartWalk, PlayerState.Walking)
                .Permit(PlayerTrigger.StartDash, PlayerState.Dashing)
                .Permit(PlayerTrigger.StartStunn, PlayerState.Stunned)
                .OnEntry(() =>
                {
                    Logger.Bruce($"Player {Player.Name}").Information("Entered Idle State");

                    if (IsCarrying)
                    {
                        animationRuntime.SetAnimation("IdleCarry", true);
                    }
                    else
                    {
                        animationRuntime.SetAnimation("IdleNoCarry", true);
                    }
                    animationRuntime.SetSpeed(1.0f);

                }
                    );

            _stateMachine.Configure(PlayerState.Walking)
                .Permit(PlayerTrigger.StopWalk, PlayerState.Idle)
                .Permit(PlayerTrigger.StartDash, PlayerState.Dashing)
                .Permit(PlayerTrigger.StartStunn, PlayerState.Stunned)
                .OnEntry(() =>
                {
                    Logger.Bruce($"Player {Player.Name}").Information("Entered Walking State");

                    if (IsCarrying)
                    {
                        animationRuntime.SetAnimation("TorsoWalkCarry", true);
                    }
                    else
                    {
                        animationRuntime.SetAnimation("TorsoWalkNoCarry", true);
                    }
                    animationRuntime.SetSpeed(2.0f);

                });
            _stateMachine.Configure(PlayerState.Dashing)
                .Permit(PlayerTrigger.StopDashIdle, PlayerState.Idle)
                .Permit(PlayerTrigger.StopDash, PlayerState.Walking)
                .Permit(PlayerTrigger.StartStunn, PlayerState.Stunned)
                .OnEntry(() =>
                {
                    Logger.Bruce($"Player {Player.Name}").Information("Entered Dashing State");

                    if (IsCarrying)
                    {
                        animationRuntime.SetAnimation("TorsoWalkCarry", true);
                    }
                    else
                    {
                        animationRuntime.SetAnimation("TorsoWalkNoCarry", true);
                    }
                    animationRuntime.SetSpeed(2.0f);
                    
                });
            _stateMachine.Configure(PlayerState.Stunned)
                .Permit(PlayerTrigger.StopStunn, PlayerState.Idle)
                .OnEntry(() =>
                {
                    Logger.Bruce($"Player {Player.Name}").Information("Entered Stunned State");
                    DropItem();
                    animationRuntime.SetAnimation("IdleNoCarry", true);
                    animationRuntime.SetSpeed(1.0f);

                });
        }

        // toggle carrying state
        public void PickupItem(in Entity entity, bool isBomb)
        {
            if (CanPickupItem())
            {

                if (!isBomb)
                {
                    _isBomb = false;
                    Player.Item = entity;

                    // Take away from Grid to allow future items to spawn
                    TransformComponent transformComponent = entity.Get<TransformComponent>();
                    AreaComponent area = AreaComponent.GetAreaetAreaOfGlobalPosition(transformComponent.Position);
                    area._itemGrid.RemoveEntity(transformComponent.Position);
                    Logger.Maddie("Depositing").Information("now removed from grid");

                    // Take item away from other player
                    Logger.Bruce($"Player {Player.Name}").Information("Now Carrying an Item");
                    Logger.Maddie($"Player {Player.Name}").Information("Now Carrying an Item");
                }
                else
                {
                    _isBomb = true;
                    Player.Bomb = entity;
                    Logger.Maddie($"Player {Player.Name}").Information("Now Carrying a Bomb");
                    
                    TransformComponent transformComponent = entity.Get<TransformComponent>();
                    AreaComponent area = AreaComponent.GetAreaetAreaOfGlobalPosition(transformComponent.Position);
                    area._itemGrid.RemoveEntity(transformComponent.Position);
                }
                if (CurrentState == PlayerState.Walking || CurrentState == PlayerState.Dashing)
                {
                    animationRuntime.SetAnimation("TorsoWalkCarry", true);
                    animationRuntime.SetSpeed(2.0f);

                }
                else
                {
                    animationRuntime.SetAnimation("IdleCarry", true);
                    animationRuntime.SetSpeed(1.0f);
                }

            }
        }

        public void DropItem()
        {
            if (IsCarrying)
            {
                Player.Item = null;
                Player.Bomb = null;
                _isBomb = false;
                _onCarryingChanged?.Invoke(false);
                Logger.Bruce($"Player {Player.Name}").Information("Now Dropped an Item");
                Logger.Maddie($"Player {Player.Name}").Information("Now Dropped an Item or Bomb");

                if (CurrentState == PlayerState.Walking || CurrentState == PlayerState.Dashing)
                {
                    animationRuntime.SetAnimation("TorsoWalkNoCarry", true);
                    animationRuntime.SetSpeed(2.0f);

                }
                else
                {
                    animationRuntime.SetAnimation("IdleNoCarry", true);
                    animationRuntime.SetSpeed(1.0f);
                }

            }
        }

        private bool CanPickupItem()
        {
            // already carrying or stunned
            if (IsCarrying || CurrentState == PlayerState.Stunned)
                return false;

            return true;
        }

        public float GetMovementSpeed()
        {
            float baseSpeed = GameConfig.Player.BaseMovementSpeed;

            // modify speed based on state
            switch (CurrentState)
            {
                case PlayerState.Walking:
                    baseSpeed = GameConfig.Player.BaseMovementSpeed;
                    break;
                case PlayerState.Dashing:
                    baseSpeed = GameConfig.Player.DashSpeed;
                    break;
                case PlayerState.Stunned:
                    baseSpeed = 0.0f;
                    break;
            }

            if (IsCarrying) //penalty : player slightly slower when carrying item
            {
                baseSpeed *= GameConfig.Player.CarryingSpeedMultiplier;
            }

            return baseSpeed;
        }

        public void Stun()
        {

            if (IsCarrying)
            {
                if (!IsBomb) ItemToDelete = Item;
                else BombToDelete = Bomb;
            }
            Fire(PlayerTrigger.StartStunn);
            DropItem();
        }

        private void UpdateDashCoolDownState(GameTime gameTime)
        {
            if (!_canDash) dashCoolDownTimer += gameTime.ElapsedGameTime.TotalSeconds;
            if (dashCoolDownTimer >= GameConfig.Player.DashCoolDown)
            {
                dashCoolDownTimer = 0;
                _canDash = true;
            }
        }

        public void UpdateState(BaseControllerComponent controllerComponent,
                                GameTime gameTime, Entity playerEntity)
        {
            UpdateDashCoolDownState(gameTime);

            switch (CurrentState)
            {
                case PlayerState.Idle:
                    if (controllerComponent.Direction.LengthSquared() >= GameConfig.Epsilon)
                    {
                        Fire(PlayerTrigger.StartWalk);
                    }
                    break;

                case PlayerState.Walking:
                    if (controllerComponent.WasDashPressed && _canDash) {
                        Fire(PlayerTrigger.StartDash);
                        if (playerEntity.Get<CharacterComponent>().Team == Teams.FireTeam)FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.DashFire, playerEntity.Get<TransformComponent>().Position);
                        else FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.DashWater, playerEntity.Get<TransformComponent>().Position);
                        // Add particle system animation if player started dashing
                        Vector3 direction = -Vector3.Normalize(
                                                playerEntity.Get<MovementComponent>().Velocity);
                        direction += Vector3.UnitY;
                        string material = playerEntity.Get<CharacterComponent>().Team == Teams.FireTeam ? "Red" : "Blue";
                        Entity ps = EntityFactory.CreateParticleSystem(playerEntity.Get<TransformComponent>().Position,
                                                direction,      // Particle direction
                                                10f,            // Particle speed
                                                150,            // Particle spawn rate [particles/s]
                                                1f,             // Particle lifetime [s]
                                                .1f,            // Particle scale
                                                GameConfig.Player.DashDuration, // Particle system lifetime [s]
                                                5f,             // Particle speed spread
                                                (float)Math.PI / 4, // Direction spread [radians]
                                                .4f,            // Particle lifetime spread [s]
                                                .05f,           // Particle scale spread   
                                                material);      // Color of the particles
                        // Make sure the particle system always has the same position as the player
                        ps.Set<TransformComponent>(playerEntity.Get<TransformComponent>());
                    }
                    else if (controllerComponent.Direction.LengthSquared() < GameConfig.Epsilon)
                    {
                        Fire(PlayerTrigger.StopWalk);
                    }
                    break;

                case PlayerState.Dashing:
                    _dashTimer += gameTime.ElapsedGameTime.TotalSeconds;
                    if (_dashTimer >= GameConfig.Player.DashDuration)
                    {
                        _dashTimer = 0;
                        if (controllerComponent.Direction.LengthSquared() >= GameConfig.Epsilon)
                        {
                            _canDash = false;
                            Fire(PlayerTrigger.StopDash);
                        }
                        else
                        {
                            _canDash = false;
                            Fire(PlayerTrigger.StopDashIdle);
                        }
                    }
                    break;

                case PlayerState.Stunned:
                    _stunTimer += gameTime.ElapsedGameTime.TotalSeconds;
                    if (_stunTimer >= GameConfig.Player.StunDuration)
                    {
                        _stunTimer = 0;
                        Fire(PlayerTrigger.StopStunn);
                    }
                    break;
            }
        }

        public void Update(MovementComponent movementComponent)
        {
            movementComponent.Speed = GetMovementSpeed();
            if (CurrentState == PlayerState.Dashing)
            {
                movementComponent.isDashing = true;
            }
            else
            {
                movementComponent.isDashing = false;
            }
        }


    }
}