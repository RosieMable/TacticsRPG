using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Minimal runtime HUD: whose turn it is, the last action's result,
// and a name/HP label above every unit. Built in code, no scene setup needed.
public class BattleHUD : MonoBehaviour
{
    const float MessageDuration = 2.5f;
    static readonly Color HeroColor = new Color(0.55f, 0.85f, 1f);
    static readonly Color EnemyColor = new Color(1f, 0.55f, 0.5f);

    BattleController owner;
    RectTransform canvasRect;
    TextMeshProUGUI turnLabel;
    TextMeshProUGUI messageLabel;
    float messageUntil;
    readonly Dictionary<Unit, TextMeshProUGUI> unitLabels = new Dictionary<Unit, TextMeshProUGUI>();
    Camera cam;
    bool messageShown;

    void Awake()
    {
        owner = GetComponent<BattleController>();

        GameObject root = new GameObject("BattleHUD", typeof(Canvas), typeof(CanvasScaler));
        root.transform.SetParent(transform, false);
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        canvasRect = (RectTransform)root.transform;

        turnLabel = CreateLabel("Turn", 30, TextAlignmentOptions.TopLeft);
        Anchor(turnLabel.rectTransform, new Vector2(0f, 1f), new Vector2(20f, -15f), new Vector2(700f, 50f));
        messageLabel = CreateLabel("Message", 26, TextAlignmentOptions.Top);
        Anchor(messageLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(1000f, 120f));
    }

    void Start()
    {
        owner.turnOrderController.TurnStarted += OnTurnStarted;
        owner.UnitAdded += OnUnitAdded;
        IReadOnlyList<Unit> units = owner.units;
        for (int i = 0; i < units.Count; ++i)
            OnUnitAdded(units[i]);
    }

    void OnDestroy()
    {
        if (owner == null)
            return;
        if (owner.turnOrderController != null)
            owner.turnOrderController.TurnStarted -= OnTurnStarted;
        owner.UnitAdded -= OnUnitAdded;
        foreach (var pair in unitLabels)
        {
            if (pair.Key == null)
                continue;
            pair.Key.KnockedOut -= OnUnitKnockedOut;
            if (pair.Key.stats != null)
                pair.Key.stats.Changed -= OnStatChanged;
        }
    }

    public void ShowMessage(string text)
    {
        messageLabel.text = text;
        messageUntil = Time.time + MessageDuration;
        messageShown = true;
    }

    void OnTurnStarted(Unit actor)
    {
        turnLabel.text = $"Turn: {actor.name} ({(actor.job != null ? actor.job.jobName : "-")})";
        turnLabel.color = actor.allegiance == Allegiance.Enemy ? EnemyColor : HeroColor;
    }

    void OnUnitAdded(Unit unit)
    {
        if (unit == null || unitLabels.ContainsKey(unit))
            return;
        TextMeshProUGUI label = CreateLabel(unit.name, 15, TextAlignmentOptions.Center);
        label.rectTransform.sizeDelta = new Vector2(160f, 24f);
        label.color = unit.allegiance == Allegiance.Enemy ? EnemyColor : HeroColor;
        unitLabels[unit] = label;
        RefreshLabel(unit, label);
        unit.KnockedOut += OnUnitKnockedOut;
        if (unit.stats != null)
            unit.stats.Changed += OnStatChanged;
    }

    void OnStatChanged(Stats sender, StatType type, int oldValue, int newValue)
    {
        if (type != StatType.HP && type != StatType.MHP)
            return;
        Unit unit = sender.GetComponent<Unit>();
        if (unit != null && unitLabels.TryGetValue(unit, out TextMeshProUGUI label))
            RefreshLabel(unit, label);
    }

    void OnUnitKnockedOut(Unit unit)
    {
        unit.KnockedOut -= OnUnitKnockedOut;
        if (unit.stats != null)
            unit.stats.Changed -= OnStatChanged;
        if (unitLabels.TryGetValue(unit, out TextMeshProUGUI label))
        {
            Destroy(label.gameObject);
            unitLabels.Remove(unit);
        }
    }

    static void RefreshLabel(Unit unit, TextMeshProUGUI label)
    {
        Stats stats = unit.stats;
        label.text = stats != null ? $"{unit.name} {stats[StatType.HP]}/{stats[StatType.MHP]}" : unit.name;
    }

    // Only repositions labels and clears the message once it times out
    void LateUpdate()
    {
        if (messageShown && Time.time > messageUntil)
        {
            messageLabel.text = "";
            messageShown = false;
        }

        if (cam == null)
            cam = Camera.main;
        if (cam == null)
            return;
        foreach (var pair in unitLabels)
        {
            Unit unit = pair.Key;
            if (unit == null)
                continue;
            TextMeshProUGUI label = pair.Value;
            Vector3 screen = cam.WorldToScreenPoint(unit.transform.position + Vector3.up * 1.2f);
            if (cam.targetTexture != null)   // pixel-art camera renders to a smaller texture
                screen *= (float)Screen.height / cam.targetTexture.height;
            label.enabled = screen.z > 0f;
            label.rectTransform.position = new Vector3(screen.x, screen.y, 0f);
        }
    }

    TextMeshProUGUI CreateLabel(string name, float size, TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject(name, typeof(TextMeshProUGUI));
        go.transform.SetParent(canvasRect, false);
        TextMeshProUGUI label = go.GetComponent<TextMeshProUGUI>();
        label.fontSize = size;
        label.alignment = alignment;
        label.outlineWidth = 0.2f;
        label.outlineColor = Color.black;
        label.raycastTarget = false;
        return label;
    }

    static void Anchor(RectTransform rt, Vector2 anchor, Vector2 offset, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = offset;
        rt.sizeDelta = size;
    }
}
