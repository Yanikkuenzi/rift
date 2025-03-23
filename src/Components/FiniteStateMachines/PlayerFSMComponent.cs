using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Config;
using Rift.Enums;
using MonoGame.Extended.ECS;


// There are many bugs here, I will fix them once merged probabily 
namespace Rift.Components.FiniteStateMachines
{
    public enum PlayerState { Idle, Walking, Dashing, Stunned }
    public enum PlayerTrigger { StartWalk, StopWalk, StartDash, StopDash, StopDashIdle, StartStunn, StopStunn }
   
    public class PlayerStateMachineComponent : StateMachineComponent<PlayerState, PlayerTrigger>
    {
        // is player carrying flag
        private bool _isCarrying;
        
        // getter
        public bool IsCarrying => _isCarrying;
        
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
        
        public int Item => Player.Item;
        
        public PlayerStateMachineComponent(CharacterComponent player) : base(PlayerState.Idle)
        {
            Player = player;
            
            // all state transitions
            _stateMachine.Configure(PlayerState.Idle)
                .Permit(PlayerTrigger.StartWalk, PlayerState.Walking)
                .Permit(PlayerTrigger.StartDash, PlayerState.Dashing)
                .Permit(PlayerTrigger.StartStunn, PlayerState.Stunned)
                .OnEntry(() =>  Logger.Bruce($"Player {Player.Name}").Information("Entered Idle State"));
               
            _stateMachine.Configure(PlayerState.Walking)
                .Permit(PlayerTrigger.StopWalk, PlayerState.Idle)
                .Permit(PlayerTrigger.StartDash, PlayerState.Dashing)
                .Permit(PlayerTrigger.StartStunn, PlayerState.Stunned)
                .OnEntry(() => Logger.Bruce($"Player {Player.Name}").Information("Entered Walking State"));
               
            _stateMachine.Configure(PlayerState.Dashing)
                .Permit(PlayerTrigger.StopDashIdle, PlayerState.Idle)
                .Permit(PlayerTrigger.StopDash, PlayerState.Walking)
                .Permit(PlayerTrigger.StartStunn, PlayerState.Stunned)
                .OnEntry(() => Logger.Bruce($"Player {Player.Name}").Information("Entered Dashing State"));
               
            _stateMachine.Configure(PlayerState.Stunned)
                .Permit(PlayerTrigger.StopStunn, PlayerState.Idle)
                .OnEntry(() => {
                    Logger.Bruce($"Player {Player.Name}").Information("Entered Stunned State");
                    DropItem(); // Forced drop when stunned
                });
        }
        
        // toggle carrying state
        public void PickupItem(int item)
        {
            if (CanPickupItem())
            {
                Player.Item = item;
                _isCarrying = true;
                _onCarryingChanged?.Invoke(true);
                Logger.Bruce($"Player {Player.Name}").Information("Now Carrying an Item");
            }
        }
        
        public void DropItem()
        {
            if (_isCarrying)
            {
                Player.Item = -1;
                _isCarrying = false;
                _onCarryingChanged?.Invoke(false);
                Logger.Bruce($"Player {Player.Name}").Information("Now Dropped an Item");
            }
        }
        
        private bool CanPickupItem()
        {
            // already carrying or stunned
            if (_isCarrying || CurrentState == PlayerState.Stunned)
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
            
            if (_isCarrying) //penalty : player slightly slower when carrying item
            {
                baseSpeed *= GameConfig.Player.CarryingSpeedMultiplier;
            }
            
            return baseSpeed;
        }
        

        public void UpdateState(BaseControllerComponent controllerComponent, GameTime gameTime){
            switch (CurrentState)
            {
                case PlayerState.Idle:
                    if (controllerComponent.Direction.LengthSquared() >= GameConfig.Epsilon)
                    {
                        Fire(PlayerTrigger.StartWalk);
                    }
                    // else if (controllerComponent.IsDashPressed)
                    // {
                    //     Fire(PlayerTrigger.StartDash);
                    // }
                    break;
                   
                case PlayerState.Walking:
                    if (controllerComponent.WasDashPressed)
                    {
                        Fire(PlayerTrigger.StartDash);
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
                        if (controllerComponent.Direction.LengthSquared() >= GameConfig.Epsilon){
                            Fire(PlayerTrigger.StopDash);
                        }else{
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

        public void Update(MovementComponent movementComponent){
            movementComponent.Speed = GetMovementSpeed();
            if (CurrentState == PlayerState.Dashing){
                movementComponent.isDashing = true;
            }else{
                movementComponent.isDashing = false;
            }
        }
       
        
    }
}