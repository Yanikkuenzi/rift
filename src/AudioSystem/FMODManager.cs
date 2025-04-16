using FMOD.Studio;
using FMOD;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Config;
using System;
using System.IO;

namespace Rift.AudioSystem
{
    public class FMODManager
    {
        private static FMODManager _instance;
        public static FMODManager Instance => _instance;
        
        private FMOD.Studio.System _studioSystem;
        private FMOD.System _coreSystem;
        private Bank _masterBank;
        private Bank _stringsBank;
        
        private World _world;
        private MusicSystem _musicSystem;
        
        public static void Initialize(World world)
        {
            if (_instance == null)
            {
                _instance = new FMODManager(world);
            }
        }
        
        private FMODManager(World world)
        {
            _world = world;
            
            Logger.Maddie("Audio").Information("Initializing FMOD audio system...");
            
            // Initialize FMOD Studio system
            FMOD.Studio.System.create(out _studioSystem);
            
            // Get the core system
            _studioSystem.getCoreSystem(out _coreSystem);
            
            // Initialize FMOD with appropriate settings
            RESULT result = _studioSystem.initialize(128, FMOD.Studio.INITFLAGS.NORMAL, FMOD.INITFLAGS.NORMAL, IntPtr.Zero);
            if (result != RESULT.OK)
            {
                Logger.Maddie("Audio").Error($"Failed to initialize FMOD: {result}");
            }

            string bankDirectory = Path.Combine(GameConfig.AssetDirectory, "Assets", "Audio", "Banks", "Desktop");
            
            // Load master banks (these should always be loaded)
            result = _studioSystem.loadBankFile(Path.Combine(bankDirectory, "Master.bank"), LOAD_BANK_FLAGS.NORMAL, out _masterBank);
            if (result != RESULT.OK)
            {
                Logger.Maddie("Audio").Error($"Failed to load Master.bank: {result}");
            }
            
            result = _studioSystem.loadBankFile(Path.Combine(bankDirectory, "Master.strings.bank"), LOAD_BANK_FLAGS.NORMAL, out _stringsBank);
            if (result != RESULT.OK)
            {
                Logger.Maddie("Audio").Error($"Failed to load Master.strings.bank: {result}");
            }

            result = _studioSystem.loadBankFile(Path.Combine(bankDirectory, "SFX.bank"), LOAD_BANK_FLAGS.NORMAL, out _stringsBank);
            if (result != RESULT.OK)
            {
                Logger.Maddie("Audio").Error($"Failed to load SFX vank: {result}");
            }

            result = _studioSystem.loadBankFile(Path.Combine(bankDirectory, "Music.bank"), LOAD_BANK_FLAGS.NORMAL, out _stringsBank);
            if (result != RESULT.OK)
            {
                Logger.Maddie("Audio").Error($"Failed to load Music bank: {result}");
            }

            //Subsystems
            FMODSoundEffectsSystem.Initialize(_world, _studioSystem);
            
            Logger.Maddie("Audio").Information("FMOD audio system initialized successfully");
        }
        
        public void Update()
        {
            _studioSystem.update();
            
            FMODSoundEffectsSystem.Instance.Update();
        }
        
        public void Release()
        {
            Logger.Maddie("Audio").Information("Releasing FMOD audio resources...");
            
            FMODSoundEffectsSystem.Instance.Release();
            
            // Release banks
            _stringsBank.unload();
            _masterBank.unload();
            
            // Release FMOD system
            _studioSystem.release();
            
            Logger.Maddie("Audio").Information("FMOD audio resources released");
        }
    }
}