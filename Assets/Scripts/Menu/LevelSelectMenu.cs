// Fletcher Johnson
// 12/9/2026
// Main menu Level Select (opened by Continue). Builds its UI in code, like SettingsMenu.
//   var levels = LevelSelectMenu.Create(canvasTransform, theme);
//   levels.LevelChosen += scene => ...;   levels.Closed += ...;   levels.Open();
// The owner handles Esc / gamepad B by calling Close(), so only one script reacts to the key.
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Cream box with Practice on top and one column per world under it (Ice | Forest | Cliffs), each level with its
/// best time. Levels unlock in order (GameProgress), like the pause menu's Level Select. The level you last played
/// is selected when it opens, so Continue + Enter still picks up where you left off.
/// </summary>
public class LevelSelectMenu : MonoBehaviour
{
    /// <summary>Runs after Close() (Back button or Esc).</summary>
    public event Action Closed;
    /// <summary>Runs with the scene name when an unlocked level is clicked. The owner loads it.</summary>
    public event Action<string> LevelChosen;

    public bool IsOpen => gameObject.activeSelf;

    const string PracticeScene = "Practice";   // GameProgress.FirstLevel; not timed, so not in BestTimes.Levels
    const int PerColumn = 3;                     // levels per world
    const float ColumnGap = 370f, RowGap = 130f;

    SettingsTheme theme;
    Button backButton;
    bool chosen;   // a level is loading (the menu is fading out): ignore Back / Esc
    readonly List<string> scenes = new List<string>();                 // Practice, then BestTimes.Levels
    readonly List<Button> buttons = new List<Button>();                // same order
    readonly List<TextMeshProUGUI> labels = new List<TextMeshProUGUI>(); // best time / lock text under each button

    // ------------------------------------------------------------------ public

    public static LevelSelectMenu Create(Transform parent, SettingsTheme theme)
    {
        var rect = UI("Level Select", parent);
        Stretch(rect);

        // Full-screen image: dims the menu behind and stops clicks reaching it
        var blocker = rect.gameObject.AddComponent<Image>();
        blocker.color = theme.overlay;

        // Hidden while building: MenuButtonFx remembers each label's resting spot when it first wakes up,
        // so it has to wake up after the buttons are finished (the first time the panel opens)
        rect.gameObject.SetActive(false);
        var menu = rect.gameObject.AddComponent<LevelSelectMenu>();
        menu.theme = theme;
        menu.Build();
        return menu;
    }

    public void Open()
    {
        chosen = false;
        Refresh();
        gameObject.SetActive(true);
        transform.SetAsLastSibling(); // draw over the menu it opened from

        // Select the level you last played (if it's open), otherwise the latest unlocked one
        int pick = scenes.IndexOf(GameProgress.LastLevel);
        if (pick < 0 || !buttons[pick].interactable)
            for (int i = buttons.Count - 1; i >= 0; i--)
                if (buttons[i].interactable) { pick = i; break; }
        Select(pick >= 0 ? buttons[pick] : backButton);
    }

    public void Close()
    {
        if (!IsOpen || chosen) return;
        gameObject.SetActive(false);
        Closed?.Invoke();
    }

    // ------------------------------------------------------------------ building

    void Build()
    {
        int columns = (BestTimes.Levels.Length + PerColumn - 1) / PerColumn;
        var box = Img("Box", transform, theme.sprite, theme.panel);
        Center(box.rectTransform, Vector2.zero, new Vector2(Mathf.Max(760f, columns * ColumnGap + 60f), 780f));

        var title = Text(box.transform, "Title", "LEVEL SELECT", 60f, theme.title, FontStyles.Bold);
        title.characterSpacing = 4f;
        Center(title.rectTransform, new Vector2(0f, 330f), new Vector2(700f, 90f));

        // Practice on its own row at the top, then the worlds in columns (BestTimes.Levels order)
        AddLevel(box.transform, PracticeScene, GameProgress.DisplayName(PracticeScene), new Vector2(0f, 240f));
        for (int i = 0; i < BestTimes.Levels.Length; i++)
        {
            float x = (i / PerColumn - (columns - 1) / 2f) * ColumnGap;
            float y = 100f - (i % PerColumn) * RowGap;
            AddLevel(box.transform, BestTimes.Levels[i].sceneName, BestTimes.Levels[i].displayName, new Vector2(x, y));
        }

        backButton = MakeButton(box.transform, "Back", "BACK", new Vector2(0f, -310f), new Vector2(240f, 64f), Close);
    }

    void AddLevel(Transform box, string scene, string displayName, Vector2 at)
    {
        Button button = MakeButton(box, displayName, displayName.ToUpper(), at, new Vector2(320f, 64f), () =>
        {
            if (chosen || !GameProgress.IsUnlocked(scene)) return;
            chosen = true;
            LevelChosen?.Invoke(scene);
        });

        var label = Text(box, "Best Time", "", 24f, new Color(theme.text.r, theme.text.g, theme.text.b, 0.7f), FontStyles.Italic);
        Center(label.rectTransform, at + new Vector2(0f, -52f), new Vector2(360f, 36f));

        scenes.Add(scene);
        buttons.Add(button);
        labels.Add(label);
    }

    // Best times and locks change between visits, so re-read them every time it opens
    void Refresh()
    {
        for (int i = 0; i < scenes.Count; i++)
        {
            string scene = scenes[i];
            bool unlocked = GameProgress.IsUnlocked(scene);
            buttons[i].interactable = unlocked;   // MenuButtonFx fades it while locked

            string text;
            if (!unlocked) text = "Finish " + GameProgress.DisplayName(GameProgress.PreviousLevel(scene)) + " first";
            else if (!BestTimes.IsLevel(scene)) text = "Tutorial";
            else text = BestTimes.TryGet(scene, out float best) ? "Best: " + BestTimes.Format(best) : "Best: --:--";
            if (unlocked && scene == GameProgress.LastLevel) text = "Last played  -  " + text;
            labels[i].text = text;
        }
        LinkNavigation();
    }

    // Arrow keys / a gamepad move round the grid (and never out to the main menu buttons behind it):
    // up and down within a world's column, left and right between columns, Practice above, Back below.
    // Locked levels are skipped.
    void LinkNavigation()
    {
        int columns = (BestTimes.Levels.Length + PerColumn - 1) / PerColumn;
        Button practice = buttons[0].interactable ? buttons[0] : null;

        // the unlocked buttons in column c, top to bottom
        List<Button> Column(int c)
        {
            var list = new List<Button>();
            for (int row = 0; row < PerColumn; row++)
            {
                int i = 1 + c * PerColumn + row;
                if (i < buttons.Count && buttons[i].interactable) list.Add(buttons[i]);
            }
            return list;
        }
        // the unlocked button nearest `row` in the nearest column from c going `step` (-1 left, +1 right)
        Button Beside(int c, int row, int step)
        {
            for (int other = c + step; other >= 0 && other < columns; other += step)
            {
                Button best = null;
                int bestGap = int.MaxValue;
                for (int r = 0; r < PerColumn; r++)
                {
                    int i = 1 + other * PerColumn + r;
                    if (i >= buttons.Count || !buttons[i].interactable) continue;
                    int gap = Mathf.Abs(r - row);
                    if (gap < bestGap) { best = buttons[i]; bestGap = gap; }
                }
                if (best != null) return best;
            }
            return null;
        }
        // the middle column's buttons, or the first column that has any
        List<Button> middle = Column(columns / 2);
        for (int c = 0; middle.Count == 0 && c < columns; c++) middle = Column(c);

        for (int c = 0; c < columns; c++)
        {
            var col = Column(c);
            for (int k = 0; k < col.Count; k++)
            {
                int row = (buttons.IndexOf(col[k]) - 1) % PerColumn;
                col[k].navigation = new Navigation
                {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = k > 0 ? col[k - 1] : (practice != null ? practice : null),
                    selectOnDown = k < col.Count - 1 ? col[k + 1] : backButton,
                    selectOnLeft = Beside(c, row, -1),
                    selectOnRight = Beside(c, row, +1),
                };
            }
        }

        Button top = middle.Count > 0 ? middle[0] : backButton;
        Button bottom = middle.Count > 0 ? middle[middle.Count - 1] : practice;
        if (practice != null)
            practice.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnDown = top };
        backButton.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = bottom };
    }

    Button MakeButton(Transform parent, string name, string label, Vector2 at, Vector2 size, UnityEngine.Events.UnityAction onClick)
    {
        var image = Img(name + " Button", parent, theme.sprite, Color.white);
        Center(image.rectTransform, at, size);
        var group = image.gameObject.AddComponent<CanvasGroup>();

        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        // image.color is white, so these colour-tint states are the button's actual colours
        var colors = button.colors;
        colors.normalColor = new Color(theme.button.r, theme.button.g, theme.button.b, 0.94f);
        colors.highlightedColor = theme.buttonHover;
        colors.selectedColor = theme.buttonHover;
        colors.pressedColor = theme.buttonPressed;
        colors.disabledColor = new Color(theme.button.r, theme.button.g, theme.button.b, 0.6f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        button.colors = colors;
        button.onClick.AddListener(onClick);

        var text = Text(image.transform, "Label", label, 30f, theme.buttonText, FontStyles.Bold);
        text.characterSpacing = 4f;

        // Same hover / select animation and tick as the main menu's buttons
        var fx = image.gameObject.AddComponent<MenuButtonFx>();
        fx.label = text.rectTransform;
        fx.group = group;
        fx.labelSlide = 0f;
        fx.sfx = theme.sfx;
        fx.hoverSound = theme.changeSound;
        return button;
    }

    // ------------------------------------------------------------------ UI helpers

    static void Select(Button button)
    {
        if (button == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null); // clear first so the button always gets OnSelect
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    static RectTransform UI(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    /// Image child. A sprite is drawn 9-sliced with the main menu buttons' corner size, so it never stretches.
    static Image Img(string name, Transform parent, Sprite sprite, Color color)
    {
        var image = UI(name, parent).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        if (sprite != null)
        {
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 0.6f;
        }
        return image;
    }

    /// Centred TMP label that fills its parent. No wrapping, and no raycasts so clicks reach the button underneath.
    static TextMeshProUGUI Text(Transform parent, string name, string value, float size, Color color, FontStyles style)
    {
        var r = UI(name, parent);
        Stretch(r);
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = value;
        t.fontSize = size;
        t.color = color;
        t.fontStyle = style;
        t.horizontalAlignment = HorizontalAlignmentOptions.Center;
        t.verticalAlignment = VerticalAlignmentOptions.Middle;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.raycastTarget = false;
        return t;
    }

    /// Puts r's centre at `at` from its parent's centre.
    static void Center(RectTransform r, Vector2 at, Vector2 size)
    {
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
        r.sizeDelta = size;
        r.anchoredPosition = at;
    }

    static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }
}
