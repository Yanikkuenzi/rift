//Our file that groups all config constants

using System;
using Rift.Components;

namespace Rift.Config
{
    public static class GameConfig
    {

        public const float Epsilon = 1e-5f;
        public static string AssetDirectory = AppDomain.CurrentDomain.BaseDirectory;
        public static class Player
        {
            public const float DashDuration = 0.5f;
            public const float StunDuration = 5f;

            public const float BaseMovementSpeed = 2.0f;
            public const float DashSpeed = 10.0f;

            public const double DashCoolDown = 1.5;
            public const float CarryingSpeedMultiplier = 0.7f;
        }

        public static class Forge
        {
            public const float heatDuration = 45.0f;

            // for now 1 simple value, might add new ones depending on items
            public const float craftingDuration = 10.0f;
        }


        public static class Item
        {
            // Number of seconds an item stays on the map before it disappears
            public const float ItemDuration = 60.0f;

            // TODO: Add config to determine how many items of each type are spawned.
            // Maybe different parameters of an exponential distribution for each 
            // item type and area?

        }

        public static class Input
        {
            public const float GamepadDeadzone = 0.15f; // ie avoid small movements around center of joystick
            public const float ControllerVibrationIntensity = 0.5f; // for future use ? could be cool to add
        }

        public static class Map

        {
            public const float MapWidth = 10.0f;
            public const float MapLength = Area.TeamAreaLength * 2 + Area.MixedAreaLegnth + 2 * RiverWidth;
            public const float RiverWidth = 0.5f;
            public const float WallWidth = 0.1f;
            // padding around the map where items can spawn
        }

        public static class Area
        {
            public const float SpawnInterval = 5f;
            public const float SpawnChance = 1.0f;
            public const float SpawnPadding = 2.0f;

            public const float TeamAreaWidth = 10.0f;
            public const float TeamAreaLength = 10f;
            public const float TeamItemGridRows = 10;
            public const float TeamItemGridCols = 10;

            public const float MixedAreaWidth = 10.0f;
            public const float MixedAreaLegnth = 5f;
            public const float MixedAreaItemGridRows = 20;
            public const float MixedAreaItemGridCols = 20;

            public const float TerrainFillFactor = 0.2f;
        }
        public static class Crystal
        {
            // Amount of Points that a Crystal adds to Altar
            public const int StrongPoints = 25;

            public const int WeakPoints = 10;



        }

        public static class Altar
        {

            public const int ThresholdPhase1 = 5;
            public const int ThresholdPhase2 = 10;
            public const int ThresholdPhase3 = 15;
            public const int ThresholdFull = 30;
        }


        public static class Bomb
        {
            public const float StandardBombCountdown = 3.0f;
            public const float RiverBombCountdown = 2.0f;

            public const float StandardBombRadius = 10.0f;
            public const float RiverBombRadius = 5.0f;

            public const float ExplosionDuration = 0.5f; // Same for both types of bombs

            public const float StandardBombEffectDuration = 3.0f;
            public const float RiverBombEffectDuration = 10.0f;
        }
    }
}