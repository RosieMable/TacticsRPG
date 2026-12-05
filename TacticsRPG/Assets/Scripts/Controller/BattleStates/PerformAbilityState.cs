using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Resolves turn.ability at turn.targetTile: spends MP, rolls hits, applies effects,
// then checks victory and continues the turn.
public class PerformAbilityState : BattleState
{
    public override void Enter()
    {
        base.Enter();
        turn.hasUnitActed = true;
        if (turn.hasUnitMoved)
            turn.lockMove = true;
        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        Unit actor = turn.actor;
        Ability ability = turn.ability;

        Stats stats = actor.GetComponent<Stats>();
        if (stats != null && ability.mpCost > 0)
            stats.SetValue(StatType.MP, stats.GetStatValue(StatType.MP) - ability.mpCost, false);

        List<string> results = new List<string>();
        foreach (Unit target in GetTargets(actor, ability, turn.targetTile))
        {
            results.Add(Resolve(actor, target, ability));
            if (target.IsKO)
                owner.RemoveUnit(target);
        }

        string summary = results.Count > 0 ? string.Join("\n", results) : "no target";
        owner.hud.ShowMessage($"{actor.name}: {ability.abilityName}\n{summary}");
        Debug.Log($"{actor.name} {ability.abilityName}: {string.Join(", ", results)}");
        yield return new WaitForSeconds(0.8f);

        if (owner.victoryConditions.CheckVictoryConditions())
            yield break;

        if (actor == null || actor.allegiance == Allegiance.Enemy || turn.hasUnitMoved)
            owner.ChangeState<SelectUnitState>();
        else
            owner.ChangeState<CommandSelectionState>();
    }

    List<Unit> GetTargets(Unit actor, Ability ability, Tile aim)
    {
        List<Unit> targets = new List<Unit>();
        foreach (Tile tile in ability.GetTilesInArea(board, aim.pos))
        {
            Unit unit = tile.content != null ? tile.content.GetComponent<Unit>() : null;
            if (ability.CanAffect(actor, unit))
                targets.Add(unit);
        }
        return targets;
    }

    // Applies every effect to one target; returns a short result line for the HUD.
    static string Resolve(Unit actor, Unit target, Ability ability)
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
