using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TestLevelGrowth : MonoBehaviour 
{
    void Start() 
    {
        VerifyLevelToExperienceCalculations();
        VerifySharedExperienceDistribution();
    }

    void VerifyLevelToExperienceCalculations()
    {
        Debug.Log("=== Level to Experience Verification ===");
        for (int level = Rank.minLevel; level <= Rank.maxLevel; ++level)
        {
            int experience = Rank.ExperienceForLevel(level);
            int checkLevel = Rank.LevelForExperience(experience);
            
            if (level != checkLevel)
            {
                Debug.LogError(string.Format("Level {0} != Check Level {1} (Exp: {2})", level, checkLevel, experience));
            }
            else if (level % 10 == 0) // Log every 10 levels to avoid spam
            {
                Debug.Log(string.Format("Level {0}: {1} EXP", level, experience));
            }
        }
        Debug.Log("Level to Experience verification complete!");
    }

    void VerifySharedExperienceDistribution()
    {
        Debug.Log("=== Experience Distribution Test ===");
        
        // Create test party
        List<Unit> party = CreateTestParty();
        
        // Award some experience
        int expToAward = 1000;
        Debug.Log(string.Format("Awarding {0} experience to party...", expToAward));
        
        ExperienceManager.AwardExperience(expToAward, party);
        
        // Clean up test objects
        for (int i = 0; i < party.Count; ++i)
        {
            DestroyImmediate(party[i].gameObject);
        }
    }

    List<Unit> CreateTestParty()
    {
        List<Unit> party = new List<Unit>();
        string[] names = { "Alice", "Bob", "Charlie", "Diana" };
        
        for (int i = 0; i < names.Length; ++i)
        {
            GameObject obj = new GameObject(names[i]);
            Stats stats = obj.AddComponent<Stats>();
            Unit unit = obj.AddComponent<Unit>();
            Rank rank = obj.AddComponent<Rank>();
            stats.Changed += OnLevelChange;
            stats.WillChange += OnExperienceException;
            
            // Initialize with random levels between 1 and 10
            int randomLevel = Random.Range(1, 11);
            rank.Init(randomLevel);
            
            Debug.Log(string.Format("Created {0} at Level {1} (EXP: {2})", names[i], rank.LVL, rank.EXP));
            party.Add(unit);
        }
        
        return party;
    }

    void OnLevelChange(Stats sender, StatType type, int oldValue, int newValue)
    {
        if (type != StatType.Level)
            return;
        Rank rank = sender.GetComponent<Rank>();
        if (rank != null)
            Debug.Log(string.Format("{0} leveled up to {1}! (EXP: {2})", sender.name, rank.LVL, rank.EXP));
    }

    void OnExperienceException(Stats sender, StatType type, ValueChangeException vce)
    {
        if (type != StatType.EXP)
            return;
        // Example: Add a 2x experience modifier
        if (Random.Range(0f, 1f) < 0.3f) // 30% chance
        {
            vce.AddModifier(new MultValueModifier(0, 2f));
            Debug.Log(string.Format("{0} received 2x experience bonus!", sender.name));
        }
    }
}