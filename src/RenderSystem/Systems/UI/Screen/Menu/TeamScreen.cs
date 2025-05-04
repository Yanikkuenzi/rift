using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
using Rift.Components;
using Rift.Enums;
using DefaultEcs;
//Leroy
using System;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Linq;
using Rift.UpdateSystem.Systems;


public class TeamScreen : IScreenBase{
        private Dictionary<PlayerIndex, GamePadState> previousGamepadStates = new();
    private KeyboardState previousKeyboardState;

    public TeamScreen() {
      
    }


    public override void Draw(GameTime gameTime)
    {
    
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.TeamChoice)
        {
            IsActive = true;

            
        }

        else{
            IsActive = false;
        }


        foreach (Players player in Enum.GetValues(typeof(Players)))
        {
            var playerIndex = (PlayerIndex)player;
            changeTeam(player);
            CharacterComponent character = PlayerServices.Singleton.GetCharacterComponent(player);
            if(player == Players.Player1){
            Logger.Leroy("TeamScreen").Information($"Player {player} is on team {character.Team}");}
            
            
        }
        
        UpdateInputStates();
    }

    private void UpdateInputStates()
{
    previousKeyboardState = Keyboard.GetState();

    foreach (PlayerIndex playerIndex in Enum.GetValues(typeof(PlayerIndex)))
    {
        previousGamepadStates[playerIndex] = GamePad.GetState(playerIndex);
    }
}


    private void changeTeam(Players player)
    {
        PlayerIndex playerIndex = (PlayerIndex)player;
        CharacterComponent character = PlayerServices.Singleton.GetCharacterComponent(player);
        Teams team = character.Team;

        if(CheckInputPressed(Keys.A, Buttons.LeftThumbstickLeft, playerIndex) || CheckInputPressed(Keys.Left, Buttons.DPadLeft, playerIndex))
        {
            Logger.Leroy("TeamScreen").Information("Left key pressed");
            switch (team)
            {
                case Teams.Unassigned:
                    character.Team = Teams.WaterTeam;
                    break;
                case Teams.FireTeam:
                    character.Team = Teams.Unassigned;
                    break;
                case Teams.WaterTeam:
                    break;
            }
        }
        else if(CheckInputPressed(Keys.D, Buttons.LeftThumbstickRight, playerIndex) || CheckInputPressed(Keys.Right, Buttons.DPadRight, playerIndex))
        {

        Logger.Leroy("TeamScreen").Information("Right key pressed");
           switch (team)
           {
               case Teams.Unassigned:
                   character.Team = Teams.FireTeam;
                   break;
               case Teams.FireTeam:
                   break;
               case Teams.WaterTeam:
                    character.Team = Teams.Unassigned;
                   break;
           }
        }   
    }

    private bool CheckInputPressed(Keys keyboardKey, Buttons gamepadButton, PlayerIndex player)
    {
    var currentKeyboardState = Keyboard.GetState();
    var currentGamepadState = GamePad.GetState(player);

    bool keyPressed = currentKeyboardState.IsKeyDown(keyboardKey) && !previousKeyboardState.IsKeyDown(keyboardKey);
    bool buttonPressed = false;

    if (currentGamepadState.IsConnected && previousGamepadStates.TryGetValue(player, out var prevState))
    {
        buttonPressed = currentGamepadState.IsButtonDown(gamepadButton) &&
                        !prevState.IsButtonDown(gamepadButton);
    }

    return keyPressed || buttonPressed;
    }   




    




}