using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using Party = System.Collections.Generic.List<UnityEngine.GameObject>;

public static class ExperienceManager
{
    const float minLevelBonus = 1.5f;
    const float maxLevelBonus = 0.5f;

    public static void AwardExperience(int amount, Party party)
    {
        // Grab a list of all of the rank components from our hero party
        List<Rank> ranks = new List<Rank>(party.Count);
        for (int i = 0; i < party.Count; ++i)
        {
            Rank r = party[i].GetComponent<Rank>();
            if (r != null)
                ranks.Add(r);
        }

        // Calculate the amount of experience each member should receive
        int min = int.MaxValue;
        int max = int.MinValue;
        
        for (int i = 0; i < ranks.Count; ++i)
        {
            if (ranks[i].LVL < min)
                min = ranks[i].LVL;
            if (ranks[i].LVL > max)
                max = ranks[i].LVL;
        }

        // Handle edge case where all party members are the same level
        if (max == min)
        {
            max = max + 1;
        }

        // Give each member experience
        for (int i = 0; i < ranks.Count; ++i)
        {
            float percent = (float)(ranks[i].LVL - min) / (float)(max - min);
            float bonus = Mathf.Lerp(minLevelBonus, maxLevelBonus, percent);
            int subAmount = Mathf.FloorToInt(amount / (float)ranks.Count * bonus);
            ranks[i].EXP += subAmount;
        }
    }
}