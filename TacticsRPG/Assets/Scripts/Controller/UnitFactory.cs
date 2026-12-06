using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitFactory : MonoBehaviour
{
    public static UnitFactory Instance { get; private set; }

    // Domain reload is disabled: forget the instance from the last play session.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Instance = null;

    [Header("Prefabs")]
    public GameObject unitPrefab;
    public List<Job> availableJobs = new List<Job>();
    
    [Header("Materials")]
    public Material allyMaterial;
    public Material enemyMaterial;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public Unit CreateUnit(string unitName, Job job, Allegiance allegiance = Allegiance.Hero)
    {
        GameObject unitGO = Instantiate(unitPrefab);
        unitGO.name = unitName;

        Unit unit = unitGO.GetComponent<Unit>();
        if (unit == null)
        {
            unit = unitGO.AddComponent<Unit>();
        }

        // Set allegiance
        unit.allegiance = allegiance;

        // Apply material based on allegiance
        SetUnitMaterial(unitGO, allegiance);

        // Add and configure stats
        Stats stats = unitGO.GetComponent<Stats>();
        if (stats == null)
        {
            stats = unitGO.AddComponent<Stats>();
        }

        ConfigureStats(stats, job);
        unit.job = job;

        Rank rank = unitGO.GetComponent<Rank>();
        if (rank == null)
            rank = unitGO.AddComponent<Rank>();
        rank.Init(1);

        // Add equipment component
        Equipment equipment = unitGO.GetComponent<Equipment>();
        if (equipment == null)
        {
            equipment = unitGO.AddComponent<Equipment>();
        }

        // Add movement component based on job/unit type
        AddMovementComponent(unitGO, job);

        return unit;
    }

    void SetUnitMaterial(GameObject unit, Allegiance allegiance)
    {
        Renderer renderer = unit.GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            switch (allegiance)
            {
                case Allegiance.Hero:
                    renderer.material = allyMaterial;
                    break;
                case Allegiance.Enemy:
                    renderer.material = enemyMaterial;
                    break;
            }
        }
    }

    void ConfigureStats(Stats stats, Job job)
    {
        // Initialize basic stats
        stats.SetBase(StatType.Level, 1);
        stats.SetBase(StatType.EXP, 0);
        
        // Defaults; Job.ApplyToUnit overwrites job-defined values
        stats.SetBase(StatType.HP, 20);
        stats.SetBase(StatType.MP, 10);
        stats.SetBase(StatType.ATK, 5);
        stats.SetBase(StatType.DEF, 5);
        stats.SetBase(StatType.INT, 5);
        stats.SetBase(StatType.RES, 5);
        stats.SetBase(StatType.SPD, 5);
        stats.SetBase(StatType.MOV, 3);
        stats.SetBase(StatType.JMP, 1);

        if (job != null)
            job.ApplyToUnit(stats.gameObject);

        // Battle starts at full HP/MP
        stats.SetBase(StatType.MHP, stats[StatType.HP]);
        stats.SetBase(StatType.MMP, stats[StatType.MP]);

        // Secondary stats (HitRateCalculator: 75 + ACC - EVA)
        stats.SetBase(StatType.ACC, 10);
        stats.SetBase(StatType.EVA, 10);
        stats.SetBase(StatType.CRT, 5);
    }

    void AddMovementComponent(GameObject unit, Job job)
    {
        // Default to walking movement
        Movement movement = unit.GetComponent<Movement>();
        if (movement == null)
        {
            movement = unit.AddComponent<WalkMovement>();
        }

        // Movement range and jumpHeight are automatically calculated from stats via properties
    }

    public Job GetRandomJob()
    {
        if (availableJobs.Count == 0)
            availableJobs.AddRange(Resources.LoadAll<Job>("Jobs"));
        if (availableJobs.Count > 0)
        {
            return availableJobs[Random.Range(0, availableJobs.Count)];
        }
        return null;
    }
}