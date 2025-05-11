
// This is i cheaky class for the Demo, find a better way to gather the data
// of things we want to display
using System;
using DefaultEcs;
using Rift.Components;
using Rift.UpdateSystem.Systems;
using Rift.Enums;
using Rift.Config;
using System.Collections.Generic;
using System.Numerics;
using Rift.Enums;



public class PlayerStats {
    public string Name;
    public int BombsThrown;
    public int BombsHit;
    public int SmallOrbs;
    public int LargeOrbs;
    public int SmallEffects;
    public int LargeEffects;
    public int DiamondEffects;
    public int Stunned; 
    public PlayerStats(string name) {
        Name = name;
        BombsThrown = 0;
        BombsHit = 0;
        Stunned = 0;
        SmallOrbs = 0;
        LargeOrbs = 0;
        SmallEffects = 0;
        LargeEffects = 0;
    }

  
}


public class HUDDataCollector{

    private static HUDDataCollector _instance = new HUDDataCollector();

    public int FireProgress = 0;
    public int WaterProgress = 0;

    public List<Vector2> ActiveEffectsWater = new List<Vector2>();
    public List<Vector2> ActiveEffectsFire = new List<Vector2>();

    public PlayerStats[] PlayerStatsArray = new PlayerStats[4];

     public static HUDDataCollector Singleton{
            get{
                if (_instance == null){
                    _instance = new HUDDataCollector();
                }
                return _instance;
            }
        }

         private HUDDataCollector() {
        for (int i = 0; i < PlayerStatsArray.Length; i++) {
            PlayerStatsArray[i] = new PlayerStats($"Player {i + 1}");
        }
    }

       
        private PlayerStats findPlayerStats(CharacterComponent characterComponent){
            switch (characterComponent.Name){
                case "Player1":
                    return PlayerStatsArray[0];
                case "Player2":
                    return PlayerStatsArray[1];
                case "Player3":
                    return PlayerStatsArray[2];
                case "Player4":
                    return PlayerStatsArray[3];
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        public void UpdateFireProgress(int amount) {
        FireProgress += amount;
        }

        public void UpdateWaterProgress(int amount) {
            WaterProgress += amount;
        }

        public void TrackSmallOrbs(CharacterComponent characterComponent){
            PlayerStats playerStats = findPlayerStats(characterComponent);
            playerStats.SmallOrbs += GameConfig.Crystal.WeakPoints;
        }

        public void TrackLargeOrbs(CharacterComponent characterComponent){
            PlayerStats playerStats = findPlayerStats(characterComponent);
            playerStats.LargeOrbs += GameConfig.Crystal.StrongPoints;
        }
        public void TrackStunned(CharacterComponent characterComponent){
            PlayerStats playerStats = findPlayerStats(characterComponent);
            playerStats.Stunned++;
        }
        public void TrackBombsThrown(CharacterComponent characterComponent){
            PlayerStats playerStats = findPlayerStats(characterComponent);
            playerStats.BombsThrown++;
        }

        public void TrackBombsHit(CharacterComponent characterComponent){
            PlayerStats playerStats = findPlayerStats(characterComponent);
            playerStats.BombsHit++;
        }

        public void TrackEffects(CharacterComponent characterComponent, ItemTypes itemType){
            switch(itemType) {
                case ItemTypes.OrbSmall:
                    TrackSmallEffects(characterComponent);
                    break;
                case ItemTypes.OrbLarge:
                    TrackLargeEffects(characterComponent);
                    break;
                case ItemTypes.Diamond:
                    TrackDiamondEffects(characterComponent);
                    break;
            }
        }
        
        private void TrackDiamondEffects(CharacterComponent characterComponent) {
            PlayerStats playerStats = findPlayerStats(characterComponent);
            playerStats.DiamondEffects++;
        }
        public void TrackSmallEffects(CharacterComponent characterComponent){
            PlayerStats playerStats = findPlayerStats(characterComponent);
            playerStats.SmallEffects++;
        }

        public void TrackLargeEffects(CharacterComponent characterComponent){
            PlayerStats playerStats = findPlayerStats(characterComponent);
            playerStats.LargeEffects++;
        }

        public void Reset(){
        FireProgress = 0;
        WaterProgress = 0;

        foreach (var playerStats in PlayerStatsArray) {
            playerStats.BombsThrown = 0;
            playerStats.BombsHit = 0;
            playerStats.Stunned = 0;
            playerStats.SmallOrbs = 0;
            playerStats.LargeOrbs = 0;
            playerStats.SmallEffects = 0;
            playerStats.LargeEffects = 0;
    }
}

       
}