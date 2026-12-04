// Written By Dylan Meyer 11/4/2026
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
/// <summary>
/// Debug menu to clear abilities if the "Save to disk" option in Ability Progress is set to True. (For Testing)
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