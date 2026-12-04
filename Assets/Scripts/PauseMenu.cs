using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Esc menu: Resume, Level Select (with best times), Settings, Main Menu. Added by GameUI.
public class PauseMenu : MonoBehaviour
{
    // True while the menu is open (the game is frozen with Time.timeScale = 0)
    public static bool IsPaused { get; private set; }

    GameObject root;        // dark background + both panels
    GameObject mainPanel;   // Resume / Level Select / Settings / Main Menu
    GameObject levelPanel;  // Ice 1-3 / Forest 1-3 / Cliffs 1-3
    SettingsMenu settings;  // shared settings screen (Assets/Scripts/Settings)

    readonly List<TextMeshProUGUI> bestTexts = new List<TextMeshProUGUI>();   // "Best:" labels
    readonly List<Behaviour> playerScripts = new List<Behaviour>();          // scripts we turned off
    bool turnPlayerBackOn;                                                   // resume waiting for LateUpdate

    // Clears the static each Play, so it's still reset if domain reload is turned off (Enter Play Mode Options)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => IsPaused = false;

    // Builds all panels and buttons (called by GameUI)
    public void Init(Transform canvas)
    {
        // Full-screen dark overlay
        var overlay = GameUI.CreatePanel("Pause Menu", canvas, Vector2.zero, Vector2.zero, GameUI.Overlay);
        GameUI.Stretch(overlay.rectTransform);
        root = overlay.gameObject;

        // Main panel: title + Resume / Level Select / Settings / Main Menu
        mainPanel = GameUI.CreatePanel("Main Panel", root.transform, Vector2.zero, new Vector2(520, 600),
                                       GameUI.PanelColor).gameObject;
        GameUI.CreateText("Title", mainPanel.transform, "PAUSED", 64, new Vector2(0, 205), new Vector2(480, 90),
                          TextAlignmentOptions.Center);
        GameUI.CreateButton("Resume", mainPanel.transform, "Resume", new Vector2(0, 90), new Vector2(360, 80), Resume);
        GameUI.CreateButton("Level Select", mainPanel.transform, "Level Select", new Vector2(0, -10),
                            new Vector2(360, 80), ShowLevelSelect);
        GameUI.CreateButton("Settings", mainPanel.transform, "Settings", new Vector2(0, -110),
                            new Vector2(360, 80), ShowSettings);
        GameUI.CreateButton("Main Menu", mainPanel.transform, "Main Menu", new Vector2(0, -210),
                            new Vector2(360, 80), () => LoadLevel(GameProgress.MainMenuScene));

        // Level select panel
        // One column per world (3 levels each, in BestTimes.Levels order): Ice | Forest | Cliffs
        const int perColumn = 3;
        int columns = (BestTimes.Levels.Length + perColumn - 1) / perColumn;
        levelPanel = GameUI.CreatePanel("Level Select Panel", root.transform, Vector2.zero,
                                        new Vector2(Mathf.Max(760, columns * 370 + 60), 740), GameUI.PanelColor).gameObject;
        GameUI.CreateText("Title", levelPanel.transform, "LEVEL SELECT", 60, new Vector2(0, 305), new Vector2(700, 90),
                          TextAlignmentOptions.Center);

        // Each level: its button, with its best time just under it
        for (int i = 0; i < BestTimes.Levels.Length; i++)
        {
            BestTimes.LevelInfo level = BestTimes.Levels[i];
            float x = (i / perColumn - (columns - 1) / 2f) * 370f;   // columns 370px apart, centred
            float y = 190 - (i % perColumn) * 150;                    // rows 150px apart

            GameUI.CreateButton(level.displayName, levelPanel.transform, level.displayName,
                                new Vector2(x, y), new Vector2(320, 62), () => LoadLevel(level.sceneName));

            bestTexts.Add(GameUI.CreateText("Best Time", levelPanel.transform, "", 30, new Vector2(x, y - 55),
                                            new Vector2(320, 44), TextAlignmentOptions.Center));
        }

        GameUI.CreateButton("Back", levelPanel.transform, "Back", new Vector2(0, -300), new Vector2(240, 60), ShowMain);

        // Settings screen (same one the main menu uses, in the pause menu's colors)
        settings = SettingsMenu.Create(root.transform, SettingsTheme.Pause());
        settings.Closed += ShowMain;

        root.SetActive(false);   // hidden until Esc
    }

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
        // Deselect the last clicked button so it doesn't stay highlighted
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    void ShowSettings()
    {
        mainPanel.SetActive(false);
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
}
