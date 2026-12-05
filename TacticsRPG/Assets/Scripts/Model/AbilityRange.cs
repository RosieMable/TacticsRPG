using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Base class for ability range calculations
public abstract class AbilityRange : ScriptableObject
{
    public abstract List<Tile> GetTilesInRange(Board board, Point pos);
}

// Range based on movement distance
