using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Input;
using Rift.Config;

namespace Rift.Components.FiniteStateMachines {
    public enum MusicState { MainMenue, Pause, Phase1, Phase2, Phase3, Phase4, Victory, EndGame }
    public enum MusicTrigger { StartGame, PauseGame, StartPhase1,  StartPhase2, StartPhase3,StartPhase4, WinGame, EndGame}

    public class MusicStateMachineComponent : StateMachineComponent<MusicState, MusicTrigger> {

        public MusicStateMachineComponent() : base(MusicState.MainMenue)
        {

        }


        public void UpdateState()
        {

        }

    }
}
