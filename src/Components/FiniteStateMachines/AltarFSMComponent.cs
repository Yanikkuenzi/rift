// Leroy
using System;


namespace Rift.Components.FiniteStateMachines
{
     public enum AltarState { Empty, Phase1, Phase2, Phase3, Full}
     public enum AltarTrigger { Offer, Debuff, Reset}

     public class AltarStateMachineComponent : StateMachineComponent<AltarState, AltarTrigger>
     {
        public AltarStateMachineComponent() : base(AltarState.Empty)
        {
            _stateMachine.Configure(AltarState.Empty)
                .Permit(AltarTrigger.Offer, AltarState.Phase1)
                .OnEntry(() => Console.WriteLine(" Entered AltarEmpty state"));
            
            _stateMachine.Configure(AltarState.Phase1)
                .Permit(AltarTrigger.Offer, AltarState.Phase2)
                .Permit(AltarTrigger.Debuff, AltarState.Empty)
                .OnEntry(() => Console.WriteLine(" Entered AltarPhase1 state"));

            _stateMachine.Configure(AltarState.Phase2)
                .Permit(AltarTrigger.Offer, AltarState.Phase3)
                .Permit(AltarTrigger.Debuff, AltarState.Phase1)
                .OnEntry(() => Console.WriteLine(" Entered AltarPhase2 state"));

            _stateMachine.Configure(AltarState.Phase3)
                .Permit(AltarTrigger.Offer, AltarState.Full)
                .Permit(AltarTrigger.Debuff, AltarState.Phase2)
                .OnEntry(() => Console.WriteLine(" Entered AltarPhase3 state"));

            _stateMachine.Configure(AltarState.Full)
                .Permit(AltarTrigger.Reset, AltarState.Empty)
                .Permit(AltarTrigger.Debuff, AltarState.Phase3)
                .OnEntry(() => Console.WriteLine(" Entered AltarFull state"));
        }
     }
}

