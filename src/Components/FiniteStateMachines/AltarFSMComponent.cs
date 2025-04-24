// Leroy
using System;
using Microsoft.Xna.Framework;
using Rift.Components;
using Rift.Config;

namespace Rift.Components.FiniteStateMachines
{
     public enum AltarState { Empty, Phase1Water, Phase1Fire, Phase2Water, Phase2Fire, Phase3Water, Phase3Fire, Phase4Water, Phase4Fire, Full}
     public enum AltarTrigger { OfferFire, OfferWater, DebuffWater, DebuffFire, Reset}

     public class AltarStateMachineComponent : StateMachineComponent<AltarState, AltarTrigger>
     {

       


        public AltarStateMachineComponent() : base(AltarState.Empty)
        {
            _stateMachine.Configure(AltarState.Empty)
                .Permit(AltarTrigger.OfferWater, AltarState.Phase1Water)
                .Permit(AltarTrigger.OfferFire, AltarState.Phase1Fire)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered empty state"));
            
            _stateMachine.Configure(AltarState.Phase1Water)
                .Permit(AltarTrigger.OfferWater, AltarState.Phase2Water)
                .Permit(AltarTrigger.OfferFire, AltarState.Phase2Fire)
                .Permit(AltarTrigger.DebuffWater, AltarState.Empty)
                .Permit(AltarTrigger.DebuffFire, AltarState.Empty)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Phase1 Water state"));

            _stateMachine.Configure(AltarState.Phase1Fire)
                .Permit(AltarTrigger.OfferWater, AltarState.Phase2Water)
                .Permit(AltarTrigger.OfferFire, AltarState.Phase2Fire)
                .Permit(AltarTrigger.DebuffWater, AltarState.Empty)
                .Permit(AltarTrigger.DebuffFire, AltarState.Empty)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Phase1 Fire state"));

            _stateMachine.Configure(AltarState.Phase2Water)
                .Permit(AltarTrigger.OfferWater, AltarState.Phase3Water)
                .Permit(AltarTrigger.OfferFire, AltarState.Phase3Fire)
                .Permit(AltarTrigger.DebuffWater, AltarState.Phase1Water)
                .Permit(AltarTrigger.DebuffFire, AltarState.Phase1Fire)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Phase2 Water state"));

                _stateMachine.Configure(AltarState.Phase2Fire)
                .Permit(AltarTrigger.OfferWater, AltarState.Phase3Water)
                .Permit(AltarTrigger.OfferFire, AltarState.Phase3Fire)
                .Permit(AltarTrigger.DebuffWater, AltarState.Phase1Water)
                .Permit(AltarTrigger.DebuffFire, AltarState.Phase1Fire)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Phase2 Fire state"));

            _stateMachine.Configure(AltarState.Phase3Water)
                .Permit(AltarTrigger.OfferWater, AltarState.Phase4Water)
                .Permit(AltarTrigger.OfferFire, AltarState.Phase4Fire)
                .Permit(AltarTrigger.DebuffWater, AltarState.Phase2Water)
                .Permit(AltarTrigger.DebuffFire, AltarState.Phase2Fire)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Phase3 Water state"));

                _stateMachine.Configure(AltarState.Phase3Fire)
                .Permit(AltarTrigger.OfferWater, AltarState.Phase4Water)
                .Permit(AltarTrigger.OfferFire, AltarState.Phase4Fire)
                .Permit(AltarTrigger.DebuffWater, AltarState.Phase2Water)
                .Permit(AltarTrigger.DebuffFire, AltarState.Phase2Fire)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Phase3 Fire state"));

             _stateMachine.Configure(AltarState.Phase4Water)
                .Permit(AltarTrigger.OfferWater, AltarState.Full)
                .Permit(AltarTrigger.OfferFire, AltarState.Full)
                .Permit(AltarTrigger.DebuffWater, AltarState.Phase3Water)
                .Permit(AltarTrigger.DebuffFire, AltarState.Phase3Fire)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Phase4 Water state"));

                _stateMachine.Configure(AltarState.Phase4Fire)
                .Permit(AltarTrigger.OfferWater, AltarState.Full)
                .Permit(AltarTrigger.OfferFire, AltarState.Full)
                .Permit(AltarTrigger.DebuffWater, AltarState.Phase3Water)
                .Permit(AltarTrigger.DebuffFire, AltarState.Phase3Fire)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Phase4 Fire state"));

            _stateMachine.Configure(AltarState.Full)
                .Permit(AltarTrigger.Reset, AltarState.Empty)
                .Permit(AltarTrigger.DebuffWater, AltarState.Phase4Water)
                .Permit(AltarTrigger.DebuffFire, AltarState.Phase4Fire)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Full state"));
        }

        public void UpdateState(AltarComponent altarComponent)
{   
    int ThresholdPhase1 = GameConfig.Altar.ThresholdPhase1;
    int ThresholdPhase2 = GameConfig.Altar.ThresholdPhase2;
    int ThresholdPhase3 = GameConfig.Altar.ThresholdPhase3;
    int ThresholdPhase4 = GameConfig.Altar.ThresholdPhase4;
    int ThresholdFull = GameConfig.Altar.ThresholdFull;

    int fireProgress = altarComponent.FireProgress;
    int waterProgress = altarComponent.WaterProgress;

    var offerTrigger = GetOfferTrigger(fireProgress, waterProgress);
    var debuffTrigger = GetDebuffTrigger(fireProgress, waterProgress);

    switch (CurrentState)
    {
        case AltarState.Empty:
            if (fireProgress > ThresholdPhase1 || waterProgress > ThresholdPhase1)
            {
                Fire(offerTrigger);
            }
            break;

        case AltarState.Phase1Fire:
        case AltarState.Phase1Water:
            if (fireProgress >= ThresholdPhase2 || waterProgress >= ThresholdPhase2)
            {
                Fire(offerTrigger);
                
            }
            if (fireProgress < ThresholdPhase1 && waterProgress < ThresholdPhase1)
            {
                Fire(debuffTrigger);
            }
            break;

        case AltarState.Phase2Fire:
        case AltarState.Phase2Water:
            if (fireProgress >= ThresholdPhase3 || waterProgress >= ThresholdPhase3)
            {
                Fire(offerTrigger);
            }
            if (fireProgress < ThresholdPhase2 && waterProgress < ThresholdPhase2)
            {
                Fire(debuffTrigger);
            }
            break;

        case AltarState.Phase3Fire:
        case AltarState.Phase3Water:
            if (fireProgress >= ThresholdPhase4 || waterProgress >= ThresholdPhase4)
            {
                Fire(offerTrigger);
            }
            if (fireProgress < ThresholdPhase3 && waterProgress < ThresholdPhase3)
            {
                Fire(debuffTrigger);
            }
            break;

        case AltarState.Phase4Fire:
        case AltarState.Phase4Water:
            if (fireProgress >= ThresholdFull || waterProgress >= ThresholdFull)
            {
                Fire(offerTrigger);
            }
            if (fireProgress < ThresholdPhase3 && waterProgress < ThresholdPhase3)
            {
                Fire(debuffTrigger);
            }
            break;
    }
}



        // Returns trigger based on which Progress is higher
        private AltarTrigger GetOfferTrigger(int fire, int water)
        {
            return fire >= water ? AltarTrigger.OfferFire : AltarTrigger.OfferWater;
        }

        private AltarTrigger GetDebuffTrigger(int fire, int water)
        {
            return fire >= water ? AltarTrigger.DebuffFire : AltarTrigger.DebuffWater;
        }
    }
}

