using System;

public class DataCollector {
    private static DataCollector _instance = new DataCollector();
    public int fireProgress = 0;
    public int waterProgress = 0;


    public static void Initialize(){
        if (_instance != null){
            throw new InvalidOperationException("Datacollector Is already Initialized");
        }
        _instance = new DataCollector();
        
    }

     public static DataCollector Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("DataCollector not Initialized");
            }
            return _instance;
        }
    }

     


    


}