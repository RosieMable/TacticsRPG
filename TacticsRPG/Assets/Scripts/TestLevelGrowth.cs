using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TestLevelGrowth : MonoBehaviour 
{
    void OnEnable()
    {
        this.AddObserver(OnLevelChange, Stats.DidChangeNotification(StatType.Level));
        this.AddObserver(OnExperienceException, Stats.WillChangeNotification(StatType.EXP));
    }

    void OnDisable()
    {
        this.RemoveObserver(OnLevelChange, Stats.DidChangeNotification(StatType.Level));
        this.RemoveObserver(OnExperienceException, Stats.WillChangeNotification(StatType.EXP));
    }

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
        List<GameObject> party = CreateTestParty();
        
        // Award some experience
        int expToAward = 1000;
        Debug.Log(string.Format("Awarding {0} experience to party...", expToAward));
        
        ExperienceManager.AwardExperience(expToAward, party);
        
        // Clean up test objects
        for (int i = 0; i < party.Count; ++i)
        {
            DestroyImmediate(party[i]);
        }
    }

    List<GameObject> CreateTestParty()
    {
        List<GameObject> party = new List<GameObject>();
        string[] names = { "Alice", "Bob", "Charlie", "Diana" };
        
        for (int i = 0; i < names.Length; ++i)
        {
            GameObject obj = new GameObject(names[i]);
            obj.AddComponent<Stats>();
            Rank rank = obj.AddComponent<Rank>();
            
            // Initialize with random levels between 1 and 10
            int randomLevel = Random.Range(1, 11);
            rank.Init(randomLevel);
            
            Debug.Log(string.Format("Created {0} at Level {1} (EXP: {2})", names[i], rank.LVL, rank.EXP));
            party.Add(obj);
        }
        
        return party;
    }

    void OnLevelChange(object sender, object args)
    {
        GameObject obj = sender as GameObject;
        if (obj != null)
        {
            Rank rank = obj.GetComponent<Rank>();
            if (rank != null)
            {
                Debug.Log(string.Format("{0} leveled up to {1}! (EXP: {2})", obj.name, rank.LVL, rank.EXP));
            }
        }
    }

    void OnExperienceException(object sender, object args)
    {
        GameObject obj = sender as GameObject;
        ValueChangeException vce = args as ValueChangeException;
        
        if (obj != null && vce != null)
        {
            // Example: Add a 2x experience modifier
            if (Random.Range(0f, 1f) < 0.3f) // 30% chance
            {
                vce.AddModifier(new MultValueModifier(0, 2f));
                Debug.Log(string.Format("{0} received 2x experience bonus!", obj.name));
            }
        }
    }
}