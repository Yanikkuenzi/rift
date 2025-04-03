using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using MonoGame.Extended.ECS;
using Rift.Components.Audio;
using Rift.Components.FiniteStateMachines;
using Rift.Config;

namespace Rift.AudioSystem
{
    public class MusicSystem
    {
        private static MusicSystem _instance;
        public static MusicSystem Instance => _instance;
       
        private World _world;
        private Entity _musicEntity;
        private MusicComponent _musicComponent;
        private MusicStateMachineComponent _musicStateMachine;
        private ContentManager _content;
       
        public static void Initialize(World world, ContentManager content)
        {
            if (_instance == null)
            {
                _instance = new MusicSystem(world, content);
            }
        }
       
        public MusicSystem(World world, ContentManager content)
        {
            _world = world;
            _content = content;
           
            // Create entity
            _musicEntity = _world.CreateEntity();
           
            // Create state machine first
            _musicStateMachine = new MusicStateMachineComponent();
            
            // Initialize the music state machine with the game state
            _musicStateMachine.Initialize(GameState.GetGameStateFSM());
           
            // Load music assets
            LoadMusicAssets();
           
            // Create music component and pass the state machine
            _musicComponent = new MusicComponent(_musicStateMachine);
           
            // Attach components to the entity
            _musicEntity.Attach(_musicStateMachine);
            _musicEntity.Attach(_musicComponent);
        }
       
        private void LoadMusicAssets()
        {
            try
            {
                Song mainMenuSong = _content.Load<Song>(GameConfig.Audio.songPath);
                _musicStateMachine.AddSong(MusicState.MainMenu, mainMenuSong);
               
                Song pauseSong = _content.Load<Song>(GameConfig.Audio.songPath);
                _musicStateMachine.AddSong(MusicState.Pause, pauseSong);
               
                Song playingSong = _content.Load<Song>(GameConfig.Audio.songPath);
                _musicStateMachine.AddSong(MusicState.Playing, playingSong);
               
                Song victorySong = _content.Load<Song>(GameConfig.Audio.songPath);
                _musicStateMachine.AddSong(MusicState.Victory, victorySong);
               
                Song endGameSong = _content.Load<Song>(GameConfig.Audio.songPath);
                _musicStateMachine.AddSong(MusicState.EndGame, endGameSong);
            }
            catch (System.Exception ex)
            {
                Logger.Maddie("Audio").Information($"Error loading music: {ex.Message}");
            }
        }
       
        public void Update(GameTime gameTime)
        {
            if (_musicStateMachine != null)
            {
                _musicStateMachine.UpdateState(gameTime);
            }
        }
       
        public void TriggerMusicEvent(MusicTrigger trigger)
        {
            if (_musicComponent != null)
            {
                _musicComponent.TriggerMusic(trigger);
            }
        }
       
        public MusicState GetCurrentMusicState()
        {
            if (_musicComponent != null)
            {
                return _musicComponent.GetCurrentState();
            }
            return MusicState.MainMenu; // Default return value
        }
    }
}