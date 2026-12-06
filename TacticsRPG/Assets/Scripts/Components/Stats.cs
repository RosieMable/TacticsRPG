using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Single source of truth for a unit's stats. Effective value = base + modifiers, clamped.
public class Stats : MonoBehaviour
{
    // Inspector-authored starting values; copied into _stats in Awake.
    [FormerlySerializedAs("_stats")]
    [SerializeField] List<Stat> _initial = new List<Stat>();

    readonly Stat[] _stats = new Stat[(int)StatType.Count];

    // Raised before a base-value change that allows exceptions; handlers may add ValueModifiers.
    public event Action<Stats, StatType, ValueChangeException> WillChange;
    // Raised whenever the effective value changes (base or modifier). Args: stats, type, old, new.
    public event Action<Stats, StatType, int, int> Changed;

    // Temporary (Phase 2 removes): NotificationCenter keys used by Rank / TestLevelGrowth.
    static readonly string[] _willChangeNotifications = BuildNames("WillChange");
    static readonly string[] _didChangeNotifications = BuildNames("DidChange");

    static string[] BuildNames(string suffix)
    {
        string[] names = new string[(int)StatType.Count];
        for (int i = 0; i < names.Length; ++i)
            names[i] = string.Format("Stats.{0}{1}", (StatType)i, suffix);
        return names;
    }

    void Awake()
    {
        for (int i = 0; i < _initial.Count; ++i)
        {
            Stat s = _initial[i];
            if (s != null && _stats[(int)s.type] == null)
                _stats[(int)s.type] = s;
        }
    }

    // Effective value (base + modifiers, clamped); 0 if the stat does not exist.
    public int this[StatType type]
    {
        get
        {
            Stat s = _stats[(int)type];
            return s != null ? s.value : 0;
        }
    }

    public bool Contains(StatType type)
    {
        return _stats[(int)type] != null;
    }

    public int GetBase(StatType type)
    {
        Stat s = _stats[(int)type];
        return s != null ? s.baseValue : 0;
    }

    // Creates the stat on demand.
    public void SetBase(StatType type, int value, bool allowExceptions = false)
    {
        Stat stat = GetOrCreate(type);
        int oldBase = stat.baseValue;
        if (oldBase == value)
            return;

        int oldValue = stat.value;

        if (allowExceptions)
        {
            ValueChangeException exc = new ValueChangeException(oldBase, value);

            if (WillChange != null)
                WillChange(this, type, exc);
            this.PostNotification(WillChangeNotification(type), exc);

            value = Mathf.FloorToInt(exc.GetModifiedValue());

            if (exc.toggle == false || value == oldBase)
                return;
        }

        stat.SetBase(value);
        NotifyIfChanged(type, stat, oldValue);
    }

    public void AddModifier(StatModifier modifier)
    {
        Stat stat = GetOrCreate(modifier.stat);
        int oldValue = stat.value;
        stat.AddModifier(modifier);
        NotifyIfChanged(modifier.stat, stat, oldValue);
    }

    public bool RemoveModifier(StatModifier modifier)
    {
        Stat stat = _stats[(int)modifier.stat];
        if (stat == null)
            return false;

        int oldValue = stat.value;
        if (!stat.RemoveModifier(modifier))
            return false;

        NotifyIfChanged(modifier.stat, stat, oldValue);
        return true;
    }

    Stat GetOrCreate(StatType type)
    {
        Stat s = _stats[(int)type];
        if (s == null)
        {
            s = new Stat(type, 0);
            _stats[(int)type] = s;
        }
        return s;
    }

    void NotifyIfChanged(StatType type, Stat stat, int oldValue)
    {
        int newValue = stat.value;
        if (newValue == oldValue)
            return;

        if (Changed != null)
            Changed(this, type, oldValue, newValue);
        this.PostNotification(DidChangeNotification(type), oldValue);
    }

    // Temporary (Phase 2 removes).
    public static string WillChangeNotification(StatType type)
    {
        return _willChangeNotifications[(int)type];
    }

    public static string DidChangeNotification(StatType type)
    {
        return _didChangeNotifications[(int)type];
    }
}
