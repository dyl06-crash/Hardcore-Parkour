// Main menu save data
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Remembers the last level the player entered so the main menu can offer Continue.
/// It listens for scene loads on its own, so no level script has to call it.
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

    /// <summary>Forget the saved level and every unlocked ability. Called by New Game.</summary>
    public static void StartNewGame()
    {
        ClearSave();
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
