// Yanik

namespace Rift.Components
{
    public class ItemComponent
    {
        public Enums.ItemTypes ItemType { get; private set; }

        public PhysicsSimulation _physicsSimulation;

        public ItemComponent(Enums.ItemTypes itemType)
        {
            ItemType = itemType;
        }

        public ItemComponent(Enums.ItemTypes itemType, PhysicsSimulation physicsSimulation)
        {
            _physicsSimulation = physicsSimulation;

            ItemType = itemType;
        }
    }
}