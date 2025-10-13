using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AbilityMenuEntry : MonoBehaviour
{
    [SerializeField] Image bullet;
    [SerializeField] Sprite normalSprite;
    [SerializeField] Sprite selectedSprite;
    [SerializeField] Sprite disabledSprite;
    [SerializeField] TextMeshProUGUI label;
    [SerializeField] Outline outline;

    private void Awake()
    {
        outline = this.GetComponentInChildren<Outline>();
    }

    public string Title
    {
        get { return label != null ? label.text : ""; }
        set { 
            if (label != null) 
                label.text = value;
            else
                Debug.LogError("Label is null in AbilityMenuEntry. Make sure the TextMeshProUGUI component is assigned in the prefab.");
        }
    }

    [System.Flags]
    enum States
    {
        None = 0,
        Selected = 1 << 0,
        Locked = 1 << 1
    }

    States State
    {
        get { return state; }
        set
        {
            if (state == value)
                return;
            state = value;

            if (IsLocked)
            {
                if (bullet != null) bullet.sprite = disabledSprite;
                if (label != null) label.color = Color.gray;
                if (outline != null) outline.effectColor = new Color32(20, 36, 44, 255);
            }
            else if (IsSelected)
            {
                if (bullet != null) bullet.sprite = selectedSprite;
                if (label != null) label.color = new Color32(249, 210, 118, 255);
                if (outline != null) outline.effectColor = new Color32(255, 160, 72, 255);
            }
            else
            {
                if (bullet != null) bullet.sprite = normalSprite;
                if (label != null) label.color = Color.white;
                if (outline != null) outline.effectColor = new Color32(20, 36, 44, 255);
            }
        }
    }
    States state;
    public bool IsLocked
    {
        get { return (State & States.Locked) != States.None; }
        set
        {
            if (value)
                State |= States.Locked;
            else
                State &= ~States.Locked;
        }
    }
    public bool IsSelected
    {
        get { return (State & States.Selected) != States.None; }
        set
        {
            if (value)
                State |= States.Selected;
            else
                State &= ~States.Selected;
        }
    }

    public void Reset()
    {
        State = States.None;
    }
}
