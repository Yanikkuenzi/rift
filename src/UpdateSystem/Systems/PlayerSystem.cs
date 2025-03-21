using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Input;

// Yanik - Update
namespace Rift.UpdateSystem.Systems
{
    // public class PlayerSystem : EntityUpdateSystem
    // {
    //     private ComponentMapper<TransformComponent> _transformMapper;
    //     private ComponentMapper<CharacterComponent> _characterMapper;
    //     private ComponentMapper<PlayerStateMachineComponent> _stateMachineMapper;
        
    //     // TODO: include reference to item carried by the player
        
    //     private InputManager _inputManager;
    //     public PlayerSystem(InputManager inputManager) 
    //         : base(Aspect.All(typeof(CharacterComponent), typeof(TransformComponent), typeof(PlayerStateMachineComponent)))
    //     {
    //         _inputManager = inputManager;
    //     }

    //     public override void Initialize(IComponentMapperService mapperService)
    //     {
    //         _transformMapper = mapperService.GetMapper<TransformComponent>();
    //         _characterMapper = mapperService.GetMapper<CharacterComponent>();
    //         _stateMachineMapper = mapperService.GetMapper<PlayerStateMachineComponent>();
    //     }

    //     public override void Update(GameTime gameTime)
    //     {
    //         float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

    //         for (int i = 0; i < ActiveEntities.Count; i++)
    //         {
    //             var entity = ActiveEntities[i];
    //             var transform = _transformMapper.Get(entity);
    //             var character = _characterMapper.Get(entity);
    //             var stateMachine = _stateMachineMapper.Get(entity);
                
    //             var inputState = _inputManager.GetPlayerInputState(character.Player);
                
    //             if (_inputManager.IsActionJustPressed(character.Player, PlayerAction.Interact))
    //             {
    //                 if (stateMachine.IsCarrying)
    //                     stateMachine.DropItem();
    //                 else {
    //                     stateMachine.PickupItem();
    //                 }
    //             }
                
    //             stateMachine.UpdateState(inputState, gameTime);
                
    //             // handle movement based on state and input
    //             if (stateMachine.CurrentState != PlayerState.Stunned)
    //             {
    //                 // Get movement speed from state machine
    //                 float speed = stateMachine.GetMovementSpeed() * character.Speed;
                    
    //                 // Convert 2d to 3d
    //                 var movement = new System.Numerics.Vector3(
    //                     inputState.MovementDirection.X,
    //                     0,
    //                     inputState.MovementDirection.Y
    //                 );
                    
    //                 // apply movement
    //                 if (movement != System.Numerics.Vector3.Zero && stateMachine.CurrentState != PlayerState.Stunned)
    //                 {
    //                     transform.Move(movement * dt * speed);
    //                 }
    //             }

    //             _transformMapper.Put(entity, transform);
    //             _stateMachineMapper.Put(entity, stateMachine);
    //         }
    //     }
    // }
}