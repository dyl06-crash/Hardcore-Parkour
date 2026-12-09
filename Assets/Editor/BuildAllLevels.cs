// Fletcher Johnson
// 12/4/2026
#if UNITY_EDITOR
using UnityEditor;

// Tools > Hardcore Parkour > Build All Levels: rebuilds Practice, the three Ice, Forest and Cliffs levels in play order.
// Same as running the four world menu items one after another (each rebuilds its scenes from scratch).
// Each builder first offers to save unsaved scene changes; cancelling that prompt skips only that builder.
public static class BuildAllLevels
{
    [MenuItem("Tools/Hardcore Parkour/Build All Levels", priority = 0)]
    public static void Build()
    {
        IceLevelBuilder.BuildPractice();
        IceLevelBuilder.BuildAll();
        ForestLevelBuilder.BuildAll();
        CliffLevelBuilder.BuildAll();
    }
}
#endif
