// Settings screen shared by the main menu and the pause menu. Builds its UI in code.
//   var settings = SettingsMenu.Create(canvasTransform, theme);
//   settings.Closed += ...;   settings.Open();
// The owner handles Esc / gamepad B by calling Close(), so only one script reacts to the key.
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Colors, sprite and sounds for the settings screen, so it matches the menu it opens from.</summary>
public class SettingsTheme
{
    public Color overlay = Color.clear;                      // full-screen dim behind the box (clear = none)
    public Color panel = GameUI.PanelColor;
    public Color title = Color.white;
    public Color text = Color.white;
    public Color section = new Color(0.55f, 0.85f, 0.5f);    // AUDIO / CONTROLS / VIDEO headings
    public Color rowSelected = new Color(1f, 1f, 1f, 0.08f);
    public Color track = new Color(1f, 1f, 1f, 0.15f);       // slider background
    public Color fill = GameUI.ButtonHover;                  // slider filled part
    public Color handle = Color.white;
    public Color handleSelected = new Color(0.75f, 1f, 0.7f);
    public Color button = GameUI.ButtonColor;
    public Color buttonHover = GameUI.ButtonHover;
    public Color buttonPressed = GameUI.ButtonPressed;
    public Color buttonText = Color.white;
    public Sprite sprite;                                    // rounded box sprite, or null for flat boxes
    public AudioSource sfx;                                  // plays changeSound (null = no sounds)
    public AudioClip changeSound;                            // tick when a value changes / a button is hovered

    /// <summary>Flat dark green look of the in-game pause menu.</summary>
    public static SettingsTheme Pause() => new SettingsTheme();
}

/// <summary>The settings screen. Made by Create() (MainMenu and PauseMenu each make one); every row reads and
/// writes GameSettings directly, so changes apply immediately.</summary>
public class SettingsMenu : MonoBehaviour
{
    /// <summary>Runs after Close() (Back button or Esc).</summary>
    public event Action Closed;

    public bool IsOpen => gameObject.activeSelf;

    // Layout sizes in canvas units
    const float RowWidth = 900f, RowHeight = 52f, RowGap = 4f, HeaderHeight = 40f;
    const float ControlLeft = -10f, ControlRight = 420f; // x range of the control part of each row
    static readonly string[] OffOn = { "Off", "On" };

    SettingsTheme theme;
    RectTransform panel;
    float cursorY; // where the next row goes, measured down from the top of the panel

    readonly List<Selectable> order = new List<Selectable>(); // rows top to bottom, for keyboard/gamepad
    readonly List<Action> refreshers = new List<Action>();    // re-read every value from GameSettings
    Button resetButton, backButton;
    List<Vector2Int> resolutions = new List<Vector2Int>();
    float lastTick; // Time.unscaledTime of the last tick sound (see Tick)

    // ------------------------------------------------------------------ public

    /// <summary>Builds the screen under parent (stretched to fill it) and leaves it hidden until Open().</summary>
    public static SettingsMenu Create(Transform parent, SettingsTheme theme)
    {
        var rect = UI("Settings Menu", parent);
        Stretch(rect);

        // Full-screen image: dims the menu behind and stops clicks reaching it
        var blocker = rect.gameObject.AddComponent<Image>();
        blocker.color = theme.overlay;

        var menu = rect.gameObject.AddComponent<SettingsMenu>();
        menu.theme = theme;
        menu.Build();
        rect.gameObject.SetActive(false);
        return menu;
    }

    /// <summary>Shows the screen with fresh values and selects the first row for keyboard/gamepad.</summary>
    public void Open()
    {
        RefreshAll();
        gameObject.SetActive(true);
        transform.SetAsLastSibling(); // draw over the panels it opened from

        if (EventSystem.current != null && order.Count > 0)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(order[0].gameObject);
        }
    }

    /// <summary>Saves settings to disk, hides the screen and raises Closed. Does nothing if already closed.</summary>
    public void Close()
    {
        if (!IsOpen) return;
        GameSettings.SaveToDisk();
        gameObject.SetActive(false);
        Closed?.Invoke();
    }

    /// <summary>Hide without saving or raising Closed (used when the owner resets itself).</summary>
    public void Hide() => gameObject.SetActive(false);

    // ------------------------------------------------------------------ building

    void Build()
    {
        var box = Img("Panel", transform, theme.sprite, theme.panel);
        panel = box.rectTransform;
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);

        var title = Text(panel, "Title", "SETTINGS", 60f, theme.title, TextAlignmentOptions.Center, true);
        title.characterSpacing = 4f;
        PlaceTop(title.rectTransform, 0f, -62f, RowWidth, 90f);
        cursorY = -122f;

        Section("AUDIO");
        AddSlider("Master Volume", 0f, 1f, 0.01f, () => GameSettings.MasterVolume, v => GameSettings.MasterVolume = v, Percent);
        AddSlider("Music Volume", 0f, 1f, 0.01f, () => GameSettings.MusicVolume, v => GameSettings.MusicVolume = v, Percent);
        AddSlider("Effects Volume", 0f, 1f, 0.01f, () => GameSettings.SfxVolume, v => GameSettings.SfxVolume = v, Percent);

        Section("CONTROLS");
        AddSlider("Mouse Sensitivity", GameSettings.MinSensitivity, GameSettings.MaxSensitivity, 0.05f,
                  () => GameSettings.MouseSensitivity, v => GameSettings.MouseSensitivity = v, v => v.ToString("0.00") + "x");
        AddToggle("Invert Mouse Y", () => GameSettings.InvertY, on => GameSettings.InvertY = on);
        AddSlider("Field of View", GameSettings.MinFieldOfView, GameSettings.MaxFieldOfView, 1f,
                  () => GameSettings.FieldOfView, v => GameSettings.FieldOfView = v, v => Mathf.RoundToInt(v).ToString());

        Section("VIDEO");
        AddToggle("Fullscreen", () => GameSettings.Fullscreen, on => GameSettings.Fullscreen = on);
        AddCycler("Resolution", ResolutionNames, () => resolutions.IndexOf(GameSettings.Resolution),
                  i => GameSettings.SetResolution(resolutions[i].x, resolutions[i].y));
        AddCycler("Quality", QualityNames, () => GameSettings.QualityLevel, i => GameSettings.QualityLevel = i);
        AddToggle("VSync", () => GameSettings.VSync, on => GameSettings.VSync = on);

        // Bottom buttons
        cursorY -= 22f;
        resetButton = MakeButton("Reset", "RESET", new Vector2(-150f, cursorY - 35f), new Vector2(280f, 70f), OnReset);
        backButton = MakeButton("Back", "BACK", new Vector2(150f, cursorY - 35f), new Vector2(280f, 70f), Close);
        cursorY -= 70f + 36f; // button height + bottom margin

        // Rows were placed from the panel's top edge, so the panel can now be sized to fit them (-cursorY = height)
        panel.sizeDelta = new Vector2(RowWidth + 100f, -cursorY);
        panel.anchoredPosition = Vector2.zero;

        LinkNavigation();
    }

    void Section(string name)
    {
        var t = Text(panel, name, name, 26f, theme.section, TextAlignmentOptions.BottomLeft, true);
        t.characterSpacing = 6f;
        PlaceTop(t.rectTransform, 0f, cursorY - HeaderHeight / 2f, RowWidth - 40f, HeaderHeight);
        cursorY -= HeaderHeight + 4f;
    }

    /// Background strip + label. Returns the row so a control can be added on its right half.
    RectTransform Row(string label, out SettingsRow row)
    {
        var bg = Img("Row - " + label, panel, theme.sprite, Color.clear);
        PlaceTop(bg.rectTransform, 0f, cursorY - RowHeight / 2f, RowWidth, RowHeight);
        cursorY -= RowHeight + RowGap;

        var text = Text(bg.rectTransform, "Label", label, 32f, theme.text, TextAlignmentOptions.MidlineLeft, false);
        PlaceCenter(text.rectTransform, -RowWidth / 2f + 30f + 200f, 0f, 400f, RowHeight);

        row = bg.gameObject.AddComponent<SettingsRow>();
        row.background = bg;
        row.normalColor = Color.clear;
        row.selectedColor = theme.rowSelected;
        return bg.rectTransform;
    }

    /// Slider row with a value label. snap = step the value is rounded to (0.01 = whole percents),
    /// get/set read and write the GameSettings value, format turns it into the label text.
    void AddSlider(string label, float min, float max, float snap, Func<float> get, Action<float> set, Func<float, string> format)
    {
        RectTransform rowRect = Row(label, out SettingsRow row);

        const float valueWidth = 110f;
        float left = ControlLeft, right = ControlRight - valueWidth - 20f;
        var root = UI("Slider", rowRect);
        PlaceCenter(root, (left + right) / 2f, 0f, right - left, 44f);

        // Invisible hit area so the whole 44px height is clickable, not just the thin bar
        var hitArea = root.gameObject.AddComponent<Image>();
        hitArea.color = Color.clear;

        const float handleSize = 28f, barHeight = 10f;
        var bar = Img("Bar", root, theme.sprite, theme.track);
        Place(bar.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(0f, barHeight));
        bar.raycastTarget = false;

        var fillArea = UI("Fill Area", root);
        Place(fillArea, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(-handleSize, barHeight));
        var fill = Img("Fill", fillArea, theme.sprite, theme.fill);
        fill.raycastTarget = false;
        fill.rectTransform.anchorMin = new Vector2(0f, 0f);
        fill.rectTransform.anchorMax = new Vector2(0f, 1f);
        fill.rectTransform.offsetMin = new Vector2(-handleSize / 2f, 0f); // start at the very left of the bar
        fill.rectTransform.offsetMax = Vector2.zero;

        var handleArea = UI("Handle Area", root);
        handleArea.anchorMin = Vector2.zero;
        handleArea.anchorMax = Vector2.one;
        handleArea.offsetMin = new Vector2(handleSize / 2f, (44f - handleSize) / 2f);
        handleArea.offsetMax = new Vector2(-handleSize / 2f, -(44f - handleSize) / 2f);
        var handle = Img("Handle", handleArea, theme.sprite, Color.white);
        handle.rectTransform.anchorMin = new Vector2(0f, 0f);
        handle.rectTransform.anchorMax = new Vector2(0f, 1f);
        handle.rectTransform.sizeDelta = new Vector2(handleSize, 0f);

        var slider = root.gameObject.AddComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = min;
        slider.maxValue = max;
        slider.wholeNumbers = false; // arrow keys move 10% of the range per press
        slider.colors = Tint(theme.handle, theme.handleSelected, theme.handleSelected);

        var valueText = Text(rowRect, "Value", "", 30f, theme.text, TextAlignmentOptions.MidlineRight, true);
        PlaceCenter(valueText.rectTransform, ControlRight - valueWidth / 2f, 0f, valueWidth, RowHeight);

        // Snap to the step, then only write to GameSettings (and tick) if the snapped value actually changed
        slider.onValueChanged.AddListener(v =>
        {
            v = Mathf.Clamp(Mathf.Round(v / snap) * snap, min, max);
            slider.SetValueWithoutNotify(v);
            if (Mathf.Approximately(v, get())) return;
            set(v);
            valueText.text = format(get());
            Tick();
        });

        refreshers.Add(() =>
        {
            slider.SetValueWithoutNotify(get());
            valueText.text = format(get());
        });

        row.control = slider;
        order.Add(slider);
    }

    /// An On/Off row is just a two-option cycler.
    void AddToggle(string label, Func<bool> get, Action<bool> set)
    {
        AddCycler(label, () => OffOn, () => get() ? 1 : 0, i => set(i == 1));
    }

    /// "<  Value  >" row. options is a function so lists like the resolutions are rebuilt on every refresh.
    void AddCycler(string label, Func<string[]> options, Func<int> get, Action<int> set)
    {
        RectTransform rowRect = Row(label, out SettingsRow row);

        var root = UI("Picker", rowRect);
        PlaceCenter(root, (ControlLeft + ControlRight) / 2f, 0f, ControlRight - ControlLeft, 44f);

        var cycler = root.gameObject.AddComponent<SettingsCycler>();
        cycler.transition = Selectable.Transition.None; // the row highlight shows selection

        var valueText = Text(root, "Value", "", 30f, theme.text, TextAlignmentOptions.Center, true);
        Stretch(valueText.rectTransform);
        cycler.valueText = valueText;

        float arrowX = (ControlRight - ControlLeft) / 2f - 26f; // 26 = half of an arrow's 52 width
        Arrow(root, "Left", "<", -arrowX, () => cycler.Step(-1));
        Arrow(root, "Right", ">", arrowX, () => cycler.Step(1));

        cycler.onChanged = i => { set(i); Tick(); };
        refreshers.Add(() => cycler.SetOptions(options(), get()));

        row.control = cycler;
        order.Add(cycler);
    }

    void Arrow(RectTransform parent, string name, string symbol, float x, Action onClick)
    {
        var image = Img(name + " Arrow", parent, theme.sprite, Color.white);
        PlaceCenter(image.rectTransform, x, 0f, 52f, 44f);

        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.colors = Tint(theme.button, theme.buttonHover, theme.buttonPressed);
        button.navigation = new Navigation { mode = Navigation.Mode.None }; // clicking keeps the row selected
        button.onClick.AddListener(() => onClick());

        var text = Text(image.rectTransform, "Label", symbol, 30f, theme.buttonText, TextAlignmentOptions.Center, true);
        text.richText = false; // so "<" isn't read as a tag
        Stretch(text.rectTransform);
    }

    Button MakeButton(string name, string label, Vector2 topPosition, Vector2 size, Action onClick)
    {
        var image = Img(name + " Button", panel, theme.sprite, Color.white);
        PlaceTop(image.rectTransform, topPosition.x, topPosition.y, size.x, size.y);

        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.colors = Tint(theme.button, theme.buttonHover, theme.buttonPressed);
        button.onClick.AddListener(() => onClick());

        var text = Text(image.rectTransform, "Label", label, 32f, theme.buttonText, TextAlignmentOptions.Center, true);
        text.characterSpacing = 4f;
        Stretch(text.rectTransform);

        // Same hover behaviour as the main menu buttons (hover selects, slight grow, tick sound)
        var fx = image.gameObject.AddComponent<MenuButtonFx>();
        fx.label = text.rectTransform;
        fx.labelSlide = 0f;
        fx.sfx = theme.sfx;
        fx.hoverSound = theme.changeSound;
        return button;
    }

    /// Up/down walks the rows, left/right changes values. Bottom: Reset <-> Back.
    /// Wraps around: first row up / last row down go to Back, and down from either button goes to the first row.
    void LinkNavigation()
    {
        for (int i = 0; i < order.Count; i++)
        {
            order[i].navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnUp = i > 0 ? order[i - 1] : backButton,
                selectOnDown = i < order.Count - 1 ? order[i + 1] : backButton,
            };
        }

        Selectable last = order.Count > 0 ? order[order.Count - 1] : null;
        Selectable first = order.Count > 0 ? order[0] : null;
        resetButton.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = last, selectOnRight = backButton, selectOnDown = first };
        backButton.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = last, selectOnLeft = resetButton, selectOnDown = first };
    }

    // ------------------------------------------------------------------ behaviour

    /// Re-reads every row from GameSettings. The resolution list is rebuilt first because that row's getter uses it.
    void RefreshAll()
    {
        resolutions = GameSettings.AvailableResolutions();
        foreach (Action refresh in refreshers) refresh();
    }

    void OnReset()
    {
        GameSettings.ResetToDefaults();
        RefreshAll();
        Tick();
    }

    string[] ResolutionNames()
    {
        var names = new string[resolutions.Count];
        for (int i = 0; i < resolutions.Count; i++) names[i] = resolutions[i].x + " x " + resolutions[i].y;
        return names;
    }

    static string[] QualityNames()
    {
        var names = new string[QualitySettings.names.Length];
        for (int i = 0; i < names.Length; i++) names[i] = GameSettings.QualityName(i);
        return names;
    }

    static string Percent(float v) => Mathf.RoundToInt(v * 100f) + "%";

    void Tick()
    {
        // Rate-limited (one per 0.06 s) so dragging a slider doesn't machine-gun the sound.
        // Unscaled time because the pause menu sets Time.timeScale to 0.
        if (theme.sfx == null || theme.changeSound == null || Time.unscaledTime - lastTick < 0.06f) return;
        lastTick = Time.unscaledTime;
        theme.sfx.PlayOneShot(theme.changeSound, 0.6f);
    }

    // ------------------------------------------------------------------ UI helpers

    /// Selected uses the hover color, so keyboard/gamepad focus looks the same as mouse hover.
    static ColorBlock Tint(Color normal, Color highlighted, Color pressed)
    {
        ColorBlock c = ColorBlock.defaultColorBlock;
        c.normalColor = normal;
        c.highlightedColor = highlighted;
        c.selectedColor = highlighted;
        c.pressedColor = pressed;
        c.disabledColor = new Color(normal.r, normal.g, normal.b, 0.5f);
        c.colorMultiplier = 1f;
        c.fadeDuration = 0.08f;
        return c;
    }

    static RectTransform UI(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static Image Img(string name, Transform parent, Sprite sprite, Color color)
    {
        var image = UI(name, parent).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        if (sprite != null)
        {
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 0.6f; // same roundness as the main menu buttons
        }
        return image;
    }

    static TextMeshProUGUI Text(Transform parent, string name, string value, float size, Color color,
                                TextAlignmentOptions alignment, bool bold)
    {
        var t = UI(name, parent).gameObject.AddComponent<TextMeshProUGUI>();
        t.text = value;
        t.fontSize = size;
        t.color = color;
        t.alignment = alignment;
        t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.raycastTarget = false; // labels never block clicks meant for the row or its control
        return t;
    }

    static void Place(RectTransform r, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        r.anchorMin = anchorMin;
        r.anchorMax = anchorMax;
        r.pivot = new Vector2(0.5f, 0.5f);
        r.sizeDelta = size;
        r.anchoredPosition = position;
    }

    /// Positioned from the top-middle of its parent (y goes negative going down).
    static void PlaceTop(RectTransform r, float x, float y, float width, float height)
    {
        Place(r, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(x, y), new Vector2(width, height));
    }

    /// Positioned from the middle of its parent.
    static void PlaceCenter(RectTransform r, float x, float y, float width, float height)
    {
        Place(r, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(width, height));
    }

    static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }
}
