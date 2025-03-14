using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using Rift.Config;

namespace Rift.Input
{
    public enum PlayerAction
    {
        MoveUp, MoveDown, MoveLeft, MoveRight,
        Dash, Interact // we can change interact later - maybe specific buttones for pick up, craft, trough bom, etc..
    }

    public class InputState
    {
        public Vector2 MovementDirection { get; set; }
        public bool IsDashPressed { get; set; }
        public bool IsInteractPressed { get; set; }
        public bool IsInteractJustPressed { get; set; }
        
        public void Reset()
        {
            MovementDirection = Vector2.Zero;
            IsDashPressed = false;
            IsInteractPressed = false;
            IsInteractJustPressed = false;
        }
    }

    public class InputManager
    {
        private Dictionary<Enums.Players, InputState> _playerInputStates = new Dictionary<Enums.Players, InputState>();
        private KeyboardState _currentKeyboardState;
        private KeyboardState _previousKeyboardState;
        private Dictionary<PlayerIndex, GamePadState> _currentGamepadStates = new Dictionary<PlayerIndex, GamePadState>();
        private Dictionary<PlayerIndex, GamePadState> _previousGamepadStates = new Dictionary<PlayerIndex, GamePadState>();
        
        public InputManager()
        {
            _playerInputStates[Enums.Players.Player1] = new InputState();
            _playerInputStates[Enums.Players.Player2] = new InputState();
        }
        
        public InputState GetPlayerInputState(Enums.Players player)
        {
            return _playerInputStates[player];
        }
        
        public void Update(GameTime gameTime)
        {
            _previousKeyboardState = _currentKeyboardState;
            foreach (var index in _currentGamepadStates.Keys)
            {
                _previousGamepadStates[index] = _currentGamepadStates[index];
            }
            
            
            _currentKeyboardState = Keyboard.GetState();
            for (int i = 0; i < 4; i++) // up to 4 controllers
            {
                var playerIndex = (PlayerIndex)i;
                _currentGamepadStates[playerIndex] = GamePad.GetState(playerIndex);
            }
            
            foreach (var state in _playerInputStates.Values)
            {
                state.Reset();
            }
            
            // Player 1 (gamepad)
            if (_currentGamepadStates.ContainsKey(PlayerIndex.One) && 
                _currentGamepadStates[PlayerIndex.One].IsConnected)
            {
                ProcessGamepadInput(Enums.Players.Player1, PlayerIndex.One);
            }
            
            // Player 2 (keyboard) -- this can be changed, adapted later
            ProcessKeyboardInput(Enums.Players.Player2);
        }
        
        private void ProcessGamepadInput(Enums.Players player, PlayerIndex index)
        {
            var state = _playerInputStates[player];
            var gamepadState = _currentGamepadStates[index];
            var prevGamepadState = _previousGamepadStates.ContainsKey(index) ? 
                _previousGamepadStates[index] : new GamePadState();
            
            // movement
            Vector2 direction = gamepadState.ThumbSticks.Left;
            direction.Y = -direction.Y; // must invert Y-axis to match world coordinates for the gamepad
            
            // apply deadzone - ignore small movements around center of joystick
            if (direction.Length() < GameConfig.Input.GamepadDeadzone)
            {
                direction = Vector2.Zero;
            }
            
            state.MovementDirection = direction;
            
            // actions
            state.IsDashPressed = gamepadState.Buttons.RightShoulder == ButtonState.Pressed;
            state.IsInteractPressed = gamepadState.Buttons.X == ButtonState.Pressed;
            state.IsInteractJustPressed = gamepadState.Buttons.X == ButtonState.Pressed && 
                                        prevGamepadState.Buttons.X == ButtonState.Released;
        }
        
        private void ProcessKeyboardInput(Enums.Players player)
        {
            var state = _playerInputStates[player];
            
            // Movement direction
            Vector2 direction = Vector2.Zero;
            
            if (_currentKeyboardState.IsKeyDown(Keys.Up)) direction.Y -= 1;
            if (_currentKeyboardState.IsKeyDown(Keys.Down)) direction.Y += 1;
            if (_currentKeyboardState.IsKeyDown(Keys.Left)) direction.X -= 1;
            if (_currentKeyboardState.IsKeyDown(Keys.Right)) direction.X += 1;
            
            // Normalize if needed
            if (direction != Vector2.Zero)
            {
                direction = Vector2.Normalize(direction);
            }
            
            state.MovementDirection = direction;
            
            // Actions
            state.IsDashPressed = _currentKeyboardState.IsKeyDown(Keys.RightShift);
            state.IsInteractPressed = _currentKeyboardState.IsKeyDown(Keys.Space);
            state.IsInteractJustPressed = _currentKeyboardState.IsKeyDown(Keys.Space) && 
                                        !_previousKeyboardState.IsKeyDown(Keys.Space);
        }
        
        public bool IsActionJustPressed(Enums.Players player, PlayerAction action)
        {
            var state = _playerInputStates[player];
            
            switch (action)
            {
                case PlayerAction.Interact:
                    return state.IsInteractJustPressed;
                default:
                    return false;
            }
        }
    }
}