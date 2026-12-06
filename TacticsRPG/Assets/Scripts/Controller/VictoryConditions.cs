using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VictoryConditions : MonoBehaviour
{
    BattleController battleController;
    
    public VictoryType victoryCondition = VictoryType.DefeatAllEnemies;
    public int surviveTurns = 5;          // SurviveXTurns: win once this many rounds have been completed
    public Unit protectedUnit;            // ProtectUnit: set by InitBattleState (first hero) if unassigned
    public Point targetLocation;          // ReachLocation
    public VictoryResult result { get; private set; }

    public event Action<VictoryResult> BattleEnded;

    void Awake()
    {
        battleController = GetComponent<BattleController>();
    }

    // Called after each action and at turn start. Returns true if the battle ended
    // (and the controller was moved to EndBattleState).
    public bool CheckVictoryConditions()
    {
        if (result != VictoryResult.None)
            return true;
        VictoryResult r = EvaluateVictoryConditions();
        if (r == VictoryResult.None)
            return false;
        result = r;
        Debug.Log($"Battle ended with result: {r}");
        BattleEnded?.Invoke(r);
        battleController.ChangeState<EndBattleState>();
        return true;
    }

    VictoryResult EvaluateVictoryConditions()
    {
        int heroes = CountAlive(Allegiance.Hero);
        int enemies = CountAlive(Allegiance.Enemy);

        switch (victoryCondition)
        {
            case VictoryType.DefeatAllEnemies:
                if (enemies == 0)
                    return VictoryResult.Victory;
                if (heroes == 0)
                    return VictoryResult.Defeat;
                break;

            case VictoryType.SurviveXTurns:
                if (heroes == 0)
                    return VictoryResult.Defeat;
                // Checked before the next unit is picked, so the battle ends as soon as the last round finishes
                TurnOrderController toc = battleController.turnOrderController;
                if (toc.Round > surviveTurns || (toc.Round == surviveTurns && toc.RoundComplete))
                    return VictoryResult.Victory;
                break;

            case VictoryType.ProtectUnit:
                if (protectedUnit == null || protectedUnit.IsKO)
                    return VictoryResult.Defeat;
                if (enemies == 0)
                    return VictoryResult.Victory;
                break;

            case VictoryType.ReachLocation:
                if (heroes == 0)
                    return VictoryResult.Defeat;
                if (AnyHeroAt(targetLocation))
                    return VictoryResult.Victory;
                break;
        }

        return VictoryResult.None;
    }

    int CountAlive(Allegiance allegiance)
    {
        IReadOnlyList<Unit> units = battleController.units;
        int count = 0;
        for (int i = 0; i < units.Count; ++i)
        {
            Unit u = units[i];
            if (u != null && u.allegiance == allegiance && !u.IsKO)
                count++;
        }
        return count;
    }

    bool AnyHeroAt(Point p)
    {
        IReadOnlyList<Unit> units = battleController.units;
        for (int i = 0; i < units.Count; ++i)
        {
            Unit u = units[i];
            if (u != null && u.allegiance == Allegiance.Hero && !u.IsKO && u.tile != null && u.tile.pos == p)
                return true;
        }
        return false;
    }
}

public enum VictoryType
{
    DefeatAllEnemies,
    SurviveXTurns,
    ProtectUnit,
    ReachLocation
}

public enum VictoryResult
{
    None,
    Victory,
    Defeat
}