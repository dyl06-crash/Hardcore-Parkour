// Fletcher Johnson
// 11/6/2026
using UnityEngine;

// Level list + saved best times (PlayerPrefs). Static so any script can use it.
public static class BestTimes
{
    // One level: scene file name + button name
    public struct LevelInfo
    {
        public string sceneName;    // must match the scene file name
        public string displayName;  // shown on the button

        public LevelInfo(string sceneName, string displayName)
        {
            this.sceneName = sceneName;
            this.displayName = displayName;
        }
    }

    // Timed levels, in Level Select order (add new ones here + in Build Profiles).
    // Only these scenes get a stopwatch; PauseMenu lays them out 3 per column, one world per column.
    public static readonly LevelInfo[] Levels =
    {
        new LevelInfo("Ice_1", "Ice 1"),
        new LevelInfo("Ice_2", "Ice 2"),
        new LevelInfo("Ice_3", "Ice 3"),
        new LevelInfo("Forest_1", "Forest 1"),
        new LevelInfo("Forest_2", "Forest 2"),
        new LevelInfo("Forest_3", "Forest 3"),
        new LevelInfo("Cliffs_1", "Cliffs 1"),
        new LevelInfo("Cliffs_2", "Cliffs 2"),
        new LevelInfo("Cliffs_3", "Cliffs 3"),
    };

    const string KeyPrefix = "BestTime_";   // save key = "BestTime_" + scene name

    // Is this scene a timed level?
    public static bool IsLevel(string sceneName)
    {
        foreach (LevelInfo level in Levels)
            if (level.sceneName == sceneName) return true;
        return false;
    }

    // Gets the saved best; false if never finished (-1 = nothing saved)
    public static bool TryGet(string sceneName, out float seconds)
    {
        seconds = PlayerPrefs.GetFloat(KeyPrefix + sceneName, -1f);
        return seconds > 0f;
    }

    // Saves the time only if it beats the old best; true = new record
    public static bool Submit(string sceneName, float seconds)
    {
        if (TryGet(sceneName, out float best) && best <= seconds) return false;

        PlayerPrefs.SetFloat(KeyPrefix + sceneName, seconds);
        PlayerPrefs.Save();
        return true;
    }

    // Wipes all best times (not called by the game; kept for testing)
    public static void ClearAll()
    {
        foreach (LevelInfo level in Levels)
            PlayerPrefs.DeleteKey(KeyPrefix + level.sceneName);
        PlayerPrefs.Save();
    }

    // 83.456 seconds -> "1:23.45" (rounds down to the hundredth)
    public static string Format(float seconds)
    {
        int hundredths = (int)(seconds * 100f);   // whole time in 1/100ths of a second
        int minutes = hundredths / 6000;
        int secs = (hundredths / 100) % 60;
        int centis = hundredths % 100;
        return minutes + ":" + secs.ToString("00") + "." + centis.ToString("00");
    }
}
