using System;
using DefaultEcs;
using Rift.Components;
using Rift.UpdateSystem.Systems;
using Rift.Enums;
using System.Collections.Generic;



namespace Rift.UpdateSystem.Systems{


public class PlayerServices {

    private static PlayerServices _instance;

    private static CharacterComponent characterComponent1;
    private static CharacterComponent characterComponent2;
    private static CharacterComponent characterComponent3; 

    private static CharacterComponent characterComponent4;



    public static void Initialize(){
        if (_instance != null){
            throw new InvalidOperationException("TutorialState Is already Initialized");
        }
        _instance = new PlayerServices();
    }

    public static PlayerServices Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("PhysicsSimulation not Initialized");
            }
            return _instance;
        }
    }
  

  
    private PlayerServices()
    {
        
        characterComponent1 = new CharacterComponent(Enums.Players.Player1, Enums.Teams.WaterTeam, "Player1", 1);
        characterComponent2 = new CharacterComponent(Enums.Players.Player2, Enums.Teams.FireTeam, "Player2", 1);
        characterComponent3 = new CharacterComponent(Enums.Players.Player3, Enums.Teams.Unassigned, "Player3", 1);
        characterComponent4 = new CharacterComponent(Enums.Players.Player4, Enums.Teams.Unassigned, "Player4", 1);
    
    }

    public CharacterComponent GetCharacterComponent(Players player)
    {
        switch (player)
        {
            case Enums.Players.Player1:
                return characterComponent1;
            case Enums.Players.Player2:
                return characterComponent2;
            case Enums.Players.Player3:
                return characterComponent3;
            case Enums.Players.Player4:
                return characterComponent4;
            default:
                throw new ArgumentOutOfRangeException(nameof(player), player, null);
        }
    }

    public List<CharacterComponent> GetCharactersInTeam(Teams team)
    {
        List<CharacterComponent> teamMembers = new List<CharacterComponent>();

        if (characterComponent1.Team == team) teamMembers.Add(characterComponent1);
        if (characterComponent2.Team == team) teamMembers.Add(characterComponent2);
        if (characterComponent3.Team == team) teamMembers.Add(characterComponent3);
        if (characterComponent4.Team == team) teamMembers.Add(characterComponent4);

        return teamMembers;
    }

    public bool CanStartGame()
    {
        int water = 0, fire = 0, unassigned = 0;

        foreach (var player in Enum.GetValues(typeof(Players)))
        {
            var character = GetCharacterComponent((Players)player);

            switch (character.Team)
            {
                case Teams.WaterTeam: water++; break;
                case Teams.FireTeam: fire++; break;
                case Teams.Unassigned: unassigned++; break;
            }
        }

        return (water == 2 && fire == 2) || (water == 1 && fire == 1 && unassigned == 2);
    }

    public void ResetAllCharacters()
    {
        characterComponent1 = new CharacterComponent(Enums.Players.Player1, Enums.Teams.WaterTeam, "Player1", 1);
        characterComponent2 = new CharacterComponent(Enums.Players.Player2, Enums.Teams.FireTeam, "Player2", 1); 
        characterComponent3 = new CharacterComponent(Enums.Players.Player3, Enums.Teams.Unassigned, "Player3", 1);
        characterComponent4 = new CharacterComponent(Enums.Players.Player4, Enums.Teams.Unassigned, "Player4", 1);
    }





    

    
    
}
}
