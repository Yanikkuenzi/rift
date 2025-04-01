//Leroy
using System;
using Microsoft.Xna.Framework;
using Rift.Input;


namespace Rift.Components.FiniteStateMachines
{
     public enum EGameState { Menu, Loading, Tutorial, Pausing, VictoryFire, VictoryWater, Playing, ExitGame }
     public enum EGameTrigger { StartTutorial, LoadGame, StartGame, FireWins, WaterWins, LoadMenu, QuitGame, RestartGame, Pause, Unpause}

     public class GameStateMachineComponent : StateMachineComponent<EGameState, EGameTrigger>
     {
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
                    .OnEntry(() => Logger.Leroy($"Game").Information("Entered Game Pausing State"));
               
               _stateMachine.Configure(EGameState.ExitGame)
                    .OnEntry(() => System.Environment.Exit(0));
          }

          public void UpdateState(InputState inputState, GameTime gameTime)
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
                    // Todo: If pause button is pressed -> pausing
                    // If fire altar is full-> 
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
                    // Todo: pause button is pressed or unpause chosen -> playing
                    // If menu is chosen -> menu
                    break;

               

               }

          }
     }

}

