using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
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

        private readonly ContentManager _content;
        private readonly string _projectDirectory;
        private readonly Dictionary<string, Song> _songs = new Dictionary<string, Song>();
        private readonly Dictionary<string, SoundEffect> _soundEffects = new Dictionary<string, SoundEffect>();

        private AudioLoader(ContentManager content)
        {
            _content = content;
            _projectDirectory = GameConfig.AssetDirectory;
        }

        public static void Initialize(ContentManager content)
        {
            if (_instance != null)
            {
                throw new InvalidOperationException("AudioLoader is already initialized.");
            }
            _instance = new AudioLoader(content);
            _instance.LoadAudioFromConfig();
        }

        private void LoadAudioFromConfig()
        {
            string configFile = Path.Combine(_projectDirectory, "Assets", "Configs", "Materials", "Materials.json");
            if (!File.Exists(configFile))
                throw new FileNotFoundException($"Audio config file not found: {configFile}");

            string json = File.ReadAllText(configFile);
            var config = JsonConvert.DeserializeObject<AudioConfig>(json);

            foreach (var audio in config.AudioFiles)
            {
                string audioPath = Path.Combine(_projectDirectory, audio.Path);
                if (!File.Exists(audioPath))
                {
                    Logger.Bruce("AudioLoader").Error($"Audio file not found: {audioPath}");
                    continue;
                }

                try
                {
                    if (audio.Type == "Song")
                    {
                        _songs[audio.Key] = _content.Load<Song>(Path.Combine("Audio", Path.GetFileNameWithoutExtension(audio.Path)));
                        Logger.Bruce("AudioLoader").Information($"Loaded Song: {audio.Key}");
                    }
                    else if (audio.Type == "SoundEffect")
                    {
                        _soundEffects[audio.Key] = _content.Load<SoundEffect>(Path.Combine("Audio", Path.GetFileNameWithoutExtension(audio.Path)));
                        Logger.Bruce("AudioLoader").Information($"Loaded SoundEffect: {audio.Key}");
                    }
                    else
                    {
                        Logger.Bruce("AudioLoader").Warning($"Unknown audio type '{audio.Type}' for {audio.Key}");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Bruce("AudioLoader").Error($"Failed to load audio '{audio.Key}': {ex.Message}");
                }
            }
        }

        public Song GetSong(string key)
        {
            if (!_songs.TryGetValue(key, out Song song))
            {
                Logger.Bruce("AudioLoader").Error($"Song key '{key}' not found.");
                throw new KeyNotFoundException($"Song key '{key}' not found.");
            }
            return song;
        }

        public SoundEffect GetSoundEffect(string key)
        {
            if (!_soundEffects.TryGetValue(key, out SoundEffect sound))
            {
                Logger.Bruce("AudioLoader").Error($"SoundEffect key '{key}' not found.");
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
            public string Type { get; set; } // "Song" or "SoundEffect"
        }
    }
}
