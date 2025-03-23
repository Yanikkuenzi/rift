// Samuel

using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;
using System.Runtime.InteropServices;

namespace Rift.Components.FiniteStateMachines
{
    public enum ForgeState { Cold, Warm, Crafting, Finished, Full}
    public enum ForgeTrigger { TakeCoal, NoCoal, StillHaveCoal, TakeItems, PutItem, OutputFull, OutputNotFull}

    public class ForgeStateMachineComponent : StateMachineComponent<ForgeState, ForgeTrigger> 
    {   
        // Timer to check if forge still has fuel
        private double _coalTimer;

        private double _craftingTimer;

        // TODO: Timers still run at twice the speed of item timer

        // flag to check if coal was taken from buffer
        public bool _tookCoal;

        //public bool tookCoal => _tookCoal;

        // Forge reference
        public Enums.ForgeTypes Forge {get; private set;}

        public ForgeStateMachineComponent(Enums.ForgeTypes forge) : base(ForgeState.Cold)
        {
            Forge = forge;

            // State transitions
            _stateMachine.Configure(ForgeState.Cold)
                .Permit(ForgeTrigger.TakeCoal, ForgeState.Warm)
                .OnEntry(() => Logger.Samuel($"Forge: {Forge}").Information("Entered Cold State"));

            _stateMachine.Configure(ForgeState.Warm)
                .Permit(ForgeTrigger.NoCoal, ForgeState.Cold)
                .Permit(ForgeTrigger.TakeItems, ForgeState.Crafting)
                .OnEntry(() => Logger.Samuel($"Forge: {Forge}").Information("Entered Warm State"));

            _stateMachine.Configure(ForgeState.Crafting)
                .Permit(ForgeTrigger.PutItem, ForgeState.Finished)
                .OnEntry(() => Logger.Samuel($"Forge: {Forge}").Information("Entered Crafting State"));

            _stateMachine.Configure(ForgeState.Finished)
                .Permit(ForgeTrigger.OutputFull, ForgeState.Full)
                .Permit(ForgeTrigger.OutputNotFull, ForgeState.Warm)
                .OnEntry(() => Logger.Samuel($"Forge: {Forge}").Information("Entered Finished State"));

            _stateMachine.Configure(ForgeState.Full)
                .Permit(ForgeTrigger.OutputNotFull, ForgeState.Warm)
                .OnEntry(() => Logger.Samuel($"Forge: {Forge}").Information("Entered Full State"));
        }

        public void UpdateState(GameTime gameTime, bool IsCoalBufferEmpty, bool IsItemBufferFull, bool IsOutputBufferFull)
        {
            switch(CurrentState)
            {
                case ForgeState.Cold:
                    if (!IsCoalBufferEmpty)
                    {
                        Console.WriteLine($"Entered Cold if statement");
                        _coalTimer = 0;
                        _tookCoal = true;
                        Fire(ForgeTrigger.TakeCoal);
                    }
                    break;

                case ForgeState.Warm:
                    _coalTimer += gameTime.ElapsedGameTime.TotalSeconds;

                    if (Math.Floor(_coalTimer) != Math.Floor(_coalTimer - gameTime.ElapsedGameTime.TotalSeconds))
                    {
                        Console.WriteLine($"Forge {Forge} Coal: Timer {_coalTimer}");
                    }

                    if (_coalTimer >= GameConfig.Forge.heatDuration)
                    {
                        if (IsCoalBufferEmpty) {
                            Fire(ForgeTrigger.NoCoal);
                        }
                        else
                        {
                            _coalTimer = 0;
                            _tookCoal = true;
                        }
                    } 
                    else
                    {
                        if (IsItemBufferFull)
                        {
                            _craftingTimer = 0;
                            Fire(ForgeTrigger.TakeItems);
                        }
                    }
                    break;
                
                case ForgeState.Crafting:
                    _craftingTimer += gameTime.ElapsedGameTime.TotalSeconds;

                    if (Math.Floor(_craftingTimer) != Math.Floor(_craftingTimer - gameTime.ElapsedGameTime.TotalSeconds))
                    {
                        Console.WriteLine($"Forge {Forge} Crafting: Timer {_craftingTimer}");
                    }

                    if (_craftingTimer >= GameConfig.Forge.craftingDuration) 
                    {
                        Fire(ForgeTrigger.PutItem);
                    }
                    break;

                case ForgeState.Finished:
                    if (IsOutputBufferFull)
                    {
                        Fire(ForgeTrigger.OutputFull);
                    }
                    else 
                    {
                        Fire(ForgeTrigger.OutputNotFull);
                    }
                    break;

                case ForgeState.Full:
                    if (!IsOutputBufferFull)
                    {
                        Fire(ForgeTrigger.OutputNotFull);
                    }
                    break;   
            }
        }
    }
}