using UnityEngine;
using System;
using System.Collections;

public class Rank : MonoBehaviour
{
    #region Consts
    public const int minLevel = 1;
    public const int maxLevel = 99;
    public const int maxExperience = 999999;
    #endregion

    #region Fields / Properties
    public int LVL
    {
        get { return stats[StatType.Level]; }
    }

    public int EXP
    {
        get { return stats[StatType.EXP]; }
        set { stats.SetBase(StatType.EXP, value, true); }
    }

    public float LevelPercent
    {
        get { return (float)(LVL - minLevel) / (float)(maxLevel - minLevel); }
    }

    public float ExperiencePercent
    {
        get
        {
            float current = EXP - ExperienceForLevel(LVL);
            float max = ExperienceForLevel(LVL + 1) - ExperienceForLevel(LVL);
            return current / max;
        }
    }

    // Raised after Level rises (new level), once per real gain; never during Init.
    public event Action<Rank, int> LeveledUp;

    static readonly StatType[] growthStats =
    {
        StatType.HP, StatType.MP, StatType.ATK, StatType.DEF, StatType.INT,
        StatType.RES, StatType.SPD, StatType.MOV, StatType.JMP
    };

    Stats stats;
    bool initializing;
    #endregion

    #region MonoBehaviour
    void Awake()
    {
        stats = GetComponent<Stats>();
    }

    void OnEnable()
    {
        stats.WillChange += OnWillChange;
        stats.Changed += OnChanged;
    }

    void OnDisable()
    {
        stats.WillChange -= OnWillChange;
        stats.Changed -= OnChanged;
    }
    #endregion

    #region Event Handlers
    void OnWillChange(Stats sender, StatType type, ValueChangeException vce)
    {
        if (type != StatType.EXP)
            return;
        vce.AddModifier(new ClampValueModifier(int.MaxValue, EXP, maxExperience));
    }

    void OnChanged(Stats sender, StatType type, int oldValue, int newValue)
    {
        if (type == StatType.EXP)
            stats.SetBase(StatType.Level, LevelForExperience(EXP));
        else if (type == StatType.Level && !initializing && newValue > oldValue)
            GrowTo(oldValue, newValue);
    }

    void GrowTo(int oldLevel, int newLevel)
    {
        Unit unit = GetComponent<Unit>();
        Job job = unit != null ? unit.job : null;
        for (int lvl = oldLevel + 1; lvl <= newLevel; ++lvl)
        {
            if (job != null)
            {
                for (int i = 0; i < growthStats.Length; ++i)
                {
                    StatType type = growthStats[i];
                    if (!job.CanGrowStat(type))
                        continue;
                    int gain = UnityEngine.Random.Range(1, 4);
                    // Raise the cap first so current HP/MP is not clamped
                    if (type == StatType.HP)
                        stats.SetBase(StatType.MHP, stats.GetBase(StatType.MHP) + gain);
                    else if (type == StatType.MP)
                        stats.SetBase(StatType.MMP, stats.GetBase(StatType.MMP) + gain);
                    stats.SetBase(type, stats.GetBase(type) + gain);
                }
            }
            if (LeveledUp != null)
                LeveledUp(this, lvl);
        }
    }
    #endregion

    #region Public Static Methods
    public static int ExperienceForLevel(int level)
    {
        float percent = Mathf.Clamp01((float)(level - minLevel) / (float)(maxLevel - minLevel));
        // Ease In Quad curve
        return Mathf.FloorToInt(maxExperience * percent * percent);
    }

    public static int LevelForExperience(int exp)
    {
        int lvl = maxLevel;
        for (; lvl >= minLevel; --lvl)
            if (exp >= ExperienceForLevel(lvl))
                break;
        return lvl;
    }
    #endregion

    #region Public Methods
    public void Init(int level)
    {
        initializing = true;
        stats.SetBase(StatType.Level, level);
        stats.SetBase(StatType.EXP, ExperienceForLevel(level));
        initializing = false;
    }
    #endregion
}