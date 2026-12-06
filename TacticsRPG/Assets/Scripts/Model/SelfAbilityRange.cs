using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability Range/Self")]
public class SelfAbilityRange : AbilityRange
{
    public override void GetTilesInRange(Board board, Point pos, List<Tile> results)
    {
        results.Clear();
        Tile tile = board.GetTile(pos);
        if (tile != null)
            results.Add(tile);
    }
}
