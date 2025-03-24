using System.CodeDom;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components.FiniteStateMachines;
using Stateless;
public class ToggleItemTimerProcessingSystem : EntitySystem
{   

    private ComponentMapper<ItemStateMachineComponent> _itemStateMachineMapper;
    private ComponentMapper<ForgeStateMachineComponent> _forgeStateMachineMapper;

    public ToggleItemTimerProcessingSystem() 
    : base(Aspect.One(typeof(ItemStateMachineComponent), typeof(ForgeStateMachineComponent))){

    }
    
    public override void Initialize(IComponentMapperService mapperService)
    {
        _itemStateMachineMapper = mapperService.GetMapper<ItemStateMachineComponent>();
        _forgeStateMachineMapper = mapperService.GetMapper<ForgeStateMachineComponent>();
    }
    public void Pause(){
        foreach (var entity in ActiveEntities){
            if (_itemStateMachineMapper.Has(entity)){
                var itemStateMachine = _itemStateMachineMapper.Get(entity);
                itemStateMachine.Pause();
            }else if (_forgeStateMachineMapper.Has(entity)){
                var forgeStateMachine = _forgeStateMachineMapper.Get(entity);
                forgeStateMachine.Pause();
            }
            
        }
    }

    public void UnPause(){
        foreach (var entity in ActiveEntities){
            if (_itemStateMachineMapper.Has(entity)){
                var itemStateMachine = _itemStateMachineMapper.Get(entity);
                itemStateMachine.UnPause();
            }else if (_forgeStateMachineMapper.Has(entity)){
                var forgeStateMachine = _forgeStateMachineMapper.Get(entity);
                forgeStateMachine.Unpause();
            }
        }
    }

   
}