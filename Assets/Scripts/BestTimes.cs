using UnityEngine;

/// <summary>
/// The list of levels plus each level's best (fastest) time.
/// Best times are saved in PlayerPrefs, so they survive quitting the game.
/// </summary>
public static class BestTimes
{
    /// <summary> One level: the scene file name and the name shown on the button. </summary>
    public struct LevelInfo
    {
        public string sceneName;
        public string displayName;

        public LevelInfo(string sceneName, string displayName)
        {
            this.sceneName = sceneName;
            this.displayName = displayName;
        }
    }

    /// <summary> Levels shown in Level Select. Add new levels here (they must also be in Build Profiles). </summary>
    public static readonly LevelInfo[] Levels =
    {
        new LevelInfo("Forest_1", "Forest 1"),
        new LevelInfo("Forest_2", "Forest 2"),
        new LevelInfo("Forest_3", "Forest 3"),
    };

    const string KeyPrefix = "BestTime_";

    /// <summary> True if this scene is one of our timed levels. </summary>
    public static bool IsLevel(string sceneName)
    {
        foreach (LevelInfo level in Levels)
            if (level.sceneName == sceneName) return true;
        return false;
    }

    /// <summary> Gets the saved best time. Returns false if the level has never been finished. </summary>
    public static bool TryGet(string sceneName, out float seconds)
    {
        seconds = PlayerPrefs.GetFloat(KeyPrefix + sceneName, -1f);
        return seconds > 0f;
    }

    /// <summary> Saves the time if it beats the old best. Returns true if it was a new best. </summary>
    public static bool Submit(string sceneName, float seconds)
    {
        if (TryGet(sceneName, out float best) && best <= seconds) return false;

        PlayerPrefs.SetFloat(KeyPrefix + sceneName, seconds);
        PlayerPrefs.Save();
        return true;
    }

    /// <summary> Deletes every saved best time. </summary>
    public static void ClearAll()
    {
        foreach (LevelInfo level in Levels)
            PlayerPrefs.DeleteKey(KeyPrefix + level.sceneName);
        PlayerPrefs.Save();
    }

    /// <summary> 83.456 seconds becomes "1:23.45". </summary>
    public static string Format(float seconds)
    {
        int hundredths = (int)(seconds * 100f);   // whole time in 1/100ths of a second
        int minutes = hundredths / 6000;
        int secs = (hundredths / 100) % 60;
        int centis = hundredths % 100;
        return minutes + ":" + secs.ToString("00") + "." + centis.ToString("00");
    }
}
