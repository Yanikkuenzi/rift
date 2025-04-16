using FMOD.Studio;
using FMOD;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Config;
using System;
using System.Collections.Generic;
using Vector3 = System.Numerics.Vector3;

namespace Rift.AudioSystem
{
    public class FMODSoundEffectsSystem
    {
        private static FMODSoundEffectsSystem _instance;
        public static FMODSoundEffectsSystem Instance => _instance;
        
        private readonly World _world;
        private readonly Entity _soundEffectsEntity;
        
        private FMOD.Studio.System _studioSystem;
        private Dictionary<string, EventDescription> _eventDescriptions;
        private List<EventInstance> _activeInstances;
        
        private const int MAX_INSTANCES = 64;

        // PROJECTILES
        private List<ProjectileSound> _activeProjectiles;
        private class ProjectileSound
        {
            public EventInstance Instance;
            public DateTime StartTime;
            public TimeSpan Duration;
            public float StartPan;
            public float EndPan;
        }
        
        public static void Initialize(World world, FMOD.Studio.System studioSystem)
        {
            if (_instance == null)
            {
                _instance = new FMODSoundEffectsSystem(world, studioSystem);
            }
        }
        
        private FMODSoundEffectsSystem(World world, FMOD.Studio.System studioSystem)
        {
            _world = world;
            _studioSystem = studioSystem;
            
            _soundEffectsEntity = world.CreateEntity();
            
            _eventDescriptions = new Dictionary<string, EventDescription>();
            _activeInstances = new List<EventInstance>();
            _activeProjectiles = new List<ProjectileSound>();
            //bank already loaded in manager
        }
        
        public void Update()
        {
            // clean the stopped instances
            for (int i = _activeInstances.Count - 1; i >= 0; i--)
            {
                EventInstance instance = _activeInstances[i];
                PLAYBACK_STATE state;
                instance.getPlaybackState(out state);
                
                if (state == PLAYBACK_STATE.STOPPED)
                {
                    instance.release();
                    _activeInstances.RemoveAt(i);
                }
            }
            
            // projectile sounds pan update
            for (int i = _activeProjectiles.Count - 1; i >= 0; i--)
            {
                var projectile = _activeProjectiles[i];
                
                TimeSpan elapsed = DateTime.Now - projectile.StartTime;
                float progress = (float)Math.Clamp(elapsed.TotalSeconds / projectile.Duration.TotalSeconds, 0.0, 1.0);
                float currentPan = projectile.StartPan + (projectile.EndPan - projectile.StartPan) * progress;
                projectile.Instance.setParameterByName("Panner", currentPan);
                
                if (progress >= 1.0f)
                {
                    _activeProjectiles.RemoveAt(i);
                }
            }
        }
        
        public bool PlaySound(string eventPath, float volume = 1.0f)
        {
            EventInstance instance = new EventInstance();
            
            try
            {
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
                
                eventDesc.createInstance(out instance);
                instance.setVolume(volume);
                instance.start();
                
                // Add to active instances
                if (_activeInstances.Count < MAX_INSTANCES)
                {
                    _activeInstances.Add(instance);
                }
                else
                {
                    // If we're over the limit of allowed active instances, release the oldest instance
                    _activeInstances[0].stop(STOP_MODE.IMMEDIATE);
                    _activeInstances[0].release();
                    _activeInstances.RemoveAt(0);
                    _activeInstances.Add(instance);
                }
                
                Logger.Maddie("Audio").Information($"Playing FMOD sound: {eventPath}");
                return true;
            }
            catch (Exception ex)
            {
                Logger.Maddie("Audio").Error($"Error playing FMOD sound: {ex.Message}");
                return false;
            }
        }
        
        public bool PlaySpatialSound(string eventPath, Vector3 position, float volume = 1.0f)
        {
            EventInstance instance = new EventInstance();
            
            try
            {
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
                
                eventDesc.createInstance(out instance);
                
                // set pan parameter
                float pan = CalculatePanFromPosition(position);
                instance.setParameterByName("Panner", pan);
                
                instance.setVolume(volume);
                
                instance.start();
                
                // Add to active instances if we're not over the limit
                if (_activeInstances.Count < MAX_INSTANCES)
                {
                    _activeInstances.Add(instance);
                }
                else
                {
                    // If we're over the limit, release the oldest instance
                    _activeInstances[0].stop(STOP_MODE.IMMEDIATE);
                    _activeInstances[0].release();
                    _activeInstances.RemoveAt(0);
                    _activeInstances.Add(instance);
                }
                
                Logger.Maddie("Audio").Information($"Playing FMOD spatial sound: {eventPath} at position {position}");
                return true;
            }
            catch (Exception ex)
            {
                Logger.Maddie("Audio").Error($"Error playing FMOD spatial sound: {ex.Message}");
                return false;
            }
        }
        
        public bool PlayProjectileSound(string eventPath, Vector3 startPosition, Vector3 endPosition, float duration = 2.0f, float volume = 1.0f)
        {
            EventInstance instance = new EventInstance();
            
            try
            {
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
                
                eventDesc.createInstance(out instance);
                
                float startPan = CalculatePanFromPosition(startPosition);
                float endPan = CalculatePanFromPosition(endPosition);
                
                instance.setParameterByName("Panner", startPan);
                instance.setVolume(volume);
                instance.start();
                
                // storing the projectile sound for updating
                _activeProjectiles.Add(new ProjectileSound
                {
                    Instance = instance,
                    StartTime = DateTime.Now,
                    Duration = TimeSpan.FromSeconds(duration),
                    StartPan = startPan,
                    EndPan = endPan
                });
                
                if (_activeInstances.Count < MAX_INSTANCES)
                {
                    _activeInstances.Add(instance);
                }
                else
                {
                    _activeInstances[0].stop(STOP_MODE.IMMEDIATE);
                    _activeInstances[0].release();
                    _activeInstances.RemoveAt(0);
                    _activeInstances.Add(instance);
                }
                
                Logger.Maddie("Audio").Information($"Playing FMOD projectile sound: {eventPath} from {startPosition} to {endPosition}");
                return true;
            }
            catch (Exception ex)
            {
                Logger.Maddie("Audio").Error($"Error playing FMOD projectile sound: {ex.Message}");
                return false;
            }
        }
        
        public void SetParameterValue(EventInstance instance, string parameterName, float value)
        {
            RESULT result = instance.setParameterByName(parameterName, value);
            if (result != RESULT.OK)
                Logger.Maddie("Audio").Warning($"Failed to set parameter '{parameterName}': {result}");   
        }
        
        private float CalculatePanFromPosition(Vector3 position)
        {
            float worldWidth = GameConfig.Map.MapWidth; 
            float normalizedZ = position.Z / (worldWidth / 2f);
            
            float pan = Math.Clamp(normalizedZ, -1.0f, 1.0f);
            
            return -pan;
        }
        
        public void Release()
        {
            foreach (EventInstance instance in _activeInstances)
            {
                instance.stop(STOP_MODE.IMMEDIATE);
                instance.release();
            }
            
            _activeInstances.Clear();
            _eventDescriptions.Clear();
            _activeProjectiles.Clear();
        }
    }
}