using Rift.Components.FiniteStateMachines;

public static class GameState {

    private static GameStateMachineComponent GameStateFSM;

    private static bool initialized = false;
    public static void Initialize(){
        initialized = true;
        GameStateFSM = new GameStateMachineComponent();
    }

    public static GameStateMachineComponent GetGameStateFSM(){
        if (!initialized) {
            Logger.Bruce("Game").Error("Game State not initialized yet");
            throw new System.Exception("Game State not initialized yet");
        }
        return GameStateFSM;
    }
}