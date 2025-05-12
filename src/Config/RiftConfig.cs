//Our file that groups all config constants

using System;
using System.Numerics;
using MonoGame.Extended.Particles.Modifiers;
using Rift.Components;
using Vortice.DXGI;

namespace Rift.Config
{
    public static class GameConfig
    {

        public const float Epsilon = 1e-5f;
        public const float Gravity = 9.81f; // in m/s^2
        public static string AssetDirectory = AppDomain.CurrentDomain.BaseDirectory;
        // For Yanik
        // public static string AssetDirectory = "C:\\Users\\b_bal\\Code\\Gamelab2025-Mountain-Team3\\src\\";

        public static class Camera
        {
            public static Vector3 cameraPos = new Vector3(43, 37, 0);
        }
        public static class Player
        {
            public static float DashDuration = 0.5f;
            public static float StunDuration = 5f;

            public static float BaseMovementSpeed = 10.0f;
            public static float DashSpeed = 20.0f;

            public static double DashCoolDown = 3;
            public static float CarryingSpeedMultiplier = 0.7f;
            // Parameters for speed change effect
            public static float SlowSpeedMultiplier = 0.3f;
            public static float FastSpeedMultiplier = 2.0f;

            public static float SpeedChangeDuration = 20f;

            public static float RespawnDuration = 5f;
        }

        public static class Forge
        {
            public static float heatDuration = 20;

            // for now 1 simple value, might add new ones depending on items
            public static float craftingDuration = 10f;

            public static float bombCraftingDuration = 6f;
        }


        public static class Item
        {
            // Number of seconds an item stays on the map before it disappears
            public static float DefaultItemDuration = 30.0f;
            public static float TerrainDropChance = 0.4f; // Chance of dropping an item when terrain is destroyed

            // Probability mass from which item is spawned
            // Same order as in the enum, higher value means that
            public static double[] ProbabilityTerrainItem = [2, 2, 2, 4, 2];


            public static class Coal
            {
                public static float SpawnChance = 1f;
                public static float ItemDuration = 50.0f;
            }
            public static class Iron
            {
                public static float SpawnChance = 1f;
                public static float ItemDuration = 50.0f;
            }
            public static class CrystalWeak
            {
                public static float SpawnChance = 0.5f;
                public static float ItemDuration = 30.0f;
            }
            public static class CrystalStrong
            {
                public static float SpawnChance = 0.2f;
                public static float ItemDuration = 30.0f;
            }
            public static class Diamond
            {
                public static float SpawnChance = 0f;
                public static float ItemDuration = 30.0f;
            }
        }

        public static class Input
        {
            public const float GamepadDeadzone = 0.15f; // ie avoid small movements around center of joystick
            public const float ControllerVibrationIntensity = 0.5f;
        }

        public static class Map

        {
            public const float MapWidth = Area.TeamAreaWidth * 2 + Area.MiddleAreaWidth + 2 * RiverWidth;
            public const float MapDepth = 40f;
            public const float RiverWidth = 2f;
            public const float WallWidth = 1f;
            // padding around the map where items can spawn
        }

        public static class Area
        {
            public const float TeamAreaWidth = 30f;
            public const float TeamAreaDepth = Map.MapDepth;
            public const int TeamGridRows = 40;
            public const int TeamGridCols = 30;

            public const float MiddleAreaWidth = 10f;
            public const float MiddleAreaDepth = Map.MapDepth;
            public const int MiddleAreaGridRows = 40;
            public const int MiddleAreaGridCols = 10;

            public const float TerrainFillFactor = 0.5f; // Doesnt work properly yet
            public static float SpawnInterval = 5f;

            public static float RockSpawnInterval = 30f;
            public static float RockSpawnChance = 1f;

            public static int RockSpawnAmountMax = 8;

            public static int RockSpawnAmountMin = 4;
        }

        public static class Crystal
        {
            // Amount of Points that a Crystal adds to Altar
            public static int StrongPoints = 20;

            public static int WeakPoints = 10;
        }

        public static class Altar
        {

            public const int ThresholdPhase1 = 0;
            public const int ThresholdPhase2 = 25;
            public const int ThresholdPhase3 = 50;
            public const int ThresholdPhase4 = 75;
            public const int ThresholdFull = 100;
        }


        public static class Bomb
        {
            public static float StandardBombCountdown = 3.0f;
            public static float RiverBombCountdown = 2.0f;

            public static float StandardBombRadius = 10.0f;
            public static float RiverBombRadius = 5.0f;
            public static float TerrainDestructionRadius = 5.0f; // Radius of the terrain destruction effect

            public static float ExplosionDuration = 0.5f; // Same for both types of bombs

            public static float StandardBombEffectDuration = 3.0f;
            public static float RiverBombEffectDuration = 20.0f;
            public static float AimingSpeed = 25.0f; // How fast does the target move while aiming
            //public static float ThrowHeight = 4.0f; // How fast does the target move while aiming
            public static float LaunchSpeed = 30.0f; // How fast does the bomb fly

            public static float Impulse = 300.0f;

            public static float CameraShakeDuration = 0.5f; // Duration of the camera shake effect
            public static float CameraShakeIntensity = 0.5f;


        }

        public static class Audio
        {
            // Bomb sounds
            public static string BombEvent = "event:/SFX/Bomb/Bomb Explode";
            public static string BombThrow = "event:/SFX/Bomb/Throw";

            // UI sounds
            public static string StandardClick = "event:/SFX/UI/StandardClick";
            public static string TutorialClick = "event:/SFX/UI/TutorialClick";
            public static string NavigationClick = "event:/SFX/UI/NavigationClick";


            // Altar sounds
            public static string StandardOrb = "event:/SFX/Altar/StandardOrb";
            public static string LargeOrb = "event:/SFX/Altar/LargeOrb";

            // Forge sounds
            public static string BombForgeDone = "event:/SFX/Forge/BombForgeDone";
            public static string OrbForgeDone = "event:/SFX/Forge/OrbForgeDone";
            public static string PlaceInForge = "event:/SFX/Forge/PlaceInForge";

            // Player sounds
            public static string PickUp = "event:/SFX/Player/PickUp";
            public static string DashFire = "event:/SFX/Player/Dash";
            public static string DashWater = "event:/SFX/Player/DashWater";

            // Rock sounds
            public static string RocksFallStart = "event:/SFX/Rocks/RocksFall";
            public static string RocksFall = "event:/SFX/Rocks/RocksFallStandard";
            public static string RocksExplode = "event:/SFX/Rocks/RocksExplode";

            //DebuffStatios
            public static string Debuff = "event:/SFX/DebuffStations/Debuff";
            public static string PowerUp = "event:/SFX/DebuffStations/PowerUp";
        }

        public static class UI
        {
            public static float scalingWidth = 1.0f;
            public static float scalingHeight = 1.0f;
        }

        public static class Graphics
        {
            public static uint cubeMapResolution = 1024;
            public static uint irradianceMapResolution = 32;
            public static uint prefilteredEnvMapResolution = 1024;
            public static uint prefiltedEnvMapSamples = 4096;
            public static uint envMapLutResolution = 2048;
            public static uint envMapLutSamples = 1024;
            public static int skyboxCubeScale = 80;
            public static float skyboxRotXRad = 0;
            public static string skyBoxName = "Sky";
            public static bool skyBoxEnabled = true;
            public static uint shadowMapResolution = 512;
            public static uint screenWidthDefault = 1920;
            public static uint screenHeightDefault = 1080;
            public static uint materialTextureHeight = 512;
            public static uint materialTextureWidth = 512;
            public static uint materialTextureMipLevels = 1;
            public static int materialTextureFormat = (int)Format.BC7_UNorm_SRgb;
            public static int materialNormalFormat = (int)Format.BC5_UNorm;
            public static int MetalRoughnessAOFormat = (int)Format.BC4_UNorm;
        }
        public static class Effects
        {
            // Probability mass from which the effect is chosen
            // Same order as in the enum, higher value means that
            // the effect is more likely to be chosen

            // FreezeRiver, IncreasedPlayerSpeed, DecreasedPlayerSpeed, IncreasedCraftingSpeed,
            // DeductPoints, DestroyItems, Inver
            // tControls
            public static double[] ProbabilityMassOrbSmall = [2, 3, 3, 2, 1, 0, 3];
            public static double[] ProbabilityMassOrbLarge = [1, 1, 1, 1, 1, 1, 1];
            // Change in crafting speed and duration of the effect
            public static float CraftingSpeedChangeDuration = 30f;
            public static float CraftingSpeedMultiplier = 3.0f;
            // Number of points deducted from the other team
            public static int PointsDeducted = 10;
            // Time the inversion of the control lasts in seconds
            public static float InvertDuration = 20f;
        }
    }
}