using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Base class for ability area of effect
public abstract class AbilityAreaOfEffect : ScriptableObject
{
    public abstract List<Tile> GetTilesInArea(Board board, Point pos);
}
