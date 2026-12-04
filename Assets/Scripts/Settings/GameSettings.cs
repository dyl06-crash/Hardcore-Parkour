// Player settings: volume, mouse, field of view and display options.
// Values are saved in PlayerPrefs and applied as soon as they change.
// Static, so nothing goes in a scene: scripts read the properties and listen to Changed
// (PlayerCamera, AudioVolume, MainMenu); SettingsMenu is the UI that edits them.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameSettings
{
    // ---------- Ranges and defaults ----------
    // Volumes are 0-1 multipliers (1 = full volume)
    public const float DefaultMasterVolume = 1f;
    public const float DefaultMusicVolume = 0.8f;
    public const float DefaultSfxVolume = 1f;

    public const float MinSensitivity = 0.25f, MaxSensitivity = 2.75f, DefaultSensitivity = 1f; // multiplier on PlayerCamera.mouseSensitivity
    public const float MinFieldOfView = 60f, MaxFieldOfView = 110f, DefaultFieldOfView = 60f;  // 60 = the player prefab's camera

    // PlayerPrefs keys are "Settings." + name, e.g. "Settings.MasterVolume"
    const string Prefix = "Settings.";

    /// <summary>Runs whenever any setting changes (sliders, Reset to Defaults...).</summary>
    public static event Action Changed;

    static float masterVolume, musicVolume, sfxVolume, sensitivity, fieldOfView;
    static bool invertY, vSync, fullscreen;
    static int qualityLevel, resolutionWidth, resolutionHeight;

    // Clears the event each Play in case "Enter Play Mode Options" has domain reload turned off
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Changed = null;

    // Loads the saved values before the first scene loads, so every script's Awake/Start already sees them
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Load()
    {
        masterVolume = PlayerPrefs.GetFloat(Prefix + "MasterVolume", DefaultMasterVolume);
        musicVolume  = PlayerPrefs.GetFloat(Prefix + "MusicVolume", DefaultMusicVolume);
        sfxVolume    = PlayerPrefs.GetFloat(Prefix + "SfxVolume", DefaultSfxVolume);
        sensitivity  = PlayerPrefs.GetFloat(Prefix + "Sensitivity", DefaultSensitivity);
        fieldOfView  = PlayerPrefs.GetFloat(Prefix + "FieldOfView", DefaultFieldOfView);
        invertY      = PlayerPrefs.GetInt(Prefix + "InvertY", 0) == 1;
        qualityLevel = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Quality", QualitySettings.GetQualityLevel()), 0, QualitySettings.names.Length - 1);
        vSync        = PlayerPrefs.GetInt(Prefix + "VSync", QualitySettings.vSyncCount > 0 ? 1 : 0) == 1;

        // Unity remembers window size and fullscreen by itself, so just read them
        fullscreen = Screen.fullScreenMode != FullScreenMode.Windowed;
        resolutionWidth = Screen.width;
        resolutionHeight = Screen.height;

        AudioListener.volume = masterVolume;
        ApplyQuality();
    }

    // ---------- Audio ----------

    /// <summary>Volume of everything (AudioListener.volume).</summary>
    public static float MasterVolume
    {
        get => masterVolume;
        set { masterVolume = Mathf.Clamp01(value); AudioListener.volume = masterVolume; Save("MasterVolume", masterVolume); }
    }

    /// <summary>Multiplier for music sources (see AudioVolume and MainMenu).</summary>
    public static float MusicVolume
    {
        get => musicVolume;
        set { musicVolume = Mathf.Clamp01(value); Save("MusicVolume", musicVolume); }
    }

    /// <summary>Multiplier for sound effect sources (see AudioVolume, MainMenu and Footsteps).</summary>
    public static float SfxVolume
    {
        get => sfxVolume;
        set { sfxVolume = Mathf.Clamp01(value); Save("SfxVolume", sfxVolume); }
    }

    // ---------- Controls ----------

    /// <summary>Multiplier on PlayerCamera.mouseSensitivity (1 = unchanged).</summary>
    public static float MouseSensitivity
    {
        get => sensitivity;
        set { sensitivity = Mathf.Clamp(value, MinSensitivity, MaxSensitivity); Save("Sensitivity", sensitivity); }
    }

    public static bool InvertY
    {
        get => invertY;
        set { invertY = value; Save("InvertY", value ? 1 : 0); }
    }

    /// <summary>Vertical field of view of the player camera, in degrees.</summary>
    public static float FieldOfView
    {
        get => fieldOfView;
        set { fieldOfView = Mathf.Clamp(value, MinFieldOfView, MaxFieldOfView); Save("FieldOfView", fieldOfView); }
    }

    // ---------- Display (only visible in a build, the editor's Game view ignores these) ----------
    // Fullscreen and resolution aren't put in PlayerPrefs: Unity remembers them itself (see Load).

    public static bool Fullscreen
    {
        get => fullscreen;
        set
        {
            fullscreen = value;
            Screen.fullScreenMode = value ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            Changed?.Invoke();
        }
    }

    public static Vector2Int Resolution => new Vector2Int(resolutionWidth, resolutionHeight);

    public static void SetResolution(int width, int height)
    {
        resolutionWidth = width;
        resolutionHeight = height;
        Screen.SetResolution(width, height, fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        Changed?.Invoke();
    }

    /// <summary>Every screen size the monitor supports, smallest first, without refresh-rate duplicates.</summary>
    public static List<Vector2Int> AvailableResolutions()
    {
        var list = new List<Vector2Int>();
        foreach (UnityEngine.Resolution r in Screen.resolutions)
        {
            var size = new Vector2Int(r.width, r.height);
            if (!list.Contains(size)) list.Add(size);
        }
        if (!list.Contains(Resolution)) list.Add(Resolution); // e.g. a resized window
        list.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
        return list;
    }

    /// <summary>Index into QualitySettings.names.</summary>
    public static int QualityLevel
    {
        get => qualityLevel;
        set
        {
            qualityLevel = Mathf.Clamp(value, 0, QualitySettings.names.Length - 1);
            ApplyQuality();
            Save("Quality", qualityLevel);
        }
    }

    /// <summary>Friendlier names for the URP template's quality levels.</summary>
    public static string QualityName(int level)
    {
        string name = QualitySettings.names[level];
        switch (name)
        {
            case "Mobile": return "Low";
            case "PC": return "High";
            default: return name;
        }
    }

    public static bool VSync
    {
        get => vSync;
        set { vSync = value; QualitySettings.vSyncCount = value ? 1 : 0; Save("VSync", value ? 1 : 0); }
    }

    // ---------- Helpers ----------

    /// <summary>Puts audio, controls and graphics back to their defaults (screen size and fullscreen stay).</summary>
    public static void ResetToDefaults()
    {
        masterVolume = DefaultMasterVolume;
        musicVolume = DefaultMusicVolume;
        sfxVolume = DefaultSfxVolume;
        sensitivity = DefaultSensitivity;
        fieldOfView = DefaultFieldOfView;
        invertY = false;
        qualityLevel = QualitySettings.names.Length - 1; // highest
        vSync = false;

        foreach (string key in new[] { "MasterVolume", "MusicVolume", "SfxVolume", "Sensitivity", "FieldOfView", "InvertY", "Quality", "VSync" })
            PlayerPrefs.DeleteKey(Prefix + key);

        AudioListener.volume = masterVolume;
        ApplyQuality();
        Changed?.Invoke();
    }

    /// <summary>Writes PlayerPrefs to disk. Called when the settings menu closes.</summary>
    public static void SaveToDisk() => PlayerPrefs.Save();

    static void ApplyQuality()
    {
        QualitySettings.SetQualityLevel(qualityLevel, true);
        QualitySettings.vSyncCount = vSync ? 1 : 0; // the quality level sets its own vSync, so put ours back
    }

    // Stores the value in memory (it reaches disk on SaveToDisk or when the game quits) and tells listeners
    static void Save(string key, float value) { PlayerPrefs.SetFloat(Prefix + key, value); Changed?.Invoke(); }
    static void Save(string key, int value) { PlayerPrefs.SetInt(Prefix + key, value); Changed?.Invoke(); }
}
