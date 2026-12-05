using UnityEngine;

// Base class for ability effects.
// Predict() must not change state: the AI and previews use it.
public abstract class AbilityEffect : ScriptableObject
{
    // Harmful effects roll to hit and are aimed at foes.
    public virtual bool IsHarmful => false;

    public abstract int Predict(Unit attacker, Unit target);

    // Returns the amount applied (damage dealt, HP/MP restored).
    public abstract int Apply(Unit attacker, Unit target);

    protected static int Get(Unit unit, StatType type)
    {
        Stats stats = unit.GetComponent<Stats>();
        return stats != null ? stats.GetStatValue(type) : 0;
    }

    // Writes through Stats so both the raw value and the Stat object (UI events) update.
    protected static void Set(Unit unit, StatType type, int value)
    {
        Stats stats = unit.GetComponent<Stats>();
        if (stats != null)
            stats.SetValue(type, value, false);
    }
}
