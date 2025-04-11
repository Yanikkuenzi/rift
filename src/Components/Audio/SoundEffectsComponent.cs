using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using MonoGame.Extended.ECS;
using Rift.Loaders;
using Rift.Config;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Microsoft.Xna.Framework;

namespace Rift.Components.Audio
{
    public class SoundEffectsComponent 
    {
        private Dictionary<string, List<string>> _soundEffectGroups;
        private Random _random;
        
        public SoundEffectsComponent()
        {
            _random = new Random();
            _soundEffectGroups = new Dictionary<string, List<string>>();
            
            _soundEffectGroups["Bomb"] = new List<string> { "Bomb1", "Bomb2" };
            
            // Could be added later
            // _soundEffectGroups["ForgeDone"] = new List<string> { "Cooked1", "Cooked2" };
        }
        
        public void PlayRandomSound(string groupName, float volume = 1.0f)
        {
            if (_soundEffectGroups.TryGetValue(groupName, out List<string> sounds) && sounds.Count > 0)
            {
                int index = _random.Next(sounds.Count);
                string soundKey = sounds[index];
                
                try
                {
                    SoundEffect sound = AudioLoader.Singleton.GetSoundEffect(soundKey);
                    if (sound != null)
                    {
                        sound.Play(volume, 0.0f, 0.0f);
                        Logger.Maddie("Audio").Information($"Playing sound effect: {soundKey}");
                    }
                    else
                    {
                        Logger.Maddie("Audio").Error($"Sound effect '{soundKey}' is null");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Maddie("Audio").Error($"Error playing sound effect: {ex.Message}");
                }
            }
            else
            {
                Logger.Maddie("Audio").Warning($"No sound effects found for group: {groupName}");
            }
        }
        
        public void PlaySound(string soundKey, float volume = 1.0f)
        {
            
            SoundEffect sound = AudioLoader.Singleton.GetSoundEffect(soundKey);
               
            sound?.Play(volume, 0.0f, 0.0f);
            Logger.Maddie("Audio").Information($"Playing sound effect: {soundKey}");
                
             
        }

        public void PlayRandomSpatialSound(string groupName, Vector3 position, float volume = 1.0f)
        {
            if (_soundEffectGroups.TryGetValue(groupName, out List<string> sounds) && sounds.Count > 0)
            {
                int index = _random.Next(sounds.Count);
                string soundKey = sounds[index];
                
                PlaySpatialSound(soundKey, position, volume);
            }
            else
            {
                Logger.Maddie("Audio").Warning($"No spatial sound effects found for group: {groupName}");
            }
        }

        //Careful !! Only use with mono sounds
        public void PlaySpatialSound(string soundKey, Vector3 position, float volume = 1.0f)
        {
             
            float pan = CalculatePanFromPosition(position);
                
            SoundEffect sound = AudioLoader.Singleton.GetSoundEffect(soundKey);
        
            sound?.Play(volume, 0.0f, pan);
            Logger.Maddie("Audio").Information($"Playing spatial sound: {soundKey} at position {position} with pan {pan}");
          
        }

        private float CalculatePanFromPosition(Vector3 position)
        {
            float worldWidth = GameConfig.Map.MapWidth; 
            float normalizedZ = position.Z / (worldWidth / 2f);
            
            float pan = Math.Clamp(normalizedZ, -1.0f, 1.0f);
            
            return -pan;
        }
    }
}