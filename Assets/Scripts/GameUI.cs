// Fletcher Johnson
// 11/6/2026
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Builds the pause menu + stopwatch in code whenever a level loads, plus UI helper methods.
// Not on any GameObject: it hooks SceneManager at startup and builds for any scene with a PlayerMovement.
public static class GameUI
{
    // Menu colors (r, g, b, alpha)
    public static readonly Color Overlay = new Color(0f, 0f, 0f, 0.6f);
    public static readonly Color PanelColor = new Color(0.07f, 0.1f, 0.08f, 0.95f);
    public static readonly Color ButtonColor = new Color(0.18f, 0.45f, 0.28f);
    public static readonly Color ButtonHover = new Color(0.25f, 0.6f, 0.38f);
    public static readonly Color ButtonPressed = new Color(0.12f, 0.3f, 0.19f);

    // Runs at game start: listen for scene loads
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded; // -= first so it never gets added twice
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Safety net for the scene you pressed Play in, in case sceneLoaded didn't build it (TryBuild never builds twice)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void BuildForStartingScene()
    {
        TryBuild(SceneManager.GetActiveScene());
    }

    // Runs every time a new level loads (portal, level select)
    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;
        TryBuild(scene);
    }

    static void TryBuild(Scene scene)
    {
        if (Object.FindAnyObjectByType<PlayerMovement>() == null) return; // no player = not a playable scene
        if (Object.FindAnyObjectByType<PauseMenu>() != null) return;      // already built

        Build(scene.name);
    }

    // Creates the canvas, event system, stopwatch and pause menu
    static void Build(string sceneName)
    {
        // Canvas that scales with the screen (designed at 1920x1080)
        var canvasGO = new GameObject("Game UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100; // draw on top of other UI

        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Buttons need an EventSystem to be clickable (new Input System version)
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            es.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        // Stopwatch only on real levels, pause menu everywhere there's a player
        if (BestTimes.IsLevel(sceneName))
            canvasGO.AddComponent<LevelStopwatch>().Init(canvasGO.transform, sceneName);

        // "Press E to unlock ..." prompt for shrines. Generated levels have no HUD prefab, so add one unless the scene
        // already has its own. Made before the pause menu so the pause overlay draws over it.
        var interactor = Object.FindAnyObjectByType<PlayerInteractor>();
        if (interactor != null && Object.FindAnyObjectByType<InteractionUI>() == null)
        {
            var prompt = CreateText("Interact Prompt", canvasGO.transform, "", 36f,
                                    new Vector2(0f, -160f), new Vector2(900f, 60f), TextAlignmentOptions.Center);
            prompt.gameObject.SetActive(false);
            var ui = canvasGO.AddComponent<InteractionUI>();
            ui.interactor = interactor;
            ui.promptText = prompt;
        }

        canvasGO.AddComponent<PauseMenu>().Init(canvasGO.transform);
    }

    // ---------- Helpers ----------
    // Positions and sizes are in pixels of the 1920x1080 reference canvas.

    // Empty UI object, positioned from the center of its parent
    public static RectTransform CreateRect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    // Makes a UI object fill its whole parent
    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    // Plain colored box
    public static Image CreatePanel(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        var image = CreateRect(name, parent, position, size).gameObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    // White TextMeshPro text
    public static TextMeshProUGUI CreateText(string name, Transform parent, string text, float fontSize,
                                             Vector2 position, Vector2 size, TextAlignmentOptions alignment)
    {
        var tmp = CreateRect(name, parent, position, size).gameObject.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = alignment;
        tmp.color = Color.white;
        tmp.raycastTarget = false; // text shouldn't block clicks
        return tmp;
    }

    // Green button with a label; onClick runs when it's pressed
    public static Button CreateButton(string name, Transform parent, string label,
                                      Vector2 position, Vector2 size, UnityAction onClick)
    {
        Image image = CreatePanel(name, parent, position, size, Color.white);
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        // Button tints the white image with these colors
        ColorBlock colors = button.colors;
        colors.normalColor = ButtonColor;
        colors.highlightedColor = ButtonHover;
        colors.selectedColor = ButtonColor;
        colors.pressedColor = ButtonPressed;
        button.colors = colors;

        button.onClick.AddListener(onClick);

        TextMeshProUGUI text = CreateText("Label", image.transform, label, 36, Vector2.zero, size,
                                          TextAlignmentOptions.Center);
        Stretch(text.rectTransform);
        return button;
    }
}
