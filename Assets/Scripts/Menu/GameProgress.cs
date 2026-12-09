// Dylan Meyer, Fletcher Johnson
// 11/19/2026
// Main menu save data
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Remembers the last level the player entered so the main menu can offer Continue, and which levels the
/// player has finished, so Level Select only opens them in order.
/// It listens for scene loads on its own; Portal tells it when a level is finished.
///
/// Adding a level: put its scene name in Levels (in play order) and add the scene to Build Settings.
/// </summary>
public static class GameProgress
{
    /// <summary>Every playable level, in play order. New Game starts at the first one.</summary>
    public static readonly string[] Levels = { "Practice", "Ice_1", "Ice_2", "Ice_3", "Forest_1", "Forest_2", "Forest_3",
                                               "Cliffs_1", "Cliffs_2", "Cliffs_3" };

    public const string MainMenuScene = "MainMenu";

    // PlayerPrefs key holding the scene name of the last level entered
    const string LastLevelKey = "LastLevel";

    public static string FirstLevel => Levels[0];
    public static string LastLevel => PlayerPrefs.GetString(LastLevelKey, "");
    // A saved name that is no longer in Levels (renamed or removed scene) does not count as a save
    public static bool HasSave => IsLevel(LastLevel);

    public static bool IsLevel(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return false;
        foreach (string level in Levels)
            if (level == sceneName) return true;
        return false;
    }

    /// <summary>"Forest_2" -> "Forest 2", for showing on the Continue button.</summary>
    public static string DisplayName(string sceneName) => sceneName.Replace('_', ' ');

    // ---- Level unlocking: levels open in play order, each one once the level before it is finished ----

    // PlayerPrefs key prefix for "finished this level at least once" (value 1)
    const string CompletedPrefix = "Completed_";

    /// <summary>True once the player has gone through this level's portal at least once.</summary>
    public static bool IsCompleted(string sceneName) => PlayerPrefs.GetInt(CompletedPrefix + sceneName, 0) == 1;

    /// <summary>Called by Portal: remembers the level as finished, which unlocks the next one.</summary>
    public static void MarkCompleted(string sceneName)
    {
        if (!IsLevel(sceneName) || IsCompleted(sceneName)) return;
        PlayerPrefs.SetInt(CompletedPrefix + sceneName, 1);
        PlayerPrefs.Save();
    }

    /// <summary>The first level is always open; every other level opens once the one before it is finished.</summary>
    public static bool IsUnlocked(string sceneName)
    {
        int i = System.Array.IndexOf(Levels, sceneName);
        if (i <= 0) return true;   // the first level, or not a level at all
        return IsCompleted(Levels[i - 1]) || IsCompleted(sceneName);
    }

    /// <summary>The level that has to be finished before this one opens ("" for the first level).</summary>
    public static string PreviousLevel(string sceneName)
    {
        int i = System.Array.IndexOf(Levels, sceneName);
        return i > 0 ? Levels[i - 1] : "";
    }

    /// <summary>True for the last level in play order: its portal ends the game with the victory screen.</summary>
    public static bool IsFinalLevel(string sceneName) => sceneName == Levels[Levels.Length - 1];

    /// <summary>Forget the saved level, every finished level and every unlocked ability. Called by New Game.</summary>
    public static void StartNewGame()
    {
        ClearSave();
        foreach (string level in Levels) PlayerPrefs.DeleteKey(CompletedPrefix + level);
        PlayerPrefs.Save();
        AbilityProgress.Clear();
    }

    /// <summary>Forget only the saved level; unlocked abilities are kept.</summary>
    public static void ClearSave()
    {
        PlayerPrefs.DeleteKey(LastLevelKey);
        PlayerPrefs.Save();
    }

    // Unity calls this once before the first scene loads. Removing the handler first avoids a double
    // subscription when Domain Reload is turned off in the Enter Play Mode settings.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ListenForLevels()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Any scene listed in Levels becomes the Continue point as soon as it loads; other scenes are ignored
    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!IsLevel(scene.name)) return;

        PlayerPrefs.SetString(LastLevelKey, scene.name);
        PlayerPrefs.Save();
    }
}
