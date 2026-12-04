// Written by Dylan Meyer 11/4/2026
using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Remembers which abilities the player has unlocked (shrines add to it, New Game clears it). Being static,
/// it survives scene loads; when PersistToDisk is on it is also written to PlayerPrefs so it survives quitting.
/// Only scenes without a LevelLoadout (e.g. Practice) give the player these abilities.
/// </summary>
public static class AbilityProgress
{
    // PlayerPrefs save key; the value is a comma-separated list of AbilityType names, e.g. "Sprint,Dash"
    const string PrefsKey = "UnlockedAbilities";

    /// <summary>
    /// false = abilities carry over between levels but reset every time you press Play (FOR TESTING)
    /// true = also saved to disk, so they survive quitting the game (Turn on for finished game)
    /// </summary>
    public static bool PersistToDisk = false;

    static HashSet<AbilityType> unlocked;

    public static IEnumerable<AbilityType> Unlocked { get { Init(); return unlocked; } }

    //Avoids a stale set if "Enter Play Mode Options" has domain reload turned off
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => unlocked = null;

    // Builds the set on first use, loading the saved list from PlayerPrefs if PersistToDisk is on
    static void Init()
    {
        if (unlocked != null) return;

        unlocked = new HashSet<AbilityType>();
        if (!PersistToDisk) return;
        string saved = PlayerPrefs.GetString(PrefsKey, "");

        foreach(string part in saved.Split(new[] {','}, StringSplitOptions.RemoveEmptyEntries))
        {
            if (Enum.TryParse(part, out AbilityType type))
                unlocked.Add(type);
        }
    }

    public static bool Has(AbilityType type)
    {
        Init();
        return unlocked.Contains(type);
    }

    public static void Add(AbilityType type)
    {
        Init();
        if (unlocked.Add(type)) Save();
    }

    /// <summary> Forget everything. Call this when starting a brand new game.</summary>
    public static void Clear()
    {
        Init();
        unlocked.Clear();
        PlayerPrefs.DeleteKey(PrefsKey); // also wipes anything saved by an earlier run
        PlayerPrefs.Save();
    }

    static void Save()
    {
        if (!PersistToDisk) return;

        PlayerPrefs.SetString(PrefsKey, string.Join(",", unlocked));
        PlayerPrefs.Save();
    }
}
