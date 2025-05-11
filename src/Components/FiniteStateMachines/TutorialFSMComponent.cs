using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using Rift.AudioSystem;
using Rift.Config;

namespace Rift.Components.FiniteStateMachines
{
    public enum TutorialState { Inactive, Loading, Intro, Movement, Item, Stations, Recipe, Crafting, Altar, Effect, Diamond, Bombs, Rock, Final, RestartMenu }
    public enum TutorialTrigger { Next, Previous, SetInactive}

    public class TutorialStateMachineComponent : StateMachineComponent<TutorialState, TutorialTrigger>
    {
        private Dictionary<PlayerIndex, bool> previousButtonStates = new();

        private KeyboardState previousKeyboardState;

        private double inputCooldownTimer = 0;
        private const double inputCooldownDuration = 5.0; // 2 seconds cooldown between state changes

        public TutorialStateMachineComponent(): base(TutorialState.Inactive){

            _stateMachine.Configure(TutorialState.Inactive)
                .Permit(TutorialTrigger.Next, TutorialState.Loading)
                .OnEntry(() => {
                    Logger.Leroy("Tutorial").Information("Entered Inactive State");
                    });

            _stateMachine.Configure(TutorialState.Loading)
                .Permit(TutorialTrigger.Next, TutorialState.Intro)
                .OnEntry(() => {
                    Logger.Leroy("Tutorial").Information("Entered Loading State");
                    MapServices.Singleton.BuildMap();
                    Fire(TutorialTrigger.Next);}
                );
            _stateMachine.Configure(TutorialState.Intro)
                .Permit(TutorialTrigger.Next, TutorialState.Movement)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {
                    Logger.Leroy("Tutorial").Information("Entered Intro State");
                });

            _stateMachine.Configure(TutorialState.Movement)
                .Permit(TutorialTrigger.Next, TutorialState.Item)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                 .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered Item State");
                    TutorialServices.InitializeItemInteraction();
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
                });

            _stateMachine.Configure(TutorialState.Item)
                .Permit(TutorialTrigger.Next, TutorialState.Stations)
                .Permit(TutorialTrigger.Previous, TutorialState.Movement)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered Item State");
                    TutorialServices.InitializeItemInteraction();
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
                });

            _stateMachine.Configure(TutorialState.Stations)
                .Permit(TutorialTrigger.Next, TutorialState.Recipe)
                .Permit(TutorialTrigger.Previous, TutorialState.Item)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered Stations State");
                    TutorialServices.InitializeForgeInteraction();
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
                });

            _stateMachine.Configure(TutorialState.Recipe)
                .Permit(TutorialTrigger.Next, TutorialState.Crafting)
                .Permit(TutorialTrigger.Previous, TutorialState.Stations)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered Recipe State");
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
                });

            _stateMachine.Configure(TutorialState.Crafting)
                .Permit(TutorialTrigger.Next, TutorialState.Altar)
                .Permit(TutorialTrigger.Previous, TutorialState.Recipe)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered Crafting State");
                    TutorialServices.InitializeCraftingInteraction();
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
                });

            _stateMachine.Configure(TutorialState.Altar)
                .Permit(TutorialTrigger.Next, TutorialState.Effect)
                .Permit(TutorialTrigger.Previous, TutorialState.Crafting)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered Altar State");
                    TutorialServices.InitializeAltarInteraction();
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
                });

            _stateMachine.Configure(TutorialState.Effect)
                .Permit(TutorialTrigger.Next, TutorialState.Diamond)
                .Permit(TutorialTrigger.Previous, TutorialState.Altar)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered Effect State");
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
                });

            _stateMachine.Configure(TutorialState.Diamond)
                .Permit(TutorialTrigger.Next, TutorialState.Bombs)
                .Permit(TutorialTrigger.Previous, TutorialState.Effect)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered Diamond State");
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
                });

            _stateMachine.Configure(TutorialState.Bombs)
                .Permit(TutorialTrigger.Next, TutorialState.Rock)
                .Permit(TutorialTrigger.Previous, TutorialState.Diamond)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered Bombs State");
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
                });
            _stateMachine.Configure(TutorialState.Rock)
                .Permit(TutorialTrigger.Next, TutorialState.Final)
                .Permit(TutorialTrigger.Previous, TutorialState.Bombs)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered Rock State");
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
                });

            _stateMachine.Configure(TutorialState.Final)
                .Permit(TutorialTrigger.Next, TutorialState.RestartMenu)
                .Permit(TutorialTrigger.Previous, TutorialState.Rock)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered Final State");
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
                });

            _stateMachine.Configure(TutorialState.RestartMenu)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {
                    Logger.Leroy("Tutorial").Information("Entered Restart State");
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.TutorialClick);
                });



        }

        public void UpdateState(GameTime gameTime)
        {
            inputCooldownTimer -= gameTime.ElapsedGameTime.TotalSeconds;
            if (inputCooldownTimer > 0)
                return;
            
               switch(CurrentState)
               {
                    case TutorialState.Inactive:
                    break;
                    case TutorialState.Loading:
                    case TutorialState.Intro:
                    case TutorialState.Movement:
                    case TutorialState.Item:
                    case TutorialState.Stations:
                    case TutorialState.Recipe:
                    case TutorialState.Crafting:
                    case TutorialState.Altar:
                    case TutorialState.Effect:
                    case TutorialState.Diamond:
                    case TutorialState.Bombs:
                    case TutorialState.Rock:
                    case TutorialState.Final:
                        if (CheckInputPressed(Keys.N, Buttons.Y))
                        {
                            Fire(TutorialTrigger.Next);
                            inputCooldownTimer = inputCooldownDuration; // reset cooldown
                        }
                        break;
                }
          }

        
        private bool CheckInputPressed(Keys keyboardKey, Buttons gamepadButton)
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