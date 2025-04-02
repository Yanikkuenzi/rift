//Leroy
using System;
using Microsoft.Xna.Framework;
using Rift.Input;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Rift.Components.FiniteStateMachines
{
     public enum EGameState { Menu, Loading, Tutorial, Pausing, VictoryFire, VictoryWater, Playing, ExitGame }
     public enum EGameTrigger { StartTutorial, LoadGame, StartGame, FireWins, WaterWins, LoadMenu, QuitGame, RestartGame, Pause, Unpause}

     public class GameStateMachineComponent : StateMachineComponent<EGameState, EGameTrigger>
     {
          private Dictionary<PlayerIndex, bool> previousButtonStates = new();
          public GameStateMachineComponent() : base(EGameState.Menu)
          {

               _stateMachine.Configure(EGameState.Menu)
                    .Permit(EGameTrigger.LoadGame, EGameState.Loading)
                    .Permit(EGameTrigger.StartTutorial, EGameState.Tutorial)
                    .Permit(EGameTrigger.QuitGame, EGameState.ExitGame)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered Menu State"));

               _stateMachine.Configure(EGameState.Loading)
                    .Permit(EGameTrigger.StartGame, EGameState.Playing)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered Loading State"));

               _stateMachine.Configure(EGameState.Tutorial)
                    .Permit(EGameTrigger.LoadGame, EGameState.Loading)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered Tutorial State"));

               _stateMachine.Configure(EGameState.Playing)
                    .Permit(EGameTrigger.WaterWins, EGameState.VictoryWater)
                    .Permit(EGameTrigger.FireWins, EGameState.VictoryWater)
                    .Permit(EGameTrigger.Pause, EGameState.Pausing)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered Playing State"));

               _stateMachine.Configure(EGameState.VictoryWater)
                    .Permit(EGameTrigger.RestartGame, EGameState.Loading)
                    .Permit(EGameTrigger.LoadMenu, EGameState.Menu)
                    .OnEntry(() => {
                         ItemServices.Singleton.DestroyAll();
                         Logger.Leroy("Game").Information("Entered VictoryWater State");
                    }
                         );

               _stateMachine.Configure(EGameState.VictoryFire)
                    .Permit(EGameTrigger.RestartGame, EGameState.Loading)
                    .Permit(EGameTrigger.LoadMenu, EGameState.Menu)
                    .OnEntry(() => {
                         ItemServices.Singleton.DestroyAll();
                         Logger.Leroy("Game").Information("Entered VictoryFire State");
                         });

               _stateMachine.Configure(EGameState.Pausing)
                    .Permit(EGameTrigger.Unpause, EGameState.Playing)
                    .Permit(EGameTrigger.LoadMenu, EGameState.Menu)
                    .Permit(EGameTrigger.QuitGame, EGameState.ExitGame)
                    .OnEntry(() => Logger.Leroy($"Game").Information("Entered Game Pausing State"));
               
               _stateMachine.Configure(EGameState.ExitGame)
                    .OnEntry(() => System.Environment.Exit(0));
          }

          public void UpdateState(GameTime gameTime)
          {
               switch(CurrentState)
               {
                    case EGameState.Menu:
                    // Todo: If Play Game is chosen -> Playing
                    // If Play Tutorial 
                    break;

                    case EGameState.Loading:
                    break;

                    case EGameState.Tutorial:
                    break;

                    case EGameState.Playing:

                    if(CheckPauseState())
                    {
                         Fire(EGameTrigger.Pause);
                         GameState.Singleton.Pause();
                         Logger.Leroy("Game").Information("Paused Game");
                    }
                    break;

                    case EGameState.VictoryFire:
                    // Todo: If menu chosen -> menu
                    // If restart game chosen -> loading
                    break;

                    case EGameState.VictoryWater:
                    // Todo: If menu chosen -> menu
                    // If restart game chosen -> loading
                    break;

                    case EGameState.Pausing:

                    if(CheckPauseState())
                    {
                         Fire(EGameTrigger.Unpause);
                         GameState.Singleton.Unpause();
                         Logger.Leroy("Game").Information("Unpaused Game");
                    }
                   
                    break;

               

               }

          }

          private bool CheckPauseState()
          {
          foreach (PlayerIndex playerIndex in Enum.GetValues(typeof(PlayerIndex)))
          {
               var gamepad = GamePad.GetState(playerIndex);
               bool pauseState = false;

               if (!gamepad.IsConnected) 
                    continue;

               bool isCurrentlyPressed = gamepad.IsButtonDown(Buttons.Start);
               bool wasPreviouslyPressed = previousButtonStates.TryGetValue(playerIndex, out bool prevState) && prevState;
               if (isCurrentlyPressed && !wasPreviouslyPressed)
               {
                    pauseState = true;
               }

               previousButtonStates[playerIndex] = isCurrentlyPressed;

               return pauseState;
          }
          return false;
          }
     }

}

