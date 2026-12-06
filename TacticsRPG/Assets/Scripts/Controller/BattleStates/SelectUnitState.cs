using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//Unit selection based on turn order system
public class SelectUnitState : BattleState
{
    public override void Enter()
    {
        base.Enter();
        StartCoroutine("ChangeCurrentUnit");
    }
    
    IEnumerator ChangeCurrentUnit()
    {
        // Turn-start effects (e.g. poison) can end the battle
        if (owner.victoryConditions.CheckVictoryConditions())
            yield break;

        // Get next unit from turn order controller
        Unit nextUnit = owner.turnOrderController.GetNextUnit();

        // Turn-end / turn-start effects can KO units or advance the round
        if (owner.victoryConditions.CheckVictoryConditions())
            yield break;

        if (nextUnit != null)
        {
            // Use the unit from turn order controller, not the index-based system
		    turn.Change(nextUnit);
		    yield return null;
            
            // Move camera to current unit and select their tile
            if (cameraRig != null && nextUnit.tile != null)
            {
                pos = nextUnit.tile.pos;
                cameraRig.follow = nextUnit.transform;
                SelectTile(pos); // Select the tile to show the indicator
            }
            
            // Update stat panel
            if (statPanelController != null)
            {
                statPanelController.DisplayUnit(nextUnit);
            }
            
            yield return null;
            
            // Check if unit is controlled by AI or player
            if (nextUnit.allegiance == Allegiance.Enemy)
                owner.ChangeState<AITurnState>();
            else
                owner.ChangeState<CommandSelectionState>();
        }
        else
        {
            // No more units, end battle
            owner.ChangeState<EndBattleState>();
        }
    }
}