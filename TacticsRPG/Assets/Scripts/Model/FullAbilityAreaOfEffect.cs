using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability AOE/Full")]
public class FullAbilityAreaOfEffect : AbilityAreaOfEffect
{
    public override List<Tile> GetTilesInArea(Board board, Point pos)
    {
        return new List<Tile>(board.tiles.Values);
    }
}
