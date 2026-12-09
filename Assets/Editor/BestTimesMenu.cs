// Fletcher Johnson
// 11/6/2026
using UnityEditor;
using UnityEngine;

/// <summary> Adds Tools > Clear Best Times to the Unity menu bar, for testing. </summary>
public static class BestTimesMenu
{
    [MenuItem("Tools/Clear Best Times")]
    static void ClearBestTimes()
    {
        BestTimes.ClearAll();
        Debug.Log("Best times cleared.");
    }
}
