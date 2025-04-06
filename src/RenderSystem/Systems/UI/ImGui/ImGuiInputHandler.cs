using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;


namespace Rift.Backend
{
    public class ImGuiInputManager
    {
        private System.Numerics.Vector2 _lastMousePosition;
        private bool _initialized;

        private bool _previousAButtonState = false;
        private bool _previousBButtonState = false;  
        private bool _previousStartButtonState = false;

        private float _previousLeftThumbstickX = 0.0f;
        private float _previousLeftThumbstickY = 0.0f;

        public event EventHandler PauseButtonPressed;


        public ImGuiInputManager()
        {
        }

        public void Update(GameTime gameTime)
        {
            var io = ImGui.GetIO();

            if (!_initialized)
            {
                io.BackendFlags |= ImGuiBackendFlags.HasMouseCursors;
                io.BackendFlags |= ImGuiBackendFlags.HasSetMousePos;
                _initialized = true;
            }

            // Time step
            io.DeltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Mouse
            var mouse = Mouse.GetState();
            var screenScale = new System.Numerics.Vector2(io.DisplayFramebufferScale.X, io.DisplayFramebufferScale.Y);
            io.AddMousePosEvent(mouse.X / screenScale.X, mouse.Y / screenScale.Y);
            io.AddMouseButtonEvent(0, mouse.LeftButton == ButtonState.Pressed);
            io.AddMouseButtonEvent(1, mouse.RightButton == ButtonState.Pressed);
            io.AddMouseButtonEvent(2, mouse.MiddleButton == ButtonState.Pressed);

            // Scroll wheel
            io.AddMouseWheelEvent(0, mouse.ScrollWheelValue - _previousScrollValue);
            _previousScrollValue = mouse.ScrollWheelValue;

            // Keyboard
            var keyboard = Keyboard.GetState();
            foreach (Keys key in Enum.GetValues(typeof(Keys)))
            {
                io.AddKeyEvent(MapKey(key), keyboard.IsKeyDown(key));
            }

            // Modifiers
            io.AddKeyEvent(ImGuiKey.ModCtrl, keyboard.IsKeyDown(Keys.LeftControl) || keyboard.IsKeyDown(Keys.RightControl));
            io.AddKeyEvent(ImGuiKey.ModShift, keyboard.IsKeyDown(Keys.LeftShift) || keyboard.IsKeyDown(Keys.RightShift));
            io.AddKeyEvent(ImGuiKey.ModAlt, keyboard.IsKeyDown(Keys.LeftAlt) || keyboard.IsKeyDown(Keys.RightAlt));
            io.AddKeyEvent(ImGuiKey.ModSuper, keyboard.IsKeyDown(Keys.LeftWindows) || keyboard.IsKeyDown(Keys.RightWindows));

            // Enable gamepad navigation
            io.ConfigFlags |= ImGuiConfigFlags.NavEnableGamepad;
            io.ConfigFlags |= ImGuiConfigFlags.NavEnableKeyboard;
            io.BackendFlags |= ImGuiBackendFlags.HasGamepad;

            // Get gamepad state
            var gamepad = GamePad.GetState(PlayerIndex.One);

            if (gamepad.IsConnected)
            {
                
                // Map D-pad for navigation
                io.AddKeyEvent(ImGuiKey.GamepadDpadUp, gamepad.IsButtonDown(Buttons.DPadUp));
                io.AddKeyEvent(ImGuiKey.GamepadDpadDown, gamepad.IsButtonDown(Buttons.DPadDown));
                io.AddKeyEvent(ImGuiKey.GamepadDpadLeft, gamepad.IsButtonDown(Buttons.DPadLeft));
                io.AddKeyEvent(ImGuiKey.GamepadDpadRight, gamepad.IsButtonDown(Buttons.DPadRight));

                // Define deadzone threshold
                float deadzone = 0.2f;

                // Retrieve current thumbstick positions
                float currentLeftThumbstickX = gamepad.ThumbSticks.Left.X;
                float currentLeftThumbstickY = gamepad.ThumbSticks.Left.Y;

                // Detect transitions and trigger events
                if (Math.Abs(currentLeftThumbstickY) > deadzone && Math.Abs(_previousLeftThumbstickY) <= deadzone)
                {
                    if (currentLeftThumbstickY > 0)
                        io.AddKeyEvent(ImGuiKey.UpArrow, true);
                    else
                        io.AddKeyEvent(ImGuiKey.DownArrow, true);
                }

                if (Math.Abs(currentLeftThumbstickX) > deadzone && Math.Abs(_previousLeftThumbstickX) <= deadzone)
                {
                    if (currentLeftThumbstickX > 0)
                        io.AddKeyEvent(ImGuiKey.RightArrow, true);
                    else
                        io.AddKeyEvent(ImGuiKey.LeftArrow, true);
                }

                // Update previous thumbstick states
                _previousLeftThumbstickX = currentLeftThumbstickX;
                _previousLeftThumbstickY = currentLeftThumbstickY;

                // Handle A and B button events
                bool currentAButtonState = gamepad.IsButtonDown(Buttons.A);
                bool currentBButtonState = gamepad.IsButtonDown(Buttons.B);
                bool currentStartButtonState = gamepad.IsButtonDown(Buttons.Start);

                if (currentAButtonState && !_previousAButtonState)
                {
                    io.AddKeyEvent(ImGuiKey.Enter, true);  // A button pressed event
                }

                if (currentBButtonState && !_previousBButtonState)
                {
                    io.AddKeyEvent(ImGuiKey.Escape, true); // B button pressed event
                }

                 if (currentStartButtonState && !_previousStartButtonState)
                {
                    io.AddKeyEvent(ImGuiKey.Escape, true);
                }

                // Update previous button states
                _previousAButtonState = currentAButtonState;
                _previousBButtonState = currentBButtonState;
                _previousStartButtonState = currentStartButtonState;
            }
        }

         

        private int _previousScrollValue = 0;

        private ImGuiKey MapKey(Keys key)
        {
            // Basic A-Z and 0-9 mapping
            if (key >= Keys.A && key <= Keys.Z)
                return ImGuiKey.A + (key - Keys.A);
            if (key >= Keys.D0 && key <= Keys.D9)
                return ImGuiKey._0 + (key - Keys.D0);
            if (key >= Keys.NumPad0 && key <= Keys.NumPad9)
                return ImGuiKey.Keypad0 + (key - Keys.NumPad0);

            return key switch
            {
                Keys.Tab => ImGuiKey.Tab,
                Keys.Enter => ImGuiKey.Enter,
                Keys.Escape => ImGuiKey.Escape,
                Keys.Back => ImGuiKey.Backspace,
                Keys.Space => ImGuiKey.Space,
                Keys.Left => ImGuiKey.LeftArrow,
                Keys.Right => ImGuiKey.RightArrow,
                Keys.Up => ImGuiKey.UpArrow,
                Keys.Down => ImGuiKey.DownArrow,
                Keys.Delete => ImGuiKey.Delete,
                Keys.LeftControl => ImGuiKey.LeftCtrl,
                Keys.RightControl => ImGuiKey.RightCtrl,
                Keys.LeftShift => ImGuiKey.LeftShift,
                Keys.RightShift => ImGuiKey.RightShift,
                Keys.LeftAlt => ImGuiKey.LeftAlt,
                Keys.RightAlt => ImGuiKey.RightAlt,
                _ => ImGuiKey.None,
            };
        }
    }
}
