// Yanik

namespace Rift.Components
{
    public class ItemComponent
    {
        public Enums.ItemTypes ItemType { get; private set; }

        public ItemComponent(Enums.ItemTypes itemType)
        {
            ItemType = itemType;
        }
    }
}