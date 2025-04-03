using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using Newtonsoft.Json;
using Rift.Config;

namespace Rift.Loaders
{
    public class AudioLoader
    {
        private static AudioLoader _instance;
        public static AudioLoader Singleton
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("AudioLoader not initialized.");
                }
                return _instance;
            }
        }

        private readonly string _projectDirectory;
        private readonly Dictionary<string, Song> _songs = new();
        private readonly Dictionary<string, SoundEffect> _soundEffects = new();

        private AudioLoader()
        {
            _projectDirectory = GameConfig.AssetDirectory;
        }

        public static void Initialize()
        {
            if (_instance != null)
            {
                throw new InvalidOperationException("AudioLoader is already initialized.");
            }
            _instance = new AudioLoader();
            _instance.InitalizeInternal();
        }

         private void InitalizeInternal() {
            string AudioConfigFile = Path.Combine(_projectDirectory, "Assets", "Configs", "Audio", "Audio.json");
            LoadAudioFromConfig(AudioConfigFile);

         }

        private void LoadAudioFromConfig(string AudioConfigFile)
        {
            string configFile = AudioConfigFile;
            if (!File.Exists(configFile))
                throw new FileNotFoundException($"Audio config file not found: {configFile}");

            string json = File.ReadAllText(configFile);
            var config = JsonConvert.DeserializeObject<AudioConfig>(json);

            foreach (var audio in config.AudioFiles)
            {
                string audioPath = Path.Combine(_projectDirectory, "Assets", "Audio", audio.Path);
                if (!File.Exists(audioPath))
                {
                    Logger.Maddie("Audio").Error($"Audio file not found: {audioPath}");
                    continue;
                }

                try
                {
                    if (audio.Type == "Song")
                    {
                        _songs[audio.Key] = Song.FromUri(audio.Key, new Uri(audioPath));
                        Logger.Maddie("Audio").Information($"Loaded Song: {audio.Key}");
                    }
                    else if (audio.Type == "SoundEffect")
                    {
                        _soundEffects[audio.Key] = SoundEffect.FromFile(audioPath);
                        Logger.Maddie("Audio").Information($"Loaded SoundEffect: {audio.Key}");
                    }
                    else
                    {
                        Logger.Maddie("Audio").Warning($"Unknown audio type '{audio.Type}' for {audio.Key}");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Maddie("Audio").Error($"Failed to load audio '{audio.Key}': {ex.Message}");
                }
            }
        }

        public Song GetSong(string key)
        {
            if (!_songs.TryGetValue(key, out Song song))
            {
                Logger.Maddie("Audio").Error($"Song key '{key}' not found.");
                throw new KeyNotFoundException($"Song key '{key}' not found.");
            }
            return song;
        }

        public SoundEffect GetSoundEffect(string key)
        {
            if (!_soundEffects.TryGetValue(key, out SoundEffect sound))
            {
                Logger.Maddie("Audio").Error($"SoundEffect key '{key}' not found.");
                throw new KeyNotFoundException($"SoundEffect key '{key}' not found.");
            }
            return sound;
        }

        private class AudioConfig
        {
            public List<AudioEntry> AudioFiles { get; set; }
        }

        private class AudioEntry
        {
            public string Key { get; set; }
            public string Path { get; set; }
            public string Type { get; set; }
        }
    }
}
