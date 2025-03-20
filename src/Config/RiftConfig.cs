//Our file that groups all config constants
namespace Rift.Config
{
    public static class GameConfig
    {
        public static class Player
        {
            public const float DashDuration = 0.5f;
            public const float StunDuration = 1.5f;
            
            public const float BaseMovementSpeed = 2.0f;
            public const float DashSpeed = 5.0f;
            public const float CarryingSpeedMultiplier = 0.7f;
        }

        public static class Forge
        {
            public const float heatDuration = 30.0f;

            // for now 1 simple value, might add new ones depending on items
            public const float craftingDuration = 10.0f;
        }
        
        
        public static class Items
        {}
        
        public static class Input
        {
            public const float GamepadDeadzone = 0.15f; // ie avoid small movements around center of joystick
            public const float ControllerVibrationIntensity = 0.5f; // for future use ? could be cool to add
        }
        
    }
}