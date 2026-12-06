using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AbilityMenuPanelController : MonoBehaviour
{
    const string ShowKey = "Show";
    const string HideKey = "Hide";
    const string EntryPoolKey = "AbilityMenuPanel.Entry";
    const int MenuCount = 4;

    [SerializeField] GameObject entryPrefab;
    [SerializeField] TextMeshProUGUI titleLabel;
    [SerializeField] PanelPosition panel;
    [SerializeField] GameObject canvas;
    List<AbilityMenuEntry> menuEntries = new List<AbilityMenuEntry>(MenuCount);
    public int selection { get; private set; }

    void Awake()
    {
        Debug.Assert(entryPrefab != null && entryPrefab.GetComponent<AbilityMenuEntry>() != null, "entryPrefab must have an AbilityMenuEntry", this);
        Debug.Assert(titleLabel != null, "titleLabel not assigned", this);
        Debug.Assert(panel != null, "panel not assigned", this);
        Debug.Assert(canvas != null, "canvas not assigned", this);
        GameObjectPoolController.AddEntry(EntryPoolKey, entryPrefab, MenuCount, int.MaxValue);
    }

    // Menu entries come from and return to the pool
    AbilityMenuEntry Dequeue()
    {
        AbilityMenuEntry entry = GameObjectPoolController.Dequeue(EntryPoolKey).GetComponent<AbilityMenuEntry>();
        entry.transform.SetParent(panel.transform, false);
        entry.transform.localScale = Vector3.one;
        entry.gameObject.SetActive(true);
        entry.Reset();
        return entry;
    }

    void Enqueue(AbilityMenuEntry entry)
    {
        GameObjectPoolController.Enqueue(entry.GetComponent<Poolable>());
    }

    void Clear()
    {
        for (int i = menuEntries.Count - 1; i >= 0; i--)
            Enqueue(menuEntries[i]);
        menuEntries.Clear();
    }

    // Panel starts hidden and disabled
    void Start()
    {
        panel.SetPosition(HideKey, false);
        canvas.SetActive(false);
    }

    //Show Menu through game events - Animation to in
    Tweener TogglePos(string pos)
    {
        Tweener t = panel.SetPosition(pos, true);
        t.easingControl.duration = 0.5f;
        t.easingControl.equation = EasingEquations.EaseOutQuad;
        return t;
    }

    // Menu appears, one entry is always highlighted as Selected
    bool SetSelection(int value)
    {
        if (value < 0 || value >= menuEntries.Count || menuEntries[value].IsLocked)
            return false;

        if (selection >= 0 && selection < menuEntries.Count)
            menuEntries[selection].IsSelected = false;

        selection = value;
        menuEntries[selection].IsSelected = true;
        return true;
    }

    #region Public Methods

    //Methods for the menu controller to select previous or next entry in the list
    // Loop to check adjacent entry is locked or not, modulus operator to have the index calue to wrap
    public void Next()
    {
        if (menuEntries.Count == 0) return;
        
        for (int i = selection + 1; i < selection + menuEntries.Count; ++i)
        {
            int index = i % menuEntries.Count;
            if (SetSelection(index))
                break;
        }
    }

    public void Previous()
    {
        if (menuEntries.Count == 0) return;
        
        for (int i = selection - 1 + menuEntries.Count; i > selection; --i)
        {
            int index = i % menuEntries.Count;
            if (SetSelection(index))
                break;
        }
    }

    //Load and Display menu
    // Title -> Title to display in the header
    //Options -> Strings to display for each entry in the menu
    public void Show(string title, List<string> options)
    {
        canvas.SetActive(true);
        Clear();
        
        titleLabel.text = title;

        for (int i = 0; i < options.Count; ++i)
        {
            AbilityMenuEntry entry = Dequeue();
            entry.Title = options[i];
            menuEntries.Add(entry);
        }

        if (menuEntries.Count > 0)
            SetSelection(0);

        TogglePos(ShowKey);
    }

    //Specify some of the menu entries are locked
    public void SetLocked(int index, bool value)
    {
        if(index < 0 || index >= menuEntries.Count) return;

        menuEntries[index].IsLocked = value;
        if(value && selection == index)
            Next();
    }

    // Hide - after menu selection (it happens with Fire1 input in Input Settings), dismiss the panel
    public void Hide()
    {
        Tweener t = TogglePos(HideKey);
        t.easingControl.completedEvent += delegate (object sender, System.EventArgs e)
        {
            if (panel.currentPosition == panel[HideKey])
            {
                Clear();
                canvas.SetActive(false);
            }
        };
    }

    #endregion
}
