//Our file that groups all config constants

using System;

namespace Rift.Config
{
    public static class GameConfig
    {   

        public const float Epsilon = 1e-5f;
        public static string AssetDirectory =  AppDomain.CurrentDomain.BaseDirectory;
        public static class Player
        {
            public const float DashDuration = 0.5f;
            public const float StunDuration = 1.5f;
            
            public const float BaseMovementSpeed = 2.0f;
            public const float DashSpeed = 10.0f;
            public const float CarryingSpeedMultiplier = 0.7f;
        }

        public static class Forge
        {
            public const float heatDuration = 30.0f;

            // for now 1 simple value, might add new ones depending on items
            public const float craftingDuration = 10.0f;
        }
        
        
        public static class Item
        {
            // Number of seconds an item stays on the map before it disappears
            public const float ItemDuration = 30.0f;
            
            // TODO: Add config to determine how many items of each type are spawned.
            // Maybe different parameters of an exponential distribution for each 
            // item type and area?

        }
        
        public static class Input
        {
            public const float GamepadDeadzone = 0.15f; // ie avoid small movements around center of joystick
            public const float ControllerVibrationIntensity = 0.5f; // for future use ? could be cool to add
        }
        
    }
}