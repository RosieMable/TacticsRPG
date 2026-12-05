using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability Effect/Damage")]
public class DamageAbilityEffect : AbilityEffect
{
    public int amount = 10;
    public StatType attackStat = StatType.ATK;
    public StatType defenseStat = StatType.DEF;

    public override bool IsHarmful => true;

    public override int Predict(Unit attacker, Unit target)
    {
        // Ratio formula: job stats range ~10-100, so a flat ATK-DEF would mostly give 1
        float ratio = (float)Get(attacker, attackStat) / Mathf.Max(1, Get(target, defenseStat));
        return Mathf.Max(1, Mathf.RoundToInt(amount * ratio));
    }

    public override int Apply(Unit attacker, Unit target)
    {
        int damage = Predict(attacker, target);
        int hp = Mathf.Max(0, Get(target, StatType.HP) - damage);
        Set(target, StatType.HP, hp);
        if (hp == 0)
            target.KnockOut();
        return damage;
    }
}
