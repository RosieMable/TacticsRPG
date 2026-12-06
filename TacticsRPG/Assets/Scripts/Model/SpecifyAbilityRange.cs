using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability Range/Specify")]
public class SpecifyAbilityRange : AbilityRange
{
    public int horizontal = 1;
    public int vertical = 1;

    public override void GetTilesInRange(Board board, Point pos, List<Tile> results)
    {
        results.Clear();
        
        for (int x = pos.x - horizontal; x <= pos.x + horizontal; ++x)
        {
            for (int z = pos.y - vertical; z <= pos.y + vertical; ++z)
            {
                Point p = new Point(x, z);
                Tile tile = board.GetTile(p);
                if (tile != null)
                    results.Add(tile);
            }
        }
    }
}
