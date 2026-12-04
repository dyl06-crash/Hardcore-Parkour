#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Builds Assets/Scenes/MainMenu.unity: a sea of forest canopy with floating islands, a slowly circling
/// camera, and the menu UI (Continue / New Game / Settings / Exit).
/// Menu: Tools > Hardcore Parkour > Build Main Menu
///
/// It also puts MainMenu first in Build Settings and takes the old ResetScene out of the list.
/// Running it again rebuilds the scene from scratch (hand edits to MainMenu.unity are replaced).
/// </summary>
public static class MainMenuBuilder
{
    const string ScenePath = "Assets/Scenes/MainMenu.unity";
    const string OldResetScene = "Assets/Scenes/ResetScene.unity";
    const string ModelFolder = "Assets/Textures/Models/FBX format/";
    const string SkyPath = "Assets/AllSkyFree/Cartoon Base BlueSky/Day_BlueSky_Nothing.mat";
    const string MusicPath = "Assets/Audio/NotJamMusicPack/Loopable/ChillMenu_Loopable.wav";
    const string HoverSoundPath = "Assets/Audio/Kenney Interface Sounds/select_001.ogg";
    const string ClickSoundPath = "Assets/Audio/Kenney Interface Sounds/click_002.ogg";
    const string BackSoundPath = "Assets/Audio/Kenney Interface Sounds/back_001.ogg";
    const string GradientPath = "Assets/Textures/UI/MenuSideGradient.png";
    const string CharacterModel = "character-oobi";

    const string Title = "HARDCORE\nPARKOUR";
    const float FloorY = -26f; // same forest floor height as the Forest levels

    // Menu palette. MainMenu.MakeSettingsTheme repeats these values so the Settings screen matches.
    static readonly Color FogColor = new Color(0.7f, 0.82f, 0.74f);
    static readonly Color Cream = new Color(0.98f, 0.96f, 0.88f);
    static readonly Color Sage = new Color(0.84f, 0.9f, 0.8f);
    static readonly Color Ink = new Color(0.09f, 0.22f, 0.16f);
    static readonly Color Leaf = new Color(0.55f, 0.85f, 0.5f);
    static readonly Color LeafDark = new Color(0.4f, 0.7f, 0.42f);
    const string TitleAccentHex = "#A6E584"; // rich-text colour of the "PARKOUR" title line

    // Per-build caches, cleared at the start of Build(). "missing" collects assets that failed to load
    // so they are reported in one warning at the end.
    static readonly Dictionary<string, GameObject> models = new Dictionary<string, GameObject>();
    static readonly Dictionary<string, Bounds> modelBounds = new Dictionary<string, Bounds>();
    static readonly List<string> missing = new List<string>();

    // Shared with the UI helpers during one build (sfx and hoverClip are handed to every MenuButtonFx).
    static TMP_FontAsset font;
    static Sprite rounded;
    static AudioSource sfx;
    static AudioClip hoverClip;

    [MenuItem("Tools/Hardcore Parkour/Build Main Menu")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        font = TMP_Settings.defaultFontAsset;
        if (font == null)
        {
            Debug.LogError("Main menu builder: no default TextMeshPro font. Use Window > TextMeshPro > Import TMP Essential Resources, then run this again.");
            return;
        }
        rounded = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        models.Clear(); modelBounds.Clear(); missing.Clear();

        Sprite gradient = MakeSideGradient();

        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        SetupLighting();

        var world = new GameObject("Menu World").transform;
        Transform cameraTarget = BuildIslands(world);
        BuildCanopy(world);
        SetupCamera(cameraTarget);

        AudioSource music = BuildAudio();
        BuildUI(gradient, music);

        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenePath);
        UpdateBuildSettings();

        if (missing.Count > 0)
            Debug.LogWarning("Main menu builder: these assets were not found and were skipped: " + string.Join(", ", missing));
        Debug.Log("Main menu built at " + ScenePath + " and set as the first scene in Build Settings.");
    }

    /// Same reset as New Game (saved level + unlocked abilities), for testing the menu's no-save state.
    [MenuItem("Tools/Hardcore Parkour/Clear Saved Progress")]
    static void ClearProgress()
    {
        GameProgress.StartNewGame();
        Debug.Log("Saved level and unlocked abilities cleared. Continue will be greyed out until a level is entered.");
    }

    // ------------------------------------------------------------------ lighting

    static void SetupLighting()
    {
        var sun = GameObject.Find("Directional Light");
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
            var l = sun.GetComponent<Light>();
            l.color = new Color(1f, 0.95f, 0.84f);
            l.intensity = 1.15f;
            l.shadows = LightShadows.Soft;
        }

        var sky = Load<Material>(SkyPath);
        if (sky != null) RenderSettings.skybox = sky;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.62f, 0.70f, 0.78f);
        RenderSettings.ambientEquatorColor = new Color(0.45f, 0.53f, 0.42f);
        RenderSettings.ambientGroundColor = new Color(0.24f, 0.22f, 0.17f);

        // Linear fog fades the far islands and hides the edge of the canopy (it ends ~112 m out)
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = FogColor;
        RenderSettings.fogStartDistance = 30f;
        RenderSettings.fogEndDistance = 125f;
    }

    // ------------------------------------------------------------------ scenery

    /// Builds the floating islands. Returns the point the camera circles around.
    static Transform BuildIslands(Transform world)
    {
        var g = new GameObject("Floating Islands").transform;
        g.SetParent(world, false);

        // The island the camera circles
        var hero = Island("Hero Island", g, new Vector3(0f, 0f, 0f), 9f, 8f, 4f, 0.15f, 0f);
        Prop("tree", hero, new Vector3(-2.6f, 0f, -1.6f), 4.8f, 30f);
        Prop("tree-pine", hero, new Vector3(-2.9f, 0f, 2.1f), 5.6f, 0f);
        Prop("flag", hero, new Vector3(3f, 0f, -2.3f), 2.4f, -30f);
        Prop("flowers", hero, new Vector3(1.9f, 0f, 2.3f), 0.6f, 40f);
        Prop("flowers-tall", hero, new Vector3(-0.6f, 0f, -3f), 0.9f, 0f);
        Prop("mushrooms", hero, new Vector3(-0.9f, 0f, 3.1f), 0.5f, 120f);
        Prop("rocks", hero, new Vector3(3.2f, 0f, 1.4f), 0.6f, 70f);
        Prop("grass", hero, new Vector3(2.1f, 0f, 0f), 0.5f, 10f);
        Prop("grass", hero, new Vector3(-1.4f, 0f, 0.4f), 0.45f, 200f);
        Character(hero, new Vector3(0.7f, 0f, 0.5f), 200f);

        var target = new GameObject("Camera Target").transform;
        target.SetParent(world, false);
        target.position = new Vector3(0f, 1.2f, 0f);

        // Stepping stumps and planks leading off the hero island
        Hex("Stump 1", g, new Vector3(-6.5f, 0.8f, 5.5f), 1.8f, 3f, 0.9f);
        Hex("Stump 2", g, new Vector3(-9f, 1.8f, 7.6f), 1.8f, 3f, 1.7f);
        Hex("Stump 3", g, new Vector3(-11.5f, 2.7f, 9.4f), 1.8f, 3f, 2.5f);
        Plank("Plank 1", g, new Vector3(6f, -0.6f, -3.6f), 2.4f, 2.4f, 0.6f);
        Plank("Plank 2", g, new Vector3(9.5f, -1.3f, -5.6f), 2.4f, 2.4f, 1.4f);
        Plank("Plank 3", g, new Vector3(13f, -2f, -7.4f), 2.4f, 2.4f, 2.2f);

        // Nearby islands, kept outside the camera's circle so it never flies through them
        var b = Island("Island B", g, new Vector3(-19f, 2f, 15f), 6f, 6f, 3f, 0.22f, 1.3f);
        Prop("tree-pine", b, new Vector3(1f, 0f, -1f), 4.5f, 0f);
        Prop("mushrooms", b, new Vector3(-1.5f, 0f, 1.2f), 0.5f, 0f);
        Floater("coin-gold", b, new Vector3(-0.6f, 1.6f, 1.4f), 0.9f, 90f);

        var c = Island("Island C", g, new Vector3(21f, -3f, -12f), 7f, 5f, 3f, 0.2f, 2.4f);
        Prop("tree", c, new Vector3(-1.6f, 0f, 0.5f), 4f, 80f);
        Prop("flowers", c, new Vector3(1.8f, 0f, -1.2f), 0.6f, 0f);
        Floater("star", c, new Vector3(1.5f, 2f, 0.4f), 1f, 70f);

        var d = Island("Island D", g, new Vector3(8f, 7f, -24f), 5f, 5f, 2.5f, 0.25f, 0.7f);
        Prop("tree-pine", d, new Vector3(0.8f, 0f, 0.6f), 3.6f, 0f);
        Prop("grass", d, new Vector3(-1.2f, 0f, -0.8f), 0.5f, 0f);

        var e = Island("Island E", g, new Vector3(-6f, -5f, 26f), 6f, 6f, 3f, 0.2f, 3.6f);
        Prop("tree", e, new Vector3(0.6f, 0f, 0.4f), 4.2f, 150f);
        Floater("coin-gold", e, new Vector3(-1.6f, 1.4f, -1f), 0.8f, -90f);

        // Far islands that fade into the fog
        var f = Island("Far Island 1", g, new Vector3(-32f, -1f, -26f), 10f, 8f, 4f, 0.15f, 3f);
        Prop("tree", f, new Vector3(-2f, 0f, 1f), 5f, 20f);
        Prop("tree-pine", f, new Vector3(2.5f, 0f, -1.5f), 6f, 0f);

        var h = Island("Far Island 2", g, new Vector3(34f, 4f, 26f), 9f, 7f, 4f, 0.15f, 4.2f);
        Prop("tree-pine", h, new Vector3(-2f, 0f, 0f), 5.5f, 0f);
        Prop("flag", h, new Vector3(2.5f, 0f, 1.5f), 2.4f, 60f);

        // Earth pillars rising out of the canopy
        Pillar(g, -24f, 10f, 2f, 3f);
        Pillar(g, 22f, 14f, 5f, 3f);
        Pillar(g, -10f, -24f, -3f, 2.6f);
        Pillar(g, 27f, -22f, -1f, 3.4f);

        return target;
    }

    /// The forest below: a dense grid of big trees standing on the forest floor, like the Forest levels.
    static void BuildCanopy(Transform world)
    {
        var canopy = new GameObject("Forest Canopy").transform;
        canopy.SetParent(world, false);

        Spawn("block-grass-low-large", canopy, new Vector3(0f, FloorY - 1f, 0f), new Vector3(260f, 1f, 260f), 0f);

        var rng = new System.Random(1234); // fixed seed: same forest every rebuild
        // 7.5 m grid out to +-112 m; each tree is jittered up to 2.8 m so the rows don't show
        const float step = 7.5f, half = 112f;
        for (float x = -half; x <= half; x += step)
            for (float z = -half; z <= half; z += step)
            {
                float px = x + Range(rng, -2.8f, 2.8f);
                float pz = z + Range(rng, -2.8f, 2.8f);
                bool pine = rng.NextDouble() < 0.45;
                float height = pine ? Range(rng, 15f, 21f) : Range(rng, 12f, 17f);
                SpawnHeight(pine ? "tree-pine" : "tree", canopy, new Vector3(px, FloorY, pz), height, Range(rng, 0f, 360f));
            }

        SetStatic(canopy.gameObject, true);
    }

    /// Reuses the default Main Camera and adds MenuCameraOrbit; Apply(0) sets its start pose so the
    /// saved scene already shows the right view in the editor.
    static void SetupCamera(Transform target)
    {
        var camGo = GameObject.Find("Main Camera");
        if (camGo == null)
        {
            camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }

        var cam = camGo.GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 55f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 400f;

        var orbit = camGo.AddComponent<MenuCameraOrbit>();
        orbit.target = target;
        orbit.Apply(0f);
    }

    /// Looping music plus a 2D one-shot source for UI sounds. These volumes are the base levels that the
    /// Settings sliders scale at runtime (MainMenu.ApplyVolumes).
    static AudioSource BuildAudio()
    {
        var go = new GameObject("Menu Audio");

        var music = go.AddComponent<AudioSource>();
        music.clip = Load<AudioClip>(MusicPath);
        music.loop = true;
        music.playOnAwake = true;
        music.volume = 0.45f;
        music.spatialBlend = 0f;

        sfx = go.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        sfx.volume = 0.8f;
        sfx.spatialBlend = 0f;

        hoverClip = Load<AudioClip>(HoverSoundPath);
        return music;
    }

    // ------------------------------------------------------------------ UI

    /// Canvas with the title, buttons, New Game confirm box and fade overlay, all wired into a MainMenu component.
    static void BuildUI(Sprite gradient, AudioSource music)
    {
        // The project only uses the new Input System, so the UI needs its input module
        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();

        var canvasGo = new GameObject("Menu UI", typeof(RectTransform));
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();
        Transform root = canvasGo.transform;

        // Soft dark band on the left so the text reads over the bright sky
        var shade = Img(root, "Side Shade", gradient, new Color(Ink.r, Ink.g, Ink.b, gradient != null ? 0.8f : 0.35f));
        shade.raycastTarget = false;
        Place(shade.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(1000f, 0f));

        // Title
        var title = UI("Title", root);
        Place(title, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(130f, -105f), new Vector2(1000f, 270f));
        var titleShadow = Text(title, "Shadow", Title, 118f, new Color(Ink.r, Ink.g, Ink.b, 0.9f),
                               HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top, FontStyles.Bold);
        titleShadow.rectTransform.anchoredPosition = new Vector2(6f, -7f);
        var titleText = Text(title, "Text", "HARDCORE\n<color=" + TitleAccentHex + ">PARKOUR</color>", 118f, Cream,
                             HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top, FontStyles.Bold);
        foreach (var t in new[] { titleShadow, titleText })
        {
            t.characterSpacing = 3f;
            t.lineSpacing = -18f;
        }

        var bar = Img(root, "Title Bar", rounded, Leaf);
        bar.raycastTarget = false;
        Place(bar.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(134f, -392f), new Vector2(150f, 10f));

        // Main buttons
        var list = UI("Buttons", root);
        Place(list, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(130f, -95f), new Vector2(460f, 368f));
        var column = list.gameObject.AddComponent<VerticalLayoutGroup>();
        column.spacing = 16f;
        column.childAlignment = TextAnchor.UpperLeft;
        column.childControlWidth = true;
        column.childControlHeight = true;
        column.childForceExpandWidth = true;
        column.childForceExpandHeight = false;

        Button continueButton = MenuButton(list, "Continue", "CONTINUE", 80f, 36f, Cream, false);
        // Placeholder text: MainMenu.Start replaces it with the saved level's name (or "No save yet")
        var detail = Text(continueButton.transform, "Saved Level", "Forest 1", 24f, new Color(Ink.r, Ink.g, Ink.b, 0.65f),
                          HorizontalAlignmentOptions.Right, VerticalAlignmentOptions.Middle, FontStyles.Italic);
        detail.rectTransform.offsetMax = new Vector2(-30f, 0f);
        Button newGameButton = MenuButton(list, "New Game", "NEW GAME", 80f, 36f, Cream, false);
        Button settingsButton = MenuButton(list, "Settings", "SETTINGS", 80f, 36f, Cream, false);
        Button exitButton = MenuButton(list, "Exit", "EXIT", 80f, 36f, Cream, false);

        var vertical = new Navigation { mode = Navigation.Mode.Vertical };
        foreach (var b in new[] { continueButton, newGameButton, settingsButton, exitButton }) b.navigation = vertical;

        // Hint line under the buttons, hidden until MainMenu.ShowHint fades it in with a message.
        // The default text is left over from before the Settings screen existed.
        var hintRect = UI("Hint", root);
        Place(hintRect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(134f, -330f), new Vector2(700f, 50f));
        var hint = hintRect.gameObject.AddComponent<CanvasGroup>();
        hint.alpha = 0f;
        hint.interactable = false;
        hint.blocksRaycasts = false;
        var hintText = Text(hintRect, "Text", "Settings are coming soon", 28f, Cream,
                            HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle, FontStyles.Italic);

        // New Game confirmation (MainMenu only opens it when there is a save to lose)
        var confirm = Img(root, "New Game Confirm", null, new Color(0f, 0f, 0f, 0.55f));
        Stretch(confirm.rectTransform);
        var box = Img(confirm.transform, "Box", rounded, Cream);
        Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700f, 330f));

        var question = Text(box.transform, "Question", "Start a new game?", 44f, Ink,
                            HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle, FontStyles.Bold);
        Place(question.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -36f), new Vector2(-60f, 60f));
        var warning = Text(box.transform, "Warning", "Your saved level and unlocked abilities will be reset.", 27f,
                           new Color(Ink.r, Ink.g, Ink.b, 0.8f), HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle, FontStyles.Normal);
        warning.textWrappingMode = TextWrappingModes.Normal;
        Place(warning.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 12f), new Vector2(-90f, 80f));

        var row = UI("Choices", box.transform);
        Place(row, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 36f), new Vector2(-80f, 76f));
        var rowLayout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        rowLayout.spacing = 20f;
        rowLayout.childControlWidth = true;
        rowLayout.childControlHeight = true;
        rowLayout.childForceExpandWidth = true;
        rowLayout.childForceExpandHeight = true;

        Button noButton = MenuButton(row, "Cancel", "CANCEL", 76f, 30f, Sage, true);
        Button yesButton = MenuButton(row, "Confirm", "NEW GAME", 76f, 30f, Sage, true);
        noButton.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnRight = yesButton };
        yesButton.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = noButton };
        confirm.gameObject.SetActive(false);

        // Fade to black (kept clear in the editor; MainMenu fades it in/out at runtime)
        var fadeImage = Img(root, "Fade", null, Color.black);
        Stretch(fadeImage.rectTransform);
        var fader = fadeImage.gameObject.AddComponent<CanvasGroup>();
        fader.alpha = 0f;
        fader.interactable = false;
        fader.blocksRaycasts = false;

        // Wire up the controller
        var menu = canvasGo.AddComponent<MainMenu>();
        menu.continueButton = continueButton;
        menu.newGameButton = newGameButton;
        menu.settingsButton = settingsButton;
        menu.exitButton = exitButton;
        menu.continueDetail = detail;
        menu.confirmPanel = confirm.gameObject;
        menu.confirmYesButton = yesButton;
        menu.confirmNoButton = noButton;
        menu.hint = hint;
        menu.hintText = hintText;
        menu.fader = fader;
        menu.music = music;
        menu.sfx = sfx;
        menu.clickSound = Load<AudioClip>(ClickSoundPath);
        menu.backSound = Load<AudioClip>(BackSoundPath);
    }

    /// Rounded button with a label, accent stripe and hover animation.
    /// centered = confirm-box style: no accent stripe and the label doesn't slide on hover.
    static Button MenuButton(Transform parent, string name, string label, float height, float fontSize, Color normal, bool centered)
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
        image.pixelsPerUnitMultiplier = 0.6f; // below 1 enlarges the 9-slice corners, so the button looks rounder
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

        Image accent = null;
        if (!centered)
        {
            accent = Img(r, "Accent", rounded, new Color(Ink.r, Ink.g, Ink.b, 0f));
            accent.raycastTarget = false;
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
        fx.sfx = sfx;
        fx.hoverSound = hoverClip;
        return button;
    }

    /// Empty UI object (RectTransform only) under parent.
    static RectTransform UI(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    /// Image child. The rounded sprite is drawn 9-sliced (same corner size as the buttons) so it never stretches.
    static Image Img(Transform parent, string name, Sprite sprite, Color color)
    {
        var image = UI(name, parent).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        if (sprite != null && sprite == rounded)
        {
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 0.6f;
        }
        return image;
    }

    /// TMP label that fills its parent. No wrapping, and no raycasts so clicks reach the button underneath.
    static TextMeshProUGUI Text(Transform parent, string name, string value, float size, Color color,
                                HorizontalAlignmentOptions h, VerticalAlignmentOptions v, FontStyles style)
    {
        var r = UI(name, parent);
        Stretch(r);
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font;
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

    /// White-to-clear horizontal gradient, tinted by the Image colour. Made once and kept as an asset.
    static Sprite MakeSideGradient()
    {
        var existing = AssetDatabase.LoadAssetAtPath<Sprite>(GradientPath);
        if (existing != null) return existing;

        EnsureFolder(Path.GetDirectoryName(GradientPath).Replace("\\", "/"));
        var tex = new Texture2D(256, 4, TextureFormat.RGBA32, false);
        // Alpha goes from 1 at the left edge to 0 at the right; the 1.6 power makes it thin out sooner
        for (int x = 0; x < tex.width; x++)
        {
            float a = Mathf.Pow(1f - x / (tex.width - 1f), 1.6f);
            for (int y = 0; y < tex.height; y++) tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
        }
        File.WriteAllBytes(GradientPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(GradientPath);
        var importer = (TextureImporter)AssetImporter.GetAtPath(GradientPath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(GradientPath);
    }

    // ------------------------------------------------------------------ scenery pieces

    /// Floating grass island with a tapered dirt underside; top is where feet go.
    /// w x d = top size and h = total depth (m); bob/phase are passed to MenuFloat.
    static Transform Island(string name, Transform parent, Vector3 top, float w, float d, float h, float bob, float phase)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.position = top;

        TileTop(t, "block-grass-overhang-large", w, d, 1f, 2.1f);

        // Underside: up to three blocks, each narrower than the one above, until the depth h is used up
        float y = -1f;
        float rest = h - 1f;
        float[] widths = { 0.8f, 0.55f, 0.3f };
        for (int i = 0; i < widths.Length && rest > 0.05f; i++)
        {
            float layer = Mathf.Min(rest, i == 0 ? 1.4f : 1.1f);
            Spawn("block-grass-large-tall", t, new Vector3(0f, y - layer, 0f), new Vector3(w * widths[i], layer, d * widths[i]), i * 90f);
            y -= layer;
            rest -= layer;
        }

        AddFloat(t.gameObject, bob, phase, 0f);
        return t;
    }

    /// Floating hexagon stump: a grass cap diam wide over a narrower column, h deep in total (m).
    static void Hex(string name, Transform parent, Vector3 top, float diam, float h, float phase)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.position = top;

        Bounds b = ModelBounds("block-grass-hexagon");
        float s = b.size.x > 0f ? diam / Mathf.Min(b.size.x, b.size.z) : 1f;
        Spawn("block-grass-hexagon", t, new Vector3(0f, -1f, 0f), new Vector3(b.size.x * s, 1f, b.size.z * s), 0f);
        Spawn("block-grass-hexagon", t, new Vector3(0f, -h, 0f), new Vector3(b.size.x * s * 0.8f, h - 1f, b.size.z * s * 0.8f), 0f);

        AddFloat(t.gameObject, 0.18f, phase, 0f);
    }

    /// Thin floating platform (0.3 m thick) tiled from the "platform" model.
    static void Plank(string name, Transform parent, Vector3 top, float w, float d, float phase)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.position = top;
        TileTop(t, "platform", w, d, 0.3f, 1.7f);
        AddFloat(t.gameObject, 0.2f, phase, 0f);
    }

    /// Earth column from the forest floor up to top, with a grass cap.
    static void Pillar(Transform parent, float x, float z, float top, float w)
    {
        var t = new GameObject("Pillar").transform;
        t.SetParent(parent, false);
        t.position = new Vector3(x, top, z);

        Spawn("block-grass-large", t, new Vector3(0f, -1f, 0f), new Vector3(w, 1f, w), 0f);
        float body = top - 1f - FloorY;
        int segments = Mathf.Max(1, Mathf.CeilToInt(body / 4f));
        float seg = body / segments;
        for (int i = 0; i < segments; i++)
            Spawn("block-grass-large-tall", t, new Vector3(0f, -1f - seg * (i + 1), 0f), new Vector3(w * 0.92f, seg, w * 0.92f), (i % 2) * 90f);

        SetStatic(t.gameObject, true);
    }

    /// Decoration standing on an island (localBase is relative to the island top; height in m, yaw in degrees).
    static void Prop(string model, Transform island, Vector3 localBase, float height, float yaw)
    {
        SpawnHeight(model, island, localBase, height, yaw);
    }

    /// Spinning pickup hovering over an island.
    static void Floater(string model, Transform island, Vector3 localBase, float height, float spin)
    {
        var go = SpawnHeight(model, island, localBase, height, 0f);
        // Random phase (radians, roughly 0..2 pi) so floaters don't bob in step with each other
        if (go != null) AddFloat(go, 0.15f, Random.Range(0f, 6f), spin);
    }

    /// The player character standing on the hero island, looping its idle animation.
    static void Character(Transform island, Vector3 localBase, float yaw)
    {
        var holder = SpawnHeight(CharacterModel, island, localBase, 1.7f, yaw);
        if (holder == null || holder.transform.childCount == 0) return;

        AnimationClip idle = null;
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(ModelFolder + CharacterModel + ".fbx"))
            if (o is AnimationClip clip && clip.name == "idle") { idle = clip; break; }

        if (idle == null) { missing.Add(CharacterModel + " idle animation"); return; }
        // The pose goes on the model root (the holder's child), because the clip's paths are relative to it
        var pose = holder.transform.GetChild(0).gameObject.AddComponent<MenuCharacterPose>();
        pose.clip = idle;
    }

    /// Adds MenuFloat: bob = up/down amplitude (m), phase in radians, spin in degrees per second.
    /// Nothing is added if there is no bob and no spin.
    static void AddFloat(GameObject go, float bob, float phase, float spin)
    {
        if (bob <= 0f && spin == 0f) return;
        var f = go.AddComponent<MenuFloat>();
        f.bobHeight = bob;
        f.bobSpeed = 0.5f; // radians per second: one full bob about every 12.5 s
        f.phase = phase;
        f.spinSpeed = spin;
    }

    // ------------------------------------------------------------------ model helpers (same approach as ForestLevelBuilder)

    /// Loads ModelFolder/name.fbx (cached). Returns null and notes it in "missing" if it isn't there.
    static GameObject Model(string name)
    {
        if (models.TryGetValue(name, out var m)) return m;
        m = AssetDatabase.LoadAssetAtPath<GameObject>(ModelFolder + name + ".fbx");
        if (m == null && !missing.Contains(name)) missing.Add(name);
        models[name] = m;
        return m;
    }

    /// Combined renderer bounds of a model at scale 1 (cached; a 1 m cube if the model is missing).
    /// Measured on a throwaway instance at the origin, because a prefab asset has no world-space bounds.
    static Bounds ModelBounds(string name)
    {
        if (modelBounds.TryGetValue(name, out var b)) return b;
        var asset = Model(name);
        b = new Bounds(Vector3.zero, Vector3.one);
        if (asset != null)
        {
            var holder = new GameObject("tmp");
            PrefabUtility.InstantiatePrefab(asset, holder.transform);
            var rs = holder.GetComponentsInChildren<Renderer>();
            if (rs.Length > 0)
            {
                b = rs[0].bounds;
                for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            }
            Object.DestroyImmediate(holder);
        }
        modelBounds[name] = b;
        return b;
    }

    /// Empty object named after the model with a prefab instance inside. Callers scale and place the holder,
    /// not the prefab instance.
    static GameObject Holder(string name, Transform parent, out Bounds b)
    {
        b = default;
        var asset = Model(name);
        if (asset == null) return null;
        b = ModelBounds(name);
        var holder = new GameObject(name);
        holder.transform.SetParent(parent, false);
        PrefabUtility.InstantiatePrefab(asset, holder.transform);
        return holder;
    }

    /// Stretches a model so its bounds are exactly size, bottom-middle at localBottom. yaw: 0/90/180/270.
    static GameObject Spawn(string name, Transform parent, Vector3 localBottom, Vector3 size, float yaw)
    {
        var go = Holder(name, parent, out Bounds b);
        if (go == null) return null;

        // At 90/270 degrees the model's X and Z line up with the world's Z and X, so the scale axes swap
        bool sideways = Mathf.Abs(Mathf.Repeat(yaw, 180f) - 90f) < 1f;
        Vector3 scale = sideways
            ? new Vector3(size.z / b.size.x, size.y / b.size.y, size.x / b.size.z)
            : new Vector3(size.x / b.size.x, size.y / b.size.y, size.z / b.size.z);
        Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
        go.transform.localScale = scale;
        go.transform.localRotation = rot;
        go.transform.localPosition = localBottom - rot * Vector3.Scale(new Vector3(b.center.x, b.min.y, b.center.z), scale);
        return go;
    }

    /// Places a model at its natural proportions, scaled to a given height, standing on localBase.
    static GameObject SpawnHeight(string name, Transform parent, Vector3 localBase, float height, float yaw)
    {
        var go = Holder(name, parent, out Bounds b);
        if (go == null) return null;

        float s = b.size.y > 0.001f ? height / b.size.y : 1f;
        Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
        go.transform.localScale = Vector3.one * s;
        go.transform.localRotation = rot;
        go.transform.localPosition = localBase - rot * (new Vector3(b.center.x, b.min.y, b.center.z) * s);
        return go;
    }

    /// Covers a w x d area centred on p with tiles no bigger than maxTile, each thick deep, tops at local y = 0.
    /// The -0.01 stops float error from adding an extra row when w or d is an exact multiple of maxTile.
    static void TileTop(Transform p, string model, float w, float d, float thick, float maxTile)
    {
        int nx = Mathf.Max(1, Mathf.CeilToInt(w / maxTile - 0.01f));
        int nz = Mathf.Max(1, Mathf.CeilToInt(d / maxTile - 0.01f));
        float tw = w / nx, td = d / nz;
        for (int ix = 0; ix < nx; ix++)
            for (int iz = 0; iz < nz; iz++)
            {
                float cx = -w / 2f + tw * (ix + 0.5f);
                float cz = -d / 2f + td * (iz + 0.5f);
                Spawn(model, p, new Vector3(cx, -thick, cz), new Vector3(tw, thick, td), 0f);
            }
    }

    static void SetStatic(GameObject go, bool on)
    {
        foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.isStatic = on;
    }

    static float Range(System.Random rng, float min, float max) => min + (float)rng.NextDouble() * (max - min);

    /// Loads an asset by path; a missing one is noted for the end-of-build warning and returns null.
    static T Load<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null && !missing.Contains(path)) missing.Add(path);
        return asset;
    }

    // ------------------------------------------------------------------ project settings

    /// MainMenu goes to index 0 (the scene a build opens with) and ResetScene is removed.
    /// Then warns about any GameProgress level that isn't enabled in Build Settings.
    static void UpdateBuildSettings()
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => s.path == ScenePath || s.path == OldResetScene);
        scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();

        foreach (string level in GameProgress.Levels)
            if (!scenes.Exists(s => s.enabled && Path.GetFileNameWithoutExtension(s.path) == level))
                Debug.LogWarning("Main menu builder: level \"" + level + "\" (from GameProgress.Levels) is not in Build Settings, so the menu can't load it.");
    }

    /// Creates an asset folder, and any missing parent folders, if it doesn't exist yet.
    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string leaf = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, leaf);
    }
}
#endif
