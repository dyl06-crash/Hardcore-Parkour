using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Esc opens the pause menu (Resume / Level Select). Level Select lists Forest 1-3
/// with each level's best time next to its button.
/// Created automatically by GameUI, so it doesn't need to be added to scenes.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    GameObject root;        // dark background + both panels
    GameObject mainPanel;   // Resume / Level Select
    GameObject levelPanel;  // Forest 1 / 2 / 3

    // Best-time text next to each level button, so we can refresh it when the panel opens
    readonly List<TextMeshProUGUI> bestTexts = new List<TextMeshProUGUI>();

    // Player scripts we switch off while paused so the player can't move or look around
    readonly List<Behaviour> playerScripts = new List<Behaviour>();
    bool turnPlayerBackOn;

    // Resets the static if "Enter Play Mode Options" has domain reload turned off
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => IsPaused = false;

    public void Init(Transform canvas)
    {
        // Full-screen dark overlay
        var overlay = GameUI.CreatePanel("Pause Menu", canvas, Vector2.zero, Vector2.zero, GameUI.Overlay);
        GameUI.Stretch(overlay.rectTransform);
        root = overlay.gameObject;

        // --- Main pause panel ---
        mainPanel = GameUI.CreatePanel("Main Panel", root.transform, Vector2.zero, new Vector2(520, 420),
                                       GameUI.PanelColor).gameObject;
        GameUI.CreateText("Title", mainPanel.transform, "PAUSED", 64, new Vector2(0, 135), new Vector2(480, 90),
                          TextAlignmentOptions.Center);
        GameUI.CreateButton("Resume", mainPanel.transform, "Resume", new Vector2(0, 15), new Vector2(360, 80), Resume);
        GameUI.CreateButton("Level Select", mainPanel.transform, "Level Select", new Vector2(0, -95),
                            new Vector2(360, 80), ShowLevelSelect);

        // --- Level select panel ---
        levelPanel = GameUI.CreatePanel("Level Select Panel", root.transform, Vector2.zero, new Vector2(760, 580),
                                        GameUI.PanelColor).gameObject;
        GameUI.CreateText("Title", levelPanel.transform, "LEVEL SELECT", 60, new Vector2(0, 215), new Vector2(700, 90),
                          TextAlignmentOptions.Center);

        for (int i = 0; i < BestTimes.Levels.Length; i++)
        {
            BestTimes.LevelInfo level = BestTimes.Levels[i];
            float y = 95 - i * 110;

            GameUI.CreateButton(level.displayName, levelPanel.transform, level.displayName,
                                new Vector2(-140, y), new Vector2(320, 80), () => LoadLevel(level.sceneName));

            bestTexts.Add(GameUI.CreateText("Best Time", levelPanel.transform, "", 34, new Vector2(185, y),
                                            new Vector2(300, 80), TextAlignmentOptions.MidlineLeft));
        }

        GameUI.CreateButton("Back", levelPanel.transform, "Back", new Vector2(0, -235), new Vector2(240, 64), ShowMain);

        root.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (!IsPaused) Pause();
        else if (levelPanel.activeSelf) ShowMain(); // Esc on Level Select goes back
        else Resume();
    }

    void LateUpdate()
    {
        // Turn the player back on at the END of the frame. If we did it right away, the camera
        // script would still see this frame's Esc press / click and unlock the mouse again.
        if (!turnPlayerBackOn) return;
        turnPlayerBackOn = false;

        foreach (Behaviour script in playerScripts)
            if (script != null) script.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f; // freezes physics, the stopwatch and anything using Time.deltaTime

        // Stop movement, mouse look and interacting.
        // (If a resume is still waiting to happen, the scripts are already off and in the list.)
        if (!turnPlayerBackOn)
        {
            playerScripts.Clear();
            AddPlayerScript(FindAnyObjectByType<PlayerMovement>());
            AddPlayerScript(FindAnyObjectByType<PlayerCamera>());
            AddPlayerScript(FindAnyObjectByType<PlayerInteractor>());
        }
        turnPlayerBackOn = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        root.SetActive(true);
        ShowMain();
    }

    void AddPlayerScript(Behaviour script)
    {
        if (script == null || !script.enabled) return;
        script.enabled = false;
        playerScripts.Add(script);
    }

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
    }

    void ShowLevelSelect()
    {
        // Refresh the best times every time the panel opens
        for (int i = 0; i < BestTimes.Levels.Length; i++)
        {
            bestTexts[i].text = BestTimes.TryGet(BestTimes.Levels[i].sceneName, out float best)
                ? "Best: " + BestTimes.Format(best)
                : "Best: --:--";
        }

        mainPanel.SetActive(false);
        levelPanel.SetActive(true);
    }

    void LoadLevel(string sceneName)
    {
        IsPaused = false;
        Time.timeScale = 1f; // otherwise the new level would start frozen
        SceneManager.LoadScene(sceneName);
    }

    void OnDestroy()
    {
        // Never leave the game frozen if this menu gets destroyed while paused
        if (IsPaused)
        {
            IsPaused = false;
            Time.timeScale = 1f;
        }
    }
}
