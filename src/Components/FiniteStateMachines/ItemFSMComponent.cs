using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;
using Rift.UpdateSystem.Systems;
using SharpDX.Win32;
using SharpDX.XAPO.Fx;
using DefaultEcs;
using Rift.Enums;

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
    public enum ItemState { TimerRunning, TimerStopped, Destroyed, InForge, Paused };
    public enum ItemTrigger { StartTimer, StopTimer, DestroyItem, ForgeDestroy, UseItem, Pause, Unpause };
    public class ItemStateMachineComponent : StateMachineComponent<ItemState, ItemTrigger>
    {
        private double _itemTimer;

        bool locked = false;

        public bool lockedForge = false;


        // TODO: Maybe change logic of items, depends on forge implementation
        public ItemStateMachineComponent() : base(ItemState.Paused)
        {
            SetLastState(ItemState.TimerRunning);
            // all state transitions
            _stateMachine.Configure(ItemState.TimerRunning)
                .Permit(ItemTrigger.StopTimer, ItemState.TimerStopped) // on pickup
                .Permit(ItemTrigger.DestroyItem, ItemState.Destroyed) // on timer run out
                .Permit(ItemTrigger.UseItem, ItemState.InForge)// on forge interaction
                .Permit(ItemTrigger.Pause, ItemState.Paused);
            // .OnEntry(() => Logger.Yanik("Item").Information("Entered Timer Running State"));

            _stateMachine.Configure(ItemState.TimerStopped)
                .Permit(ItemTrigger.StartTimer, ItemState.TimerRunning) // on drop
                .Permit(ItemTrigger.DestroyItem, ItemState.Destroyed) // on bomb hit
                .Permit(ItemTrigger.UseItem, ItemState.InForge)
                .Permit(ItemTrigger.Pause, ItemState.Paused);
            // .OnEntry(() =>  Logger.Yanik("Item").Information("Entered Timer Stopped State"));

            _stateMachine.Configure(ItemState.Destroyed)
                .Permit(ItemTrigger.Pause, ItemState.Paused);
            // .OnEntry(() =>  Logger.Yanik("Item").Information("Entered Timer Destroyed State"));

            _stateMachine.Configure(ItemState.InForge)
                .Permit(ItemTrigger.ForgeDestroy, ItemState.Destroyed)
                .Permit(ItemTrigger.Pause, ItemState.Paused);
            // .OnEntry(() => Logger.Yanik("Item").Information("Entered InForge State"));
            _stateMachine.Configure(ItemState.Paused)
                .Permit(ItemTrigger.DestroyItem, ItemState.Destroyed)
                .Permit(ItemTrigger.UseItem, ItemState.InForge)
                .Permit(ItemTrigger.StartTimer, ItemState.TimerRunning) // on drop
                .Permit(ItemTrigger.StopTimer, ItemState.TimerStopped); // on pickup
                                                                        // .OnEntry(() => Logger.Yanik("Item").Information("Entered Paused State"));


        }

        public void Pause()
        {
            Fire(ItemTrigger.Pause);
        }

        public void UnPause()
        {
            switch (LastState)
            {
                case ItemState.Destroyed:
                    Fire(ItemTrigger.DestroyItem);
                    break;
                case ItemState.InForge:
                    Fire(ItemTrigger.UseItem);
                    break;
                case ItemState.TimerRunning:
                    Fire(ItemTrigger.StartTimer);
                    break;
                case ItemState.TimerStopped:
                    Fire(ItemTrigger.StopTimer);
                    break;
                case ItemState.Paused:
                    Fire(ItemTrigger.StartTimer); // bug alert: if the player is carrying an item
                                                  //            after the game was won 
                                                  //            and then we press play again the timer will restart
                                                  //            even though it shouldn't. Doesn't matter as restarting the game should happen
                    break;
                default:
                    throw new Exception($"{LastState} not handled for pausing");
            }
        }

        public void UpdateState(GameTime gameTime, ItemTypes itemType)
        {
            var duration = GameConfig.Item.DefaultItemDuration;
            switch (itemType)
            {
                case ItemTypes.Coal:
                    duration = GameConfig.Item.Coal.ItemDuration;
                    break;
                case ItemTypes.Iron:
                    duration = GameConfig.Item.Iron.ItemDuration;
                    break;
                case ItemTypes.CrystalWeak:
                    duration = GameConfig.Item.CrystalWeak.ItemDuration;
                    break;
                case ItemTypes.CrystalStrong:
                    duration = GameConfig.Item.CrystalStrong.ItemDuration;
                    break;
            }

            switch (CurrentState)
            {
                case ItemState.TimerRunning:
                    _itemTimer += gameTime.ElapsedGameTime.TotalSeconds;
                    // if (Math.Floor(_itemTimer) != Math.Floor(_itemTimer - gameTime.ElapsedGameTime.TotalSeconds))
                    // {
                    //    Logger.Yanik("Item").Information($"Timer {_itemTimer}");
                    // }
                    // TODO: Probably want to have different durations for different items
                    if (_itemTimer >= duration)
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
                case ItemState.Destroyed:
                    break;

                case ItemState.Paused:
                    break;
                default:
                    throw new Exception($"{CurrentState} is not handled");
            }
        }

        public void Update(PlayerStateMachineComponent playerStateMachineComponent, in Entity item)
        {
            bool isCarrying = playerStateMachineComponent.IsCarrying;
            if (lockedForge)
            {
                Fire(ItemTrigger.UseItem);
                playerStateMachineComponent.DropItem();
                //Logger.Samuel($"Check").Information($"Entered Item Update state");
            }
            else if (isCarrying)
            {
                Fire(ItemTrigger.StartTimer);
                playerStateMachineComponent.DropItem();
            }
            else
            {
                Fire(ItemTrigger.StopTimer);
                playerStateMachineComponent.PickupItem(item, false);
            }
        }
    }
}