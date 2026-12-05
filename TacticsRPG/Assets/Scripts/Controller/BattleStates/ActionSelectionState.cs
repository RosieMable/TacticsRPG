using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Lists the actor's abilities in the chosen category; abilities without enough MP are locked.
public class ActionSelectionState : BaseAbilityMenuState
{
    public static AbilityCategory category;

    // Domain reload is disabled: reset the menu category on each play.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => category = AbilityCategory.Attack;

    List<Ability> abilities = new List<Ability>();

    public static bool CanAfford(Unit unit, Ability ability)
    {
        Stats stats = unit.GetComponent<Stats>();
        return stats != null && stats.GetStatValue(StatType.MP) >= ability.mpCost;
    }

    protected override void LoadMenu()
    {
        menuTitle = category.ToString();
        abilities = turn.actor.Abilities.Where(a => a != null && a.category == category).ToList();
        menuOptions = abilities.Select(a => a.mpCost > 0 ? $"{a.abilityName} ({a.mpCost})" : a.abilityName).ToList();
        abilityMenuPanelController.Show(menuTitle, menuOptions);
        for (int i = 0; i < abilities.Count; ++i)
            abilityMenuPanelController.SetLocked(i, !CanAfford(turn.actor, abilities[i]));
    }

    protected override void Confirm()
    {
        int index = abilityMenuPanelController.selection;
        if (index < 0 || index >= abilities.Count || !CanAfford(turn.actor, abilities[index]))
            return;
        turn.ability = abilities[index];
        owner.ChangeState<AbilityTargetState>();
    }

    protected override void Cancel()
    {
        owner.ChangeState<CategorySelectionState>();
    }
}
