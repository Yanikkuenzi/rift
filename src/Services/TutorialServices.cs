using System;


public class TutorialService {

    private static TutorialService _instance;



    public static void Initialize(){
        if (_instance != null){
            throw new InvalidOperationException("TutorialState Is already Initialized");
        }
        _instance = new TutorialService();
    }

    public static TutorialService Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("PhysicsSimulation not Initialized");
            }
            return _instance;
        }
    }

    public static void InitializeMovement(){

    }

    public static void InitializeItemInteraction(){

    }

    public static void InitializeForgeInteraction(){

    }

    public static void InitializeCraftingInteraction(){

    }
    
    public static void InitializeBombsInteraction(){

    }

    public static void InitializeRiverBombsInteraction(){

    }

    public static void InitializeAltarInteraction(){

    }
    
}