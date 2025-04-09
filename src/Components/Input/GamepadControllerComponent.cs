using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

using Vector3 = System.Numerics.Vector3;
namespace Rift.Components;


public class GamepadControllerComponent : BaseControllerComponent
{
    private PlayerIndex _playerIndex;
    private GamePadState _previousState;

    public GamepadControllerComponent(PlayerIndex playerIndex = PlayerIndex.One) : base()
    {
        _playerIndex = playerIndex;
        _previousState = GamePad.GetState(_playerIndex);
    }

    public override void Update()
    {
        base.Reset();

        GamePadState state = GamePad.GetState(_playerIndex);

        if (!state.IsConnected)
            return;

        Vector2 leftStick = state.ThumbSticks.Left;
        // Flip Y axis for typical movement (up = -1 becomes up = +1)
        Direction.X = -leftStick.Y;
        Direction.Z = -leftStick.X;


        if (Direction != Vector3.Zero)
        {
            Direction = Vector3.Normalize(Direction);
        }

        Vector2 rightStick = state.ThumbSticks.Right;
        // Flip Y axis for typical movement (up = -1 becomes up = +1)
        Aim.X = -rightStick.Y;
        Aim.Z = -rightStick.X;

        if (Aim != Vector3.Zero)
        {
            Aim = Vector3.Normalize(Aim);
        }

        // Example buttons, feel free to customize:
        IsDashPressed = state.IsButtonDown(Buttons.RightShoulder);
        IsInteractPressed = state.IsButtonDown(Buttons.A);
        IsForgeInteractPressed = state.IsButtonDown(Buttons.X);
        WasInteractPressed = _previousState.IsButtonUp(Buttons.A) && state.IsButtonDown(Buttons.A);
        WasForgeInteractPressed = _previousState.IsButtonUp(Buttons.X) && state.IsButtonDown(Buttons.X);
        WasDashPressed = _previousState.IsButtonUp(Buttons.RightShoulder) && state.IsButtonDown(Buttons.RightShoulder);
        WasThrowPressed = state.IsButtonUp(Buttons.RightTrigger) && _previousState.IsButtonDown(Buttons.RightTrigger);
        WasThrowReleased = state.IsButtonUp(Buttons.RightTrigger) && _previousState.IsButtonDown(Buttons.RightTrigger);
        IsPausePressed = state.IsButtonDown(Buttons.Start);
        WasPausePressed = _previousState.IsButtonUp(Buttons.Start) && state.IsButtonDown(Buttons.Start);
        WasCheatBombsPressed = state.IsButtonUp(Buttons.B) && _previousState.IsButtonDown(Buttons.B);

        _previousState = state;
    }
}

