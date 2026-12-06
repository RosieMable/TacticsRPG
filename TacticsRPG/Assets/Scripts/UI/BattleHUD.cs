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
    readonly List<Unit> stale = new List<Unit>();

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

    public void ShowMessage(string text)
    {
        messageLabel.text = text;
        messageUntil = Time.time + MessageDuration;
    }

    void LateUpdate()
    {
        Unit actor = owner.turn.actor;
        turnLabel.text = actor != null ? $"Turn: {actor.name} ({(actor.job != null ? actor.job.jobName : "-")})" : "";
        turnLabel.color = actor != null && actor.allegiance == Allegiance.Enemy ? EnemyColor : HeroColor;
        if (Time.time > messageUntil)
            messageLabel.text = "";

        UpdateUnitLabels();
    }

    void UpdateUnitLabels()
    {
        Camera cam = Camera.main;
        IReadOnlyList<Unit> units = owner.units;
        for (int i = 0; i < units.Count; ++i)
        {
            Unit unit = units[i];
            if (unit == null)
                continue;
            if (!unitLabels.TryGetValue(unit, out TextMeshProUGUI label))
            {
                label = CreateLabel(unit.name, 15, TextAlignmentOptions.Center);
                label.rectTransform.sizeDelta = new Vector2(160f, 24f);
                label.color = unit.allegiance == Allegiance.Enemy ? EnemyColor : HeroColor;
                unitLabels[unit] = label;
            }

            Stats stats = unit.GetComponent<Stats>();
            label.text = $"{unit.name} {stats[StatType.HP]}/{stats[StatType.MHP]}";

            if (cam == null)
                continue;
            Vector3 screen = cam.WorldToScreenPoint(unit.transform.position + Vector3.up * 1.2f);
            if (cam.targetTexture != null)   // pixel-art camera renders to a smaller texture
                screen *= (float)Screen.height / cam.targetTexture.height;
            label.enabled = screen.z > 0f;
            label.rectTransform.position = new Vector3(screen.x, screen.y, 0f);
        }

        // Drop labels of units that left the battle
        stale.Clear();
        foreach (var pair in unitLabels)
            if (pair.Key == null || pair.Key.IsKO)
                stale.Add(pair.Key);
        foreach (Unit unit in stale)
        {
            Destroy(unitLabels[unit].gameObject);
            unitLabels.Remove(unit);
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
