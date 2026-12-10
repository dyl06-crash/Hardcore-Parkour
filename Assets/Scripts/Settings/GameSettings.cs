// Dylan Meyer
// 11/23/2026
// Player settings: master volume, mouse sensitivity and field of view.
// Values are saved in PlayerPrefs and applied as soon as they change.
using System;
using UnityEngine;

public static class GameSettings
{
    // ---------- Ranges and defaults ----------
    public const float DefaultMasterVolume = 1f;
    public const float MinSensitivity = 0.25f, MaxSensitivity = 2.75f, DefaultSensitivity = 1f; // multiplier on PlayerCamera.mouseSensitivity
    public const float MinFieldOfView = 60f, MaxFieldOfView = 110f, DefaultFieldOfView = 60f;  // 60 = the player prefab's camera

    const string Prefix = "Settings.";

    /// <summary>Runs whenever any setting changes (sliders, Reset).</summary>
    public static event Action Changed;

    static float masterVolume, sensitivity, fieldOfView;

    // Clears the event each Play (the project skips domain reload), then loads the saved values
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Changed = null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Load()
    {
        masterVolume = PlayerPrefs.GetFloat(Prefix + "MasterVolume", DefaultMasterVolume);
        sensitivity  = PlayerPrefs.GetFloat(Prefix + "Sensitivity", DefaultSensitivity);
        fieldOfView  = PlayerPrefs.GetFloat(Prefix + "FieldOfView", DefaultFieldOfView);
        AudioListener.volume = masterVolume;
    }

    /// <summary>Volume of everything (AudioListener.volume).</summary>
    public static float MasterVolume
    {
        get => masterVolume;
        set { masterVolume = Mathf.Clamp01(value); AudioListener.volume = masterVolume; Save("MasterVolume", masterVolume); }
    }

    /// <summary>Multiplier on PlayerCamera.mouseSensitivity (1 = unchanged).</summary>
    public static float MouseSensitivity
    {
        get => sensitivity;
        set { sensitivity = Mathf.Clamp(value, MinSensitivity, MaxSensitivity); Save("Sensitivity", sensitivity); }
    }

    /// <summary>Vertical field of view of the player camera, in degrees.</summary>
    public static float FieldOfView
    {
        get => fieldOfView;
        set { fieldOfView = Mathf.Clamp(value, MinFieldOfView, MaxFieldOfView); Save("FieldOfView", fieldOfView); }
    }

    /// <summary>Puts every setting back to its default.</summary>
    public static void ResetToDefaults()
    {
        masterVolume = DefaultMasterVolume;
        sensitivity = DefaultSensitivity;
        fieldOfView = DefaultFieldOfView;

        foreach (string key in new[] { "MasterVolume", "Sensitivity", "FieldOfView" })
            PlayerPrefs.DeleteKey(Prefix + key);

        AudioListener.volume = masterVolume;
        Changed?.Invoke();
    }

    /// <summary>Writes PlayerPrefs to disk. Called when the settings menu closes.</summary>
    public static void SaveToDisk() => PlayerPrefs.Save();

    static void Save(string key, float value) { PlayerPrefs.SetFloat(Prefix + key, value); Changed?.Invoke(); }
}
