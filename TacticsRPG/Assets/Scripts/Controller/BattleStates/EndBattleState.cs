using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Shows Victory/Defeat; confirm reloads the battle scene.
public class EndBattleState : BattleState
{
    GameObject panel;

    public override void Enter()
    {
        base.Enter();
        if (abilityMenuPanelController != null)
            abilityMenuPanelController.Hide();
        VictoryResult result = owner.victoryConditions.result;
        panel = CreatePanel(result == VictoryResult.Victory ? "Victory!" : result == VictoryResult.Defeat ? "Defeat" : "Battle Over");
    }

    public override void Exit()
    {
        base.Exit();
        if (panel != null)
            Destroy(panel);
    }

    protected override void OnFire(object sender, InfoEventArgs<int> e)
    {
        if (e.info == 0)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    static GameObject CreatePanel(string title)
    {
        GameObject root = new GameObject("EndBattlePanel", typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        GameObject backdrop = new GameObject("Backdrop", typeof(Image));
        backdrop.transform.SetParent(root.transform, false);
        Image image = backdrop.GetComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.6f);
        Stretch(image.rectTransform);

        AddLabel(root.transform, title, 72, new Vector2(0f, 40f));
        AddLabel(root.transform, "Press Confirm to play again", 28, new Vector2(0f, -40f));
        return root;
    }

    static void AddLabel(Transform parent, string text, float size, Vector2 offset)
    {
        GameObject go = new GameObject("Label", typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI label = go.GetComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.rectTransform.sizeDelta = new Vector2(800f, 100f);
        label.rectTransform.anchoredPosition = offset;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
