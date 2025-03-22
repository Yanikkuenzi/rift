using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;

namespace Rift.Components.FiniteStateMachines
{
    // TimerRunning inidcates that the item vanishes after a certain time,
    // this happens when the item is spawned or a player dropps it.
    // TimerStopped indicates that the item does not vanish which happens
    // when a player picked it up or the item rests on the table next to the forge.
    // Destroyed is entered when the item timer runs out or a player is hit by a 
    // bomb while carrying the item.
    // InForge indicates that the item was placed in the forge but there is 
    // either no coal, i.e, the forge is not running, or that the second 
    // item has not been put into the forge yet.
    public enum ItemState { TimerRunning, TimerStopped, Destroyed, InForge };
    public enum ItemTrigger { StartTimer, StopTimer, DestroyItem, UseItem };
   
    public class ItemStateMachineComponent : StateMachineComponent<ItemState, ItemTrigger>
    {
        private double _itemTimer;
        
        // TODO: Maybe change logic of items, depends on forge implementation
        public ItemStateMachineComponent() : base(ItemState.TimerRunning)
        {
            // all state transitions
            _stateMachine.Configure(ItemState.TimerRunning)
                .Permit(ItemTrigger.StopTimer, ItemState.TimerStopped) // on pickup
                .Permit(ItemTrigger.DestroyItem, ItemState.Destroyed) // on timer run out
                .OnEntry(() => Console.WriteLine($"Item: Entered TimerRunning state"));
               
            _stateMachine.Configure(ItemState.TimerStopped)
                .Permit(ItemTrigger.StartTimer, ItemState.TimerRunning) // on drop
                .Permit(ItemTrigger.DestroyItem, ItemState.Destroyed) // on bomb hit
                .Permit(ItemTrigger.UseItem, ItemState.InForge) // on forge interaction
                .OnEntry(() => Console.WriteLine($"Item: Entered TimerStopped state"));
               
            _stateMachine.Configure(ItemState.Destroyed)
                .OnEntry(() => Console.WriteLine($"Item: Entered Destroyed state"));
               
            _stateMachine.Configure(ItemState.InForge)
                .Permit(ItemTrigger.DestroyItem, ItemState.Destroyed) // on forginng complete
                .OnEntry(() => {
                    Console.WriteLine($"Item: Entered InForge state");
                });
        }
        
        // How does collision detection work here?
        // One straight-forward way to implement item pickup
        // is to loop over all players and their corresponding input state
        // and check if the player is in the same position as the item and
        // if the player presses the interact button.

        // public void UpdateState(InputState[] inputStates, TransformComponenet[] transforms,  GameTime gameTime)
        public void UpdateState(GameTime gameTime)
        {
            switch (CurrentState)
            {
                case ItemState.TimerRunning:
                    _itemTimer += gameTime.ElapsedGameTime.TotalSeconds;
                    // TODO: Probably want to have different durations for different items
                    if (_itemTimer >= GameConfig.Item.ItemDuration)
                    {
                        _itemTimer = 0;
                        Fire(ItemTrigger.DestroyItem);
                    }
                    break;
                   
                case ItemState.TimerStopped:
                    // TODO: Transition to ItemState.TimerRunning when player drops item,
                    // ItemState.Destroyed when player is hit by bomb and ItemState.InForge
                    // when player puts the item into the forge.
                    break;
                    
                case ItemState.InForge:
                    // What about this?
                    break;
            }
        }
    }
}