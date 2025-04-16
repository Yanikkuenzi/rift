using System;
using Microsoft.Xna.Framework;
using Rift.Input;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Rift.Components.FiniteStateMachines
{
    public enum TutorialState { Inactive, Loading, Movement, ItemInteraction, ForgeInteraction, CraftingInteraction, BombsInteraction, RiverBombsInteraction, AltarInteraction, Completed, RestartMenu }
    public enum TutorialTrigger { Next, Previous, SetInactive}

    public class TutorialStateMachineComponent : StateMachineComponent<TutorialState, TutorialTrigger>
    {
        private Dictionary<PlayerIndex, bool> previousButtonStates = new();

        private KeyboardState previousKeyboardState;

        public TutorialStateMachineComponent(): base(TutorialState.Inactive){

            _stateMachine.Configure(TutorialState.Inactive)
                .Permit(TutorialTrigger.Next, TutorialState.Loading)
                .OnEntry(() => {
                    Logger.Leroy("Tutorial").Information("Entered Inactive State");
                    });

            _stateMachine.Configure(TutorialState.Loading)
                .Permit(TutorialTrigger.Next, TutorialState.Movement)
                .OnEntry(() => {
                    Logger.Leroy("Tutorial").Information("Entered Loading State");
                    Fire(TutorialTrigger.Next);}
                );

            _stateMachine.Configure(TutorialState.Movement)
                .Permit(TutorialTrigger.Next, TutorialState.ItemInteraction)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered Movement State");
                    TutorialServices.InitializeMovement();
                
                });

            _stateMachine.Configure(TutorialState.ItemInteraction)
                .Permit(TutorialTrigger.Next, TutorialState.ForgeInteraction)
                .Permit(TutorialTrigger.Previous, TutorialState.Movement)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered ItemInteraction State");
                    TutorialServices.InitializeItemInteraction();
                });

            _stateMachine.Configure(TutorialState.ForgeInteraction)
                .Permit(TutorialTrigger.Next, TutorialState.CraftingInteraction)
                .Permit(TutorialTrigger.Previous, TutorialState.ItemInteraction)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered ForgeInteraction State");
                    TutorialServices.InitializeForgeInteraction();
                });

            _stateMachine.Configure(TutorialState.CraftingInteraction)
                .Permit(TutorialTrigger.Next, TutorialState.AltarInteraction)
                .Permit(TutorialTrigger.Previous, TutorialState.ForgeInteraction)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered CraftingInteraction State");
                    TutorialServices.InitializeCraftingInteraction();
                });

                _stateMachine.Configure(TutorialState.AltarInteraction)
                .Permit(TutorialTrigger.Next, TutorialState.BombsInteraction)
                .Permit(TutorialTrigger.Previous, TutorialState.CraftingInteraction)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered AltarInteraction State");
                    TutorialServices.InitializeAltarInteraction();
                });

            _stateMachine.Configure(TutorialState.BombsInteraction)
                .Permit(TutorialTrigger.Next, TutorialState.RiverBombsInteraction)
                .Permit(TutorialTrigger.Previous, TutorialState.AltarInteraction)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered BombsInteraction State");
                    TutorialServices.InitializeBombsInteraction();
                });

            _stateMachine.Configure(TutorialState.RiverBombsInteraction)
                .Permit(TutorialTrigger.Next, TutorialState.Completed)
                .Permit(TutorialTrigger.Previous, TutorialState.BombsInteraction)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => {Logger.Leroy("Tutorial").Information("Entered RiverBombsInteraction State");
                    TutorialServices.InitializeRiverBombsInteraction();
                });

        
            _stateMachine.Configure(TutorialState.Completed)
                .Permit(TutorialTrigger.Next, TutorialState.RestartMenu)
                 .Permit(TutorialTrigger.Previous, TutorialState.RiverBombsInteraction)
                .OnEntry(() => Logger.Leroy("Tutorial").Information("Entered Completed State"));

            _stateMachine.Configure(TutorialState.RestartMenu)
                .Permit(TutorialTrigger.SetInactive, TutorialState.Inactive)
                .OnEntry(() => Logger.Leroy("Tutorial").Information("Entered Restart State"));



        }

        public void UpdateState(GameTime gameTime)
          {
               switch(CurrentState)
               {
                    case TutorialState.Inactive:
                    if (CheckInputPressed(Keys.N, Buttons.Y))
                    {
                         Fire(TutorialTrigger.Next);
                    
                    }
                    break;

                    case TutorialState.Loading:
                    if (CheckInputPressed(Keys.N, Buttons.Y))
                    {
                         Fire(TutorialTrigger.Next);
                    
                    }
                    break;

                    case TutorialState.Movement:
                    if (CheckInputPressed(Keys.N, Buttons.Y))
                    {
                         Fire(TutorialTrigger.Next);
                    
                    }
                    break;

                    case TutorialState.ItemInteraction:
                    if (CheckInputPressed(Keys.N, Buttons.Y))
                    {
                         Fire(TutorialTrigger.Next);
                    
                    }
                    break;

                    case TutorialState.ForgeInteraction:
                    if (CheckInputPressed(Keys.N, Buttons.Y))
                    {
                         Fire(TutorialTrigger.Next);
                    
                    }
                    break;

                    case TutorialState.CraftingInteraction:
                    if (CheckInputPressed(Keys.N, Buttons.Y))
                    {
                         Fire(TutorialTrigger.Next);
                    
                    }
                    break;

                    case TutorialState.AltarInteraction:
                    if (CheckInputPressed(Keys.N, Buttons.Y))
                    {
                         Fire(TutorialTrigger.Next);
                    
                    }
                    break;

                    case TutorialState.BombsInteraction:
                    if (CheckInputPressed(Keys.N, Buttons.Y))
                    {
                         Fire(TutorialTrigger.Next);
                    
                    }
                    break;

                    case TutorialState.RiverBombsInteraction:
                    if (CheckInputPressed(Keys.N, Buttons.Y))
                    {
                         Fire(TutorialTrigger.Next);
                    
                    }
                    break;

                    case TutorialState.Completed:
                    if (CheckInputPressed(Keys.N, Buttons.Y))
                    {
                         Fire(TutorialTrigger.Next);
                    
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