using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class VictoryConditions : MonoBehaviour
{
    BattleController battleController;
    
    public VictoryType victoryCondition = VictoryType.DefeatAllEnemies;
    public VictoryResult result { get; private set; }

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
        battleController.ChangeState<EndBattleState>();
        return true;
    }

    VictoryResult EvaluateVictoryConditions()
    {
        List<Unit> heroUnits = GetAliveUnits(Allegiance.Hero);
        List<Unit> enemyUnits = GetAliveUnits(Allegiance.Enemy);

        switch (victoryCondition)
        {
            case VictoryType.DefeatAllEnemies:
                if (enemyUnits.Count == 0)
                    return VictoryResult.Victory;
                if (heroUnits.Count == 0)
                    return VictoryResult.Defeat;
                break;

            case VictoryType.SurviveXTurns:
                // Implementation would depend on turn tracking
                break;

            case VictoryType.ProtectUnit:
                // Would need to specify which unit to protect
                break;

            case VictoryType.ReachLocation:
                // Would need to specify target location
                break;
        }

        return VictoryResult.None;
    }

    List<Unit> GetAliveUnits(Allegiance allegiance)
    {
        return battleController.units
            .Where(u => u != null && u.allegiance == allegiance && !u.IsKO)
            .ToList();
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