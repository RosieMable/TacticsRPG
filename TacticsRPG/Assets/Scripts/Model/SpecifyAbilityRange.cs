using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability Range/Specify")]
public class SpecifyAbilityRange : AbilityRange
{
    public int horizontal = 1;
    public int vertical = 1;

    public override List<Tile> GetTilesInRange(Board board, Point pos)
    {
        List<Tile> retValue = new List<Tile>();
        
        for (int x = pos.x - horizontal; x <= pos.x + horizontal; ++x)
        {
            for (int z = pos.y - vertical; z <= pos.y + vertical; ++z)
            {
                Point p = new Point(x, z);
                Tile tile = board.GetTile(p);
                if (tile != null)
                    retValue.Add(tile);
            }
        }
        
        return retValue;
    }
}
