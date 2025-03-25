using System;
using System.Windows.Forms;
using MonoGame.Extended.ECS;
using Rift.Components.FiniteStateMachines;

public class GameState {

    private GameStateMachineComponent GameStateFSM;

    private static GameState _instance;


    public static void Initialize(){
        if (_instance != null){
            throw new InvalidOperationException("GameState Is already Initialized");
        }
        _instance = new GameState();
        _instance.InitalizeInternal();
    }

     public static GameState Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("PhysicsSimulation not Initialized");
            }
            return _instance;
        }
    }

    private void InitalizeInternal(){
    }

    private GameState(){
        GameStateFSM = new GameStateMachineComponent();
    }

    public static GameStateMachineComponent GetGameStateFSM(){
        return _instance.GameStateFSM;
    }

    public void Pause(){
        ItemServices.Singleton.Pause();
        ForgeServices.Singleton.Pause();
    }
    public void Unpause(){
        ItemServices.Singleton.UnPause();
        ForgeServices.Singleton.UnPause();
    }

    
}