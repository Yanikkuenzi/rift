using MonoGame.Extended.ECS;

namespace Rift.Components
{
    public class AreaComponent
    {
        public World _world;
        public PhysicsSimulation _physicsSimulation;
        public Enums.Areas _area { get; private set; }
        public ItemComponent[] _items;

        public bool SpawnTriggered {get; set;} = true;

        public AreaComponent(Enums.Areas area, World world, PhysicsSimulation physicsSimulation)
        {
            _world = world;
            _physicsSimulation = physicsSimulation;
            _area = area;
            _items = []; // will be replaced by a item list
        }
        public AreaComponent(Enums.Areas area, World world, PhysicsSimulation physicsSimulation, bool spawnTriggered)
        {
            _world = world;
            _physicsSimulation = physicsSimulation;
            _area = area;
            _items = []; // will be replaced by a item list
            SpawnTriggered = spawnTriggered;
        }
    }
}