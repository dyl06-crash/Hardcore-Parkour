#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// The Practice level: a short tutorial before the Icy Kingdom, built from the Ice builder's snow pieces.
// Menu: Tools > Hardcore Parkour > Build Practice Level. Running it again rebuilds the scene from scratch.
//
// A straight trail north. Every stop has a sign that teaches one thing:
//   move and look, jump gaps, jump up ledges, checkpoints and falling, ice, thin ice, blinking ice,
//   EASY vs HARD routes (a mini fork), the three abilities, then the Sprint shrine.
// The portal to Ice_1 is across a 6.5 m gap that only a sprint jump clears, so you have to pick up
// Sprint (press E at the shrine) and use it once before you leave.
//
// No Sprint until the shrine: every gap before it is 3 - 4.3 m (a walking jump reaches ~5.6 m).
// There's no LevelLoadout here: you play with what you've unlocked. On a new game that's nothing,
// and replaying it after Sprint is unlocked skips the shrine (it hides itself) and you already have Sprint.
public static partial class IceLevelBuilder
{
    const string PracticeFolder = "Assets/Scenes/Practice";

    [MenuItem("Tools/Hardcore Parkour/Build Practice Level")]
    public static void BuildPractice()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!Prepare()) return;
        EnsureFolder(PracticeFolder);

        string path;
        loadout = null;                                   // no LevelLoadout (see the top of this file)
        music = "SwitchWithMeTheme_Loopable.wav";         // lighter than the Ice world's track
        rng = new System.Random(4);
        try { path = BuildPracticeLevel(); }
        finally { loadout = new[] { AbilityType.Sprint }; music = null; }

        AddToBuildSettings(new List<string> { path });
        if (missing.Count > 0)
            Debug.LogWarning("Practice builder: these models were not found and were skipped: " + string.Join(", ", missing));
        Debug.Log("Practice level built: " + path + " (added to the build scene list).");
    }

    static string BuildPracticeLevel()
    {
        BeginScene("Level_Practice_TrainingGrounds", "AllSkyFree/Cartoon Base BlueSky/Day_BlueSky_Nothing.mat",
                   new Color(0.82f, 0.9f, 0.98f));
        Color tip = Color.white;

        // ================= START: controls (all four signs are on screen from the spawn at the default FOV)
        Mesa("Start", 0f, 0f, 12f, 12f, 0f, G.Shared);                       // z -6..6
        Wall("Start Backstop", 0f, -6.4f, 12.8f, 1f, 3f);
        Sign("WASD / ARROWS\nTO MOVE", -3f, -1f, 0f, 0f, tip);
        Sign("MOUSE TO LOOK\nESC = PAUSE", 3f, -1f, 0f, 0f, tip);
        Sign("SPACE\nTO JUMP", -2.8f, 3.5f, 0f, 0f, tip);
        Sign("GET TO THE\nPORTAL AT THE END", 2.8f, 3.5f, 0f, 0f, tip);

        // ================= JUMPING: two gaps, then two ledges up
        Mesa("Hop 1", 0f, 12f, 6f, 6f, 0f, G.Shared);                        // gap 3
        Mesa("Hop 2", 0f, 22f, 10f, 6f, 0f, G.Shared);                       // gap 4
        Sign("JUMP UP ONTO\nHIGHER LEDGES", -3.5f, 23.5f, 0f, 0f, tip);
        Mesa("Step Up 1", 0f, 31f, 6f, 6f, 1.2f, G.Shared);                  // gap 3, up 1.2
        Mesa("Step Up 2", 0f, 40f, 6f, 6f, 2.4f, G.Shared);                  // gap 3, up 1.2

        // ================= CAMP 1: checkpoints and falling
        Mesa("Camp 1", 0f, 52f, 12f, 10f, 2.4f, G.Shared);                   // gap 4, z 47..57
        Sign("FLAGS ARE\nCHECKPOINTS", -4.5f, 50f, 2.4f, 0f, tip);
        Sign("FALL = BACK TO\nTHE LAST FLAG", 4.5f, 50f, 2.4f, 0f, tip);
        Sign("ICE IS SLIPPERY\nYOU KEEP SLIDING", -4.5f, 55.5f, 2.4f, 0f, tip);

        // ================= ICE RUN: a walled ice sheet, 4 m of snow at the end to jump from
        Mesa("Ice Run", 0f, 70f, 6f, 18f, 2.4f, G.Shared);                   // gap 4, z 61..79
        IcePatch("Ice Run Ice", 0f, 68f, 6f, 14f, 2.4f, G.Shared);
        Wall("Ice Run Wall W", -3.4f, 70f, 1f, 18f, 4.4f);
        Wall("Ice Run Wall E", 3.4f, 70f, 1f, 18f, 4.4f);

        // ================= THIN ICE: cracks and drops when you stand on it
        // Tiles are 4 m deep with 3.5 m gaps (a 7.5 m rhythm), so a normal walking hop lands with time to jump again.
        Mesa("Ice Exit", 0f, 86f, 10f, 8f, 2.4f, G.Shared);                  // gap 3, z 82..90
        Sign("THIN ICE CRACKS\nDON'T STOP ON IT", -3.5f, 88.5f, 2.4f, 0f, tip);
        ThinIce("Thin Ice 1", 0f, 95.5f, 3f, 4f, 2.4f, true, G.Shared);      // gap 3.5, z 93.5..97.5
        ThinIce("Thin Ice 2", 0f, 103f, 3f, 4f, 2.4f, true, G.Shared);       // gap 3.5, z 101..105

        // ================= CAMP 2: blinking ice
        Mesa("Camp 2", 0f, 113.5f, 12f, 10f, 2.4f, G.Shared);                // gap 3.5, z 108.5..118.5
        Sign("BLINKING ICE\nWATCH IT, THEN GO", -4.5f, 116.5f, 2.4f, 0f, tip);
        // later tiles run a little behind, so the wave follows you across at walking pace
        BlinkIce("Blink Ice 1", 0f, 124f, 3f, 4f, 2.4f, 2.5f, 1.5f, 0f, G.Shared);       // gap 3.5
        BlinkIce("Blink Ice 2", 0f, 131.5f, 3f, 4f, 2.4f, 2.5f, 1.5f, -0.9f, G.Shared);  // gap 3.5
        BlinkIce("Blink Ice 3", 0f, 139f, 3f, 4f, 2.4f, 2.5f, 1.5f, -1.8f, G.Shared);    // gap 3.5, z 137..141

        // ================= THE FORK: every level has an easy way and a hard way
        Mesa("Fork", 0f, 149f, 18f, 10f, 2.4f, G.Shared);                    // gap 3, x -9..9, z 144..154
        Sign("EVERY LEVEL HAS\nAN EASY + HARD WAY", -6.5f, 146f, 2.4f, 0f, tip);
        Sign("LATER LEVELS HIDE\nSECRET SHORTCUTS", 6.5f, 146f, 2.4f, 0f, tip);
        Sign("^ HARD ^\n(QUICK)", -2.5f, 152.5f, 2.4f, 0f, FastColor);
        Sign("EASY\n(LONG) -->", 3.5f, 153f, 2.4f, 0f, SafeColor);

        // HARD: straight on, over two pillars (hex tips point along z, so the gaps are ~3.8 / 4 / 4.3 m)
        Pillar("Hard Pillar 1", 0f, 159.5f, 3f, 2.4f, G.Hard);
        Pillar("Hard Pillar 2", 0f, 167f, 3f, 2.4f, G.Hard);

        // EASY: round the east side on bridges (about twice as far)
        Bridge("Easy Span 1", 9f, 149f, 15f, 149f, 2.4f, 3f, G.Easy);
        Mesa("Easy Bend 1", 18f, 149f, 6f, 6f, 2.4f, G.Easy);
        Bridge("Easy Span 2", 18f, 152f, 18f, 178f, 2.4f, 3f, G.Easy);
        Mesa("Easy Bend 2", 18f, 181f, 6f, 6f, 2.4f, G.Easy);
        Bridge("Easy Span 3", 15f, 181f, 9f, 181f, 2.4f, 3f, G.Easy);

        // ================= SHRINE PLATEAU: the abilities, the Sprint shrine, then a sprint jump to the portal
        // The two shrine signs stand well off the x = 0 run-up, so a diagonal sprint doesn't clip them.
        Mesa("Shrine Plateau", 0f, 181f, 18f, 16f, 2.4f, G.Shared);          // x -9..9, z 173..189
        Sign("SPRINT: HOLD LEFT\nSHIFT (ICE WORLD)", -6.5f, 178f, 2.4f, 0f, MainColor);
        Sign("DOUBLE JUMP: SPACE\nIN THE AIR (FOREST)", -6.5f, 183f, 2.4f, 0f, new Color(0.55f, 1f, 0.55f));
        Sign("DASH: Q\n(CLIFFS WORLD)", 6.5f, 178f, 2.4f, 0f, new Color(1f, 0.55f, 0.2f));
        Sign("LEVELS ARE TIMED\nHARD WAYS = FASTER", 6.5f, 185f, 2.4f, 0f, tip);
        Shrine(SprintShrinePrefab, 0f, 184.5f, 2.4f, 180f);
        Sign("PRESS E AT THE\nSHRINE: GET SPRINT", -4.2f, 186.5f, 2.4f, 0f, MainColor);
        Sign("SPRINT + JUMP\nTO THE PORTAL", 4.2f, 187f, 2.4f, 0f, MainColor);

        Mesa("Portal Ledge", 0f, 199.5f, 10f, 8f, 2.4f, G.Shared);           // gap 6.5: too far to walk-jump, easy with Sprint
        Wall("Portal Ledge Back", 0f, 203.9f, 10.8f, 1f, 6.4f);

        // ================= Gameplay
        // Each checkpoint trigger stays on its own platform, so a short jump never counts as reaching it.
        PlayerStart(0f, -5.2f, 0f);
        CheckpointAt(0f, 52f, 2.4f, 12f, 10f);         // Camp 1
        CheckpointAt(0f, 86f, 2.4f, 10f, 8f);          // Ice Exit (a thin-ice miss comes back here)
        CheckpointAt(0f, 113.5f, 2.4f, 12f, 10f);      // Camp 2
        CheckpointAt(0f, 147.5f, 2.4f, 18f, 7f);       // the fork
        CheckpointAt(0f, 181f, 2.4f, 18f, 16f);        // shrine plateau (a missed sprint jump comes back here)
        PortalGate(0f, 201f, 2.4f, 0f, "Ice_1");

        // ================= Decoration (off the line of every jump)
        Tree("tree-pine-snow", -5f, -4.5f, 0f, 3f, 0f);
        Tree("tree-snow", 5f, -4.5f, 0f, 2.8f, 90f);
        Prop("character-oobi", -4.6f, 2.6f, 0f, 1.2f, 160f);              // a friendly coach by the first signs
        Prop("barrel", 5f, 48f, 2.4f, 1f, 0f);
        Prop("crate", -5f, 48f, 2.4f, 1f, 20f);
        Prop("crate", -5f, 110f, 2.4f, 1f, 0f);
        Prop("barrel", 5f, 110f, 2.4f, 1f, 0f);
        Tree("tree-pine-snow", -7.5f, 152.5f, 2.4f, 2.6f, 0f);
        Tree("tree-pine-snow-small", 20f, 147f, 2.4f, 2.4f, 0f);
        Tree("tree-pine-snow", -7.5f, 187.5f, 2.4f, 2.8f, 90f);
        Tree("tree-snow", 7.5f, 174.5f, 2.4f, 2.6f, 0f);
        Prop("chest", 4f, 202f, 2.4f, 1f, 180f);
        Prop("character-oodi", -3.5f, 202f, 2.4f, 1.2f, 180f);            // someone waiting at the portal

        return EndScene("Practice", PracticeFolder);
    }
}
#endif
