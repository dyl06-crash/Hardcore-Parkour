// Written By Dylan Meyer 11/4/2026
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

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