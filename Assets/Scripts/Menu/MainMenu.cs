// Main menu: Continue / New Game / Settings / Exit
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Sits on the main menu Canvas and runs its buttons, New Game confirmation, Settings screen, fades and volumes.
/// The scene is made by Tools > Hardcore Parkour > Build Main Menu, which also fills in these references.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Header("Main buttons")]
    public Button continueButton;
    public Button newGameButton;
    public Button settingsButton;
    public Button exitButton;
    [Tooltip("Small text on the Continue button that names the saved level")]
    public TextMeshProUGUI continueDetail;

    [Header("New Game confirmation (only shown when there is a save to lose)")]
    public GameObject confirmPanel;
    public Button confirmYesButton;
    public Button confirmNoButton;

    [Header("Hint line (short message under the buttons)")]
    public CanvasGroup hint;
    public TextMeshProUGUI hintText;

    [Header("Fade to black")]
    public CanvasGroup fader;
    // Seconds per fade (in when the menu opens, out before loading a level or quitting)
    public float fadeTime = 0.6f;

    [Header("Audio")]
    public AudioSource music;
    public AudioSource sfx;
    public AudioClip clickSound;
    public AudioClip backSound;

    // Set once a level load or quit has started, so further button presses are ignored
    bool busy;
    float musicBase = 1f;  // volumes set in the scene, before the Settings sliders scale them
    float sfxBase = 1f;
    Coroutine hintRoutine;
    SettingsMenu settings;

    void Awake()
    {
        continueButton.onClick.AddListener(OnContinue);
        newGameButton.onClick.AddListener(OnNewGame);
        settingsButton.onClick.AddListener(OnSettings);
        exitButton.onClick.AddListener(OnExit);

        if (confirmYesButton != null) confirmYesButton.onClick.AddListener(OnConfirmYes);
        if (confirmNoButton != null) confirmNoButton.onClick.AddListener(CloseConfirm);

        if (music != null) musicBase = music.volume;
        if (sfx != null) sfxBase = sfx.volume;
    }

    void OnEnable() => GameSettings.Changed += ApplyVolumes;
    void OnDisable() => GameSettings.Changed -= ApplyVolumes;

    void Start()
    {
        // Coming back from a level: make sure the mouse is usable and time is running
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        bool hasSave = GameProgress.HasSave;
        continueButton.interactable = hasSave;
        if (continueDetail != null)
            continueDetail.text = hasSave ? GameProgress.DisplayName(GameProgress.LastLevel) : "No save yet";

        if (confirmPanel != null) confirmPanel.SetActive(false);
        if (hint != null) hint.alpha = 0f;
        ApplyVolumes();

        // Settings screen, styled like the New Game confirmation box
        settings = SettingsMenu.Create(transform, MakeSettingsTheme());
        settings.Closed += OnSettingsClosed;
        if (fader != null) fader.transform.SetAsLastSibling(); // the fade stays on top of everything

        Select(hasSave ? continueButton : newGameButton);

        if (fader != null)
        {
            fader.alpha = 1f;
            StartCoroutine(Fade(1f, 0f, false));
        }
    }

    void Update()
    {
        // Esc (or B on a gamepad) closes Settings
        if (settings != null && settings.IsOpen)
        {
            if (CancelPressed()) settings.Close();
            return;
        }

        // Esc (or B on a gamepad) backs out of the confirmation box
        if (confirmPanel != null && confirmPanel.activeSelf && CancelPressed())
            CloseConfirm();
    }

    // ------------------------------------------------------------------ buttons

    void OnContinue()
    {
        if (busy || !GameProgress.HasSave) return;
        Play(clickSound);
        StartCoroutine(LoadLevel(GameProgress.LastLevel));
    }

    void OnNewGame()
    {
        if (busy) return;
        Play(clickSound);

        if (GameProgress.HasSave && confirmPanel != null) OpenConfirm();
        else BeginNewGame();
    }

    void OnSettings()
    {
        if (busy) return;
        Play(clickSound);
        settings.Open();
        // Open() moves the Settings panel to the front, so put the fader back on top
        if (fader != null) fader.transform.SetAsLastSibling();
    }

    void OnSettingsClosed()
    {
        Play(backSound);
        Select(settingsButton);
    }

    void OnExit()
    {
        if (busy) return;
        Play(clickSound);
        StartCoroutine(Quit());
    }

    void OnConfirmYes()
    {
        if (busy) return;
        Play(clickSound);
        confirmPanel.SetActive(false);
        BeginNewGame();
    }

    void BeginNewGame()
    {
        GameProgress.StartNewGame();
        StartCoroutine(LoadLevel(GameProgress.FirstLevel));
    }

    // ------------------------------------------------------------------ confirmation box

    void OpenConfirm()
    {
        confirmPanel.SetActive(true);
        Select(confirmNoButton); // the safe choice is the default
    }

    void CloseConfirm()
    {
        if (busy) return;
        Play(backSound);
        confirmPanel.SetActive(false);
        Select(newGameButton);
    }

    // ------------------------------------------------------------------ helpers

    IEnumerator LoadLevel(string sceneName)
    {
        busy = true;
        yield return Fade(0f, 1f, true);
        SceneManager.LoadScene(sceneName);
    }

    IEnumerator Quit()
    {
        busy = true;
        yield return Fade(0f, 1f, true);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    /// Fades the black overlay from/to the given alpha; fadeMusic also fades the music out to silence.
    /// Uses unscaled time so it works even if paused.
    IEnumerator Fade(float from, float to, bool fadeMusic)
    {
        if (fader == null) yield break;

        // Block clicks while fading; keep blocking afterwards only if the screen ends up black
        fader.blocksRaycasts = true;
        for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / fadeTime);
            fader.alpha = Mathf.Lerp(from, to, k);
            if (fadeMusic && music != null) music.volume = Mathf.Lerp(musicBase * GameSettings.MusicVolume, 0f, k);
            yield return null;
        }
        fader.alpha = to;
        fader.blocksRaycasts = to > 0.5f;
    }

    void ShowHint(string message)
    {
        if (hint == null) return;
        if (hintText != null) hintText.text = message;
        if (hintRoutine != null) StopCoroutine(hintRoutine);
        hintRoutine = StartCoroutine(HintRoutine());
    }

    // Fade in over 0.15 s, hold for 1.8 s, fade out over 0.5 s (all real time)
    IEnumerator HintRoutine()
    {
        for (float t = 0f; t < 0.15f; t += Time.unscaledDeltaTime) { hint.alpha = t / 0.15f; yield return null; }
        hint.alpha = 1f;
        yield return new WaitForSecondsRealtime(1.8f);
        for (float t = 0f; t < 0.5f; t += Time.unscaledDeltaTime) { hint.alpha = 1f - t / 0.5f; yield return null; }
        hint.alpha = 0f;
    }

    /// Music / Effects sliders scale the volumes the scene was built with.
    void ApplyVolumes()
    {
        if (busy) return; // don't fight the fade-out
        if (music != null) music.volume = musicBase * GameSettings.MusicVolume;
        if (sfx != null) sfx.volume = sfxBase * GameSettings.SfxVolume;
    }

    /// Cream box, ink text and leaf-green highlights, matching the rest of the main menu.
    SettingsTheme MakeSettingsTheme()
    {
        Color cream = new Color(0.98f, 0.96f, 0.88f);
        Color sage = new Color(0.84f, 0.9f, 0.8f);
        Color ink = new Color(0.09f, 0.22f, 0.16f);
        Color leaf = new Color(0.55f, 0.85f, 0.5f);
        Color leafDark = new Color(0.4f, 0.7f, 0.42f);

        // Reuse the menu buttons' hover tick for Settings value changes and button hovers
        var fx = continueButton.GetComponent<MenuButtonFx>();
        return new SettingsTheme
        {
            overlay = new Color(0f, 0f, 0f, 0.55f),
            panel = cream,
            title = ink,
            text = ink,
            section = new Color(0.25f, 0.5f, 0.3f),
            rowSelected = new Color(leaf.r, leaf.g, leaf.b, 0.35f),
            track = new Color(ink.r, ink.g, ink.b, 0.15f),
            fill = leafDark,
            handle = ink,
            handleSelected = new Color(0.22f, 0.48f, 0.3f),
            button = sage,
            buttonHover = leaf,
            buttonPressed = leafDark,
            buttonText = ink,
            sprite = continueButton.image != null ? continueButton.image.sprite : null, // the menu's rounded box
            sfx = sfx,
            changeSound = fx != null ? fx.hoverSound : null,
        };
    }

    void Select(Button button)
    {
        if (button != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    void Play(AudioClip clip)
    {
        if (sfx != null && clip != null) sfx.PlayOneShot(clip);
    }

    static bool CancelPressed()
    {
        return (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);
    }
}
