using FMOD.Studio;
using FMOD;
using Microsoft.Xna.Framework;
using DefaultEcs;
using Rift.Config;
using System;
using System.Collections.Generic;
using Rift.Components.FiniteStateMachines;

namespace Rift.AudioSystem
{
    public class FMODMusicSystem
    {
        private static FMODMusicSystem _instance;
        public static FMODMusicSystem Instance => _instance;
        
        private readonly World _world;
        private readonly Entity _musicEntity;
        
        private FMOD.Studio.System _studioSystem;
        private Dictionary<string, EventDescription> _eventDescriptions;
        private EventInstance _currentMusicInstance;
        
        // Mapping from game states to FMOD event paths
        private Dictionary<EGameState, string> _musicEventPaths;
        
        // Keep track of the current playing music state
        private EGameState _currentGameState;
        
        public static void Initialize(World world, FMOD.Studio.System studioSystem)
        {
            if (_instance == null)
            {
                _instance = new FMODMusicSystem(world, studioSystem);
            }
        }
        
        private FMODMusicSystem(World world, FMOD.Studio.System studioSystem)
        {
            _world = world;
            _studioSystem = studioSystem;
            
            _musicEntity = world.CreateEntity();
            
            _eventDescriptions = new Dictionary<string, EventDescription>();
            
            // Initialize the mapping from game states to FMOD event paths
            _musicEventPaths = new Dictionary<EGameState, string>
            {
                { EGameState.Menu, "event:/Music/UI Screens" },
                //{ EGameState.Loading, "event:/Music/MenuMusic" },
                { EGameState.Tutorial, "event:/Music/Tutorial Music" },
                { EGameState.Playing, "event:/Music/Gameplay Music" },
                { EGameState.Pausing, "event:/Music/UI Screens" },
                //{ EGameState.VictoryFire, "event:/Music/VictoryMusic" },
                //{ EGameState.VictoryWater, "event:/Music/VictoryMusic" },
                { EGameState.Final, "event:/Music/UI Screens" }
            };
            
            // Start with menu music as default
            _currentGameState = EGameState.Menu;
            
            // Start playing the initial music based on current game state
            PlayMusic(_musicEventPaths[_currentGameState]);
            
            Logger.Maddie("Audio").Information("FMOD Music System initialized");
        }
        
        public void Update(GameTime gameTime)
        {
            // Get the current game state
            EGameState gameState = GameState.GetGameStateFSM().CurrentState;
            
            // If the game state has changed, change the music
            if (gameState != _currentGameState)
            {
                ChangeMusic(gameState);
                _currentGameState = gameState;
            }
            
            // Update any music parameters here if needed
            // For example, you might want to adjust music intensity based on gameplay factors
        }
        
        public void ChangeMusic(EGameState gameState)
        {
            if (_musicEventPaths.TryGetValue(gameState, out string eventPath))
            {
                PlayMusic(eventPath);
            }
            else
            {
                Logger.Maddie("Audio").Warning($"No music event path defined for game state: {gameState}");
            }
        }
        
        private bool PlayMusic(string eventPath)
        {
            try
            {
                // Stop current music if any is playing
                if (_currentMusicInstance.handle != IntPtr.Zero)
                {
                    // You might want to implement crossfading here instead of stopping immediately
                    _currentMusicInstance.stop(STOP_MODE.ALLOWFADEOUT);
                    _currentMusicInstance.release();
                }
                
                // Get or create the event description
                if (!_eventDescriptions.TryGetValue(eventPath, out EventDescription eventDesc))
                {
                    RESULT result = _studioSystem.getEvent(eventPath, out eventDesc);
                    if (result != RESULT.OK)
                    {
                        Logger.Maddie("Audio").Error($"Failed to get FMOD event '{eventPath}': {result}");
                        return false;
                    }
                    _eventDescriptions[eventPath] = eventDesc;
                }
                
                // Create the event instance
                eventDesc.createInstance(out _currentMusicInstance);
                
                // Start the music
                _currentMusicInstance.start();
                
                Logger.Maddie("Audio").Information($"Playing FMOD music: {eventPath}");
                return true;
            }
            catch (Exception ex)
            {
                Logger.Maddie("Audio").Error($"Error playing FMOD music: {ex.Message}");
                return false;
            }
        }
        
        public void SetParameter(string parameterName, float value)
        {
            if (_currentMusicInstance.handle != IntPtr.Zero)
            {
                RESULT result = _currentMusicInstance.setParameterByName(parameterName, value);
                if (result != RESULT.OK)
                    Logger.Maddie("Audio").Warning($"Failed to set music parameter '{parameterName}': {result}");
            }
        }
        
        public void Release()
        {
            if (_currentMusicInstance.handle != IntPtr.Zero)
            {
                _currentMusicInstance.stop(STOP_MODE.IMMEDIATE);
                _currentMusicInstance.release();
            }
            
            _eventDescriptions.Clear();
            
            Logger.Maddie("Audio").Information("FMOD Music System released");
        }
    }
}