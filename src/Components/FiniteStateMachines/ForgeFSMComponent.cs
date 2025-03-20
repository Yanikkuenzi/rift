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
                .OnEntry(() => Console.WriteLine($"Forge {Forge}: Entered Cold state"));

            _stateMachine.Configure(ForgeState.Warm)
                .Permit(ForgeTrigger.NoCoal, ForgeState.Cold)
                .Permit(ForgeTrigger.StillHaveCoal, ForgeState.Warm)
                .Permit(ForgeTrigger.TakeItems, ForgeState.Crafting)
                .OnEntry(() => Console.WriteLine($"Forge {Forge}: Entered Warm state"));

            _stateMachine.Configure(ForgeState.Crafting)
                .Permit(ForgeTrigger.PutItem, ForgeState.Finished)
                .OnEntry(() => Console.WriteLine($"Forge {Forge}: Entered Crafting state"));

            _stateMachine.Configure(ForgeState.Finished)
                .Permit(ForgeTrigger.OutputFull, ForgeState.Full)
                .Permit(ForgeTrigger.OutputNotFull, ForgeState.Warm)
                .OnEntry(() => Console.WriteLine($"Forge {Forge}: Entered Finished state"));

            _stateMachine.Configure(ForgeState.Full)
                .Permit(ForgeTrigger.OutputNotFull, ForgeState.Warm)
                .OnEntry(() => Console.WriteLine($"Forge {Forge}: Entered Full state"));
        }

        public void UpdateState(InputState inputState, GameTime gameTime, bool IsCoalBufferEmpty, bool IsItemBufferFull, bool IsOutputBufferFull)
        {
            switch(CurrentState)
            {
                case ForgeState.Cold:
                    if (!IsCoalBufferEmpty)
                    {
                        _coalTimer = 0;
                        _tookCoal = true;
                        Fire(ForgeTrigger.TakeCoal);
                    }
                    break;

                case ForgeState.Warm:
                    _coalTimer += gameTime.ElapsedGameTime.TotalSeconds;

                    if (_coalTimer >= GameConfig.Forge.heatDuration)
                    {
                        if (IsCoalBufferEmpty) {
                            Fire(ForgeTrigger.NoCoal);
                        }
                        else
                        {
                            _coalTimer = 0;
                            _tookCoal = true;
                            Fire(ForgeTrigger.StillHaveCoal);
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