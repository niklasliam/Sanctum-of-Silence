using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Will create the same controls page for the start of the game
/// and for the pause menu.
/// </summary>
public class ControlsPanel
{
    private readonly GameObject panel;
    private readonly Button returnButton;
    private readonly TextMeshProUGUI hint;
    private static readonly Color TextColor = new Color32(239, 233, 220, 255);
    private static readonly Color Red = new Color32(255, 164, 138, 255);

    public bool IsOpen => panel.activeSelf;

    public ControlsPanel(Transform canvas, UnityAction close)
    {
        panel = new GameObject("Controls", typeof(RectTransform));
        panel.SetActive(false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.SetParent(canvas, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        MenuBlur.AddBackground(panel);

        AddText("THE SANCTUM OF SILENCE", 0, 386, 23, Red).characterSpacing = 9;
        AddText("Controls", 0, 308, 68, TextColor);
        AddImage(panel.transform, "Divider", 0, 8, 2, 414, new Color(1, 1, 1, 0.18f));

        AddColumn(-407, "MOUSE & KEYBOARD", new[] { "W A S D", "Mouse", "E", "F", "Esc" });
        AddColumn(407, "CONTROLLER", new[] { "Left stick", "Right stick", "RT / R2", "LT / L2", "Menu / Options" });

        returnButton = AddButton(panel.transform, "Back", -310, close);
        hint = AddText("", 0, -394, 23, TextColor);
    }

    /// <summary>
    /// Shows the input for every action on the fitting side of the screen.
    /// </summary>
    private void AddColumn(float x, string device, string[] inputs)
    {
        string[] actions = { "Move", "Look around", "Interact / close note", "Flashlight", "Pause" };
        AddText(device, x, 180, 30, Red).characterSpacing = 4;
        for (int i = 0; i < actions.Length; i++)
        {
            float y = 110 - i * 75;
            AddImage(panel.transform, actions[i], x, y, 675, 66, new Color(0, 0, 0, 0.64f));
            AddText(actions[i], x - 140, y, 29, TextColor, 342).alignment = TextAlignmentOptions.MidlineLeft;
            AddText(inputs[i], x + 178, y, 28, TextColor, 265).alignment = TextAlignmentOptions.MidlineRight;
        }
    }

    public void Show(bool introduction)
    {
        panel.SetActive(true);
        returnButton.GetComponentInChildren<TextMeshProUGUI>().text = introduction ? "Continue" : "Back";
        hint.text = introduction ? "Enter / A   •   Start now" : "Esc / Menu   •   Back to pause";
        returnButton.Select();
    }

    public void Hide()
    {
        panel.SetActive(false);
    }

    private TextMeshProUGUI AddText(string text, float x, float y, float size, Color color, float width = 750)
    {
        TextMeshProUGUI label = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        Place(label.rectTransform, panel.transform, x, y, width, size * 1.4f);
        label.text = text;
        label.color = color;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        return label;
    }

    private static Image AddImage(Transform parent, string name, float x, float y, float width, float height, Color color)
    {
        Image image = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
        Place(image.rectTransform, parent, x, y, width, height);
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static void Place(RectTransform rect, Transform parent, float x, float y, float width, float height)
    {
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * 0.5f;
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, y);
    }

    public static Button AddButton(Transform parent, string text, float y, UnityAction action)
    {
        Image image = AddImage(parent, text + " Button", 0, y, 380, 72, Color.white);
        image.raycastTarget = true;
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        TextMeshProUGUI label = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        Place(label.rectTransform, button.transform, 0, 0, 370, 70);
        label.text = text;
        StyleButton(button, y);
        return button;
    }

    /// <summary>
    /// Keeps the title and volume controls in the same position in both menus.
    /// </summary>
    public static void StyleTitle(TextMeshProUGUI label, string title, float y, float size)
    {
        RectTransform rect = label.rectTransform;
        rect.localScale = Vector3.one;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * 0.5f;
        rect.anchoredPosition = new Vector2(0, y);
        rect.sizeDelta = new Vector2(1700, size * 1.6f);
        label.margin = Vector4.zero;
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = size;
        label.color = TextColor;
        label.text = title;
        label.raycastTarget = false;
    }

    public static void StyleOptions(GameObject panel)
    {
        foreach (TextMeshProUGUI label in panel.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (label.text == "Options") StyleTitle(label, "Options", 260, 100);
            if (label.text.StartsWith("Adjust Volume"))
            {
                label.font = TMP_Settings.defaultFontAsset;
                StyleTitle(label, "Volume", 83, 34);
            }
            if (label.text.StartsWith("Controls") || label.text.StartsWith("Mouse and Keyboard"))
            {
                label.gameObject.SetActive(false);
            }
        }

        Slider slider = panel.GetComponentInChildren<Slider>(true);
        slider.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        StyleButton(panel.GetComponentInChildren<Button>(true), -202);
    }

    //Use the same colors for mouse hover and controller selection.
    public static void StyleButton(Button button, float y)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        rect.localScale = Vector3.one;
        rect.anchoredPosition = new Vector2(0, y);
        rect.sizeDelta = new Vector2(380, 72);
        ColorBlock colors = button.colors;
        colors.normalColor = new Color32(26, 29, 33, 225);
        colors.highlightedColor = colors.selectedColor = new Color32(130, 33, 32, 255);
        colors.pressedColor = new Color32(83, 17, 16, 255);
        button.colors = colors;
        TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>(true);
        label.text = label.text.Trim();
        label.font = TMP_Settings.defaultFontAsset;
        label.color = TextColor;
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = 31;
        label.raycastTarget = false;
    }
}
