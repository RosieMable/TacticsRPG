using System.Collections.Generic;
using UnityEngine;

public static class ExperienceManager
{
    // Splits amount evenly across living party members that have a Rank.
    public static void AwardExperience(int amount, IReadOnlyList<Unit> party)
    {
        int count = 0;
        for (int i = 0; i < party.Count; ++i)
            if (IsEligible(party[i]))
                ++count;
        if (count == 0)
            return;

        int share = Mathf.Max(1, amount / count);
        // Snapshot: leveling must not depend on list mutation
        List<Rank> ranks = new List<Rank>(count);
        for (int i = 0; i < party.Count; ++i)
            if (IsEligible(party[i]))
                ranks.Add(party[i].rank);
        for (int i = 0; i < ranks.Count; ++i)
            ranks[i].EXP += share;
    }

    static bool IsEligible(Unit u)
    {
        return u != null && !u.IsKO && u.rank != null;
    }
}
