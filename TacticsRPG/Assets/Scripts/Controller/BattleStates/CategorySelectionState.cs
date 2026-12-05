using System.Collections.Generic;
using System.Linq;

// Lists the ability categories the actor's job has.
// A category with a single ability (e.g. Attack) goes straight to targeting.
public class CategorySelectionState : BaseAbilityMenuState
{
    List<AbilityCategory> categories = new List<AbilityCategory>();

    protected override void LoadMenu()
    {
        menuTitle = "Action";
        categories = turn.actor.Abilities
            .Where(a => a != null)
            .Select(a => a.category)
            .Distinct()
            .OrderBy(c => c)
            .ToList();
        menuOptions = categories.Select(c => c.ToString()).ToList();
        if (menuOptions.Count == 0)
            menuOptions.Add("(none)");
        abilityMenuPanelController.Show(menuTitle, menuOptions);
        if (categories.Count == 0)
            abilityMenuPanelController.SetLocked(0, true);
    }

    protected override void Confirm()
    {
        int index = abilityMenuPanelController.selection;
        if (index < 0 || index >= categories.Count)
            return;

        AbilityCategory category = categories[index];
        List<Ability> abilities = turn.actor.Abilities.Where(a => a != null && a.category == category).ToList();
        if (abilities.Count == 1)
        {
            if (!ActionSelectionState.CanAfford(turn.actor, abilities[0]))
                return;
            turn.ability = abilities[0];
            owner.ChangeState<AbilityTargetState>();
        }
        else
        {
            ActionSelectionState.category = category;
            owner.ChangeState<ActionSelectionState>();
        }
    }

    protected override void Cancel()
    {
        owner.ChangeState<CommandSelectionState>();
    }
}
