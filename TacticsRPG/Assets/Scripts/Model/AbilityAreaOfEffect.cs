using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Base class for ability area of effect
public abstract class AbilityAreaOfEffect : ScriptableObject
{
    // Clears results, then fills it
    public abstract void GetTilesInArea(Board board, Point pos, List<Tile> results);

    public List<Tile> GetTilesInArea(Board board, Point pos)
    {
        List<Tile> results = new List<Tile>();
        GetTilesInArea(board, pos, results);
        return results;
    }
}
