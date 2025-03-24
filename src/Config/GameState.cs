using System;
using System.Windows.Forms;
using MonoGame.Extended.ECS;
using Rift.Components.FiniteStateMachines;

public class GameState {

    private GameStateMachineComponent GameStateFSM;

    private static GameState _instance;
    private static ToggleItemTimerProcessingSystem  _toggleInstance;


    public static void Initialize(WorldBuilder worldBuilder){
        if (_instance != null){
            throw new InvalidOperationException("GameState Is already Initialized");
        }
        _instance = new GameState();
        _toggleInstance = new ToggleItemTimerProcessingSystem();
        worldBuilder.AddSystem(_toggleInstance);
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

    public static void Pause(){
        _toggleInstance.Pause();
    }
    public static void Unpause(){
        _toggleInstance.UnPause();
    }

    
}