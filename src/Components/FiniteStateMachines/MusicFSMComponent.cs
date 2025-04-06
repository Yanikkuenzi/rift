using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Media;
using Rift.Input;
using Rift.Config;
using Rift.Loaders;
using System;

namespace Rift.Components.FiniteStateMachines
{
    public enum MusicState { MainMenu, Pause, Playing, Victory, EndGame }
    public enum MusicTrigger { StartGame, PauseGame, ResumeGame, WinGame, EndGame }
    public class MusicStateMachineComponent : StateMachineComponent<MusicState, MusicTrigger>
    {
        private Dictionary<MusicState, string> _songKeys;

        public MusicStateMachineComponent() : base(MusicState.MainMenu)
        {
            _songKeys = new Dictionary<MusicState, string>
            {
                { MusicState.MainMenu, "StartTheme" },
                { MusicState.Playing, "MainTheme" },
                { MusicState.Pause, "StartTheme" },
                { MusicState.Victory, "MainTheme" },
                { MusicState.EndGame, "StartTheme" }
            };
            ConfigureFSM();
            InitializeInternal();
        }

        private void InitializeInternal()
        {
            Logger.Maddie("Audio").Information("Initializing music FSM");
            PlayStateMusic();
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
            Logger.Maddie("Audio").Information($"Playing music for state: {CurrentState}");
            if (_songKeys.TryGetValue(CurrentState, out string songKey))
            {
                try
                {
                    MediaPlayer.Stop();
                    var song = AudioLoader.Singleton.GetSong(songKey);
                    if (song != null)
                    {
                        MediaPlayer.Play(song);
                        MediaPlayer.IsRepeating = true;
                        Logger.Maddie("Audio").Information($"Now playing: {songKey}");
                    }
                    else
                    {
                        Logger.Maddie("Audio").Error($"Song '{songKey}' is null");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Maddie("Audio").Error($"Error playing music: {ex.Message}");
                }
            }
        }

        public void UpdateState(GameTime gameTime)
        {
            MusicState targetMusicState = MapGameStateToMusicState();

            if (CurrentState != targetMusicState)
            {
                Logger.Maddie("Audio").Information($"Attempting transition from {CurrentState} to {targetMusicState}");
                
                switch (targetMusicState)
                {
                    case MusicState.Playing:
                        if (CurrentState == MusicState.Pause && _stateMachine.CanFire(MusicTrigger.ResumeGame))
                            _stateMachine.Fire(MusicTrigger.ResumeGame);
                        else if (_stateMachine.CanFire(MusicTrigger.StartGame))
                            _stateMachine.Fire(MusicTrigger.StartGame);
                        else
                            PlayStateMusic();
                        break;
                        
                    case MusicState.Pause:
                        if (_stateMachine.CanFire(MusicTrigger.PauseGame))
                            _stateMachine.Fire(MusicTrigger.PauseGame);
                        else
                            PlayStateMusic();
                        break;
                        
                    case MusicState.Victory:
                        if (_stateMachine.CanFire(MusicTrigger.WinGame))
                            _stateMachine.Fire(MusicTrigger.WinGame);
                        else
                            PlayStateMusic();
                        break;
                        
                    case MusicState.EndGame:
                        if (_stateMachine.CanFire(MusicTrigger.EndGame))
                            _stateMachine.Fire(MusicTrigger.EndGame);
                        else
                            PlayStateMusic();
                        break;
                        
                    case MusicState.MainMenu:
                        if (_stateMachine.CanFire(MusicTrigger.StartGame))
                            _stateMachine.Fire(MusicTrigger.StartGame);
                        else
                            PlayStateMusic();
                        break;
                }
            }
        }

        private MusicTrigger? DetermineTrigger(MusicState currentState, MusicState targetState)
        {
            if (targetState == MusicState.Playing)
            {
                if (currentState == MusicState.MainMenu || currentState == MusicState.Victory || currentState == MusicState.EndGame)
                    return MusicTrigger.StartGame;
                else if (currentState == MusicState.Pause)
                    return MusicTrigger.ResumeGame;
            }
            else if (targetState == MusicState.Pause && (currentState == MusicState.Playing || currentState == MusicState.MainMenu))
            {
                return MusicTrigger.PauseGame;
            }
            else if (targetState == MusicState.Victory && currentState == MusicState.Playing)
            {
                return MusicTrigger.WinGame;
            }
            else if (targetState == MusicState.EndGame)
            {
                return MusicTrigger.EndGame;
            }
            else if (targetState == MusicState.MainMenu && currentState == MusicState.EndGame)
            {
                return MusicTrigger.StartGame;
            }

            return null;
        }

        private MusicState MapGameStateToMusicState()
        {
            EGameState gameState = GameState.GetGameStateFSM().CurrentState;
            return gameState switch
            {
                EGameState.Menu or EGameState.Loading or EGameState.Tutorial => MusicState.MainMenu,
                EGameState.Pausing => MusicState.Pause,
                EGameState.Playing => MusicState.Playing,
                EGameState.VictoryFire or EGameState.VictoryWater or EGameState.Final => MusicState.Victory,
                _ => MusicState.MainMenu
            };
        }
    } 
}