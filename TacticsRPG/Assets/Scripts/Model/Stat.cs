using System;
using System.Collections.Generic;
using UnityEngine;

// Plain data. All mutation and change events go through Stats.
[Serializable]
public class Stat
{
    [SerializeField] StatType _type;
    [SerializeField] int _baseValue;
    [SerializeField] int _minValue = int.MinValue;
    [SerializeField] int _maxValue = int.MaxValue;

    // Not serialized: Unity skips field initializers when deserializing, so create lazily.
    List<StatModifier> _modifiers;
    List<StatModifier> modifiers => _modifiers ??= new List<StatModifier>();

    public StatType type { get { return _type; } }
    public int baseValue { get { return _baseValue; } }
    public int minValue { get { return _minValue; } }
    public int maxValue { get { return _maxValue; } }

    // (base + sum flat) * (100 + sum percent) / 100, clamped.
    public int value
    {
        get
        {
            long flat = _baseValue;
            long pct = 0;
            for (int i = 0; _modifiers != null && i < _modifiers.Count; ++i)
            {
                StatModifier m = _modifiers[i];
                if (m.type == StatModType.Percentage)
                    pct += m.value;
                else
                    flat += m.value;
            }

            long result = pct == 0 ? flat : flat * (100 + pct) / 100;
            if (result < _minValue) return _minValue;
            if (result > _maxValue) return _maxValue;
            return (int)result;
        }
    }

    public Stat(StatType type, int baseValue)
    {
        _type = type;
        _baseValue = baseValue;
    }

    internal void SetBase(int value) { _baseValue = value; }
    internal void AddModifier(StatModifier modifier) { modifiers.Add(modifier); }
    internal bool RemoveModifier(StatModifier modifier) { return _modifiers != null && _modifiers.Remove(modifier); }
}

[Serializable]
public class StatModifier
{
    public StatType stat;
    public int value;
    public StatModType type;
    public object source; // What's causing this modifier (equipment, spell, etc.)

    public StatModifier(StatType stat, int value, StatModType type, object source = null)
    {
        this.stat = stat;
        this.value = value;
        this.type = type;
        this.source = source;
    }
}
