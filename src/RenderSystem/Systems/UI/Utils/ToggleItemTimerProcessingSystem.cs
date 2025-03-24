using System.CodeDom;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components.FiniteStateMachines;
using Stateless;
public class ToggleItemTimerProcessingSystem : EntitySystem
{   

    private ComponentMapper<ItemStateMachineComponent> _stateMachineMapper;

    public ToggleItemTimerProcessingSystem() : base(Aspect.All(typeof(ItemStateMachineComponent))){

    }
    
    public override void Initialize(IComponentMapperService mapperService)
    {
        _stateMachineMapper = mapperService.GetMapper<ItemStateMachineComponent>();

    }
    public void Pause(){
        foreach (var entity in ActiveEntities){
            var stateMachine = _stateMachineMapper.Get(entity);
            if (stateMachine.running){
                stateMachine.Fire(ItemTrigger.StopTimer);
            }
        }
    }

    public void UnPause(){
        foreach (var entity in ActiveEntities){
            var stateMachine = _stateMachineMapper.Get(entity);
            if (stateMachine.running){
                stateMachine.Fire(ItemTrigger.StartTimer);
            }
        }
    }

   
}