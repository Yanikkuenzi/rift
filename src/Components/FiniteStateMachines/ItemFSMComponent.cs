using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;
using Rift.UpdateSystem.Systems;
using SharpDX.Win32;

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

        bool locked = false;

        public bool running = true; 
        public bool lockedForge = false;
        
        // TODO: Maybe change logic of items, depends on forge implementation
        public ItemStateMachineComponent() : base(ItemState.TimerStopped)
        {
            // all state transitions
            _stateMachine.Configure(ItemState.TimerRunning)
                .Permit(ItemTrigger.StopTimer, ItemState.TimerStopped) // on pickup
                .Permit(ItemTrigger.DestroyItem, ItemState.Destroyed) // on timer run out
                .Permit(ItemTrigger.UseItem, ItemState.InForge) // on forge interaction
                .OnEntry(() => Logger.Yanik("Item").Information("Entered Timer Running State"));
               
            _stateMachine.Configure(ItemState.TimerStopped)
                .Permit(ItemTrigger.StartTimer, ItemState.TimerRunning) // on drop
                .Permit(ItemTrigger.DestroyItem, ItemState.Destroyed) // on bomb hit
                .Permit(ItemTrigger.UseItem, ItemState.InForge) // on forge interaction
                .OnEntry(() =>  Logger.Yanik("Item").Information("Entered Timer Stopped State"));
               
            _stateMachine.Configure(ItemState.Destroyed)
                .OnEntry(() =>  Logger.Yanik("Item").Information("Entered Timer Destroyed State"));
               
            _stateMachine.Configure(ItemState.InForge)
                .Permit(ItemTrigger.DestroyItem, ItemState.Destroyed) // on forginng complete
                .OnEntry(() => {
                     Logger.Yanik("Item").Information("Entered InForge State");
                });
        }
        
        public void UpdateState(GameTime gameTime)
        {
            switch (CurrentState)
            {
                case ItemState.TimerRunning:
                    _itemTimer += gameTime.ElapsedGameTime.TotalSeconds;
                    if (Math.Floor(_itemTimer) != Math.Floor(_itemTimer - gameTime.ElapsedGameTime.TotalSeconds))
                    {
                       Logger.Yanik("Item").Information($"Timer {_itemTimer}");
                    }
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

        public void Update(PlayerStateMachineComponent playerStateMachineComponent, int itemId){
            bool isCarrying = playerStateMachineComponent.IsCarrying;
            if (lockedForge) {
                Fire(ItemTrigger.UseItem);
                playerStateMachineComponent.DropItem();
                running = false;
            } else if (isCarrying){
                Fire(ItemTrigger.StartTimer);
                playerStateMachineComponent.DropItem();
                running = true;
            }else{
                Fire(ItemTrigger.StopTimer);
                running = false;
                playerStateMachineComponent.PickupItem(itemId, false);
            }
        }
    }
}