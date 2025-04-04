//Leroy
using System;
using Microsoft.Xna.Framework;
using Rift.Input;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Rift.Components.FiniteStateMachines
{
     public enum EGameState { Menu, Loading, Tutorial, Pausing, VictoryFire, VictoryWater, Playing, Final, ExitGame}
     public enum EGameTrigger { StartTutorial, LoadGame, StartGame, FireWins, WaterWins, LoadMenu, QuitGame, LoadFinal, Pause, Unpause}

     public class GameStateMachineComponent : StateMachineComponent<EGameState, EGameTrigger>
     {
          private Dictionary<PlayerIndex, bool> previousButtonStates = new();

          private KeyboardState previousKeyboardState;
          public GameStateMachineComponent() : base(EGameState.Menu)
          {

               _stateMachine.Configure(EGameState.Menu)
                    .Permit(EGameTrigger.LoadGame, EGameState.Loading)
                    .Permit(EGameTrigger.StartTutorial, EGameState.Tutorial)
                    .Permit(EGameTrigger.QuitGame, EGameState.ExitGame)
                    .OnEntry(() => {
                         Logger.Leroy("Game").Information("Entered Menu State");
                         GameState.Singleton.ResetGame();
                    });

               _stateMachine.Configure(EGameState.Loading)
                    .Permit(EGameTrigger.StartGame, EGameState.Playing)
                    .OnEntry(() => {
                         Logger.Leroy("Game").Information("Entered Loading State");
                         Fire(EGameTrigger.StartGame);});

               _stateMachine.Configure(EGameState.Tutorial)
                    .Permit(EGameTrigger.LoadGame, EGameState.Loading)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered Tutorial State"));

               _stateMachine.Configure(EGameState.Playing)
                    .Permit(EGameTrigger.WaterWins, EGameState.VictoryWater)
                    .Permit(EGameTrigger.FireWins, EGameState.VictoryFire)
                    .Permit(EGameTrigger.Pause, EGameState.Pausing)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered Playing State"));

               _stateMachine.Configure(EGameState.VictoryWater)
                    .Permit(EGameTrigger.LoadFinal, EGameState.Final)
                    .OnEntry(() => {
                         ItemServices.Singleton.DestroyAll();
                         Logger.Leroy("Game").Information("Entered VictoryWater State");
                    }
                         );

               _stateMachine.Configure(EGameState.VictoryFire)
                    .Permit(EGameTrigger.LoadFinal, EGameState.Final)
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
               
               _stateMachine.Configure(EGameState.Final)
                    .Permit(EGameTrigger.LoadGame, EGameState.Loading)
                    .Permit(EGameTrigger.LoadMenu, EGameState.Menu)
                    .Permit(EGameTrigger.QuitGame, EGameState.ExitGame)
                    .OnEntry(() => {
                         Logger.Leroy("Game").Information("Entered Final State");
                    });
               
               _stateMachine.Configure(EGameState.ExitGame)
                    .OnEntry(() => System.Environment.Exit(0));
          }

          public void UpdateState(GameTime gameTime)
          {
               switch(CurrentState)
               {
                    case EGameState.Menu:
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
                     if(CheckAButtonPressed()){
                         Fire(EGameTrigger.LoadFinal);
                    }
                    break;

                    case EGameState.VictoryWater:
                    if(CheckAButtonPressed()){
                         Fire(EGameTrigger.LoadFinal);
                    }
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

          var keyboardState = Keyboard.GetState();
          bool isPKeyPressed = keyboardState.IsKeyDown(Keys.P);
          bool wasPKeyPreviouslyPressed = previousKeyboardState.IsKeyDown(Keys.P);
          bool pauseState = false;

          if (isPKeyPressed && !wasPKeyPreviouslyPressed)
          {
               pauseState = true;
          }

          // Check gamepad input
          foreach (PlayerIndex playerIndex in Enum.GetValues(typeof(PlayerIndex)))
          {
               var gamepad = GamePad.GetState(playerIndex);

               if (!gamepad.IsConnected)
                    continue;

               bool isCurrentlyPressed = gamepad.IsButtonDown(Buttons.Start);
               bool wasPreviouslyPressed = previousButtonStates.TryGetValue(playerIndex, out bool prevState) && prevState;

               if (isCurrentlyPressed && !wasPreviouslyPressed)
               {
                    pauseState = true;
               }

               previousButtonStates[playerIndex] = isCurrentlyPressed;
          }

          // Update the keyboard state after checking
          previousKeyboardState = keyboardState;

          return pauseState;
          }


         private bool CheckAButtonPressed()
          {
          var keyboardState = Keyboard.GetState();
          bool isSpacePressed = keyboardState.IsKeyDown(Keys.Space);
          bool wasSpacePreviouslyPressed = previousKeyboardState.IsKeyDown(Keys.Space);
          bool aButtonPressed = false;

          if (isSpacePressed && !wasSpacePreviouslyPressed)
          {
               aButtonPressed = true;
          }

          // Check gamepad input
          foreach (PlayerIndex playerIndex in Enum.GetValues(typeof(PlayerIndex)))
          {
               var gamepad = GamePad.GetState(playerIndex);

               if (!gamepad.IsConnected)
                    continue;

               bool isCurrentlyPressed = gamepad.IsButtonDown(Buttons.A);
               bool wasPreviouslyPressed = previousButtonStates.TryGetValue(playerIndex, out bool prevState) && prevState;

               if (isCurrentlyPressed && !wasPreviouslyPressed)
               {
                    aButtonPressed = true;
               }

               previousButtonStates[playerIndex] = isCurrentlyPressed;
          }
          previousKeyboardState = keyboardState;

          return aButtonPressed;
          }

     }

}

