#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builds Assets/Scenes/MovementTest.unity: a grey-box course (ramps, stairs, jump pillars, gaps, beams, tunnel)
/// for tuning player movement. Menu: Tools > Create Movement Test Scene
/// Every block goes on the Ground layer (added if missing), the layer the player can jump off.
/// Running it again replaces the scene; the Player is not added, so drop yours at SpawnPoint.
/// </summary>
public static class MovementTestSceneBuilder
{
    const string GroundLayerName = "Ground";
    const string ScenePath = "Assets/Scenes/MovementTest.unity";
    const string MatFolder = "Assets/Materials/MovementTest";

    // Set up by Build() and used by Block(): parent object, Ground layer index, one colour per section
    static Transform root;
    static int groundLayer;
    static Material matFloor, matRamp, matStep, matJump, matGap, matBeam, matMisc;

    [MenuItem("Tools/Create Movement Test Scene")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EnsureFolder("Assets/Scenes");
        EnsureFolder("Assets/Materials");
        EnsureFolder(MatFolder);

        groundLayer = EnsureLayer(GroundLayerName);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        matFloor = MakeMat("TestFloor", new Color(0.45f, 0.45f, 0.45f));
        matRamp  = MakeMat("TestRamp",  new Color(0.25f, 0.55f, 0.95f));
        matStep  = MakeMat("TestStep",  new Color(0.95f, 0.6f, 0.2f));
        matJump  = MakeMat("TestJump",  new Color(0.3f, 0.8f, 0.4f));
        matGap   = MakeMat("TestGap",   new Color(0.65f, 0.4f, 0.9f));
        matBeam  = MakeMat("TestBeam",  new Color(0.9f, 0.3f, 0.3f));
        matMisc  = MakeMat("TestMisc",  new Color(0.9f, 0.85f, 0.3f));

        root = new GameObject("TestCourse").transform;

        BuildFloorAndBounds();
        BuildSpawn();
        BuildRamps();
        BuildStairs();
        BuildWallTest();
        BuildJumpHeights();
        BuildGaps();
        BuildBeams();
        BuildTunnel();

        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("Movement test scene created at " + ScenePath +
                  ". Put your Player at SpawnPoint and delete the default Main Camera if your camera is on the Player.");
    }

    // ---------- Sections (course runs toward +Z, lanes spread along X) ----------

    static void BuildFloorAndBounds()
    {
        // Floor top surface is at y = 0
        Block("Floor", new Vector3(0, -0.5f, 30), new Vector3(120, 1, 100), matFloor);

        // Boundary walls so you can't fall off the world
        Block("Wall_Back",  new Vector3(0, 5, 80.5f),  new Vector3(120, 10, 1), matMisc);
        Block("Wall_Front", new Vector3(0, 5, -20.5f), new Vector3(120, 10, 1), matMisc);
        Block("Wall_Left",  new Vector3(-60.5f, 5, 30), new Vector3(1, 10, 100), matMisc);
        Block("Wall_Right", new Vector3(60.5f, 5, 30),  new Vector3(1, 10, 100), matMisc);
    }

    static void BuildSpawn()
    {
        var spawn = new GameObject("SpawnPoint");
        spawn.transform.SetParent(root);
        spawn.transform.position = new Vector3(0, 1.1f, 0);
    }

    // Slopes at 15, 30, 45, 60 degrees: tests slope handling and sliding
    static void BuildRamps()
    {
        float[] angles = { 15f, 30f, 45f, 60f };
        float length = 8f;
        for (int i = 0; i < angles.Length; i++)
        {
            float a = angles[i];
            float rad = a * Mathf.Deg2Rad;
            Vector3 start = new Vector3(-45f + i * 7f, 0f, 10f);
            // Up-slope direction; the -a X rotation below tilts the block the same way, so its low end sits at start
            Vector3 dir = new Vector3(0, Mathf.Sin(rad), Mathf.Cos(rad));
            Vector3 center = start + dir * (length / 2f);
            Block("Ramp_" + a + "deg", center, new Vector3(4, 0.5f, length), matRamp, new Vector3(-a, 0, 0));
        }
    }

    // Stairs with 0.2, 0.4, 0.6 step heights: tests step handling
    static void BuildStairs()
    {
        float[] stepHeights = { 0.2f, 0.4f, 0.6f };
        for (int s = 0; s < stepHeights.Length; s++)
        {
            float h = stepHeights[s];
            float x = -17f + s * 5f;
            for (int i = 0; i < 8; i++)
            {
                float top = (i + 1) * h;
                Block("Stairs_" + h + "_step" + (i + 1),
                      new Vector3(x, top / 2f, 10f + i + 0.5f),
                      new Vector3(4, top, 1), matStep);
            }
        }
    }

    // A tall flat wall: jump/run into it to test sticking and wall friction
    static void BuildWallTest()
    {
        Block("WallFrictionTest", new Vector3(0, 3, 14), new Vector3(8, 6, 1), matMisc);
    }

    // Pillars of increasing height: find your max jump height
    static void BuildJumpHeights()
    {
        float[] heights = { 0.5f, 1f, 1.5f, 2f, 2.5f, 3f };
        for (int i = 0; i < heights.Length; i++)
        {
            float h = heights[i];
            Block("JumpHeight_" + h, new Vector3(10f, h / 2f, 10f + i * 5f), new Vector3(3, h, 3), matJump);
        }
    }

    // Platforms at height 1 with growing gaps: find your max jump distance
    static void BuildGaps()
    {
        float[] gaps = { 2f, 3f, 4f, 5f, 6f, 7f };
        float z = 10f;
        float firstLen = 6f;
        Block("Gap_Start", new Vector3(20f, 0.5f, z + firstLen / 2f), new Vector3(4, 1, firstLen), matGap);
        z += firstLen;
        for (int i = 0; i < gaps.Length; i++)
        {
            z += gaps[i];
            float len = 4f;
            Block("Gap_" + gaps[i] + "m", new Vector3(20f, 0.5f, z + len / 2f), new Vector3(4, 1, len), matGap);
            z += len;
        }
    }

    // Beams of decreasing width: tests precision and edge behavior
    static void BuildBeams()
    {
        float[] widths = { 2f, 1f, 0.5f, 0.25f };
        for (int i = 0; i < widths.Length; i++)
        {
            float w = widths[i];
            float x = 30f + i * 4f;
            // small entry step so you can hop up onto it
            Block("Beam_" + w + "_entry", new Vector3(x, 0.25f, 9f), new Vector3(2, 0.5f, 2), matBeam);
            Block("Beam_" + w, new Vector3(x, 0.5f, 10f + 6f), new Vector3(w, 1, 12), matBeam);
        }
    }

    // Low-ceiling tunnel: tests head bumps and jumping under ceilings
    static void BuildTunnel()
    {
        float x = 50f;
        float z = 15f;
        float clearance = 2.2f; // floor to underside of the ceiling (m)
        Block("Tunnel_WallL", new Vector3(x - 2.75f, 1.5f, z), new Vector3(0.5f, 3, 8), matMisc);
        Block("Tunnel_WallR", new Vector3(x + 2.75f, 1.5f, z), new Vector3(0.5f, 3, 8), matMisc);
        Block("Tunnel_Ceiling", new Vector3(x, clearance + 0.25f, z), new Vector3(6, 0.5f, 8), matMisc);
    }

    // ---------- Helpers ----------

    // Static cube on the Ground layer: world-space center and size (m), optional world rotation in degrees
    static GameObject Block(string name, Vector3 center, Vector3 size, Material mat, Vector3? euler = null)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(root);
        go.transform.position = center;
        go.transform.localScale = size;
        if (euler.HasValue) go.transform.eulerAngles = euler.Value;
        go.layer = groundLayer;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        go.isStatic = true;
        return go;
    }

    // Reuses the material asset if it already exists, otherwise creates a URP Lit one (Standard without URP)
    static Material MakeMat(string name, Color color)
    {
        string path = MatFolder + "/" + name + ".mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        var m = new Material(sh);
        m.color = color;
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    // Returns the layer's index, adding it to TagManager if needed. Layers 0-7 are Unity's own,
    // so it takes the first empty user slot from 8 up.
    static int EnsureLayer(string layerName)
    {
        int existing = LayerMask.NameToLayer(layerName);
        if (existing != -1) return existing;

        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tagManager.FindProperty("layers");
        for (int i = 8; i < 32; i++)
        {
            var p = layers.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(p.stringValue))
            {
                p.stringValue = layerName;
                tagManager.ApplyModifiedProperties();
                return i;
            }
        }
        Debug.LogWarning("No free layer slots; geometry left on Default layer.");
        return 0;
    }

    // Creates one folder level only (the parent must exist), so Build() makes parents first
    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string leaf = Path.GetFileName(path);
        AssetDatabase.CreateFolder(parent, leaf);
    }
}
#endif
