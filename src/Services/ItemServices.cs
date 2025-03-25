using System;
using System.CodeDom;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components.FiniteStateMachines;
using Stateless;
public class ItemServices : EntitySystem
{   

    private static ItemServices _instance;

    public static ItemServices Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("PhysicsSimulation not Initialized");
            }
            return _instance;
        }
    }


    private ItemServices() 
    : base(Aspect.All(typeof(ItemStateMachineComponent))){

    }

    public static void Initialize(WorldBuilder worldBuilder){
        if (_instance != null){
            throw new InvalidOperationException("GameState Is already Initialized");
        }
        _instance = new ItemServices();
        worldBuilder.AddSystem(_instance);
    }

    private ComponentMapper<ItemStateMachineComponent> _itemStateMachineMapper;

    public override void Initialize(IComponentMapperService mapperService)
    {
        _itemStateMachineMapper = mapperService.GetMapper<ItemStateMachineComponent>();
    }


    public void Pause(){
        foreach (var entity in ActiveEntities){
            if (_itemStateMachineMapper.Has(entity)){
                var itemStateMachine = _itemStateMachineMapper.Get(entity);
                itemStateMachine.Pause();
            }
            
        }
    }

    public void UnPause(){
        foreach (var entity in ActiveEntities){
            if (_itemStateMachineMapper.Has(entity)){
                var itemStateMachine = _itemStateMachineMapper.Get(entity);
                itemStateMachine.UnPause();
            }
        }
    }

    public void DestroyAll(){
        foreach (var entity in ActiveEntities){
             if (_itemStateMachineMapper.Has(entity)){
                var itemStateMachine = _itemStateMachineMapper.Get(entity);
                itemStateMachine.Fire(ItemTrigger.DestroyItem);
            }
        }
    }

   
}