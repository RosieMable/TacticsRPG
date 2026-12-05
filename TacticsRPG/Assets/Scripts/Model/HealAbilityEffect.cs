using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability Effect/Heal")]
public class HealAbilityEffect : AbilityEffect
{
    public int amount = 10;
    public StatType powerStat = StatType.INT;

    public override int Predict(Unit attacker, Unit target)
    {
        int heal = amount + Get(attacker, powerStat) / 10;
        return Mathf.Max(0, Mathf.Min(heal, Get(target, StatType.MHP) - Get(target, StatType.HP)));
    }

    public override int Apply(Unit attacker, Unit target)
    {
        int heal = Predict(attacker, target);
        Set(target, StatType.HP, Get(target, StatType.HP) + heal);
        return heal;
    }
}
