using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Enemy turn: plan with ComputerPlayer, walk there, show the aim, then perform.
public class AITurnState : BattleState
{
    public override void Enter()
    {
        base.Enter();
        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        Unit actor = turn.actor;
        AIPlan plan = new ComputerPlayer(board, units).Evaluate(actor, !turn.hasUnitMoved, !turn.hasUnitActed);
        yield return new WaitForSeconds(0.5f);

        if (plan.moveTo != null && plan.moveTo != actor.tile)
        {
            // Fresh search so tile.prev links lead from the actor to moveTo
            Movement mover = actor.movement;
            List<Tile> range = mover.GetTilesInRange(board);
            board.SelectTiles(range);
            SelectTile(plan.moveTo.pos);
            yield return new WaitForSeconds(0.4f);
            board.DeSelectTiles(range);
            yield return StartCoroutine(mover.Traverse(plan.moveTo));
            turn.hasUnitMoved = true;
        }

        if (plan.ability == null)
        {
            owner.ChangeState<SelectUnitState>();
            yield break;
        }

        List<Tile> tiles = new List<Tile>();
        List<Tile> area = new List<Tile>();
        plan.ability.GetTilesInRange(board, actor.tile.pos, tiles);
        plan.ability.GetTilesInArea(board, plan.aim.pos, area);
        board.SelectTiles(tiles, Board.AbilityColor);
        board.SelectTiles(area, Board.AreaColor);
        SelectTile(plan.aim.pos);
        yield return new WaitForSeconds(0.6f);
        board.DeSelectTiles(tiles);
        board.DeSelectTiles(area);

        turn.ability = plan.ability;
        turn.targetTile = plan.aim;
        owner.ChangeState<PerformAbilityState>();
    }
}
