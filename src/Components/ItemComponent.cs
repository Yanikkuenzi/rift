// Yanik

namespace Rift.Components
{
    class ItemComponent
    {
        public Enums.ItemTypes ItemType { get; private set; }

        public ItemComponent(Enums.ItemTypes itemType, string name, int value)
        {
            ItemType = itemType;
        }
    }
}