using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability AOE/Specify")]
public class SpecifyAbilityAreaOfEffect : AbilityAreaOfEffect
{
    public List<Point> pattern = new List<Point>();

    public override void GetTilesInArea(Board board, Point pos, List<Tile> results)
    {
        results.Clear();
        
        for (int i = 0; i < pattern.Count; ++i)
        {
            Point p = pos + pattern[i];
            Tile tile = board.GetTile(p);
            if (tile != null)
                results.Add(tile);
        }
    }
}
