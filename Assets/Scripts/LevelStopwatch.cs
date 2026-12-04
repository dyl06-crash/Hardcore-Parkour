using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Top-right level timer. Added by GameUI; stopped by the Portal.
// It starts on the player's first move, jump or dash, so loading the scene doesn't count toward the time.
public class LevelStopwatch : MonoBehaviour
{
    // The stopwatch in this level, so Portal can reach it
    public static LevelStopwatch Current { get; private set; }

    public float Elapsed { get; private set; }   // seconds since the first move (timed DisappearingPlatforms use it)

    // Clears the static each Play, so it's still reset if domain reload is turned off (Enter Play Mode Options)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Current = null;

    string sceneName;           // level being timed
    bool running;               // is the clock counting
    bool started;               // has the player made their first move yet
    TextMeshProUGUI timeText;   // on-screen time

    // Builds the timer box (called by GameUI)
    public void Init(Transform canvas, string levelSceneName)
    {
        Current = this;
        sceneName = levelSceneName;

        // Dark box pinned 30px in from the top-right corner
        var box = GameUI.CreatePanel("Stopwatch", canvas, new Vector2(-30, -30), new Vector2(300, 84),
                                     new Color(0f, 0f, 0f, 0.45f));
        box.rectTransform.anchorMin = box.rectTransform.anchorMax = new Vector2(1, 1);
        box.rectTransform.pivot = new Vector2(1, 1);
        box.rectTransform.anchoredPosition = new Vector2(-30, -30);
        box.raycastTarget = false;   // don't block clicks

        timeText = GameUI.CreateText("Time", box.transform, "", 54, Vector2.zero, new Vector2(300, 84),
                                     TextAlignmentOptions.Center);
        GameUI.Stretch(timeText.rectTransform);

        Elapsed = 0f;
        running = true;
        started = false;
        UpdateText();
    }

    // Clear Current when the level unloads
    void OnDestroy()
    {
        if (Current == this) Current = null;
    }

    void Update()
    {
        // The run starts on the first move, jump or dash. Ignored while paused, so keys used in the pause menu don't start it.
        if (running && !started && Time.timeScale > 0f && RunInputPressed()) started = true;

        // deltaTime is 0 while paused, so the clock stops on its own
        if (running && started) Elapsed += Time.deltaTime;
        UpdateText();
    }

    // Movement keys (WASD / arrows), jump (Space) or dash (Q): the same keys PlayerMovement and DashAbility read
    static bool RunInputPressed()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return true;   // no keyboard: just start
        return k.wKey.isPressed || k.aKey.isPressed || k.sKey.isPressed || k.dKey.isPressed
            || k.upArrowKey.isPressed || k.downArrowKey.isPressed || k.leftArrowKey.isPressed || k.rightArrowKey.isPressed
            || k.spaceKey.isPressed || k.qKey.isPressed;
    }

    void UpdateText()
    {
        // <mspace> keeps digits the same width so they don't wiggle
        timeText.text = "<mspace=0.6em>" + BestTimes.Format(Elapsed) + "</mspace>";
    }

    // Called by Portal: stop the clock and save if it's a record
    public void Finish()
    {
        if (!running) return;   // only count once
        running = false;

        bool newBest = BestTimes.Submit(sceneName, Elapsed);
        Debug.Log($"{sceneName} finished in {BestTimes.Format(Elapsed)}" + (newBest ? " - new best!" : ""));
    }
}
