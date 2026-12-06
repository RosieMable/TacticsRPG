using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatusEffect : MonoBehaviour
{
    public StatusType type;
    public int duration = -1; // -1 means permanent
    public bool removeOnBattleEnd = true;
    
    protected Stats _stats;
    List<StatModifier> _modifiers = new List<StatModifier>();

    protected virtual void Awake()
    {
        _stats = GetComponent<Stats>();
    }

    protected virtual void Start()
    {
        ApplyEffect();
    }

    protected virtual void OnDestroy()
    {
        RemoveEffect();
    }

    protected virtual void ApplyEffect()
    {
        // Override in derived classes
    }

    protected virtual void RemoveEffect()
    {
        // Remove all stat modifiers
        if (_stats != null)
        {
            for (int i = 0; i < _modifiers.Count; ++i)
                _stats.RemoveModifier(_modifiers[i]);
        }
        _modifiers.Clear();
    }

    protected void AddStatModifier(StatType statType, int value, StatModType modType = StatModType.Flat)
    {
        var modifier = new StatModifier(statType, value, modType, this);
        _stats.AddModifier(modifier);
        _modifiers.Add(modifier);
    }

    public virtual void OnTurnStart()
    {
        if (duration > 0)
        {
            duration--;
            if (duration <= 0)
            {
                Destroy(this);
            }
        }
    }

    public virtual void OnTurnEnd()
    {
        // Override for effects that trigger at turn end
    }
}

public enum StatusType
{
    Poison,
    Haste,
    Slow,
    Stop,
    Protect,
    Shell,
    Regen,
    KO
}