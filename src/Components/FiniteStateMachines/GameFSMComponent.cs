//Leroy
using System;
using Microsoft.Xna.Framework;
using Rift.Input;


namespace Rift.Components.FiniteStateMachines
{
     public enum GameState { Menu, Loading, Tutorial, Pausing, VictoryFire, VictoryWater, Playing }
     public enum GameTrigger { StartTutorial, LoadGame, StartGame, FireWins, WaterWins, QuitGame, RestartGame, Pause, Unpause}

     public class GameStateMachineComponent : StateMachineComponent<GameState, GameTrigger>
     {
          public GameStateMachineComponent() : base(GameState.Menu)
          {

               _stateMachine.Configure(GameState.Menu)
                    .Permit(GameTrigger.LoadGame, GameState.Loading)
                    .Permit(GameTrigger.StartTutorial, GameState.Tutorial)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered Menu State"));

               _stateMachine.Configure(GameState.Loading)
                    .Permit(GameTrigger.StartGame, GameState.Playing)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered Loading State"));

               _stateMachine.Configure(GameState.Tutorial)
                    .Permit(GameTrigger.LoadGame, GameState.Loading)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered Tutorial State"));

               _stateMachine.Configure(GameState.Playing)
                    .Permit(GameTrigger.WaterWins, GameState.VictoryWater)
                    .Permit(GameTrigger.FireWins, GameState.VictoryWater)
                    .Permit(GameTrigger.Pause, GameState.Pausing)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered Playing State"));

               _stateMachine.Configure(GameState.VictoryWater)
                    .Permit(GameTrigger.RestartGame, GameState.Loading)
                    .Permit(GameTrigger.QuitGame, GameState.Menu)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered VictoryWater State"));

               _stateMachine.Configure(GameState.VictoryFire)
                    .Permit(GameTrigger.RestartGame, GameState.Loading)
                    .Permit(GameTrigger.QuitGame, GameState.Menu)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered VictoryFire State"));

               _stateMachine.Configure(GameState.Pausing)
                    .Permit(GameTrigger.Unpause, GameState.Playing)
                    .Permit(GameTrigger.QuitGame, GameState.Menu)
                    .OnEntry(() => Logger.Leroy($"Game").Information("Entered Game Pausing State"));
          }

          public void UpdateState(InputState inputState, GameTime gameTime)
          {
               switch(CurrentState)
               {
                    case GameState.Menu:
                    // Todo: If Play Game is chosen -> Playing
                    // If Play Tutorial 
                    break;

                    case GameState.Loading:
                    break;

                    case GameState.Tutorial:
                    break;

                    case GameState.Playing:
                    // Todo: If pause button is pressed -> pausing
                    // If fire altar is full-> 
                    break;

                    case GameState.VictoryFire:
                    // Todo: If menu chosen -> menu
                    // If restart game chosen -> loading
                    break;

                    case GameState.VictoryWater:
                    // Todo: If menu chosen -> menu
                    // If restart game chosen -> loading
                    break;

                    case GameState.Pausing:
                    // Todo: pause button is pressed or unpause chosen -> playing
                    // If menu is chosen -> menu
                    break;
               }

          }
     }

}

