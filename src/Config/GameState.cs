using System;
using System.Windows.Forms;
using DefaultEcs;
using Rift.AudioSystem;
using Rift.Components.FiniteStateMachines;


public class GameState {

    private GameStateMachineComponent GameStateFSM;

    private TutorialStateMachineComponent TutorialFSM;

    private static GameState _instance;



    public static void Initialize(World world){
        if (_instance != null){
            throw new InvalidOperationException("GameState Is already Initialized");
        }
        _instance = new GameState(world);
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

    // private World _entityWorld;
    // private bool hasWorld = false;

    // public void SetWorld(World entityWorld) {
    //     hasWorld = true;
    //     _entityWorld = entityWorld;
    // }


    private void InitalizeInternal(){
    }

    private GameState(World world){
        GameStateFSM = new GameStateMachineComponent(world);
        TutorialFSM = new TutorialStateMachineComponent();
    }

    public static GameStateMachineComponent GetGameStateFSM(){
        return _instance.GameStateFSM;
    }


    public static TutorialStateMachineComponent GetTutorialStateFSM(){
        return _instance.TutorialFSM;
    }

    public void Pause(){
        ItemServices.Singleton.Pause();
        ForgeServices.Singleton.Pause();
    }
    public void Unpause(){
        ItemServices.Singleton.UnPause();
        ForgeServices.Singleton.UnPause();
    }

    public void ResetGame(){
        HUDDataCollector.Singleton.Reset();
        ItemServices.Singleton.DestroyAll();
        MapServices.Singleton.DestroyAll();
        _instance.TutorialFSM.Fire(TutorialTrigger.SetInactive);
    }

    public void DestroyMap(){
        ItemServices.Singleton.DestroyAll();
        MapServices.Singleton.DestroyAll();
    }

    // public Entity GetEntity(int entityId){
    //     if (!hasWorld){
    //         throw new Exception("A world has not been set");
    //     }
    //     return _entityWorld.GetEntity(entityId);
    // }

    
}