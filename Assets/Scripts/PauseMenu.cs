using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Esc menu: Resume, Level Select (with best times), Settings, Main Menu. Added by GameUI.
// Styled like the main menu (MainMenuBuilder): a dark shade down the left side, a cream title with a drop
// shadow, and cream rounded buttons that turn green, grow and slide when you hover them (MenuButtonFx).
public class PauseMenu : MonoBehaviour
{
    // True while the menu is open (the game is frozen with Time.timeScale = 0)
    public static bool IsPaused { get; private set; }

    // ---- Main menu colors (the same values MainMenuBuilder uses) ----
    static readonly Color Cream = new Color(0.98f, 0.96f, 0.88f);
    static readonly Color Sage = new Color(0.84f, 0.9f, 0.8f);
    static readonly Color Ink = new Color(0.09f, 0.22f, 0.16f);
    static readonly Color Leaf = new Color(0.55f, 0.85f, 0.5f);
    static readonly Color LeafDark = new Color(0.4f, 0.7f, 0.42f);
    const string AccentHex = "#A6E584"; // light green of the title's second line

    // Rounded box and left-side shade, drawn in code (the main menu's versions are editor-only assets)
    static Sprite rounded;
    static Sprite sideGradient;

    GameObject root;        // whole pause screen (hidden until Esc)
    GameObject mainPanel;   // side shade, title, Resume / Level Select / Settings / Main Menu
    GameObject levelPanel;  // Ice 1-3 / Forest 1-3 / Cliffs 1-3
    SettingsMenu settings;  // shared settings screen (Assets/Scripts/Settings)
    Button resumeButton;    // selected when the menu opens, like Continue on the main menu
    Button backButton;      // selected when Level Select opens

    readonly List<TextMeshProUGUI> bestTexts = new List<TextMeshProUGUI>();   // "Best:" labels
    readonly List<Behaviour> playerScripts = new List<Behaviour>();          // scripts we turned off
    bool turnPlayerBackOn;                                                   // resume waiting for LateUpdate

    // Clears the static each Play, so it's still reset if domain reload is turned off (Enter Play Mode Options)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        IsPaused = false;
        rounded = null;       // remade on the next Init
        sideGradient = null;
    }

    // Builds all panels and buttons (called by GameUI)
    public void Init(Transform canvas)
    {
        if (rounded == null) rounded = MakeRoundedSprite();
        if (sideGradient == null) sideGradient = MakeSideGradient();

        // Light dim over the frozen level, so it still shows behind the menu like the main menu's scenery
        root = Img(canvas, "Pause Menu", null, new Color(Ink.r, Ink.g, Ink.b, 0.25f)).gameObject;
        Stretch((RectTransform)root.transform);
        // Hidden while building: MenuButtonFx remembers each label's resting spot when it first wakes up,
        // so it has to wake up after the buttons are finished (the first time the menu opens)
        root.SetActive(false);

        BuildMainPanel();
        BuildLevelSelect();

        // Settings screen (same one the main menu uses, in the main menu's colors)
        settings = SettingsMenu.Create(root.transform, MakeSettingsTheme());
        settings.Closed += ShowMain;
    }

    // ------------------------------------------------------------------ building

    // Same layout as the main menu: title and buttons down the left side over a dark shade
    void BuildMainPanel()
    {
        var panel = UI("Main Panel", root.transform);
        Stretch(panel);
        mainPanel = panel.gameObject;

        // Soft dark band on the left so the text reads over the level
        var shade = Img(panel, "Side Shade", sideGradient, new Color(Ink.r, Ink.g, Ink.b, 0.8f));
        Place(shade.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(1000f, 0f));

        // Title: "PAUSED" with the level's name under it in light green (like HARDCORE / PARKOUR)
        string levelName = GameProgress.DisplayName(SceneManager.GetActiveScene().name).ToUpper();
        var title = UI("Title", panel);
        Place(title, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(130f, -105f), new Vector2(1000f, 270f));
        var shadow = Text(title, "Shadow", "PAUSED\n" + levelName, 118f, new Color(Ink.r, Ink.g, Ink.b, 0.9f),
                          HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top, FontStyles.Bold);
        shadow.rectTransform.anchoredPosition = new Vector2(6f, -7f);
        var titleText = Text(title, "Text", "PAUSED\n<color=" + AccentHex + ">" + levelName + "</color>", 118f, Cream,
                             HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top, FontStyles.Bold);
        foreach (var t in new[] { shadow, titleText })
        {
            t.characterSpacing = 3f;
            t.lineSpacing = -18f;
        }

        var bar = Img(panel, "Title Bar", rounded, Leaf);
        Place(bar.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(134f, -392f), new Vector2(150f, 10f));

        // Buttons stacked down the left
        var list = UI("Buttons", panel);
        Place(list, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(130f, -95f), new Vector2(460f, 368f));
        var column = list.gameObject.AddComponent<VerticalLayoutGroup>();
        column.spacing = 16f;
        column.childAlignment = TextAnchor.UpperLeft;
        column.childControlWidth = true;
        column.childControlHeight = true;
        column.childForceExpandWidth = true;
        column.childForceExpandHeight = false;

        resumeButton = MenuButton(list, "Resume", "RESUME", 80f, 36f, Cream, false, Resume);
        Button levels = MenuButton(list, "Level Select", "LEVEL SELECT", 80f, 36f, Cream, false, ShowLevelSelect);
        Button settingsButton = MenuButton(list, "Settings", "SETTINGS", 80f, 36f, Cream, false, ShowSettings);
        Button mainMenu = MenuButton(list, "Main Menu", "MAIN MENU", 80f, 36f, Cream, false,
                                     () => LoadLevel(GameProgress.MainMenuScene));

        var vertical = new Navigation { mode = Navigation.Mode.Vertical };
        foreach (var b in new[] { resumeButton, levels, settingsButton, mainMenu }) b.navigation = vertical;
    }

    // Cream box in the middle, like the main menu's New Game confirmation: one column per world
    void BuildLevelSelect()
    {
        var panel = Img(root.transform, "Level Select Panel", null, new Color(0f, 0f, 0f, 0.55f));
        Stretch(panel.rectTransform);
        levelPanel = panel.gameObject;

        // One column per world (3 levels each, in BestTimes.Levels order): Ice | Forest | Cliffs
        const int perColumn = 3;
        int columns = (BestTimes.Levels.Length + perColumn - 1) / perColumn;
        var box = Img(panel.transform, "Box", rounded, Cream);
        Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
              new Vector2(Mathf.Max(760f, columns * 370f + 60f), 740f));

        var title = Text(box.transform, "Title", "LEVEL SELECT", 60f, Ink,
                         HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle, FontStyles.Bold);
        title.characterSpacing = 4f;
        Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 305f), new Vector2(700f, 90f));

        // Each level: its button, with its best time just under it
        for (int i = 0; i < BestTimes.Levels.Length; i++)
        {
            BestTimes.LevelInfo level = BestTimes.Levels[i];
            float x = (i / perColumn - (columns - 1) / 2f) * 370f;   // columns 370px apart, centred
            float y = 190 - (i % perColumn) * 150;                    // rows 150px apart

            Button button = MenuButton(box.transform, level.displayName, level.displayName.ToUpper(), 64f, 30f, Sage, true,
                                       () => LoadLevel(level.sceneName));
            Place((RectTransform)button.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                  new Vector2(x, y), new Vector2(320f, 64f));

            var best = Text(box.transform, "Best Time", "", 26f, new Color(Ink.r, Ink.g, Ink.b, 0.7f),
                            HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle, FontStyles.Italic);
            Place(best.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                  new Vector2(x, y - 55f), new Vector2(320f, 40f));
            bestTexts.Add(best);
        }

        backButton = MenuButton(box.transform, "Back", "BACK", 64f, 30f, Sage, true, ShowMain);
        Place((RectTransform)backButton.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
              new Vector2(0f, -300f), new Vector2(240f, 64f));
    }

    // Settings in the main menu's cream colors (the same values as MainMenu.MakeSettingsTheme)
    static SettingsTheme MakeSettingsTheme() => new SettingsTheme
    {
        overlay = new Color(0f, 0f, 0f, 0.55f),
        panel = Cream,
        title = Ink,
        text = Ink,
        rowSelected = new Color(Leaf.r, Leaf.g, Leaf.b, 0.35f),
        track = new Color(Ink.r, Ink.g, Ink.b, 0.15f),
        fill = LeafDark,
        handle = Ink,
        handleSelected = new Color(0.22f, 0.48f, 0.3f),
        button = Sage,
        buttonHover = Leaf,
        buttonPressed = LeafDark,
        buttonText = Ink,
        sprite = rounded,
    };

    // ------------------------------------------------------------------ opening and closing

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (!IsPaused) Pause();
        else if (settings.IsOpen) settings.Close();  // Esc on Settings saves and goes back
        else if (levelPanel.activeSelf) ShowMain(); // Esc on Level Select goes back
        else Resume();
    }

    void LateUpdate()
    {
        // Turn the player back on at the end of the frame so the camera doesn't catch this Esc press
        if (!turnPlayerBackOn) return;
        turnPlayerBackOn = false;

        foreach (Behaviour script in playerScripts)
            if (script != null) script.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;   // lock + hide mouse for gameplay
        Cursor.visible = false;
    }

    // Freeze the game and open the menu
    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f; // freezes physics, the stopwatch and anything using Time.deltaTime

        // Turn off movement, mouse look and interacting.
        // If a Resume is still waiting for LateUpdate, they're still off and already listed, so keep that list.
        if (!turnPlayerBackOn)
        {
            playerScripts.Clear();
            AddPlayerScript(FindAnyObjectByType<PlayerMovement>());
            AddPlayerScript(FindAnyObjectByType<PlayerCamera>());
            AddPlayerScript(FindAnyObjectByType<PlayerInteractor>());
        }
        turnPlayerBackOn = false;

        Cursor.lockState = CursorLockMode.None;   // free the mouse for clicking
        Cursor.visible = true;

        root.SetActive(true);
        ShowMain();
    }

    // Turns a script off and remembers it (skips ones already off)
    void AddPlayerScript(Behaviour script)
    {
        if (script == null || !script.enabled) return;
        script.enabled = false;
        playerScripts.Add(script);
    }

    // Unfreeze and close the menu
    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        root.SetActive(false);
        turnPlayerBackOn = true; // finished in LateUpdate
    }

    void ShowMain()
    {
        mainPanel.SetActive(true);
        levelPanel.SetActive(false);
        settings.Hide();
        // Highlight Resume, like the main menu highlights Continue, so arrow keys / a gamepad work straight away
        Select(resumeButton);
    }

    void ShowSettings()
    {
        // The main panel stays visible behind the Settings box, like on the main menu
        levelPanel.SetActive(false);
        settings.Open();
    }

    void ShowLevelSelect()
    {
        // Refresh best times each time the panel opens
        for (int i = 0; i < BestTimes.Levels.Length; i++)
        {
            bestTexts[i].text = BestTimes.TryGet(BestTimes.Levels[i].sceneName, out float best)
                ? "Best: " + BestTimes.Format(best)
                : "Best: --:--";
        }

        mainPanel.SetActive(false);
        levelPanel.SetActive(true);
        Select(backButton);
    }

    void LoadLevel(string sceneName)
    {
        IsPaused = false;
        Time.timeScale = 1f; // otherwise the new level would start frozen
        SceneManager.LoadScene(sceneName);
    }

    void OnDestroy()
    {
        // Never leave the game frozen if the menu is destroyed while paused
        if (IsPaused)
        {
            IsPaused = false;
            Time.timeScale = 1f;
        }
    }

    static void Select(Button button)
    {
        if (button == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null); // clear first so the button always gets OnSelect
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    // ------------------------------------------------------------------ UI helpers (copied from MainMenuBuilder)

    /// Rounded button with a label, accent stripe and hover animation.
    /// centered = confirm-box style: no accent stripe and the label doesn't slide on hover.
    static Button MenuButton(Transform parent, string name, string label, float height, float fontSize, Color normal,
                             bool centered, UnityEngine.Events.UnityAction onClick)
    {
        var r = UI(name + " Button", parent);
        r.pivot = centered ? new Vector2(0.5f, 0.5f) : new Vector2(0f, 0.5f); // left-pivot grows to the right
        var layout = r.gameObject.AddComponent<LayoutElement>();
        layout.minHeight = height;
        layout.preferredHeight = height;
        var group = r.gameObject.AddComponent<CanvasGroup>();

        var image = r.gameObject.AddComponent<Image>();
        image.sprite = rounded;
        image.type = Image.Type.Sliced;
        image.color = Color.white;

        var button = r.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        // image.color is white, so these colour-tint states are the button's actual colours
        var colors = button.colors;
        colors.normalColor = new Color(normal.r, normal.g, normal.b, 0.94f);
        colors.highlightedColor = Leaf;
        colors.selectedColor = Leaf;
        colors.pressedColor = LeafDark;
        colors.disabledColor = new Color(normal.r, normal.g, normal.b, 0.6f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        button.colors = colors;
        button.onClick.AddListener(onClick);

        Image accent = null;
        if (!centered)
        {
            accent = Img(r, "Accent", rounded, new Color(Ink.r, Ink.g, Ink.b, 0f));
            Place(accent.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(14f, 0f), new Vector2(9f, -26f));
        }

        var text = Text(r, "Label", label, fontSize, Ink,
                        centered ? HorizontalAlignmentOptions.Center : HorizontalAlignmentOptions.Left,
                        VerticalAlignmentOptions.Middle, FontStyles.Bold);
        text.characterSpacing = 4f;
        if (!centered)
        {
            text.rectTransform.offsetMin = new Vector2(38f, 0f);
            text.rectTransform.offsetMax = new Vector2(-20f, 0f);
        }

        var fx = r.gameObject.AddComponent<MenuButtonFx>();
        fx.label = text.rectTransform;
        fx.accent = accent;
        fx.group = group;
        fx.labelSlide = centered ? 0f : 14f;
        return button;
    }

    /// Empty UI object (RectTransform only) under parent.
    static RectTransform UI(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    /// Image child. The rounded sprite is drawn 9-sliced so its corners never stretch.
    static Image Img(Transform parent, string name, Sprite sprite, Color color)
    {
        var image = UI(name, parent).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = sprite == null; // full-screen dims block clicks to the game; decorations don't
        if (sprite != null && sprite == rounded) image.type = Image.Type.Sliced;
        return image;
    }

    /// TMP label that fills its parent. No wrapping, and no raycasts so clicks reach the button underneath.
    static TextMeshProUGUI Text(Transform parent, string name, string value, float size, Color color,
                                HorizontalAlignmentOptions h, VerticalAlignmentOptions v, FontStyles style)
    {
        var r = UI(name, parent);
        Stretch(r);
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = value;
        t.fontSize = size;
        t.color = color;
        t.fontStyle = style;
        t.horizontalAlignment = h;
        t.verticalAlignment = v;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.raycastTarget = false;
        return t;
    }

    static void Place(RectTransform r, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
    {
        r.anchorMin = anchorMin;
        r.anchorMax = anchorMax;
        r.pivot = pivot;
        r.sizeDelta = size;
        r.anchoredPosition = position;
    }

    static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }

    /// White rounded square that 9-slices: same corner size on the canvas as the main menu's buttons.
    static Sprite MakeRoundedSprite()
    {
        const int size = 64, radius = 17;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                // Distance outside the rounded corner's circle (0 or less = inside), with a 1px soft edge
                float cx = Mathf.Clamp(x + 0.5f, radius, size - radius);
                float cy = Mathf.Clamp(y + 0.5f, radius, size - radius);
                float outside = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy)) - radius;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(0.5f - outside)));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                             SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
    }

    /// White-to-clear horizontal gradient for the left-side shade (same curve as the main menu's).
    static Sprite MakeSideGradient()
    {
        var tex = new Texture2D(256, 4, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        // Alpha goes from 1 at the left edge to 0 at the right; the 1.6 power makes it thin out sooner
        for (int x = 0; x < tex.width; x++)
        {
            float a = Mathf.Pow(1f - x / (tex.width - 1f), 1.6f);
            for (int y = 0; y < tex.height; y++) tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
    }
}
