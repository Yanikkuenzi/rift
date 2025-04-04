// Leroy
using System;
using Microsoft.Xna.Framework;
using Rift.Components;
using Rift.Config;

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
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered empty state"));
            
            _stateMachine.Configure(AltarState.Phase1)
                .Permit(AltarTrigger.Offer, AltarState.Phase2)
                .Permit(AltarTrigger.Debuff, AltarState.Empty)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Phase1 state"));

            _stateMachine.Configure(AltarState.Phase2)
                .Permit(AltarTrigger.Offer, AltarState.Phase3)
                .Permit(AltarTrigger.Debuff, AltarState.Phase1)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Phase2 state"));

            _stateMachine.Configure(AltarState.Phase3)
                .Permit(AltarTrigger.Offer, AltarState.Full)
                .Permit(AltarTrigger.Debuff, AltarState.Phase2)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Phase3 state"));

            _stateMachine.Configure(AltarState.Full)
                .Permit(AltarTrigger.Reset, AltarState.Empty)
                .Permit(AltarTrigger.Debuff, AltarState.Phase3)
                .OnEntry(() => Logger.Leroy("Altar").Information("Entered Phase4 state"));
        }

        public void UpdateState(AltarComponent altarComponent)
        {

            int ThresholdPhase1 = GameConfig.Altar.ThresholdPhase1;
            int ThresholdPhase2 = GameConfig.Altar.ThresholdPhase2;
            int ThresholdPhase3 = GameConfig.Altar.ThresholdPhase3;
            int ThresholdFull = GameConfig.Altar.ThresholdFull;

            int fireProgress = altarComponent.FireProgress;
            int waterProgress = altarComponent.WaterProgress;

            switch(CurrentState)
            {
                case AltarState.Empty:

                    if (fireProgress >= ThresholdPhase1 || waterProgress >= ThresholdPhase1)
                    {
                        Fire(AltarTrigger.Offer);
                    }
                break;

                case AltarState.Phase1:

                if (fireProgress >= ThresholdPhase2 || waterProgress >= ThresholdPhase2)
                    {
                        Fire(AltarTrigger.Offer);
                    }
               
                if (fireProgress < ThresholdPhase1 && waterProgress < ThresholdPhase1)
                    {
                        Fire(AltarTrigger.Debuff);
                    }
                break;

                case AltarState.Phase2:

                if (fireProgress >= ThresholdPhase3 || waterProgress >= ThresholdPhase3)
                    {
                        Fire(AltarTrigger.Offer);
                    }
                
                 if (fireProgress < ThresholdPhase2 && waterProgress < ThresholdPhase2)
                    {
                        Fire(AltarTrigger.Debuff);
                    }

                break;

                case AltarState.Phase3:

                if (fireProgress >= ThresholdFull || waterProgress >= ThresholdFull)
                    {
                        Fire(AltarTrigger.Offer);
                    }

                if (fireProgress < ThresholdPhase3 && waterProgress < ThresholdPhase3)
                    {
                        Fire(AltarTrigger.Debuff);
                    }
            
                break;


                case AltarState.Full:
                    altarComponent.FireProgress = 0;
                    altarComponent.WaterProgress = 0;
                    Fire(AltarTrigger.Reset);
                    
                    
                if (fireProgress >= ThresholdFull && fireProgress > waterProgress){
                    GameState.GetGameStateFSM().Fire(EGameTrigger.FireWins);
                }else if (waterProgress >= ThresholdFull && waterProgress > fireProgress){
                    GameState.GetGameStateFSM().Fire(EGameTrigger.WaterWins);
                }else{
                    throw new Exception("Was there a tie??");
                }
                   

                break;
            }
        }
     }
}

