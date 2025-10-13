using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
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

    private void Awake()
    {
        //Configure pool manager to generate menu entries
        if (entryPrefab == null)
        {
            Debug.LogError("entryPrefab is null! Make sure to assign the AbilityMenuEntry prefab in the inspector.");
            return;
        }
        
        if (entryPrefab.GetComponent<AbilityMenuEntry>() == null)
        {
            Debug.LogError("entryPrefab does not have an AbilityMenuEntry component! Make sure the prefab has the correct component attached.");
            return;
        }
        
        bool success = GameObjectPoolController.AddEntry(EntryPoolKey, entryPrefab, MenuCount, int.MaxValue);
        if (!success)
        {
            Debug.LogWarning($"Pool entry '{EntryPoolKey}' already exists or failed to create.");
        }
        else
        {
            Debug.Log($"Successfully added pool entry '{EntryPoolKey}' with prefab: {entryPrefab.name}");
        }
    }

    //Methods to get and return menu entries to the pool manager
    AbilityMenuEntry Dequeue()
    {
        Poolable p = GameObjectPoolController.Dequeue(EntryPoolKey);
        if (p == null)
        {
            Debug.LogError($"Failed to dequeue poolable object for key: {EntryPoolKey}. Make sure the prefab has been added to the pool.");
            return null;
        }
        
        AbilityMenuEntry entry = p.GetComponent<AbilityMenuEntry>();
        if (entry == null)
        {
            Debug.LogError($"Pooled object does not have AbilityMenuEntry component. Make sure the prefab has the correct component.");
            return null;
        }
        
        if (panel == null || panel.transform == null)
        {
            Debug.LogError("Panel or panel.transform is null. Make sure the panel is properly assigned in the inspector.");
            return null;
        }
        
        entry.transform.SetParent(panel.transform, false);
        entry.transform.localScale = Vector3.one;
        entry.gameObject.SetActive(true);  // Ensure the pooled object is active
        entry.Reset();
        return entry;
    }

    void Enqueue (AbilityMenuEntry entry)
    {
        if (entry == null)
        {
            Debug.LogWarning("Trying to enqueue null AbilityMenuEntry");
            return;
        }
        
        Poolable p = entry.GetComponent<Poolable>();
        if (p == null)
        {
            Debug.LogError("AbilityMenuEntry does not have a Poolable component");
            return;
        }
        
        GameObjectPoolController.Enqueue(p);
    }

    //Method to clear the menu
    void Clear()
    {
        for (int i = menuEntries.Count - 1; i >= 0; i--)
        {
            if (menuEntries[i] != null)
                Enqueue(menuEntries[i]);
        }
        menuEntries.Clear();
    }

    //Validate all required components are assigned
    void ValidateComponents()
    {
        bool isValid = true;
        
        if (entryPrefab == null)
        {
            Debug.LogError("AbilityMenuPanelController: entryPrefab is not assigned!", this);
            isValid = false;
        }
        
        if (titleLabel == null)
        {
            Debug.LogError("AbilityMenuPanelController: titleLabel is not assigned!", this);
            isValid = false;
        }
        
        if (panel == null)
        {
            Debug.LogError("AbilityMenuPanelController: panel is not assigned!", this);
            isValid = false;
        }
        
        if (canvas == null)
        {
            Debug.LogError("AbilityMenuPanelController: canvas is not assigned!", this);
            isValid = false;
        }
        
        if (isValid)
        {
            Debug.Log("AbilityMenuPanelController: All components properly assigned!", this);
        }
    }

    //Start - Panel hidden and disabled
    private void Start()
    {
        ValidateComponents();
        
        if (panel != null)
            panel.SetPosition(HideKey, false);
        if (canvas != null)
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
        // Check if menuEntries list is empty or index is out of bounds
        if (menuEntries == null || menuEntries.Count == 0)
        {
            Debug.LogWarning("Cannot set selection: menuEntries list is empty");
            return false;
        }
        
        if (value < 0 || value >= menuEntries.Count)
        {
            Debug.LogWarning($"Cannot set selection: index {value} is out of range (0-{menuEntries.Count - 1})");
            return false;
        }
        
        //Don't select entries that are locked
        if (menuEntries[value].IsLocked)
            return false;

        //Deselect the previously selected entry
        if (selection >= 0 && selection < menuEntries.Count)
            menuEntries[selection].IsSelected = false;

        selection = value;

        // Select the new entry
        if(selection >= 0 && selection < menuEntries.Count)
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
        
        if (titleLabel != null)
            titleLabel.text = title;
        else
            Debug.LogError("titleLabel is null. Make sure it's assigned in the inspector.");
            
        for (int i = 0; i < options.Count; ++i)
        {
            AbilityMenuEntry entry = Dequeue();
            if (entry != null)
            {
                entry.Title = options[i];
                menuEntries.Add(entry);
            }
            else
            {
                Debug.LogError($"Failed to create menu entry for option: {options[i]}");
            }
        }

        // Only set selection if we have menu entries
        if (menuEntries.Count > 0)
        {
            SetSelection(0);
        }
        else
        {
            Debug.LogError("No menu entries were created! Check prefab assignments and pool configuration.");
        }
        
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
