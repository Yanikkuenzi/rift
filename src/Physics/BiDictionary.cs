using System;
using System.Collections.Generic;
using BepuPhysics;

namespace Rift;
public class BiDictionary<TKey, TValue>
{
    private readonly Dictionary<TKey, TValue> _forward = new();
    private readonly Dictionary<TValue, TKey> _reverse = new();

    public int Count => _forward.Count;

    public void Add(TKey key, TValue value)
    {
        if (_forward.ContainsKey(key))
            throw new ArgumentException($"Duplicate key.{key}");
        if (_reverse.ContainsKey(value))
            throw new ArgumentException($"Duplicate value not allowed. {value}");

        _forward[key] = value;
        _reverse[value] = key;
    }

    public bool TryGetByKey(TKey key, out TValue value) => _forward.TryGetValue(key, out  value);
    public bool TryGetByValue(TValue value, out TKey key) => _reverse.TryGetValue(value, out key);

    public bool RemoveByKey(TKey key)
    {
        if (_forward.TryGetValue(key, out TValue value))
        {
            _forward.Remove(key);
            _reverse.Remove(value);
            return true;
        }
        return false;
    }

    public bool RemoveByValue(TValue value)
    {
        if (_reverse.TryGetValue(value, out TKey key))
        {
            _reverse.Remove(value);
            _forward.Remove(key);
            return true;
        }
        return false;
    }

    public void Clear()
    {
        _forward.Clear();
        _reverse.Clear();
    }

    internal bool TryGetByKey(BodyHandle bodyHandle, out int entityId)
    {
        throw new NotImplementedException();
    }
}
