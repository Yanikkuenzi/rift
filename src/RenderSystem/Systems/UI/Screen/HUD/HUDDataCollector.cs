
// This is i cheaky class for the Demo, find a better way to gather the data
// of things we want to display
using System;

public class HUDDataCollector{

    private static HUDDataCollector _instance = new HUDDataCollector();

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

        public int FireTeam = 0;
        public int WaterTeam = 0;

       
}