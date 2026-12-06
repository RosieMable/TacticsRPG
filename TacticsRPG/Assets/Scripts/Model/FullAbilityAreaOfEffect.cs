using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability AOE/Full")]
public class FullAbilityAreaOfEffect : AbilityAreaOfEffect
{
    public override void GetTilesInArea(Board board, Point pos, List<Tile> results)
    {
        results.Clear();
        results.AddRange(board.tiles.Values);
    }
}
