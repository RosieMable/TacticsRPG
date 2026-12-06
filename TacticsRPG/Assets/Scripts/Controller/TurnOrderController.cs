using System;
using System.Collections.Generic;
using UnityEngine;

// Single unit registry + turn queue. Raises round/turn events; drives status effects.
public class TurnOrderController : MonoBehaviour
{
    static readonly Comparison<Unit> BySpeedDescending = (a, b) => Speed(b).CompareTo(Speed(a));

    readonly List<Unit> units = new List<Unit>();
    readonly List<Unit> turnQueue = new List<Unit>();
    readonly List<StatusEffect> effects = new List<StatusEffect>();
    int queueHead;

    public IReadOnlyList<Unit> Units => units;
    public Unit currentUnit { get; private set; }
    public int Round { get; private set; }

    // True when every unit in the current round has had its turn
    public bool RoundComplete
    {
        get
        {
            for (int i = queueHead; i < turnQueue.Count; ++i)
                if (IsAlive(turnQueue[i]))
                    return false;
            return true;
        }
    }

    public event Action<int> RoundStarted;
    public event Action<Unit> TurnStarted;
    public event Action<Unit> TurnEnded;

    static int Speed(Unit u)
    {
        Stats s = u.stats;
        return s != null && s.Contains(StatType.SPD) ? s[StatType.SPD] : 1;
    }

    static bool IsAlive(Unit u)
    {
        return u != null && !u.IsKO;
    }

    void CalculateTurnOrder()
    {
        turnQueue.Clear();
        queueHead = 0;
        for (int i = 0; i < units.Count; ++i)
            if (IsAlive(units[i]))
                turnQueue.Add(units[i]);
        turnQueue.Sort(BySpeedDescending);
    }

    // Next living unit in the queue, or null when the queue is exhausted.
    Unit DequeueAlive()
    {
        while (queueHead < turnQueue.Count)
        {
            Unit u = turnQueue[queueHead++];
            if (IsAlive(u))
                return u;
        }
        return null;
    }

    public Unit GetNextUnit()
    {
        Unit prev = currentUnit;
        currentUnit = null;
        if (IsAlive(prev))
        {
            RunEffects(prev, false);
            TurnEnded?.Invoke(prev);
        }

        while (true)
        {
            Unit next = DequeueAlive();
            if (next == null)
            {
                CalculateTurnOrder();
                if (turnQueue.Count == 0)
                    return null;
                Round++;
                RoundStarted?.Invoke(Round);
                next = DequeueAlive();
                if (next == null)
                    return null;
            }

            RunEffects(next, true);
            if (!IsAlive(next))
                continue;   // KO'd by its own turn-start effects: pick another

            currentUnit = next;
            TurnStarted?.Invoke(next);
            return next;
        }
    }

    // Effects may KO the unit (-> RemoveUnit mutates the registry), so work on a copy
    // and stop once the unit is gone.
    void RunEffects(Unit unit, bool turnStart)
    {
        unit.GetComponents(effects);
        for (int i = 0; i < effects.Count; ++i)
        {
            StatusEffect e = effects[i];
            if (e == null)
                continue;
            if (turnStart)
                e.OnTurnStart();
            else
                e.OnTurnEnd();
            if (!IsAlive(unit))
                break;
        }
        effects.Clear();
    }

    public void AddUnit(Unit unit)
    {
        if (!units.Contains(unit))
            units.Add(unit);
    }

    public void RemoveUnit(Unit unit)
    {
        units.Remove(unit);
        int idx = turnQueue.IndexOf(unit);
        if (idx >= 0)
        {
            turnQueue.RemoveAt(idx);
            if (idx < queueHead)
                queueHead--;
        }
        if (currentUnit == unit)
            currentUnit = null;
    }
}
