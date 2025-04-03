using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Media;
using Stateless;
using Rift.Input;
using Rift.Config;
using MonoGame.Extended.ECS;
using System.Collections.Generic;
using System.Net;

namespace Rift.Components.FiniteStateMachines
{
    // Keeping your existing music states, but we'll map them to game states
    public enum MusicState { MainMenu, Pause, Playing, Victory, EndGame }
    public enum MusicTrigger { StartGame, PauseGame, ResumeGame, WinGame, EndGame }
    
    public class MusicStateMachineComponent : StateMachineComponent<MusicState, MusicTrigger>
    {
        private Dictionary<MusicState, Song> _songs;
        private GameStateMachineComponent _gameStateFSM;
        
        public MusicStateMachineComponent() : base(MusicState.MainMenu)
        {
            _songs = new Dictionary<MusicState, Song>();
            ConfigureFSM();
        }
        
        public void Initialize(GameStateMachineComponent gameStateFSM)
        {
            _gameStateFSM = gameStateFSM;
        }
        
        public void AddSong(MusicState state, Song song)
        {
            if (_songs.ContainsKey(state))
            {
                _songs[state] = song;
            }
            else
            {
                _songs.Add(state, song);
            }
        }
        
        // You can also add songs by game state for convenience
        public void AddSongForGameState(EGameState gameState, Song song)
        {
            MusicState musicState = MapGameStateToMusicState(gameState);
            AddSong(musicState, song);
        }
        
        private void ConfigureFSM()
        {
            _stateMachine.Configure(MusicState.MainMenu)
                .Permit(MusicTrigger.StartGame, MusicState.Playing)
                .Permit(MusicTrigger.PauseGame, MusicState.Pause)
                .OnEntry(t => PlayStateMusic());

            _stateMachine.Configure(MusicState.Pause)
                .Permit(MusicTrigger.ResumeGame, MusicState.Playing)
                .OnEntry(t => PlayStateMusic());

            _stateMachine.Configure(MusicState.Playing)
                .Permit(MusicTrigger.PauseGame, MusicState.Pause)
                .Permit(MusicTrigger.WinGame, MusicState.Victory)
                .Permit(MusicTrigger.EndGame, MusicState.EndGame)
                .OnEntry(t => PlayStateMusic());

            _stateMachine.Configure(MusicState.Victory)
                .Permit(MusicTrigger.StartGame, MusicState.Playing)
                .Permit(MusicTrigger.EndGame, MusicState.EndGame)
                .OnEntry(t => PlayStateMusic());

            _stateMachine.Configure(MusicState.EndGame)
                .Permit(MusicTrigger.StartGame, MusicState.MainMenu)
                .OnEntry(t => PlayStateMusic());
        }
        
        private void PlayStateMusic()
        {
            if (_songs.TryGetValue(CurrentState, out Song song))
            {
                MediaPlayer.Stop();
                MediaPlayer.Play(song);
                MediaPlayer.IsRepeating = true;
            }
        }
        
        // Convert game state to music state
        private MusicState MapGameStateToMusicState(EGameState gameState)
        {
            switch (gameState)
            {
                case EGameState.Menu:
                case EGameState.Loading:
                case EGameState.Tutorial:
                    return MusicState.MainMenu;
                
                case EGameState.Pausing:
                    return MusicState.Pause;
                
                case EGameState.Playing:
                    return MusicState.Playing;
                
                case EGameState.VictoryFire:
                case EGameState.VictoryWater:
                    return MusicState.Victory;
                
                default:
                    return MusicState.MainMenu;
            }
        }
        
        // Convert game trigger to music trigger
        private bool TryMapGameTriggerToMusicTrigger(EGameTrigger gameTrigger, out MusicTrigger musicTrigger)
        {
            switch (gameTrigger)
            {
                case EGameTrigger.StartGame:
                case EGameTrigger.LoadGame:
                    musicTrigger = MusicTrigger.StartGame;
                    return true;
                
                case EGameTrigger.Pause:
                    musicTrigger = MusicTrigger.PauseGame;
                    return true;
                
                case EGameTrigger.Unpause:
                    musicTrigger = MusicTrigger.ResumeGame;
                    return true;
                
                case EGameTrigger.FireWins:
                case EGameTrigger.WaterWins:
                    musicTrigger = MusicTrigger.WinGame;
                    return true;
                
                case EGameTrigger.QuitGame:
                    musicTrigger = MusicTrigger.EndGame;
                    return true;
                
                default:
                    musicTrigger = MusicTrigger.StartGame;
                    return false;
            }
        }
        
        public void UpdateState(GameTime gameTime)
        {
            if (_gameStateFSM == null)
                return;
            
            // Sync with game state
            MusicState targetMusicState = MapGameStateToMusicState(_gameStateFSM.CurrentState);
            
            // If we're not in the right state and we can transition to it, do so
            if (CurrentState != targetMusicState)
            {
                // Find an appropriate trigger to change state
                if (CurrentState == MusicState.Pause && targetMusicState == MusicState.Playing && 
                    _stateMachine.CanFire(MusicTrigger.ResumeGame))
                {
                    _stateMachine.Fire(MusicTrigger.ResumeGame);
                }
                else if (CurrentState == MusicState.Playing && targetMusicState == MusicState.Pause && 
                    _stateMachine.CanFire(MusicTrigger.PauseGame))
                {
                    _stateMachine.Fire(MusicTrigger.PauseGame);
                }
                else if (targetMusicState == MusicState.Victory && 
                    _stateMachine.CanFire(MusicTrigger.WinGame))
                {
                    _stateMachine.Fire(MusicTrigger.WinGame);
                }
                else if ((targetMusicState == MusicState.MainMenu || targetMusicState == MusicState.Playing) &&
                    _stateMachine.CanFire(MusicTrigger.StartGame))
                {
                    _stateMachine.Fire(MusicTrigger.StartGame);
                }
                else if (targetMusicState == MusicState.EndGame && 
                    _stateMachine.CanFire(MusicTrigger.EndGame))
                {
                    _stateMachine.Fire(MusicTrigger.EndGame);
                }
                
            }
        }
    }
}