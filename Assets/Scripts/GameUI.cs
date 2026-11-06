using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Builds the in-game UI (pause menu + stopwatch) by code every time a scene with a player loads,
/// so nobody has to add anything to the level scenes by hand.
/// Also has small helper functions for making text, panels and buttons.
/// </summary>
public static class GameUI
{
    // Colors used by the menus
    public static readonly Color Overlay = new Color(0f, 0f, 0f, 0.6f);
    public static readonly Color PanelColor = new Color(0.07f, 0.1f, 0.08f, 0.95f);
    public static readonly Color ButtonColor = new Color(0.18f, 0.45f, 0.28f);
    public static readonly Color ButtonHover = new Color(0.25f, 0.6f, 0.38f);
    public static readonly Color ButtonPressed = new Color(0.12f, 0.3f, 0.19f);

    // Runs once when the game starts, before the first scene loads
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded; // -= first so it never gets added twice
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;
        if (Object.FindAnyObjectByType<PlayerMovement>() == null) return; // no player = not a playable scene
        if (Object.FindAnyObjectByType<PauseMenu>() != null) return;      // already built

        Build(scene.name);
    }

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

        // Buttons need an EventSystem to be clickable. We use the new Input System's UI module.
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            es.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        // Stopwatch only on real levels (Forest 1-3), pause menu everywhere there is a player
        if (BestTimes.IsLevel(sceneName))
            canvasGO.AddComponent<LevelStopwatch>().Init(canvasGO.transform, sceneName);

        canvasGO.AddComponent<PauseMenu>().Init(canvasGO.transform);
    }

    // ---------- Helpers ----------

    /// <summary> Empty UI object placed relative to the center of its parent. </summary>
    public static RectTransform CreateRect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    /// <summary> Makes a UI object stretch to fill its whole parent. </summary>
    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public static Image CreatePanel(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        var image = CreateRect(name, parent, position, size).gameObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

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
