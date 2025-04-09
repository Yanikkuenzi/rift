// Samuel
using System.Collections.Generic;
using System.Linq;
using MonoGame.Extended.ECS;
using Rift.Components.FiniteStateMachines;

namespace Rift.Components
{
    public class ForgeComponent
    {
        public Enums.ForgeTypes ForgeType { get; private set; }

        // Item buffers
        private List<ItemComponent> _coalBuffer;
        private List<ItemStateMachineComponent> _coalBufferStates;
        private List<ItemComponent> _itemBuffer;
        private List<ItemStateMachineComponent> _itemBufferStates;
        private List<Entity> _outputBuffer;

        private const int bufferSize = 2;

        public ForgeComponent(Enums.ForgeTypes forgeType)
        {
            ForgeType = forgeType;
            _coalBuffer = new List<ItemComponent>();
            _coalBufferStates = new List<ItemStateMachineComponent>();
            _itemBuffer = new List<ItemComponent>();
            _itemBufferStates = new List<ItemStateMachineComponent>();
            _outputBuffer = new List<Entity>();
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

        private bool AddToBufferEntity(List<Entity> buffer, Entity item)
        {
            if (buffer.Count < bufferSize) {
                buffer.Add(item);
                return true;
            }
            
            return false;
        }

        private bool AddToBufferStates(List<ItemStateMachineComponent> bufferStates, ItemStateMachineComponent itemState)
        {
            if (bufferStates.Count < bufferSize) {
                bufferStates.Add(itemState);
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

        private Entity RemoveFromBufferEntity(List<Entity> buffer)
        {
            if (buffer.Count > 0) {
                var item = buffer[0];
                buffer.RemoveAt(0);
                return item;
            }
            return null;
        }

        private ItemStateMachineComponent RemoveFromBufferStates(List<ItemStateMachineComponent> bufferStates)
        {
            if (bufferStates.Count > 0) {
                var itemState = bufferStates[0];
                bufferStates.RemoveAt(0);
                return itemState;
            }
            return null;
        }

        private bool IsBufferEmpty(List<ItemComponent> buffer) 
        {
            return buffer.Count == 0;
        }

        private bool IsBufferEntityEmpty(List<Entity> buffer) 
        {
            return buffer.Count == 0;
        }

        // Not sure to use >= or ==
        private bool IsBufferFull(List<ItemComponent> buffer)
        {
            return buffer.Count >= bufferSize;
        }

        private bool IsBufferEntityFull(List<Entity> buffer)
        {
            return buffer.Count >= bufferSize;
        }

        public void emptyBuffers()
        {
            _coalBuffer.Clear();
            _coalBufferStates.Clear();
            _itemBuffer.Clear();
            _itemBufferStates.Clear();
            _outputBuffer.Clear();
        }

        // Public methods for buffer interaction
        public bool AddToCoalBuffer(ItemComponent item) => AddToBuffer(_coalBuffer, item);
        public bool AddToCoalBufferStates(ItemStateMachineComponent itemState) => AddToBufferStates(_coalBufferStates, itemState);
        public bool AddToItemBuffer(ItemComponent item) => AddToBuffer(_itemBuffer, item);
        public bool AddToItemBufferStates(ItemStateMachineComponent itemState) => AddToBufferStates(_itemBufferStates, itemState);
        public bool AddToOutputBuffer(Entity entity) => AddToBufferEntity(_outputBuffer, entity);

        public ItemComponent RemoveFromCoalBuffer() => RemoveFromBuffer(_coalBuffer);
        public ItemStateMachineComponent RemoveFromCoalBufferStates() => RemoveFromBufferStates(_coalBufferStates);
        public ItemComponent RemoveFromItemBuffer() => RemoveFromBuffer(_itemBuffer);
        public ItemStateMachineComponent RemoveFromItemBufferStates() => RemoveFromBufferStates(_itemBufferStates);
        public Entity RemoveFromOutputBuffer() => RemoveFromBufferEntity(_outputBuffer);

        public bool IsCoalBufferEmpty() => IsBufferEmpty(_coalBuffer);
        public bool IsItemBufferEmpty() => IsBufferEmpty(_itemBuffer);
        public bool IsOutputBufferEmpty() => IsBufferEntityEmpty(_outputBuffer);

        public bool IsCoalBufferFull() => IsBufferFull(_coalBuffer);
        public bool IsItemBufferFull() => IsBufferFull(_itemBuffer);
        public bool IsOutputBufferFull() => IsBufferEntityFull(_outputBuffer);


        public bool HasItemCombination(Enums.ItemTypes type1, Enums.ItemTypes type2)
        {
            if (_itemBuffer.Count != 2) return false;

            var types = _itemBuffer.Select(item => item.ItemType).ToList();
            return types.Contains(type1) && types.Contains(type2);
        }

        public bool HasItem(Enums.ItemTypes type)
        {
            if (IsItemBufferEmpty()) return false;

            var types = _itemBuffer.Select(item => item.ItemType).ToList();
            return types.Contains(type);
        }

        // TODO: remove, only for debugging
        public void SetItemBuffer(List<ItemComponent> buf) => _itemBuffer = buf;
    }
}