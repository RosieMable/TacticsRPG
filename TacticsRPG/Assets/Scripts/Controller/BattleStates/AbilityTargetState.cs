using System.Collections.Generic;

// Player picks the aim tile for turn.ability inside its range.
// Range is drawn in AbilityColor; the area hit from the cursor in AreaColor.
public class AbilityTargetState : BattleState
{
    List<Tile> tiles;
    List<Tile> area = new List<Tile>();

    public override void Enter()
    {
        base.Enter();
        tiles = turn.ability.GetTilesInRange(board, turn.actor.tile.pos);
        if (turn.ability.IsHarmful)
            tiles.Remove(turn.actor.tile);
        board.SelectTiles(tiles, Board.AbilityColor);
        ShowArea();
    }

    public override void Exit()
    {
        base.Exit();
        board.DeSelectTiles(area);
        area.Clear();
        if (tiles != null)
        {
            board.DeSelectTiles(tiles);
            tiles = null;
        }
    }

    protected override void OnMove(object sender, InfoEventArgs<Point> e)
    {
        SelectTile(e.info + pos);
        ShowArea();
    }

    protected override void OnFire(object sender, InfoEventArgs<int> e)
    {
        if (e.info == 0)
        {
            if (tiles.Contains(owner.currentTile) && HasValidTarget())
            {
                turn.targetTile = owner.currentTile;
                owner.ChangeState<PerformAbilityState>();
            }
        }
        else
        {
            owner.ChangeState<CategorySelectionState>();
        }
    }

    // Only allow confirming when the area holds a unit the ability may affect
    bool HasValidTarget()
    {
        foreach (Tile t in area)
        {
            Unit unit = t.content != null ? t.content.GetComponent<Unit>() : null;
            if (turn.ability.CanAffect(turn.actor, unit))
                return true;
        }
        return false;
    }

    void ShowArea()
    {
        // Restore the previous area to range colour (or default outside the range)
        foreach (Tile t in area)
            board.SelectTiles(new List<Tile> { t }, tiles.Contains(t) ? Board.AbilityColor : UnityEngine.Color.white);
        area = tiles.Contains(owner.currentTile)
            ? turn.ability.GetTilesInArea(board, pos)
            : new List<Tile>();
        board.SelectTiles(area, Board.AreaColor);
    }
}
