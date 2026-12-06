using System.Collections.Generic;
using UnityEngine;

// Stateless rules for who an ability hits and what happens to them.
public static class AbilityResolver
{
    // Scratch list of tiles; cleared on every use, reset so no stale tiles survive a play session.
    static readonly List<Tile> areaScratch = new List<Tile>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => areaScratch.Clear();

    // Fills results (cleared first) with the units the ability affects when aimed at aim.
    public static void GetTargets(Board board, Unit actor, Ability ability, Tile aim, List<Unit> results)
    {
        results.Clear();
        ability.GetTilesInArea(board, aim.pos, areaScratch);
        for (int i = 0; i < areaScratch.Count; ++i)
        {
            Unit unit = areaScratch[i].unit;
            if (ability.CanAffect(actor, unit))
                results.Add(unit);
        }
        areaScratch.Clear();
    }

    // Applies every effect to one target; returns a short result line for the HUD.
    public static string Resolve(Unit actor, Unit target, Ability ability)
    {
        List<string> parts = new List<string>();
        foreach (AbilityEffect effect in ability.effects)
        {
            if (effect == null || target.IsKO)
                continue;
            if (effect.IsHarmful)
            {
                int hitRate = HitRateCalculator.CalculateHitRate(actor, target, ability);
                if (!HitRateCalculator.RollHit(hitRate))
                {
                    parts.Add($"miss ({hitRate}%)");
                    continue;
                }
                parts.Add($"{effect.Apply(actor, target)} dmg");
            }
            else
            {
                parts.Add($"+{effect.Apply(actor, target)}");
            }
        }
        return $"{target.name} {string.Join(", ", parts)}{(target.IsKO ? " - KO!" : "")}";
    }
}
