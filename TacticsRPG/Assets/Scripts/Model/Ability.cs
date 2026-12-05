using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Ability")]
public class Ability : ScriptableObject
{
    public string abilityName;
    public string description;
    public Sprite icon;
    public int mpCost;
    public AbilityCategory category;

    [Header("Components")]
    public AbilityRange range;
    public AbilityAreaOfEffect areaOfEffect;
    public List<AbilityEffect> effects = new List<AbilityEffect>();

    // Harmful abilities affect foes only; helpful ones affect the actor's side only.
    public bool IsHarmful => effects.Exists(e => e != null && e.IsHarmful);

    public bool CanAffect(Unit actor, Unit target)
    {
        if (target == null || target.IsKO)
            return false;
        return IsHarmful ? target.allegiance != actor.allegiance : target.allegiance == actor.allegiance;
    }

    public List<Tile> GetTilesInRange(Board board, Point pos)
    {
        return range.GetTilesInRange(board, pos);
    }

    public List<Tile> GetTilesInArea(Board board, Point pos)
    {
        return areaOfEffect.GetTilesInArea(board, pos);
    }
}

public enum AbilityCategory
{
    Attack,
    Magic,
    Support,
    Item
}