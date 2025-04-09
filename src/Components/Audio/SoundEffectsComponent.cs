using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using MonoGame.Extended.ECS;
using Rift.Loaders;
using Rift.Config;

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
    }
}