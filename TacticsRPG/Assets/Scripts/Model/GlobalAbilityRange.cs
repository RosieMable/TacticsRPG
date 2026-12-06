using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability Range/Global")]
public class GlobalAbilityRange : AbilityRange
{
    public override void GetTilesInRange(Board board, Point pos, List<Tile> results)
    {
        results.Clear();
        results.AddRange(board.tiles.Values);
    }
}
