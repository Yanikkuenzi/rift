
// This is i cheaky class for the Demo, find a better way to gather the data
// of things we want to display
using System;

public class HUDDataCollector{

    private static HUDDataCollector _instance = new HUDDataCollector();

    public int FireProgress = 0;
    public int WaterProgress = 0;

    public int BombsCraftedWaterTeam = 0;

    public int BombsCraftedFireTeam = 0; 

    public int SmallOrbFireTeam = 0;

    public int SmallOrbWaterTeam = 0;

    public int LargeOrbFireTeam = 0;

    public int LargeOrbWaterTeam = 0;

     public static HUDDataCollector Singleton{
            get{
                if (_instance == null){
                    throw new System.Exception("GBuffer not Initialized");
                }
                return _instance;
            }
        }

        private HUDDataCollector(){
        }

        public void UpdateFireProgress(int amount) {
            WaterProgress += amount;;
        }

        public void UpdateWaterProgress(int amount) {
            WaterProgress += amount;
        }

        public void TrackBombsCrafted(Rift.Enums.Teams team){

        }

        public void TrackSmallOrbs(Rift.Enums.Teams team){
            if(team == Rift.Enums.Teams.FireTeam){
                SmallOrbFireTeam++;
            }
            else{
                SmallOrbWaterTeam++;
            }
        }

        public void TrackLargeOrbs(Rift.Enums.Teams team){
            if(team == Rift.Enums.Teams.FireTeam){
                LargeOrbFireTeam++;
            }
            else{
                LargeOrbWaterTeam++;
            }
        }

        public void Reset(){
        
        FireProgress = 0;
        WaterProgress = 0;
        
        BombsCraftedWaterTeam = 0;
        BombsCraftedFireTeam = 0; 
        
        SmallOrbFireTeam = 0;
        SmallOrbWaterTeam = 0;
        
        LargeOrbFireTeam = 0;
        LargeOrbWaterTeam = 0;

        }


        

       
}