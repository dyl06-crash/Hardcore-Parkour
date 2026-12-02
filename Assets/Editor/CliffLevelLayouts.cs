#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Layout for the first Cliffside level (World 3). Built with the same pieces as the ice levels
// (IceLevelBuilder.cs), but out of the Kenney GRASS blocks instead of the snow ones.
// Menu: Tools > Hardcore Parkour > Build Cliffside Level. Running it again rebuilds Cliff_1 from scratch,
// so change the design here, not by hand in the scene.
//
// Numbers: x = left/right, z = forward, "top" = height of the walking surface. All in metres.
// The player heads toward +z. Gaps in the comments are edge to edge.
//
// Jump limits, simulated from PlayerMovement (jump 8, gravity -20, walk 7, sprint 12) and DashAbility
// (25 m/s for 0.15 s, then 80% of walk speed, and it stops your fall while it lasts):
//   sprint jump                       ~9.5 m across
//   sprint jump + dash                ~14 m
//   sprint jump + double jump         ~19 m (double jump late, right before you'd land)
//   sprint jump + double jump + dash  ~24 m (double jump late, dash right after it peaks)
//   a double jump climbs up to ~3.2 m, a single jump ~1.6 m
// By World 3 the player has Sprint, Double Jump and Dash, so the routes use all three.
//
// Shape (same as the ice levels):
//   Start -> shared opening -> climb a cliff face -> FORK 1 (checkpoint) -> three routes -> MERGE (checkpoint)
//   -> ramp down onto a narrow ledge path along a cliff wall -> FORK 2 (checkpoint) -> three routes -> portal
// The three routes at each fork:
//   FAST (red sign)    straight ahead over hexagon pillars, gaps of 15-18 m: double jump + dash
//   MAIN (yellow sign) out to the right, gaps of 8.5-10.5 m: sprint + double jump
//   SAFE (blue sign)   out to the left, rope bridges and 4-5 m hops: sprint jumps only
//
// Everything sits high above a grassy valley (the walking surfaces are 14-21 m up, the valley floor is
// at -8), and a ring of cliffs around the valley's rim makes it read as a canyon.
public static partial class IceLevelBuilder
{
    const string CliffSceneFolder = "Assets/Scenes/Cliffside";
    const string DoubleJumpShrinePrefab = "Assets/Prefabs/Double Jump Shrine.prefab";
    const string DashShrinePrefab = "Assets/Prefabs/Dash Srine.prefab";   // (the prefab's file name is spelled "Srine")

    [MenuItem("Tools/Hardcore Parkour/Build Cliffside Level")]
    public static void BuildCliffside()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer != 8)
        {
            Debug.LogError("Cliffside builder: layer 8 must be named \"Ground\" (PlayerMovement's ground check uses it).");
            return;
        }

        blockStyle = "grass";   // every Mesa, Pillar, Bridge... now uses the grass blocks
        models.Clear(); modelBounds.Clear(); missing.Clear();
        EnsureFolder(CliffSceneFolder);
        portalMat = MakeMaterial(MaterialFolder + "/CliffPortal.mat", new Color(1f, 0.62f, 0.3f), 0.5f, 2.4f);

        rng = new System.Random(31);
        string scene = BuildCliff1();
        AddToBuildSettings(new List<string> { scene });
        blockStyle = "snow";    // back to the default, so nothing else is affected

        if (missing.Count > 0)
            Debug.LogWarning("Cliffside builder: these models were not found and were skipped: " + string.Join(", ", missing));

        EditorSceneManager.OpenScene(scene);
        Debug.Log("Cliffside level built: " + scene + " (added to the build scene list).");
    }

    // ======================================================================================
    // Cliff_1 - Eagle Ridge: first Cliffside level. Learn to chain double jump and dash over big drops.
    // ======================================================================================
    static string BuildCliff1()
    {
        BeginScene("Level_Cliff_1_EagleRidge", "AllSkyFree/Epic_BlueSunset/Epic_BlueSunset.mat", new Color(0.86f, 0.76f, 0.7f));
        wallGroup.name = "Cliff Walls";
        lakeGroup.name = "Valley";
        RenderSettings.fogStartDistance = 90f;    // see further than in the ice levels: the view is the point
        RenderSettings.fogEndDistance = 380f;

        // ---------------- Opening: short hops, then the first big gap (double jump or dash)
        Mesa("Start", 0f, 0f, 16f, 14f, 14f, G.Shared);
        Mesa("Hop1", 0f, 15f, 6f, 6f, 14f, G.Shared);             // gap 5
        Mesa("Hop2", 1f, 27.5f, 7f, 7f, 14.5f, G.Shared);         // gap 6, up 0.5
        Mesa("Outcrop", 0f, 48f, 10f, 10f, 14f, G.Shared);        // gap 12: too far for a sprint jump, so double jump or dash
        Mesa("Ridge", 0f, 62f, 10f, 10f, 14f, G.Shared);          // gap 4

        // ---------------- The cliff face: ledges stuck to the wall, each 2 m higher (needs the double jump)
        Mesa("Summit", 0f, 78f, 14f, 12f, 20f, G.Shared);         // the cliff you climb; its top is Fork 1
        Ledge("Climb1", -4.5f, 70.5f, 3f, 3f, 16f, G.Shared);     // gap 2 from the Ridge, up 2
        Ledge("Climb2", 0f, 70.5f, 3f, 3f, 18f, G.Shared);        // gap 1.5, up 2
        Ledge("Climb3", 4.5f, 70.5f, 3f, 3f, 18f, G.Shared);      // gap 1.5, then up 2 onto the Summit

        // ---------------- Fork 1 FAST: straight ahead over two pillars (gaps 18, 16, 18)
        Pillar("Fast1_Pillar1", 0f, 103.5f, 3f, 20f, G.Hard);     // gap 18
        Pillar("Fast1_Pillar2", -1f, 122.5f, 3f, 20f, G.Hard);    // gap 16, then gap 18 to Merge 1

        // ---------------- Fork 1 MAIN: out to the right on a rope bridge, then sprint + double jumps
        Bridge("Main1_Bridge1", 7f, 78f, 16f, 78f, 20f, 3f, G.Main);
        Mesa("Main1_A", 20f, 78f, 8f, 8f, 20f, G.Main);
        Mesa("Main1_B", 20f, 94f, 7f, 7f, 21f, G.Main);           // gap 8.5, up 1
        Mesa("Main1_C", 20f, 110f, 7f, 7f, 21f, G.Main);          // gap 9
        Mesa("Main1_D", 20f, 126f, 7f, 7f, 20f, G.Main);          // gap 9, down 1
        Mesa("Main1_E", 20f, 145f, 8f, 10f, 20f, G.Main);         // gap 10.5
        Bridge("Main1_Bridge2", 16f, 145f, 7f, 145f, 20f, 3f, G.Main);

        // ---------------- Fork 1 SAFE: out to the left, small hops and rope bridges
        Bridge("Safe1_Bridge1", -7f, 78f, -18f, 78f, 20f, 3f, G.Easy);
        Mesa("Safe1_A", -22f, 78f, 8f, 8f, 20f, G.Easy);
        Mesa("Safe1_B", -22f, 90f, 7f, 7f, 20f, G.Easy);          // gap 4.5
        Mesa("Safe1_C", -22f, 102f, 7f, 7f, 20.5f, G.Easy);       // gap 5, up 0.5
        Bridge("Safe1_Bridge2", -22f, 105.5f, -22f, 125f, 20.5f, 3f, G.Easy);
        Mesa("Safe1_D", -22f, 129f, 8f, 8f, 20.5f, G.Easy);
        Mesa("Safe1_E", -22f, 143f, 8f, 8f, 20f, G.Easy);         // gap 6, down 0.5
        Bridge("Safe1_Bridge3", -18f, 145f, -7f, 145f, 20f, 3f, G.Easy);

        // ---------------- Merge 1, then a ramp down onto a narrow ledge path along a sheer cliff wall
        Mesa("Merge1", 0f, 149f, 14f, 14f, 20f, G.Shared);
        Ramp("DownRamp", -1f, 156f, 20f, -1f, 170f, 17f, 5f, false, false, G.Shared);   // lines up with the ledge path
        Wall("SheerCliff", -6f, 195f, 4f, 50f, 30f);              // rock wall on your left, 13 m above the path
        Ledge("CliffPath1", -2.5f, 178f, 3f, 16f, 17f, G.Shared); // 3 m wide path hugging the wall
        Ledge("CliffPath2", -2.5f, 196f, 3f, 14f, 17.5f, G.Shared);// gap 3, up 0.5
        Ledge("CliffPath3", -2.5f, 214f, 3f, 14f, 18f, G.Shared); // gap 4, up 0.5, then gap 3 to Fork 2
        Mesa("Fork2", 0f, 230f, 14f, 12f, 18f, G.Shared);

        // ---------------- Fork 2 FAST: three pillars, stepping up (gaps 17, 15, 15, 17)
        Pillar("Fast2_Pillar1", 0f, 254.5f, 3f, 18f, G.Hard);     // gap 17
        Pillar("Fast2_Pillar2", 1f, 272.5f, 3f, 19f, G.Hard);     // gap 15, up 1
        Pillar("Fast2_Pillar3", 0f, 290.5f, 3f, 19f, G.Hard);     // gap 15, then gap 17 to the portal

        // ---------------- Fork 2 MAIN: out to the right, sprint + double jumps
        Bridge("Main2_Bridge1", 7f, 230f, 15f, 230f, 18f, 3f, G.Main);
        Mesa("Main2_A", 19f, 230f, 8f, 8f, 18f, G.Main);
        Mesa("Main2_B", 19f, 246f, 7f, 7f, 18f, G.Main);          // gap 8.5
        Mesa("Main2_C", 19f, 262f, 7f, 7f, 19f, G.Main);          // gap 9, up 1
        Mesa("Main2_D", 19f, 278f, 7f, 7f, 19f, G.Main);          // gap 9
        Mesa("Main2_E", 19f, 296f, 7f, 9f, 19f, G.Main);          // gap 10
        Mesa("Main2_F", 19f, 316f, 8f, 10f, 19f, G.Main);         // gap 10.5
        Bridge("Main2_Bridge2", 15f, 316f, 7f, 316f, 19f, 3f, G.Main);

        // ---------------- Fork 2 SAFE: out to the left, small hops and rope bridges
        Bridge("Safe2_Bridge1", -7f, 230f, -18f, 230f, 18f, 3f, G.Easy);
        Mesa("Safe2_A", -22f, 230f, 8f, 8f, 18f, G.Easy);
        Mesa("Safe2_B", -22f, 242f, 7f, 7f, 18f, G.Easy);         // gap 4.5
        Mesa("Safe2_C", -22f, 254f, 7f, 7f, 18.5f, G.Easy);       // gap 5, up 0.5
        Bridge("Safe2_Bridge2", -22f, 257.5f, -22f, 280f, 18.5f, 3f, G.Easy);
        Mesa("Safe2_D", -22f, 284f, 8f, 8f, 18.5f, G.Easy);
        Mesa("Safe2_E", -22f, 297f, 8f, 8f, 19f, G.Easy);         // gap 5, up 0.5
        Bridge("Safe2_Bridge3", -22f, 301f, -22f, 311f, 19f, 3f, G.Easy);
        Mesa("Safe2_F", -22f, 316f, 8f, 10f, 19f, G.Easy);
        Bridge("Safe2_Bridge4", -18f, 316f, -7f, 316f, 19f, 3f, G.Easy);

        Mesa("PortalIsland", 0f, 316f, 14f, 14f, 19f, G.Shared);

        // ---------------- Gameplay
        PlayerStart(0f, -4f, 14f);
        CheckpointAt(0f, 78f, 20f, 14f, 12f);      // Fork 1 (top of the cliff face)
        CheckpointAt(0f, 149f, 20f, 14f, 14f);     // Merge 1
        CheckpointAt(0f, 230f, 18f, 14f, 12f);     // Fork 2
        PortalGate(0f, 320f, 19f, 0f, "Cliff_2");  // Cliff_2 isn't built yet, so the portal has nowhere to go for now

        // Ability shrines so you can playtest this level on its own (abilities reset every time you press Play).
        // In the finished game the player already has all three by World 3, so these can be deleted then.
        Shrine(SprintShrinePrefab, -6f, 5f, 14f, 180f);
        Shrine(DoubleJumpShrinePrefab, -2.5f, 5f, 14f, 180f);
        Shrine(DashShrinePrefab, 1f, 5f, 14f, 180f);
        Sign("LEFT CTRL\nTO DASH", 5.5f, 3f, 14f, 0f, Color.white);
        Sign("DOUBLE JUMP\nUP THE CLIFF", 3f, 64f, 14f, 0f, Color.white);

        // Fork signs (face the player arriving from the south)
        Sign("FAST\nROUTE", -2.5f, 82.5f, 20f, 0f, FastColor);
        Sign("<--\nSAFE ROUTE", -5.5f, 80.5f, 20f, 0f, SafeColor);
        Sign("MAIN ROUTE\n-->", 5.5f, 80.5f, 20f, 0f, MainColor);
        Sign("FAST\nROUTE", 2.5f, 234.5f, 18f, 0f, FastColor);
        Sign("<--\nSAFE ROUTE", -5.5f, 232.5f, 18f, 0f, SafeColor);
        Sign("MAIN ROUTE\n-->", 5.5f, 232.5f, 18f, 0f, MainColor);

        // ---------------- Decoration (grass-world trees, rocks and flowers)
        Tree("tree", -6.5f, -5.5f, 14f, 3f, 0f);
        Tree("tree-pine", 6.5f, -5.5f, 14f, 3.2f, 270f);
        Prop("flowers", -3f, -6f, 14f, 1.4f, 0f);
        Prop("rocks", 2.5f, 29.5f, 14.5f, 1.4f, 90f);
        Tree("tree-pine", -3.5f, 50.5f, 14f, 2.8f, 0f);
        Prop("grass", 3f, 46f, 14f, 1.5f, 0f);
        Prop("stones", -3.5f, 60f, 14f, 1.3f, 180f);
        Tree("tree", -5.5f, 74.5f, 20f, 2.8f, 90f);
        Prop("flowers-tall", 5f, 75f, 20f, 1.4f, 0f);
        Tree("tree-pine", -25f, 131.5f, 20.5f, 2.6f, 180f);
        Prop("mushrooms", 22f, 112f, 21f, 1.5f, 0f);
        Tree("tree-pine", 5.5f, 153.5f, 20f, 2.9f, 90f);
        Prop("rocks", -4.5f, 153f, 20f, 1.5f, 0f);
        Prop("plant", -3.4f, 190f, 17.5f, 1.4f, 0f);
        Tree("tree", 5.5f, 226f, 18f, 2.8f, 0f);
        Prop("flowers", -24f, 286f, 18.5f, 1.4f, 90f);
        Tree("tree-pine", 22f, 318f, 19f, 2.6f, 0f);
        Tree("tree", -5.5f, 321.5f, 19f, 3f, 0f);
        Tree("tree-pine", 5.5f, 321.5f, 19f, 3f, 180f);
        Prop("flowers", -4f, 311f, 19f, 1.4f, 0f);

        return EndCliffScene("Cliff_1");
    }

    // ------------------------------------------------------------------ Cliffside scene helpers

    static string EndCliffScene(string sceneName)
    {
        Valley();
        string path = CliffSceneFolder + "/" + sceneName + ".unity";
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), path);
        return path;
    }

    // Grassy valley floor far below the level, trees and rocks on it, a ring of lower cliffs around its rim
    // so it reads as a canyon, and the death plane (falling respawns you at the last checkpoint)
    static void Valley()
    {
        const float pad = 110f;  // valley reaches this far past the outermost platform
        float x0 = minX - pad, x1 = maxX + pad, z0 = minZ - pad, z1 = maxZ + pad;
        float w = x1 - x0, d = z1 - z0;
        var center = new Vector3((x0 + x1) / 2f, LakeTop, (z0 + z1) / 2f);
        Spawn(Block("low-large"), lakeGroup, center - new Vector3(0, 0.5f, 0), new Vector3(w, 0.5f, d), 0f);

        // trees and rocks scattered across the valley floor
        string[] floorProps = { "tree-pine", "tree", "tree-pine", "rocks", "stones" };
        for (int i = 0; i < 160; i++)
        {
            float px = Mathf.Lerp(x0 + 8f, x1 - 8f, (float)rng.NextDouble());
            float pz = Mathf.Lerp(z0 + 8f, z1 - 8f, (float)rng.NextDouble());
            string model = floorProps[rng.Next(floorProps.Length)];
            float scale = model.StartsWith("tree") ? 4f + (float)rng.NextDouble() * 4f : 3f + (float)rng.NextDouble() * 3f;
            SpawnUniform(model, lakeGroup, new Vector3(px, LakeTop, pz), scale, rng.Next(4) * 90f);
        }

        // canyon rim: grassy cliffs around the edge of the valley (looks only). Their tops are mostly
        // below the level (which is 14-21 m up), so you look out over them and feel how high up you are.
        for (float z = z0; z <= z1; z += 40f)
        {
            BackdropCliff(x0 + Jitter(8f), z + Jitter(8f), 34f + Jitter(10f), 38f + Jitter(8f), 12f + Jitter(8f));
            BackdropCliff(x1 + Jitter(8f), z + Jitter(8f), 34f + Jitter(10f), 38f + Jitter(8f), 12f + Jitter(8f));
        }
        for (float x = x0; x <= x1; x += 40f)
        {
            BackdropCliff(x + Jitter(8f), z0 + Jitter(8f), 38f + Jitter(8f), 34f + Jitter(10f), 12f + Jitter(8f));
            BackdropCliff(x + Jitter(8f), z1 + Jitter(8f), 38f + Jitter(8f), 34f + Jitter(10f), 12f + Jitter(8f));
        }

        var plane = new GameObject("DeathPlane");
        plane.transform.SetParent(gameplayGroup, false);
        plane.transform.position = new Vector3(center.x, DeathY, center.z);
        var box = plane.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(w + 60f, 2f, d + 60f);
        plane.AddComponent<DeathPlane>();
    }

    // A big cliff standing on the valley floor, `top` metres high. Scenery only: no collider.
    static void BackdropCliff(float x, float z, float w, float d, float top)
    {
        var p = new GameObject("Canyon Cliff").transform;
        p.SetParent(lakeGroup, false);
        p.position = new Vector3(x, top, z);
        p.gameObject.isStatic = true;
        const float bigTile = 12f;   // far away, so big tiles are fine and keep the object count down
        Seamless(p, Block("large"), w, d, -1f, 1f, bigTile, null);
        StraightBody(p, Block("large-tall"), w - 0.15f, d - 0.15f, -1f, top - LakeTop - 0.5f, 12f, bigTile, null);
        if (rng.Next(2) == 0)
            SpawnUniform("tree-pine", lakeGroup, new Vector3(x + Jitter(w / 3f), top, z + Jitter(d / 3f)), 5f + Jitter(1.5f), rng.Next(4) * 90f);
    }

    // Random number between -range and +range
    static float Jitter(float range) => ((float)rng.NextDouble() * 2f - 1f) * range;
}
#endif
