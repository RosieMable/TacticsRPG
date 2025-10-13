using UnityEngine;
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
        get { return stats.GetStatValue(StatType.Level); }
    }

    public int EXP
    {
        get { return stats.GetStatValue(StatType.EXP); }
        set { stats.SetStatValue(StatType.EXP, value); }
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

    Stats stats;
    #endregion

    #region MonoBehaviour
    void Awake()
    {
        stats = GetComponent<Stats>();
    }

    void OnEnable()
    {
        this.AddObserver(OnExpWillChange, Stats.WillChangeNotification(StatType.EXP));
        this.AddObserver(OnExpDidChange, Stats.DidChangeNotification(StatType.EXP));
    }

    void OnDisable()
    {
        this.RemoveObserver(OnExpWillChange, Stats.WillChangeNotification(StatType.EXP));
        this.RemoveObserver(OnExpDidChange, Stats.DidChangeNotification(StatType.EXP));
    }
    #endregion

    #region Notification Handlers
    void OnExpWillChange(object sender, object args)
    {
        ValueChangeException vce = args as ValueChangeException;
        vce.AddModifier(new ClampValueModifier(int.MaxValue, EXP, maxExperience));
    }

    void OnExpDidChange(object sender, object args)
    {
        stats.SetValue(StatType.Level, LevelForExperience(EXP), false);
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
        stats.SetValue(StatType.Level, level, false);
        stats.SetValue(StatType.EXP, ExperienceForLevel(level), false);
    }
    #endregion
}