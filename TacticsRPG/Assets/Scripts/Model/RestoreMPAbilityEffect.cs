using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability Effect/Restore MP")]
public class RestoreMPAbilityEffect : AbilityEffect
{
    public int amount = 5;

    public override int Predict(Unit attacker, Unit target)
    {
        return Mathf.Max(0, Mathf.Min(amount, Get(target, StatType.MMP) - Get(target, StatType.MP)));
    }

    public override int Apply(Unit attacker, Unit target)
    {
        int restore = Predict(attacker, target);
        Set(target, StatType.MP, Get(target, StatType.MP) + restore);
        return restore;
    }
}
