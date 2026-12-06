using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability AOE/Self")]
public class SelfAbilityAreaOfEffect : AbilityAreaOfEffect
{
    public override void GetTilesInArea(Board board, Point pos, List<Tile> results)
    {
        results.Clear();
        Tile tile = board.GetTile(pos);
        if (tile != null)
            results.Add(tile);
    }
}
