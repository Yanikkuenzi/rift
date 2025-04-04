using BepuPhysics;

namespace Rift.Components
{

    public class RiverComponent
    {
        public StaticHandle PhysicsHandle { get; private set; }
        public CollisionLayerMask TeamMask { get; private set; }


        public RiverComponent(StaticHandle physicsHandle, CollisionLayerMask teamMask) {
            PhysicsHandle = physicsHandle;
            TeamMask = teamMask;
        }

    }
}