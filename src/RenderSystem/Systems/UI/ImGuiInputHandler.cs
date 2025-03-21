using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Rift.RenderSystem.Systems.UI
{
    class ImGuiInputHandler
    {
        private MouseState _prevMouseState;
        private KeyboardState _prevKeyboardState;

        private ImGuiMouseCursor _lastCursor;

        public ImGuiInputHandler()
        {
        }




void UpdateKeyboardInputs()
    {
        var io = ImGui.GetIO();
        KeyboardState keyboardState = Keyboard.GetState();

        // Control & Function Keys

        
        io.AddKeyEvent(ImGuiKey.Tab, keyboardState.IsKeyDown(Keys.Tab));
        io.AddKeyEvent(ImGuiKey.LeftArrow, keyboardState.IsKeyDown(Keys.Left));
        io.AddKeyEvent(ImGuiKey.RightArrow, keyboardState.IsKeyDown(Keys.Right));
        io.AddKeyEvent(ImGuiKey.UpArrow, keyboardState.IsKeyDown(Keys.Up));
        io.AddKeyEvent(ImGuiKey.DownArrow, keyboardState.IsKeyDown(Keys.Down));
        io.AddKeyEvent(ImGuiKey.PageUp, keyboardState.IsKeyDown(Keys.PageUp));
        io.AddKeyEvent(ImGuiKey.PageDown, keyboardState.IsKeyDown(Keys.PageDown));
        io.AddKeyEvent(ImGuiKey.Home, keyboardState.IsKeyDown(Keys.Home));
        io.AddKeyEvent(ImGuiKey.End, keyboardState.IsKeyDown(Keys.End));
        io.AddKeyEvent(ImGuiKey.Insert, keyboardState.IsKeyDown(Keys.Insert));
        io.AddKeyEvent(ImGuiKey.Delete, keyboardState.IsKeyDown(Keys.Delete));
        io.AddKeyEvent(ImGuiKey.Backspace, keyboardState.IsKeyDown(Keys.Back));
        io.AddKeyEvent(ImGuiKey.Space, keyboardState.IsKeyDown(Keys.Space));
        io.AddKeyEvent(ImGuiKey.Enter, keyboardState.IsKeyDown(Keys.Enter));
        io.AddKeyEvent(ImGuiKey.Escape, keyboardState.IsKeyDown(Keys.Escape));
        io.AddKeyEvent(ImGuiKey.KeypadEnter, keyboardState.IsKeyDown(Keys.Enter));

        // Modifier Keys
        io.AddKeyEvent(ImGuiKey.LeftShift, keyboardState.IsKeyDown(Keys.LeftShift));
        io.AddKeyEvent(ImGuiKey.RightShift, keyboardState.IsKeyDown(Keys.RightShift));
        io.AddKeyEvent(ImGuiKey.LeftCtrl, keyboardState.IsKeyDown(Keys.LeftControl));
        io.AddKeyEvent(ImGuiKey.RightCtrl, keyboardState.IsKeyDown(Keys.RightControl));
        io.AddKeyEvent(ImGuiKey.LeftAlt, keyboardState.IsKeyDown(Keys.LeftAlt));
        io.AddKeyEvent(ImGuiKey.RightAlt, keyboardState.IsKeyDown(Keys.RightAlt));
        io.AddKeyEvent(ImGuiKey.LeftSuper, keyboardState.IsKeyDown(Keys.LeftWindows));
        io.AddKeyEvent(ImGuiKey.RightSuper, keyboardState.IsKeyDown(Keys.RightWindows));

        // Function Keys (F1-F12)
        for (int i = 1; i <= 12; i++)
        {
            io.AddKeyEvent(ImGuiKey.F1 + (i - 1), keyboardState.IsKeyDown(Keys.F1 + (i - 1)));
        }

        // Letters A-Z
        for (int i = 0; i < 26; i++)
        {
            io.AddKeyEvent(ImGuiKey.A + i, keyboardState.IsKeyDown(Keys.A + i));
        }

        // Numbers 0-9
        for (int i = 0; i < 10; i++)
        {
            io.AddKeyEvent(ImGuiKey._0 + i, keyboardState.IsKeyDown(Keys.D0 + i));
        }

        // Numeric Keypad (Keypad 0-9)
        for (int i = 0; i < 10; i++)
        {
            io.AddKeyEvent(ImGuiKey.Keypad0 + i, keyboardState.IsKeyDown(Keys.NumPad0 + i));
        }

        // Modifier Combination Keys
        io.AddKeyEvent(ImGuiKey.ModShift, keyboardState.IsKeyDown(Keys.LeftShift) || keyboardState.IsKeyDown(Keys.RightShift));
        io.AddKeyEvent(ImGuiKey.ModCtrl, keyboardState.IsKeyDown(Keys.LeftControl) || keyboardState.IsKeyDown(Keys.RightControl));
        io.AddKeyEvent(ImGuiKey.ModAlt, keyboardState.IsKeyDown(Keys.LeftAlt) || keyboardState.IsKeyDown(Keys.RightAlt));
        io.AddKeyEvent(ImGuiKey.ModSuper, keyboardState.IsKeyDown(Keys.LeftWindows) || keyboardState.IsKeyDown(Keys.RightWindows));
    }


    public void Update()
        {
            KeyboardState keyboardState = Keyboard.GetState();
            MouseState mouseState = Mouse.GetState();

            UpdateKeyboardInputs();

            //UpdateKeyModifiers(keyboardState);
            UpdateMousePosition(mouseState);
            UpdateMouseButtons(mouseState);
            UpdateMouseScroll(mouseState);

            _prevMouseState = mouseState;
            _prevKeyboardState = keyboardState;
        }

        
        void UpdateMousePosition(MouseState mouseState)
        {
            var io = ImGui.GetIO();
            io.MousePos = new System.Numerics.Vector2(mouseState.X, mouseState.Y);
        }

        void UpdateMouseButtons(MouseState mouseState)
        {
            var io = ImGui.GetIO();

            io.MouseDown[0] = mouseState.LeftButton == ButtonState.Pressed;
            io.MouseDown[1] = mouseState.RightButton == ButtonState.Pressed;
            io.MouseDown[2] = mouseState.MiddleButton == ButtonState.Pressed;
        }

        void UpdateMouseScroll(MouseState mouseState)
        {
            var io = ImGui.GetIO();
            float scrollDelta = mouseState.ScrollWheelValue - _prevMouseState.ScrollWheelValue;
            io.MouseWheel = scrollDelta / 120.0f; // 120 is the default wheel delta step
        }

    }

}