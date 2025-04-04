using System;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components.FiniteStateMachines;

public class AltarServices : EntitySystem
{   

    private static AltarServices _instance;

    public static AltarServices Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("PhysicsSimulation not Initialized");
            }
            return _instance;
        }
    }


    private AltarServices() 
    : base(Aspect.All(typeof(AltarStateMachineComponent))){

    }

    public static void Initialize(WorldBuilder worldBuilder){
        if (_instance != null){
            throw new InvalidOperationException("AltarService Is already Initialized");
        }
        _instance = new AltarServices();
        worldBuilder.AddSystem(_instance);
    }

    private ComponentMapper<AltarStateMachineComponent> _altarStateMachineMapper;

    public override void Initialize(IComponentMapperService mapperService)
    {
        _altarStateMachineMapper = mapperService.GetMapper<AltarStateMachineComponent>();
    }

     public void Reset(){
        foreach (var entity in ActiveEntities){
            if (_altarStateMachineMapper.Has(entity)){
                var altarStateMachine = _altarStateMachineMapper.Get(entity);
                //////////////////////////////////////trigger reset game + reset altar component
            }
            
        }
    }

}
