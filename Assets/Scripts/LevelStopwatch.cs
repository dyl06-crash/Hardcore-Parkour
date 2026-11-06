using TMPro;
using UnityEngine;

/// <summary>
/// Stopwatch in the top-right corner. Starts when the level loads, stops when the player
/// reaches the Portal, and saves the time if it's a new best.
/// Created automatically by GameUI, so it doesn't need to be added to scenes.
/// </summary>
public class LevelStopwatch : MonoBehaviour
{
    /// <summary> The stopwatch in the current level (null if this scene isn't a timed level). </summary>
    public static LevelStopwatch Current { get; private set; }

    public float Elapsed { get; private set; }

    string sceneName;
    bool running;
    TextMeshProUGUI timeText;

    public void Init(Transform canvas, string levelSceneName)
    {
        Current = this;
        sceneName = levelSceneName;

        // Dark box pinned to the top-right corner
        var box = GameUI.CreatePanel("Stopwatch", canvas, new Vector2(-30, -30), new Vector2(300, 84),
                                     new Color(0f, 0f, 0f, 0.45f));
        box.rectTransform.anchorMin = box.rectTransform.anchorMax = new Vector2(1, 1);
        box.rectTransform.pivot = new Vector2(1, 1);
        box.rectTransform.anchoredPosition = new Vector2(-30, -30); // 30px in from the corner
        box.raycastTarget = false;

        timeText = GameUI.CreateText("Time", box.transform, "", 54, Vector2.zero, new Vector2(300, 84),
                                     TextAlignmentOptions.Center);
        GameUI.Stretch(timeText.rectTransform);

        Elapsed = 0f;
        running = true;
        UpdateText();
    }

    void OnDestroy()
    {
        if (Current == this) Current = null;
    }

    void Update()
    {
        // Time.deltaTime is 0 while paused, so pausing stops the clock automatically
        if (running) Elapsed += Time.deltaTime;
        UpdateText();
    }

    void UpdateText()
    {
        // <mspace> gives every digit the same width so the numbers don't wiggle
        timeText.text = "<mspace=0.6em>" + BestTimes.Format(Elapsed) + "</mspace>";
    }

    /// <summary> Called by the Portal when the level is finished. </summary>
    public void Finish()
    {
        if (!running) return;
        running = false;

        bool newBest = BestTimes.Submit(sceneName, Elapsed);
        Debug.Log($"{sceneName} finished in {BestTimes.Format(Elapsed)}" + (newBest ? " - new best!" : ""));
    }
}
