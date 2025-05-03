using System.Collections.Generic;
using System.Linq;
using DefaultEcs;
using Rift.Components.FiniteStateMachines;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Rift.Enums;

namespace Rift.Components
{
    // Generic buffer class
    public class Buffer<T>
    {
        private readonly List<T> _items;
        private readonly int _capacity;

        public Buffer(int capacity)
        {
            _capacity = capacity;
            _items = new List<T>();
        }

        public bool Add(T item)
        {
            if (_items.Count >= _capacity) return false;
            _items.Add(item);
            return true;
        }

        public T Remove()
        {
            if (_items.Count == 0) return default;
            var item = _items[0];
            _items.RemoveAt(0);
            return item;
        }

        // Helper functions
        public bool IsEmpty() => _items.Count == 0;
        public bool IsFull() => _items.Count >= _capacity;
        public void Clear() => _items.Clear();
        public int Count => _items.Count;
        public List<T> Items => _items;

        public List<T> ToList() => new List<T>(_items);
    }

    public class ForgeComponent
    {
        public Enums.ForgeTypes ForgeType { get; private set; }

        private const int bufferSize = 2;

        private readonly Buffer<ItemComponent> _coalBuffer;
        private readonly Buffer<ItemStateMachineComponent> _coalBufferStates;
        private readonly Buffer<ItemComponent> _itemBuffer;
        private readonly Buffer<ItemStateMachineComponent> _itemBufferStates;
        private readonly Buffer<Entity> _outputBuffer;
        public Vector3 deposit1 {get; set;}
        public Vector3 deposit2 {get;set;}
        public Entity ParticleSystem;
        public Teams Team;
        

        public ForgeComponent(Enums.ForgeTypes forgeType, Teams team)
        {
            ForgeType = forgeType;
            _coalBuffer = new Buffer<ItemComponent>(bufferSize);
            _coalBufferStates = new Buffer<ItemStateMachineComponent>(bufferSize);
            _itemBuffer = new Buffer<ItemComponent>(bufferSize);
            _itemBufferStates = new Buffer<ItemStateMachineComponent>(bufferSize);
            _outputBuffer = new Buffer<Entity>(bufferSize);
            deposit1 = Vector3.Zero;
            deposit2 = Vector3.Zero;
            Team = team;
        }

        // Public accessors for buffer interactions
        public bool AddToCoalBuffer(ItemComponent item) => _coalBuffer.Add(item);
        public bool AddToCoalBufferStates(ItemStateMachineComponent state) => _coalBufferStates.Add(state);
        public bool AddToItemBuffer(ItemComponent item) => _itemBuffer.Add(item);
        public bool AddToItemBufferStates(ItemStateMachineComponent state) => _itemBufferStates.Add(state);
        public bool AddToOutputBuffer(Entity entity) => _outputBuffer.Add(entity);

        public ItemComponent RemoveFromCoalBuffer() => _coalBuffer.Remove();
        public ItemStateMachineComponent RemoveFromCoalBufferStates() => _coalBufferStates.Remove();
        public ItemComponent RemoveFromItemBuffer() => _itemBuffer.Remove();
        public ItemStateMachineComponent RemoveFromItemBufferStates() => _itemBufferStates.Remove();
        public Entity? RemoveFromOutputBuffer() => _outputBuffer.Remove();

        public bool IsCoalBufferEmpty() => _coalBuffer.IsEmpty();
        public bool IsItemBufferEmpty() => _itemBuffer.IsEmpty();
        public bool IsOutputBufferEmpty() => _outputBuffer.IsEmpty();

        public bool IsCoalBufferFull() => _coalBuffer.IsFull();
        public bool IsItemBufferFull() => _itemBuffer.IsFull();
        public bool IsOutputBufferFull() => _outputBuffer.IsFull();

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

        private Entity? RemoveFromBufferEntity(List<Entity> buffer)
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

        public void EmptyBuffers()
        {
            _coalBuffer.Clear();
            _coalBufferStates.Clear();
            _itemBuffer.Clear();
            _itemBufferStates.Clear();
            _outputBuffer.Clear();
        }

        // Check for recipe in item buffer (2 types)
        public bool HasItemCombination(Enums.ItemTypes type1, Enums.ItemTypes type2)
        {
            if (_itemBuffer.Count != 2) return false;

            var types = _itemBuffer.Items.Select(item => item.ItemType).ToList();
            return types.Contains(type1) && types.Contains(type2);
        }

        // Check if single type contained in item buffer
        public bool HasItem(Enums.ItemTypes type)
        {
            if (_itemBuffer.IsEmpty()) return false;

            return _itemBuffer.Items.Any(item => item.ItemType == type);
        }

        public (Enums.ItemTypes? First, Enums.ItemTypes? Second) GetItemBufferTypes()
        {
            // grab the backing list
            var items = _itemBuffer.Items;

            // first slot
            Enums.ItemTypes? first = null;
            if (items.Count > 0)
                first = items[0].ItemType;

            // second slot
            Enums.ItemTypes? second = null;
            if (items.Count > 1)
                second = items[1].ItemType;

            return (first, second);
        }
    }
}