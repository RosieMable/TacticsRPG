using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability Range/Global")]
public class GlobalAbilityRange : AbilityRange
{
    public override List<Tile> GetTilesInRange(Board board, Point pos)
    {
        return new List<Tile>(board.tiles.Values);
    }
}
