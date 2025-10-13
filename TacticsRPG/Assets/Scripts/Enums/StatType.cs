using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum StatType
{
    // Basic Stats
    Level,
    EXP,
    HP,
    MHP,    // Max Hit Points
    MP,
    MMP,    // Max Magic Points
    
    // Primary Attributes
    ATK,    // Physical Attack
    DEF,    // Physical Defense
    MAT,    // Magic Attack
    MDF,    // Magic Defense
    INT,    // Intelligence
    RES,    // Status Resistance
    SPD,    // Speed
    MOV,    // Movement Range
    JMP,    // Jump Height
    
    // Secondary Stats
    CTR,    // Counter
    AVD,    // Avoid
    ACC,    // Accuracy
    EVA,    // Evasion
    CRT,    // Critical
    Count   // For array sizing
}

public enum StatModType
{
    Flat,
    Percentage
}