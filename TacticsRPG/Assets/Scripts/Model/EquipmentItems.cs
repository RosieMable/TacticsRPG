using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Weapon")]
public class Weapon : Item
{
    void Reset() { itemType = ItemType.Weapon; }
    void OnValidate() { itemType = ItemType.Weapon; }
}

[CreateAssetMenu(menuName = "RPG/Armor")]
public class Armor : Item
{
    void Reset() { itemType = ItemType.Armor; }
    void OnValidate() { itemType = ItemType.Armor; }
}

[CreateAssetMenu(menuName = "RPG/Accessory")]
public class Accessory : Item
{
    void Reset() { itemType = ItemType.Accessory; }
    void OnValidate() { itemType = ItemType.Accessory; }
}