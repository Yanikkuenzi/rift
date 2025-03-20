// Samuel
using System.Collections.Generic;
using System.Linq;

namespace Rift.Components
{
    public class ForgeComponent
    {
        public Enums.ForgeTypes ForgeType { get; private set; }

        // Item buffers
        private List<ItemComponent> _coalBuffer;
        private List<ItemComponent> _itemBuffer;
        private List<ItemComponent> _outputBuffer;

        private const int bufferSize = 2;

        public ForgeComponent(Enums.ForgeTypes forgeType)
        {
            ForgeType = forgeType;
            _coalBuffer = new List<ItemComponent>();
            _itemBuffer = new List<ItemComponent>();
            _outputBuffer = new List<ItemComponent>();
        }

        // Add item to buffer is not full yet
        private bool AddToBuffer(List<ItemComponent> buffer, ItemComponent item)
        {
            if (buffer.Count < bufferSize) {
                buffer.Add(item);
                return true;
            }
            
            return false;
        }

        // remove item, return null if list empty
        private ItemComponent RemoveFromBuffer(List<ItemComponent> buffer)
        {
            if (buffer.Count > 0) {
                var item = buffer[0];
                buffer.RemoveAt(0);
                return item;
            }
            return null;
        }

        private bool IsBufferEmpty(List<ItemComponent> buffer) 
        {
            return buffer.Count == 0;
        }

        // Not sure to use >= or ==
        private bool IsBufferFull(List<ItemComponent> buffer)
        {
            return buffer.Count >= bufferSize;
        }

        // Public methods for buffer interaction
        public bool AddToCoalBuffer(ItemComponent item) => AddToBuffer(_coalBuffer, item);
        public bool AddToItemBuffer(ItemComponent item) => AddToBuffer(_itemBuffer, item);
        public bool AddToOutputBuffer(ItemComponent item) => AddToBuffer(_outputBuffer, item);

        public ItemComponent RemoveFromCoalBuffer() => RemoveFromBuffer(_coalBuffer);
        public ItemComponent RemoveFromItemBuffer() => RemoveFromBuffer(_itemBuffer);
        public ItemComponent RemoveFromOutputBuffer() => RemoveFromBuffer(_outputBuffer);

        public bool IsCoalBufferEmpty() => IsBufferEmpty(_coalBuffer);
        public bool IsItemBufferEmpty() => IsBufferEmpty(_itemBuffer);
        public bool IsOutputBufferEmpty() => IsBufferEmpty(_outputBuffer);

        public bool IsCoalBufferFull() => IsBufferFull(_coalBuffer);
        public bool IsItemBufferFull() => IsBufferFull(_itemBuffer);
        public bool IsOutputBufferFull() => IsBufferFull(_outputBuffer);


        public bool HasItemCombination(Enums.ItemTypes type1, Enums.ItemTypes type2)
        {
            if (_itemBuffer.Count != 2) return false;

            var types = _itemBuffer.Select(item => item.ItemType).ToList();
            return types.Contains(type1) && types.Contains(type2);
        }
    }
}