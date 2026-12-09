// Fletcher Johnson
// 12/4/2026
using UnityEngine;

/// <summary>
/// The abilities a level is played with. The level builders put one in every level scene except Practice.
/// The player gets exactly these abilities in this level, whatever was unlocked anywhere else,
/// so every route plays (and every best time is set) the way the level was designed.
/// Scenes without a LevelLoadout (Practice, test scenes) still use AbilityProgress as before.
/// </summary>
public class LevelLoadout : MonoBehaviour
{
    public AbilityType[] abilities = new AbilityType[0];

    /// <summary>The loadout of the level that is loaded right now (null in scenes without one).</summary>
    public static LevelLoadout Current { get; private set; }

    // Clears the static each Play, in case domain reload is turned off in the Enter Play Mode settings
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Current = null;

    // Awake runs before any Start, so PlayerMovement and the shrines can already see it
    void Awake() => Current = this;

    void OnDestroy()
    {
        if (Current == this) Current = null;
    }

    /// <summary>Does this level hand out the ability by itself? (Its shrine is then not needed.)</summary>
    public static bool Grants(AbilityType type)
    {
        if (Current == null) return false;
        foreach (AbilityType t in Current.abilities)
            if (t == type) return true;
        return false;
    }
}
