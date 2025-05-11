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
        
        private Dictionary<EGameState, string> _musicEventPaths;
        
        private EGameState _currentGameState;

        private string _currentEventPath;
        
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
            
            _musicEventPaths = new Dictionary<EGameState, string>
            {
                { EGameState.Menu, "event:/Music/UI Screens" },
                //{ EGameState.Loading, "event:/Music/MenuMusic" },
                { EGameState.Tutorial, "event:/Music/Tutorial Music" },
                { EGameState.Playing, "event:/Music/Gameplay Music" },
                //{ EGameState.Pausing, "event:/Music/UI Screens" },
                { EGameState.VictoryFire, "event:/Music/Fire Victory" }, // Added victory music events
                { EGameState.VictoryWater, "event:/Music/Water Victory" }, // Added victory music events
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
            EGameState gameState = GameState.GetGameStateFSM().CurrentState;
            
            if (gameState != _currentGameState)
            {
                ChangeMusic(gameState);
                _currentGameState = gameState;
            }
            
        }
        
        public void ChangeMusic(EGameState gameState)
        {
            if (_musicEventPaths.TryGetValue(gameState, out string eventPath))
            {
                if (eventPath != _currentEventPath)
                {
                    PlayMusic(eventPath);
                }
                else
                {
                    Logger.Maddie("Audio").Information($"Music event {eventPath} is already playing, not restarting");
                }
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
                _currentEventPath = eventPath;
        
                if (_currentMusicInstance.handle != IntPtr.Zero)
                {
                    _currentMusicInstance.getDescription(out EventDescription currentDesc);
            
                    currentDesc.getPath(out string currentPath);
            
                    if (currentPath == eventPath)
                    {
                    Logger.Maddie("Audio").Information($"Music event {eventPath} is already playing, not restarting");
                    return true;
                    }
            
                    _currentMusicInstance.stop(STOP_MODE.ALLOWFADEOUT);
                    _currentMusicInstance.release();
                }
        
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
        
                eventDesc.createInstance(out _currentMusicInstance);
        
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
        
        public void SetParameter(string parameterName, int value)
        {
            if (_currentMusicInstance.handle != IntPtr.Zero)
            {
                RESULT result = _studioSystem.setParameterByName(parameterName, value);
                if (result != RESULT.OK)
                    Logger.Maddie("Audio").Warning($"Failed to set music parameter '{parameterName}': {result}");
                else
                    Logger.Maddie("Audio").Information($"Set FMOD parameter '{parameterName}' to {value}");
            }
        }
        
        public void UpdateGameplayParameters(string phase, bool fireLeading)
        {
            int phaseValue;
            switch (phase)
            {
                case "Start": phaseValue = 0; break;
                case "Phase1": phaseValue = 1; break;
                case "Phase2": phaseValue = 2; break;
                case "Phase3": phaseValue = 3; break;
                case "Phase4": phaseValue = 4; break;
                default: phaseValue = 0; break;
            }
            
            SetParameter("GamePhase", phaseValue);
            SetParameter("Lead", fireLeading ? 0 : 1);
            
            Logger.Maddie("Audio").Information($"Updated gameplay parameters - Phase: {phase}, Lead: {(fireLeading ? "Fire" : "Water")}");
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