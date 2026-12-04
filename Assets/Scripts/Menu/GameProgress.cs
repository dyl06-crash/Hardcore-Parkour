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
    public static readonly string[] Levels = { "Forest_1", "Forest_2", "Forest_3", "Cliffs_1", "Cliffs_2", "Cliffs_3" };

    public const string MainMenuScene = "MainMenu";

    const string LastLevelKey = "LastLevel";

    public static string FirstLevel => Levels[0];
    public static string LastLevel => PlayerPrefs.GetString(LastLevelKey, "");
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

    public static void ClearSave()
    {
        PlayerPrefs.DeleteKey(LastLevelKey);
        PlayerPrefs.Save();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ListenForLevels()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!IsLevel(scene.name)) return;

        PlayerPrefs.SetString(LastLevelKey, scene.name);
        PlayerPrefs.Save();
    }
}
