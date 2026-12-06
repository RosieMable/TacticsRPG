using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatPanelController : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI unitNameText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI mpText;
    public TextMeshProUGUI expText;
    public Image avatarImage;
    public GameObject panel;

    Unit currentUnit;
    Stats currentStats;

    void Start()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    void OnDisable()
    {
        Hide();
    }

    public void DisplayUnit(Unit unit)
    {
        if (currentStats != null)
            currentStats.Changed -= OnStatChanged;

        currentUnit = unit;
        currentStats = unit != null ? unit.GetComponent<Stats>() : null;
        
        if (panel != null)
            panel.SetActive(unit != null);

        if (unit != null && currentStats != null)
        {
            UpdateDisplay();
            currentStats.Changed += OnStatChanged;
        }
    }

    public void Hide()
    {
        if (currentStats != null)
            currentStats.Changed -= OnStatChanged;

        currentUnit = null;
        currentStats = null;
        
        if (panel != null)
            panel.SetActive(false);
    }

    void UpdateDisplay()
    {
        if (currentUnit == null || currentStats == null) return;

        // Update unit name
        if (unitNameText != null)
            unitNameText.text = currentUnit.name;

        // Update level
        if (levelText != null && currentStats.Contains(StatType.Level))
            levelText.text = "LV " + currentStats[StatType.Level];

        // Update HP
        if (hpText != null && currentStats.Contains(StatType.HP))
        {
            hpText.text = $"HP: {currentStats[StatType.HP]}/{currentStats[StatType.MHP]}";
        }

        // Update MP
        if (mpText != null && currentStats.Contains(StatType.MP))
        {
            mpText.text = $"MP: {currentStats[StatType.MP]}/{currentStats[StatType.MMP]}";
        }

        // Update EXP
        if (expText != null && currentStats.Contains(StatType.EXP))
        {
            int exp = currentStats[StatType.EXP];
            int level = currentStats[StatType.Level];
            int expNeeded = Rank.ExperienceForLevel(level + 1);
            expText.text = $"EXP: {exp}/{expNeeded}";
        }

        // Update avatar (if you have sprites for different units)
        if (avatarImage != null)
        {
            // Set avatar sprite based on unit type or leave default
        }
    }

    void OnStatChanged(Stats sender, StatType type, int oldValue, int newValue)
    {
        UpdateDisplay();
    }
}