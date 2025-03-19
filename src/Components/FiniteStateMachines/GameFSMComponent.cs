//Leroy
using System;


namespace Rift.Components.FiniteStateMachines
{
     public enum GameState { Menu, Loading, Tutorial, Pausing, Victory, Playing }
     public enum GameTrigger { StartTutorial, LoadGame, StartGame, FinishGame, QuitGame, RestartGame, Pause, Unpause}

     public class GameStateMachineComponent : StateMachineComponent<GameState, GameTrigger>
     {
          public GameStateMachineComponent() : base(GameState.Menu)
          {

               _stateMachine.Configure(GameState.Menu)
                    .Permit(GameTrigger.LoadGame, GameState.Loading)
                    .Permit(GameTrigger.StartTutorial, GameState.Tutorial)
                    .OnEntry(() => Console.WriteLine(" Entered GameMenu state"));

               _stateMachine.Configure(GameState.Loading)
                    .Permit(GameTrigger.StartGame, GameState.Playing)
                    .OnEntry(() => Console.WriteLine(" Entered GameLoading state"));

               _stateMachine.Configure(GameState.Tutorial)
                    .Permit(GameTrigger.LoadGame, GameState.Loading)
                    .OnEntry(() => Console.WriteLine(" Entered GameTutorial state"));

               _stateMachine.Configure(GameState.Playing)
                    .Permit(GameTrigger.FinishGame, GameState.Victory)
                    .Permit(GameTrigger.Pause, GameState.Pausing)
                    .OnEntry(() => Console.WriteLine(" Entered GamePlaying state"));

               _stateMachine.Configure(GameState.Victory)
                    .Permit(GameTrigger.RestartGame, GameState.Loading)
                    .Permit(GameTrigger.QuitGame, GameState.Menu)
                    .OnEntry(() => Console.WriteLine(" Entered GameVictory state"));

               _stateMachine.Configure(GameState.Pausing)
                    .Permit(GameTrigger.Unpause, GameState.Playing)
                    .Permit(GameTrigger.QuitGame, GameState.Menu)
                    .OnEntry(() => Console.WriteLine(" Entered GamePausing state"));
          }
     }

}

