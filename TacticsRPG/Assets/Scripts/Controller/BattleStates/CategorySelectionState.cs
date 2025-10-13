using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CategorySelectionState : BaseAbilityMenuState
{
    protected override void LoadMenu()
    {
        if (menuOptions == null)
        {
            menuTitle = "Action";
            menuOptions = new List<string>();
            menuOptions.Add("Attack");
            menuOptions.Add("White Magic");
            menuOptions.Add("Black Magic");
        }

        abilityMenuPanelController.Show(menuTitle, menuOptions);
    }

    protected override void Confirm()
    {
        switch (abilityMenuPanelController.selection)
        {
            case 0: // Attack
                Attack();
                break;
            case 1: // White Magic
                SetCategory(0);
                break;
            case 2: // Black Magic
                SetCategory(1);
                break;
        }
    }

    void Attack()
    {
        owner.turn.hasUnitActed = true;
        if (owner.turn.hasUnitMoved)
            owner.turn.lockMove = true;
        owner.ChangeState<AbilityTargetState>();
    }

    void SetCategory (int index)
	{
		ActionSelectionState.category = index;
		owner.ChangeState<ActionSelectionState>();
	}

    protected override void Cancel()
    {
        owner.ChangeState<CommandSelectionState>();
    }
}
