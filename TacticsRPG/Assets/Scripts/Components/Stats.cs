using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stats : MonoBehaviour
{
    [SerializeField] List<Stat> _stats = new List<Stat>();
    Dictionary<StatType, Stat> _statDict = new Dictionary<StatType, Stat>();
    
    // Tutorial-based array approach for compatibility
    int[] _data = new int[(int)StatType.Count];
    
    // Cached notification strings for performance
    static Dictionary<StatType, string> _willChangeNotifications = new Dictionary<StatType, string>();
    static Dictionary<StatType, string> _didChangeNotifications = new Dictionary<StatType, string>();

    void Awake()
    {
        // Initialize the dictionary for faster lookups
        for (int i = 0; i < _stats.Count; ++i)
        {
            _statDict[_stats[i].type] = _stats[i];
            // Sync with array data
            _data[(int)_stats[i].type] = _stats[i].baseValue;
        }
    }

    public Stat this[StatType type]
    {
        get
        {
            if (_statDict.ContainsKey(type))
                return _statDict[type];
            return null;
        }
    }
    
    // Tutorial-based indexer for int values
    public int GetStatValue(StatType s)
    {
        return _data[(int)s];
    }
    
    public void SetStatValue(StatType s, int value)
    {
        SetValue(s, value, true);
    }

    public bool Contains(StatType type)
    {
        return _statDict.ContainsKey(type);
    }

    public void AddStat(StatType type, int baseValue)
    {
        var stat = new Stat(type, baseValue);
        _stats.Add(stat);
        _statDict[type] = stat;
        _data[(int)type] = baseValue;
    }

    // Helper methods for common operations (legacy compatibility)
    public int GetStatValueComplex(StatType type)
    {
        Stat stat = this[type];
        return stat != null ? stat.value : _data[(int)type];
    }
    
    // Tutorial-based notification methods
    public static string WillChangeNotification(StatType type)
    {
        if (!_willChangeNotifications.ContainsKey(type))
            _willChangeNotifications.Add(type, string.Format("Stats.{0}WillChange", type.ToString()));
        return _willChangeNotifications[type];
    }

    public static string DidChangeNotification(StatType type)
    {
        if (!_didChangeNotifications.ContainsKey(type))
            _didChangeNotifications.Add(type, string.Format("Stats.{0}DidChange", type.ToString()));
        return _didChangeNotifications[type];
    }

    public void SetValue(StatType type, int value, bool allowExceptions)
    {
        int oldValue = _data[(int)type];
        if (oldValue == value)
            return;

        if (allowExceptions)
        {
            // Allow exceptions to the rule here
            ValueChangeException exc = new ValueChangeException(oldValue, value);

            // The notification is unique per stat type
            this.PostNotification(WillChangeNotification(type), exc);

            // Did anything modify the value?
            value = Mathf.FloorToInt(exc.GetModifiedValue());

            // Did something nullify the change?
            if (exc.toggle == false || value == oldValue)
                return;
        }

        _data[(int)type] = value;
        
        // Update Stat object if it exists
        if (_statDict.ContainsKey(type))
        {
            _statDict[type].SetBaseValue(value);
        }
        
        this.PostNotification(DidChangeNotification(type), oldValue);
    }

    public void SetBaseValue(StatType type, int value)
    {
        SetValue(type, value, false);
    }

    // Experience and leveling system
    public void AddExperience(int amount)
    {
        Stat exp = this[StatType.EXP];
        Stat level = this[StatType.Level];
        
        if (exp != null && level != null)
        {
            int currentExp = exp.value;
            int currentLevel = level.value;
            
            exp.SetBaseValue(currentExp + amount);
            
            // Check for level up (simple formula: 100 * level EXP needed)
            int expNeededForNextLevel = 100 * (currentLevel + 1);
            if (exp.value >= expNeededForNextLevel)
            {
                LevelUp();
            }
        }
    }

    void LevelUp()
    {
        Stat level = this[StatType.Level];
        if (level != null)
        {
            level.SetBaseValue(level.value + 1);
            
            // Increase stats on level up (basic implementation)
            IncreaseRandomStats();
        }
    }

    void IncreaseRandomStats()
    {
        // Simple stat growth - in a real game you'd have job-based growth rates
        StatType[] growthStats = { StatType.HP, StatType.MP, StatType.ATK, StatType.DEF, StatType.INT, StatType.RES, StatType.SPD };
        
        foreach (StatType statType in growthStats)
        {
            Stat stat = this[statType];
            if (stat != null && UnityEngine.Random.Range(0f, 1f) < 0.5f) // 50% chance to grow
            {
                int growth = UnityEngine.Random.Range(1, 4); // 1-3 points growth
                stat.SetBaseValue(stat.baseValue + growth);
            }
        }
    }
}