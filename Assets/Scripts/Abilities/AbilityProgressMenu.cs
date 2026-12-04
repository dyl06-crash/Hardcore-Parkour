// Written By Dylan Meyer 11/4/2026
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor-only menu item (Tools > Clear Saved Abilities) that wipes the saved unlocked abilities,
/// e.g. to test shrines again. The #if keeps UnityEditor code out of builds, since this isn't in an Editor folder.
/// </summary>
public static class AbilityProgressMenu
{
    [MenuItem("Tools/Clear Saved Abilities")]
    static void ClarSavedAbilities()
    {
        AbilityProgress.Clear();
        Debug.Log("Saved abilities cleared.");
    }
}
#endif