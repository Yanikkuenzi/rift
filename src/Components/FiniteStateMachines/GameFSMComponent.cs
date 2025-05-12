//Leroy
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using Rift.Enums;
using DefaultEcs;
using Rift.UpdateSystem.Systems;
using Rift.AudioSystem;
using Rift.Config;
using Rift.RenderSystem.Utils;


namespace Rift.Components.FiniteStateMachines
{
     public enum EGameState { Menu, Story, TeamChoice, TeamChoiceTut, CharacterChoice, Loading, Tutorial, Pausing, Settings, VictoryFire, VictoryWater, Playing, Stats, Final, ExitGame }
     public enum EGameTrigger { StartTutorial, LoadStory, LoadGame, StartGame, FireWins, WaterWins, LoadMenu, QuitGame, LoadFinal, Pause, Unpause, LoadSettings, QuitSettings, UnpauseTutorial }

     public class GameStateMachineComponent : StateMachineComponent<EGameState, EGameTrigger>
     {
          private World _world;
          private Dictionary<PlayerIndex, bool> previousButtonStates = new();

          private KeyboardState previousKeyboardState;

          public EGameState previousState;

          public AltarState waterAltarState = AltarState.Empty;
          public AltarState fireAltarState = AltarState.Empty;

          private bool onceEntry = false;
          public GameStateMachineComponent(World world) : base(EGameState.Menu)
          {
               _world = world;

               _stateMachine.Configure(EGameState.Menu)
                    .Permit(EGameTrigger.LoadGame, EGameState.TeamChoice)
                    .Permit(EGameTrigger.StartTutorial, EGameState.TeamChoiceTut)
                    .Permit(EGameTrigger.LoadSettings, EGameState.Settings)
                    .Permit(EGameTrigger.QuitGame, EGameState.ExitGame)
                    .Permit(EGameTrigger.LoadFinal, EGameState.Stats)
                    .Permit(EGameTrigger.LoadStory, EGameState.Story)
                    .OnEntry(() =>
                    {
                         Logger.Leroy("Game").Information("Entered Menu State");
                         GameState.Singleton.ResetGame();
                    })
                    .OnExit(() =>
                    {
                         previousState = CurrentState;
                    });
               _stateMachine.Configure(EGameState.Story)
                    .Permit(EGameTrigger.LoadMenu, EGameState.Menu)
                    .OnEntry(() =>
                    {
                         Logger.Leroy("Game").Information("Entered Story State");

                    });


               _stateMachine.Configure(EGameState.TeamChoice)
                    .Permit(EGameTrigger.StartGame, EGameState.CharacterChoice)
                    .OnEntry(() =>
                    {
                         Logger.Leroy("Game").Information("Entered TeamChoice State");
                    });

               _stateMachine.Configure(EGameState.TeamChoiceTut)
                    .Permit(EGameTrigger.StartTutorial, EGameState.Tutorial)
                    .OnEntry(() =>
                    {
                         Logger.Leroy("Game").Information("Entered TeamChoiceTut State");
                    });


               _stateMachine.Configure(EGameState.CharacterChoice)
                    .Permit(EGameTrigger.StartGame, EGameState.Loading)
                    .OnEntry(() =>
                    {
                         Logger.Leroy("Game").Information("Entered Character State");
                         FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardClick);
                         Fire(EGameTrigger.StartGame);
                    });


               _stateMachine.Configure(EGameState.Loading)
                    .Permit(EGameTrigger.StartGame, EGameState.Playing)
                    .OnEntry(() =>
                    {
                         Logger.Leroy("Game").Information("Entered Loading State");
                         Fire(EGameTrigger.StartGame);
                         MapServices.Singleton.BuildMap();
                    });

               _stateMachine.Configure(EGameState.Tutorial)
                    .Permit(EGameTrigger.LoadGame, EGameState.Loading)
                    .Permit(EGameTrigger.LoadMenu, EGameState.Menu)
                    .Permit(EGameTrigger.Pause, EGameState.Pausing)
                    .Permit(EGameTrigger.QuitGame, EGameState.ExitGame)
                    .OnEntry(() =>
                    {
                         Logger.Leroy("Game").Information("Entered Tutorial State");
                    })
                    .OnExit(() =>
                    {
                         previousState = CurrentState;
                    });

               _stateMachine.Configure(EGameState.Playing)
                    .Permit(EGameTrigger.WaterWins, EGameState.VictoryWater)
                    .Permit(EGameTrigger.FireWins, EGameState.VictoryFire)
                    .Permit(EGameTrigger.Pause, EGameState.Pausing)
                    .OnEntry(() => Logger.Leroy("Game").Information("Entered Playing State"))
                    .OnExit(() =>
                    {
                         foreach (Entity playerEntity in _world.GetEntities()
                      .With<PlayerStateMachineComponent>().AsEnumerable())
                         {
                              playerEntity.Get<VibrationStateMachineComponent>().Fire(VibrationTrigger.Stop);
                         }
                         previousState = CurrentState;
                    });

               _stateMachine.Configure(EGameState.VictoryWater)
                    .Permit(EGameTrigger.LoadFinal, EGameState.Stats)
                    .OnEntry(() =>
                    {
                         ItemServices.Singleton.DestroyAll();
                         Logger.Leroy("Game").Information("Entered VictoryWater State");
                    });

               _stateMachine.Configure(EGameState.VictoryFire)
                    .Permit(EGameTrigger.LoadFinal, EGameState.Stats)
                    .Permit(EGameTrigger.LoadMenu, EGameState.Menu)
                    .OnEntry(() =>
                    {
                         ItemServices.Singleton.DestroyAll();
                         Logger.Leroy("Game").Information("Entered VictoryFire State");
                    });

               _stateMachine.Configure(EGameState.Pausing)
                    .Permit(EGameTrigger.Unpause, EGameState.Playing)
                    .Permit(EGameTrigger.UnpauseTutorial, EGameState.Tutorial)
                    .Permit(EGameTrigger.LoadMenu, EGameState.Menu)
                    .Permit(EGameTrigger.LoadSettings, EGameState.Settings)
                    .Permit(EGameTrigger.QuitGame, EGameState.ExitGame)
                    .OnEntry(() => Logger.Leroy($"Game").Information("Entered Game Pausing State"))
                    .OnExit(() =>
                    {
                         previousState = CurrentState;
                    });

               _stateMachine.Configure(EGameState.Final)
                    .Permit(EGameTrigger.LoadGame, EGameState.TeamChoice)
                    .Permit(EGameTrigger.LoadMenu, EGameState.Menu)
                    .Permit(EGameTrigger.QuitGame, EGameState.ExitGame)
                    .OnEntry(() =>
                    {
                         Logger.Leroy("Game").Information("Entered Final State");
                    });

               _stateMachine.Configure(EGameState.Stats)
                    .Permit(EGameTrigger.LoadFinal, EGameState.Final)
                    .OnEntry(() =>
                    {
                         Logger.Leroy("Game").Information("Entered Stats State");
                         GameState.Singleton.DestroyMap();
                    });

               _stateMachine.Configure(EGameState.ExitGame)
                    .OnEntry(() => System.Environment.Exit(0));

               _stateMachine.Configure(EGameState.Settings)
                    .Permit(EGameTrigger.QuitSettings, EGameState.Pausing)
                    .Permit(EGameTrigger.LoadMenu, EGameState.Menu)
                    .OnEntry(() =>
                    {
                         Logger.Leroy("Game").Information("Entered Settings State");
                    });
          }

          public void UpdateState(GameTime gameTime)
          {
               switch (CurrentState)
               {
                    case EGameState.Menu:
                         if (!onceEntry)
                         {
                              onceEntry = true;
                              Logger.Leroy("Game").Information("Entered Menu State");
                              //DX11Params.Singleton.ToggleFullScreen();
                         }

                         break;

                    case EGameState.Loading:
                         break;

                    case EGameState.Story:
                         if (CheckInputPressedAllPlayers(Keys.Space, Buttons.Start)
                         || CheckInputPressedAllPlayers(Keys.Escape, Buttons.B)
                         || CheckInputPressedAllPlayers(Keys.Escape, Buttons.Y)
                         || CheckInputPressedAllPlayers(Keys.Escape, Buttons.X))
                         {
                              Fire(EGameTrigger.LoadMenu);

                         }
                         break;

                    case EGameState.TeamChoice:
                         if (CheckInputPressedAllPlayers(Keys.Space, Buttons.Start) && PlayerServices.Singleton.CanStartGame())
                         {
                              Fire(EGameTrigger.StartGame);
                         }

                         break;

                    case EGameState.TeamChoiceTut:
                         if (CheckInputPressedAllPlayers(Keys.Space, Buttons.Start) && PlayerServices.Singleton.CanStartGame())
                         {
                              Fire(EGameTrigger.StartTutorial);
                              GameState.GetTutorialStateFSM().Fire(TutorialTrigger.Next);
                         }

                         break;

                    case EGameState.CharacterChoice:
                         break;



                    case EGameState.Tutorial:

                         if (CheckInputPressedAllPlayers(Keys.P, Buttons.Start))
                         {
                              Fire(EGameTrigger.Pause);
                              GameState.Singleton.Pause();
                              Logger.Leroy("Game").Information("Paused Game");
                         }
                         break;

                    case EGameState.Playing:

                         if (CheckInputPressedAllPlayers(Keys.P, Buttons.Start))
                         {
                              Fire(EGameTrigger.Pause);
                              GameState.Singleton.Pause();
                              Logger.Leroy("Game").Information("Paused Game");
                         }
                         break;

                    case EGameState.VictoryFire:
                         if (CheckInputPressedAllPlayers(Keys.P, Buttons.Start))
                         {
                              Fire(EGameTrigger.LoadFinal);
                         }
                         break;

                    case EGameState.VictoryWater:
                         if (CheckInputPressedAllPlayers(Keys.P, Buttons.Start))
                         {
                              Fire(EGameTrigger.LoadFinal);
                         }
                         break;

                    case EGameState.Pausing:

                         if (CheckInputPressedAllPlayers(Keys.P, Buttons.Start))
                         {
                              if (previousState == EGameState.Playing)
                                   Fire(EGameTrigger.Unpause);
                              else
                                   Fire(EGameTrigger.UnpauseTutorial);
                              GameState.Singleton.Unpause();
                         }
                         break;

                    case EGameState.Settings:

                         if (CheckInputPressedAllPlayers(Keys.Escape, Buttons.B))
                         {
                              if (previousState == EGameState.Menu)
                                   Fire(EGameTrigger.LoadMenu);
                              else
                                   Fire(EGameTrigger.QuitSettings);

                              Logger.Leroy("Game").Information("Quit Settings Menu");
                         }
                         break;

                    case EGameState.Stats:
                         if (CheckInputPressedAllPlayers(Keys.P, Buttons.Start))
                         {
                              Fire(EGameTrigger.LoadFinal);
                         }
                         break;



               }

          }



          private bool CheckInputPressedAllPlayers(Keys keyboardKey, Buttons gamepadButton)
          {
               var keyboardState = Keyboard.GetState();
               bool isKeyPressed = keyboardState.IsKeyDown(keyboardKey);
               bool wasKeyPreviouslyPressed = previousKeyboardState.IsKeyDown(keyboardKey);
               bool inputPressed = false;

               if (isKeyPressed && !wasKeyPreviouslyPressed)
               {
                    inputPressed = true;
               }

               foreach (PlayerIndex playerIndex in Enum.GetValues(typeof(PlayerIndex)))
               {
                    var gamepad = GamePad.GetState(playerIndex);

                    if (!gamepad.IsConnected)
                         continue;

                    bool isCurrentlyPressed = gamepad.IsButtonDown(gamepadButton);
                    bool wasPreviouslyPressed = previousButtonStates.TryGetValue(playerIndex, out bool prevState) && prevState;

                    if (isCurrentlyPressed && !wasPreviouslyPressed)
                    {
                         inputPressed = true;
                    }

                    previousButtonStates[playerIndex] = isCurrentlyPressed;
               }

               previousKeyboardState = keyboardState;

               return inputPressed;
          }







     }

}

