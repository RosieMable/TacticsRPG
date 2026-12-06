using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Base class for ability range calculations
public abstract class AbilityRange : ScriptableObject
{
    // Clears results, then fills it
    public abstract void GetTilesInRange(Board board, Point pos, List<Tile> results);

    public List<Tile> GetTilesInRange(Board board, Point pos)
    {
        List<Tile> results = new List<Tile>();
        GetTilesInRange(board, pos, results);
        return results;
    }
}

// Range based on movement distance
