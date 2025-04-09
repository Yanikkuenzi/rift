using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;

public class InputMovementUpdateSystem : EntityUpdateSystem
{

    private ComponentMapper<KeyboardControllerComponent> _keyboardControllerMapper;
    private ComponentMapper<GamepadControllerComponent> _gamepadControllerMapper;

    private ComponentMapper<MovementComponent> _movementMapper;



    public InputMovementUpdateSystem() : base(Aspect.All(typeof(MovementComponent))
                     .One(typeof(KeyboardControllerComponent), typeof(GamepadControllerComponent)))
    {
    }

    public override void Initialize(IComponentMapperService mapperService)
    {
        _keyboardControllerMapper = mapperService.GetMapper<KeyboardControllerComponent>();
        _gamepadControllerMapper = mapperService.GetMapper<GamepadControllerComponent>();

        _movementMapper = mapperService.GetMapper<MovementComponent>();
    }

    public override void Update(GameTime gameTime)
    {
        foreach (var entity in ActiveEntities){

            MovementComponent movementComponent = _movementMapper.Get(entity);

            if (_keyboardControllerMapper.Has(entity)){
                KeyboardControllerComponent keyboard = _keyboardControllerMapper.Get(entity);
                keyboard.UpdateDirection(movementComponent);
            }

            if (_gamepadControllerMapper.Has(entity)){
                GamepadControllerComponent gamepad = _gamepadControllerMapper.Get(entity);
                gamepad.UpdateDirection(movementComponent);
            }
         
        }
    }
}