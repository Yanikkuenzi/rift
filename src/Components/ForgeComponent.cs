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

        private readonly Entity?[] _outputBuffer;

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
            _outputBuffer = new Entity?[2];
            deposit1 = Vector3.Zero;
            deposit2 = Vector3.Zero;
            Team = team;
        }

        // Public accessors for buffer interactions
        public bool AddToCoalBuffer(ItemComponent item) => _coalBuffer.Add(item);
        public bool AddToCoalBufferStates(ItemStateMachineComponent state) => _coalBufferStates.Add(state);
        public bool AddToItemBuffer(ItemComponent item) => _itemBuffer.Add(item);
        public bool AddToItemBufferStates(ItemStateMachineComponent state) => _itemBufferStates.Add(state);

        public bool AddToOutputBuffer(int slot, Entity item)
        {
            if (_outputBuffer[slot].HasValue || slot < 0 || slot > 1) return false;
            _outputBuffer[slot] = item;
            return true;
        }

        public ItemComponent RemoveFromCoalBuffer() => _coalBuffer.Remove();
        public ItemStateMachineComponent RemoveFromCoalBufferStates() => _coalBufferStates.Remove();
        public ItemComponent RemoveFromItemBuffer() => _itemBuffer.Remove();
        public ItemStateMachineComponent RemoveFromItemBufferStates() => _itemBufferStates.Remove();

        public Entity? RemoveFromOutputBuffer(int slot)
        {
            if (slot < 0 || slot > 1) return null;
            var e = _outputBuffer[slot];
            _outputBuffer[slot] = null;
            return e;
        }

        public bool IsCoalBufferEmpty() => _coalBuffer.IsEmpty();
        public bool IsItemBufferEmpty() => _itemBuffer.IsEmpty();
        public bool IsOutputBufferEmpty(int slot) => slot is >= 0 and < 2 && !_outputBuffer[slot].HasValue;

        public bool IsCoalBufferFull() => _coalBuffer.IsFull();
        public bool IsItemBufferFull() => _itemBuffer.IsFull();
        public bool IsOutputBufferFull() => _outputBuffer.All(s => s.HasValue);

        public void EmptyBuffers()
        {
            _coalBuffer.Clear();
            _coalBufferStates.Clear();
            _itemBuffer.Clear();
            _itemBufferStates.Clear();
            _outputBuffer[0] = null;
            _outputBuffer[1] = null;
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