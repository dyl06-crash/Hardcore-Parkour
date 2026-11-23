// Main menu: Continue / New Game / Settings / Exit
// The scene is made by Tools > Hardcore Parkour > Build Main Menu, which also fills in these references.
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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

    [Header("Hint line (\"Settings are coming soon\")")]
    public CanvasGroup hint;
    public TextMeshProUGUI hintText;

    [Header("Fade to black")]
    public CanvasGroup fader;
    public float fadeTime = 0.6f;

    [Header("Audio")]
    public AudioSource music;
    public AudioSource sfx;
    public AudioClip clickSound;
    public AudioClip backSound;

    bool busy;
    float musicVolume = 1f;
    Coroutine hintRoutine;

    void Awake()
    {
        continueButton.onClick.AddListener(OnContinue);
        newGameButton.onClick.AddListener(OnNewGame);
        settingsButton.onClick.AddListener(OnSettings);
        exitButton.onClick.AddListener(OnExit);

        if (confirmYesButton != null) confirmYesButton.onClick.AddListener(OnConfirmYes);
        if (confirmNoButton != null) confirmNoButton.onClick.AddListener(CloseConfirm);
    }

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
        if (music != null) musicVolume = music.volume;

        Select(hasSave ? continueButton : newGameButton);

        if (fader != null)
        {
            fader.alpha = 1f;
            StartCoroutine(Fade(1f, 0f, false));
        }
    }

    void Update()
    {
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
        ShowHint("Settings are coming soon");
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

    /// Fades the black overlay (and optionally the music). Uses unscaled time so it works even if paused.
    IEnumerator Fade(float from, float to, bool fadeMusic)
    {
        if (fader == null) yield break;

        fader.blocksRaycasts = true;
        for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / fadeTime);
            fader.alpha = Mathf.Lerp(from, to, k);
            if (fadeMusic && music != null) music.volume = Mathf.Lerp(musicVolume, 0f, k);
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

    IEnumerator HintRoutine()
    {
        for (float t = 0f; t < 0.15f; t += Time.unscaledDeltaTime) { hint.alpha = t / 0.15f; yield return null; }
        hint.alpha = 1f;
        yield return new WaitForSecondsRealtime(1.8f);
        for (float t = 0f; t < 0.5f; t += Time.unscaledDeltaTime) { hint.alpha = 1f - t / 0.5f; yield return null; }
        hint.alpha = 0f;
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
