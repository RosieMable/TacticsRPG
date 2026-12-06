using System.Collections.Generic;
using UnityEngine;

// One AI option: where to stand, what to use, where to aim.
public class AIPlan
{
    public Tile moveTo;
    public Ability ability;   // null = just move
    public Tile aim;
    public float score;
}

// Brute-force planner: scores every (move tile, affordable ability, aim tile)
// using AbilityEffect.Predict, and falls back to closing in on the nearest foe.
public class ComputerPlayer
{
    const float KOBonus = 50f;
    const float MPCostWeight = 0.5f;
    const float DistanceWeight = 0.1f;

    readonly Board board;
    readonly IReadOnlyList<Unit> units;
    readonly List<Tile> rangeTiles = new List<Tile>();
    readonly List<Tile> areaTiles = new List<Tile>();
    readonly List<Tile> selfTile = new List<Tile>();

    public ComputerPlayer(Board board, IReadOnlyList<Unit> units)
    {
        this.board = board;
        this.units = units;
    }

    public AIPlan Evaluate(Unit actor, bool canMove = true, bool canAct = true)
    {
        List<Tile> moveTiles = canMove ? GetMoveTiles(actor) : SelfOnly(actor);
        Stats stats = actor.stats;
        int mp = stats != null ? stats[StatType.MP] : 0;

        AIPlan best = null;
        foreach (Tile moveTile in moveTiles)
        {
            float closeness = -DistanceWeight * NearestFoeDistance(actor, moveTile);
            foreach (Ability ability in actor.Abilities)
            {
                if (!canAct)
                    break;
                if (ability == null || ability.mpCost > mp)
                    continue;
                ability.GetTilesInRange(board, moveTile.pos, rangeTiles);
                for (int a = 0; a < rangeTiles.Count; ++a)
                {
                    Tile aim = rangeTiles[a];
                    float score = Score(actor, moveTile, ability, aim);
                    if (score <= 0f)
                        continue;
                    score += closeness - MPCostWeight * ability.mpCost;
                    if (best == null || score > best.score)
                        best = new AIPlan { moveTo = moveTile, ability = ability, aim = aim, score = score };
                }
            }
        }

        if (best != null && best.score > 0f)
            return best;

        // Nothing useful in reach: move as close as possible to the nearest foe.
        Tile closest = actor.tile;
        int closestDist = NearestFoeDistance(actor, actor.tile);
        foreach (Tile t in moveTiles)
        {
            int d = NearestFoeDistance(actor, t);
            if (d < closestDist)
            {
                closest = t;
                closestDist = d;
            }
        }
        return new AIPlan { moveTo = closest };
    }

    List<Tile> SelfOnly(Unit actor)
    {
        selfTile.Clear();
        selfTile.Add(actor.tile);
        return selfTile;
    }

    // Reachable empty tiles plus the current one.
    List<Tile> GetMoveTiles(Unit actor)
    {
        Movement mover = actor.movement;
        List<Tile> tiles = mover != null ? mover.GetTilesInRange(board) : new List<Tile>();
        if (!tiles.Contains(actor.tile))
            tiles.Add(actor.tile);
        return tiles;
    }

    float Score(Unit actor, Tile moveTile, Ability ability, Tile aim)
    {
        float score = 0f;
        ability.GetTilesInArea(board, aim.pos, areaTiles);
        for (int i = 0; i < areaTiles.Count; ++i)
        {
            Tile tile = areaTiles[i];
            Unit target = UnitAt(actor, moveTile, tile);
            if (!ability.CanAffect(actor, target))
                continue;
            Stats ts = target.stats;
            int hp = ts != null ? ts[StatType.HP] : 0;

            foreach (AbilityEffect effect in ability.effects)
            {
                if (effect == null)
                    continue;
                int amount = effect.Predict(actor, target);
                if (effect.IsHarmful)
                {
                    float hit = HitRateCalculator.CalculateHitRate(actor, target, ability) / 100f;
                    float value = Mathf.Min(amount, hp) * hit + (amount >= hp ? KOBonus * hit : 0f);
                    score += value;
                }
                else
                {
                    score += amount;
                }
            }
        }
        return score;
    }

    // Unit on a tile, as if the actor already stood on moveTile.
    static Unit UnitAt(Unit actor, Tile moveTile, Tile tile)
    {
        if (tile == moveTile)
            return actor;
        Unit unit = tile.unit;
        return unit == actor ? null : unit;
    }

    int NearestFoeDistance(Unit actor, Tile from)
    {
        int best = int.MaxValue;
        for (int i = 0; i < units.Count; ++i)
        {
            Unit u = units[i];
            if (u == null || u.IsKO || u.allegiance == actor.allegiance || u.tile == null)
                continue;
            int d = Mathf.Abs(u.tile.pos.x - from.pos.x) + Mathf.Abs(u.tile.pos.y - from.pos.y);
            if (d < best)
                best = d;
        }
        return best;
    }
}
