using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Resolves turn.ability at turn.targetTile: spends MP, rolls hits, applies effects,
// then checks victory and continues the turn.
public class PerformAbilityState : BattleState
{
    const int ExpPerKO = 100;
    readonly List<Unit> targets = new List<Unit>();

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

        Stats stats = actor.stats;
        if (ability.mpCost > 0)
            stats.SetBase(StatType.MP, stats[StatType.MP] - ability.mpCost);

        List<string> results = new List<string>();
        AbilityResolver.GetTargets(board, actor, ability, turn.targetTile, targets);
        foreach (Unit target in targets)
        {
            bool wasAlive = !target.IsKO;
            int targetLevel = Mathf.Max(1, target.stats[StatType.Level]);
            results.Add(AbilityResolver.Resolve(actor, target, ability));
            if (wasAlive && target.IsKO && target.allegiance != actor.allegiance)
                AwardKOExperience(actor, ExpPerKO * targetLevel);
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

    // Splits KO experience across the actor's living allies (actor included).
    void AwardKOExperience(Unit actor, int amount)
    {
        List<Unit> allies = new List<Unit>();
        foreach (Unit u in owner.units)
            if (u != null && u.allegiance == actor.allegiance && !u.IsKO)
                allies.Add(u);
        ExperienceManager.AwardExperience(amount, allies);
    }
}
