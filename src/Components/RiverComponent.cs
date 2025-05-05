using BepuPhysics;
using Rift.Enums;

namespace Rift.Components
{

    public class RiverComponent
    {
        public StaticHandle PhysicsHandle { get; private set; }
        public Teams Team { get; private set; }


        public RiverComponent(StaticHandle physicsHandle, Teams team) {
            PhysicsHandle = physicsHandle;
            Team = team;
        }

    }
}