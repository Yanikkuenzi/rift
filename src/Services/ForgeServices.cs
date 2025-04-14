using System;
using System.CodeDom;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Stateless;
public class ForgeServices : EntitySystem
{   

    private static ForgeServices _instance;

    public static ForgeServices Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("PhysicsSimulation not Initialized");
            }
            return _instance;
        }
    }


    private ForgeServices() 
    : base(Aspect.All(typeof(ForgeStateMachineComponent))){

    }

    public static void Initialize(WorldBuilder worldBuilder){
        if (_instance != null){
            throw new InvalidOperationException("GameState Is already Initialized");
        }
        _instance = new ForgeServices();
        worldBuilder.AddSystem(_instance);
    }

    private ComponentMapper<ForgeStateMachineComponent> _forgeStateMachineMapper;
    private ComponentMapper<ForgeComponent> _forgeMapper;

    public override void Initialize(IComponentMapperService mapperService)
    {
        _forgeStateMachineMapper = mapperService.GetMapper<ForgeStateMachineComponent>();
        _forgeMapper = mapperService.GetMapper<ForgeComponent>();
    }


    public void Pause(){
        foreach (var entity in ActiveEntities){
            if (_forgeStateMachineMapper.Has(entity)){
                var forgeStateMachine = _forgeStateMachineMapper.Get(entity);
                forgeStateMachine.Pause();
            }
            
        }
    }

    public void UnPause(){
        foreach (var entity in ActiveEntities){
            if (_forgeStateMachineMapper.Has(entity)){
                var forgeStateMachine = _forgeStateMachineMapper.Get(entity);
                forgeStateMachine.Unpause();
            }
        }
    }

    // TODO: Not working yet, reset isnt called
    public void Reset() {
        foreach (var entity in ActiveEntities) {
            if (_forgeStateMachineMapper.Has(entity)) {
                var forgeComponent = _forgeMapper.Get(entity);
                forgeComponent.EmptyBuffers();
                var forgeStateMachine = _forgeStateMachineMapper.Get(entity);
                forgeStateMachine.Unpause();
                forgeStateMachine.Reset();
                Logger.Samuel($"Forge: ").Information("reset was applied");
            }
        }
    }
}