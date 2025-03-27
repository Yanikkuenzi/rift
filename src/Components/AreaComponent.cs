using MonoGame.Extended.ECS;
using System.Numerics;

namespace Rift.Components
{
    public class AreaComponent
    {
        public World _world;
        public PhysicsSimulation _physicsSimulation;
        public Enums.Areas _area { get; private set; }
        public Vector3 _position_offest = new Vector3(0, 0, 0);
        public bool SpawnTriggered { get; set; } = true;


        public AreaComponent(Enums.Areas area, Vector3 position_offest, bool spawnTriggered = true)
        {
            _area = area;
            SpawnTriggered = spawnTriggered;
            _position_offest = position_offest;
        }

        public AreaComponent(Enums.Areas area, bool spawnTriggered = true)
        {
            _area = area;
            SpawnTriggered = spawnTriggered;
        }
    }
}