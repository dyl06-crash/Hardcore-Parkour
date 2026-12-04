#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds the three Cliffs world levels (Cliffs_1, Cliffs_2, Cliffs_3): sandstone canyons and cliff faces.
/// Menu: Tools > Hardcore Parkour > Build Cliff Levels
///
/// The layouts live in CliffLevelLayouts.cs. Running the menu again rebuilds the scenes from scratch
/// (any hand edits to those scenes are replaced), so change the designs there.
///
/// The look, all from the project's own assets:
///   - Rock: Floor05 (grey cracked stone) turned into a sandstone texture with dark cracks. The builder
///     saves it once as Assets/Textures/CliffRock.png (delete that file to make it again).
///   - Wood bridges, rope railings, crumbling/blinking blocks, rocks, trees: the Kenney models.
///   - Portal: Floor04 (red-orange cracks) glowing orange.
///
/// The Cliffs world needs DASH (DashAbility, Q). Every route has a DASH TUNNEL: a pit inside a rock tunnel
/// whose roof is only 2.2 m above the floor. The low roof stops you jumping high, so even sprint + double
/// jump falls short (about 6 m at best), but a jump + double jump + dash gets you about 9.5 m.
/// The spawn of every Cliffs level has a Sprint, a Double Jump and a Dash shrine, so the levels also
/// work when started from Level Select (shrines you already have don't show).
/// </summary>
public static partial class CliffLevelBuilder
{
    const string ModelFolder = "Assets/Textures/Models/FBX format/";
    const string SceneFolder = "Assets/Scenes/Cliffs";
    const string MaterialFolder = "Assets/Textures/Materials";
    const string PlayerPrefab = "Assets/Player/PlayerCharControl.prefab";
    const string SprintShrinePrefab = "Assets/Prefabs/Sprint Shrine.prefab";
    const string DoubleJumpShrinePrefab = "Assets/Prefabs/Double Jump Shrine.prefab";
    const string DashShrinePrefab = "Assets/Prefabs/Dash Srine.prefab";
    const string CheckpointPrefab = "Assets/Prefabs/Checkpoint.prefab";
    const string RockSource = "Assets/Textures/Floor05.png";     // grey cracked stone
    const string RockTexture = "Assets/Textures/CliffRock.png";  // made from Floor05 by this builder
    const string PortalTexture = "Assets/Textures/Floor04.png";  // red-orange cracks: the glowing portal panel

    const float FloorY = -30f;     // canyon floor far below the routes (decoration)
    const float DeathY = -14f;     // falling below this sends you back to your last checkpoint
    const float TopTile = 3f;      // biggest rock tile on walking surfaces (each tile shows the texture once)
    const float BodyTile = 5f;     // biggest rock tile on cliff bodies

    enum G { Shared, Easy, Hard, Secret }   // which route a piece belongs to (each gets its own folder in the Hierarchy)

    static int groundLayer;
    static Transform root, sharedGroup, easyGroup, hardGroup, secretGroup, decorGroup, floorGroup, gameplayGroup;
    static readonly Dictionary<string, GameObject> models = new Dictionary<string, GameObject>();
    static readonly Dictionary<string, Bounds> modelBounds = new Dictionary<string, Bounds>();
    static readonly List<string> missing = new List<string>();
    static Material rockTopMat, rockSideMat, portalMat;
    static System.Random rng;
    static readonly AbilityType[] loadout = { AbilityType.Sprint, AbilityType.DoubleJump, AbilityType.Dash };   // Cliffs world
    static string music;   // music track for the level being built (null = the Cliffs world's track); EndScene resets it

    [MenuItem("Tools/Hardcore Parkour/Build Cliff Levels")]
    public static void BuildAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer != 8)
        {
            Debug.LogError("Cliff builder: layer 8 must be named \"Ground\" (PlayerMovement's ground check uses it).");
            return;
        }

        models.Clear(); modelBounds.Clear(); missing.Clear();
        EnsureFolder(SceneFolder);
        rockTopMat = MakeMaterial(MaterialFolder + "/CliffRockTop.mat", new Color(1f, 0.97f, 0.93f), 0.12f, 0f, null);   // flat sandstone
        rockSideMat = MakeMaterial(MaterialFolder + "/CliffRock.mat", new Color(0.88f, 0.8f, 0.72f), 0.08f, 0f, null);
        portalMat = MakeMaterial(MaterialFolder + "/CliffPortal.mat", new Color(1f, 0.55f, 0.25f), 0.5f, 2.4f, null);   // solid glow

        var built = new List<string>();
        rng = new System.Random(1); built.Add(BuildCliffs1());
        rng = new System.Random(2); built.Add(BuildCliffs2());
        rng = new System.Random(3); built.Add(BuildCliffs3());
        AddToBuildSettings(built);

        if (missing.Count > 0)
            Debug.LogWarning("Cliff builder: these models were not found and were skipped: " + string.Join(", ", missing));

        EditorSceneManager.OpenScene(built[0]);
        Debug.Log("Cliff levels built: " + string.Join(", ", built) + " (added to the build scene list).");
    }

    // ------------------------------------------------------------------ scene setup

    static void BeginScene(string title, string skyPath, Color fog)
    {
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // the player prefab brings its own camera
        var cam = GameObject.Find("Main Camera");
        if (cam != null) Object.DestroyImmediate(cam);

        var sun = GameObject.Find("Directional Light");
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(38f, -60f, 0f);   // low, warm afternoon sun
            var l = sun.GetComponent<Light>();
            l.color = new Color(1f, 0.87f, 0.7f);
            l.intensity = 1.25f;
            l.shadows = LightShadows.Soft;
        }

        var sky = AssetDatabase.LoadAssetAtPath<Material>("Assets/" + skyPath);
        if (sky != null) RenderSettings.skybox = sky;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.7f, 0.68f, 0.72f);
        RenderSettings.ambientEquatorColor = new Color(0.62f, 0.5f, 0.4f);
        RenderSettings.ambientGroundColor = new Color(0.34f, 0.25f, 0.19f);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = fog;
        RenderSettings.fogStartDistance = 50f;
        RenderSettings.fogEndDistance = 200f;

        root = new GameObject(title).transform;
        sharedGroup = Group("Spawn, Goal and Cliffs");
        easyGroup = Group("Easy Route");
        hardGroup = Group("Hard Route");
        secretGroup = Group("Secret Route");
        decorGroup = Group("Decoration");
        floorGroup = Group("Canyon Floor");
        gameplayGroup = Group("Gameplay");
    }

    static string EndScene(string sceneName)
    {
        Loadout(loadout);
        LevelPolish.Apply(LevelPolish.World.Cliffs, root, FloorY, music);   // post-processing, dust, backdrop, props, music, footsteps
        music = null;
        string path = SceneFolder + "/" + sceneName + ".unity";
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), path);
        return path;
    }

    static Transform Group(string name)
    {
        var t = new GameObject(name).transform;
        t.SetParent(root, false);
        return t;
    }

    static Transform GroupFor(G g)
    {
        switch (g)
        {
            case G.Easy: return easyGroup;
            case G.Hard: return hardGroup;
            case G.Secret: return secretGroup;
            default: return sharedGroup;
        }
    }

    // ------------------------------------------------------------------ walkable pieces
    // Every piece's pivot sits on the middle of its walking surface, so "top" is where your feet go.
    // x / z are the centre of the piece, w is its width (along x), d is its depth (along z).

    /// Solid block of sandstone: cliffs, canyon walls, pillars, tunnel walls and roofs. Its body goes h metres down.
    static Transform Rock(string name, float x, float z, float w, float d, float top, float h, G g)
    {
        var p = Piece(name, x, z, top, g);
        AddBox(p.gameObject, w, h, d);
        float cap = Mathf.Min(1f, h);
        RockTiles(p, w, d, -cap, cap, TopTile, rockTopMat);
        RockShell(p, w, d, -cap, h - cap, BodyTile, rockSideMat);
        return p;
    }

    /// Solid sandstone you can't jump off (it's not on the Ground layer): the cliff face itself, barriers, tunnel
    /// walls and roofs. It blocks you and you can stand on it, but you can't jump from it, so it's never a shortcut.
    static void Wall(string name, float x, float z, float w, float d, float top, float h, G g)
    {
        Rock(name, x, z, w, d, top, h, g).gameObject.layer = 0;
    }

    /// Thin rock shelf (0.5 m thick) sticking out of a cliff face.
    static void Ledge(string name, float x, float z, float w, float d, float top, G g)
    {
        var p = Piece(name, x, z, top, g);
        AddBox(p.gameObject, w, 0.5f, d);
        RockTiles(p, w, d, -0.5f, 0.5f, TopTile, rockTopMat);
    }

    /// Wooden plank bridge (0.3 m thick) with rope railings along its two long sides.
    static void Bridge(string name, float x, float z, float w, float d, float top, G g)
    {
        var p = Piece(name, x, z, top, g);
        AddBox(p.gameObject, w, 0.3f, d);
        TileTop(p, "platform", w, d, 0.3f, 1.7f);
        bool alongZ = d > w;
        float length = alongZ ? d : w, half = (alongZ ? w : d) / 2f - 0.15f;
        for (int side = -1; side <= 1; side += 2)
            Railing(p, alongZ ? new Vector3(side * half, 0, 0) : new Vector3(0, 0, side * half), length, alongZ);
    }

    /// Wooden plank platform (0.3 m thick), no railings.
    static void Plank(string name, float x, float z, float w, float d, float top, G g)
    {
        var p = Piece(name, x, z, top, g);
        AddBox(p.gameObject, w, 0.3f, d);
        TileTop(p, "platform", w, d, 0.3f, 1.7f);
    }

    /// Crumbles a moment after you land on it, comes back a few seconds later.
    static void Vanish(string name, float x, float z, float w, float d, float top, G g)
    {
        var p = Piece(name, x, z, top, g);
        p.gameObject.isStatic = false;
        AddBox(p.gameObject, w, 0.5f, d);
        var visual = Spawn("block-moving-blue", p, new Vector3(0, -0.5f, 0), new Vector3(w, 0.5f, d), 0f);
        if (visual != null) SetStatic(visual, false);
        var dp = p.gameObject.AddComponent<DisappearingPlatform>();
        dp.mode = DisappearingPlatform.Mode.OnTouch;
        dp.warnTime = 0.5f;
        dp.goneTime = 2.5f;
    }

    /// Blinks in and out on a timer, no matter where the player is.
    static void Blink(string name, float x, float z, float w, float d, float top, float visible, float hidden, float offset, G g)
    {
        var p = Piece(name, x, z, top, g);
        p.gameObject.isStatic = false;
        AddBox(p.gameObject, w, 0.5f, d);
        var visual = Spawn("block-moving-large", p, new Vector3(0, -0.5f, 0), new Vector3(w, 0.5f, d), 0f);
        if (visual != null) SetStatic(visual, false);
        var dp = p.gameObject.AddComponent<DisappearingPlatform>();
        dp.mode = DisappearingPlatform.Mode.Timed;
        dp.visibleTime = visible;
        dp.hiddenTime = hidden;
        dp.timeOffset = offset;
        dp.warnTime = 0.45f;
    }

    static Transform Piece(string name, float x, float z, float top, G g)
    {
        var go = new GameObject(name);
        go.transform.SetParent(GroupFor(g), false);
        go.transform.position = new Vector3(x, top, z);
        go.layer = groundLayer;
        go.isStatic = true;
        return go.transform;
    }

    /// One BoxCollider for the whole piece, hanging down from the pivot (the walking surface).
    static void AddBox(GameObject go, float w, float h, float d)
    {
        var box = go.AddComponent<BoxCollider>();
        box.center = new Vector3(0, -h / 2f, 0);
        box.size = new Vector3(w, h, d);
    }

    /// A flat layer of rock tiles (cubes with the rock material) that butt edge to edge. Each tile shows the
    /// texture once, so the cracks are about the same size everywhere. No colliders: the piece's box does that.
    static void RockTiles(Transform parent, float w, float d, float bottom, float height, float tile, Material mat)
    {
        int nx = Mathf.Max(1, Mathf.RoundToInt(w / tile));
        int nz = Mathf.Max(1, Mathf.RoundToInt(d / tile));
        float tw = w / nx, td = d / nz;
        for (int ix = 0; ix < nx; ix++)
            for (int iz = 0; iz < nz; iz++)
                RockCube(parent, new Vector3(-w / 2f + tw * (ix + 0.5f), bottom + height / 2f, -d / 2f + td * (iz + 0.5f)),
                         new Vector3(tw, height, td), mat);
    }

    /// The body of a rock going depth metres down from local height top. Only the outer ring of tiles is
    /// made (nobody sees the inside), in layers no taller than a tile.
    static void RockShell(Transform parent, float w, float d, float top, float depth, float tile, Material mat)
    {
        if (depth <= 0.05f) return;
        int nx = Mathf.Max(1, Mathf.RoundToInt(w / tile));
        int nz = Mathf.Max(1, Mathf.RoundToInt(d / tile));
        int ny = Mathf.Max(1, Mathf.RoundToInt(depth / tile));
        float tw = w / nx, td = d / nz, th = depth / ny;
        for (int iy = 0; iy < ny; iy++)
            for (int ix = 0; ix < nx; ix++)
                for (int iz = 0; iz < nz; iz++)
                {
                    bool inside = ix > 0 && ix < nx - 1 && iz > 0 && iz < nz - 1;
                    if (inside && iy < ny - 1) continue;   // the bottom layer is kept whole (seen from below)
                    RockCube(parent, new Vector3(-w / 2f + tw * (ix + 0.5f), top - th * (iy + 0.5f), -d / 2f + td * (iz + 0.5f)),
                             new Vector3(tw, th, td), mat);
                }
    }

    static void RockCube(Transform parent, Vector3 localCenter, Vector3 size, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Rock";
        Object.DestroyImmediate(go.GetComponent<BoxCollider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localCenter;
        go.transform.localScale = size;
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        go.layer = groundLayer;
        go.isStatic = parent.gameObject.isStatic;
    }

    /// Fills a w x d area with copies of a model, tiles at most maxTile wide, height thick.
    static void TileTop(Transform p, string model, float w, float d, float thick, float maxTile)
    {
        int nx = Mathf.Max(1, Mathf.CeilToInt(w / maxTile - 0.01f));
        int nz = Mathf.Max(1, Mathf.CeilToInt(d / maxTile - 0.01f));
        float tw = w / nx, td = d / nz;
        for (int ix = 0; ix < nx; ix++)
            for (int iz = 0; iz < nz; iz++)
            {
                float cx = -w / 2 + tw * (ix + 0.5f);
                float cz = -d / 2 + td * (iz + 0.5f);
                Spawn(model, p, new Vector3(cx, -thick, cz), new Vector3(tw, thick, td), 0f);
            }
    }

    /// Rope fence along one side of a bridge. It has a collider so you can't walk off the side.
    static void Railing(Transform bridge, Vector3 offset, float length, bool alongZ)
    {
        var rail = new GameObject("Railing").transform;
        rail.SetParent(bridge, false);
        rail.localPosition = offset;
        rail.gameObject.isStatic = true;
        var box = rail.gameObject.AddComponent<BoxCollider>();   // default layer: blocks you, but isn't "ground"
        box.center = new Vector3(0, 0.5f, 0);
        box.size = alongZ ? new Vector3(0.2f, 1f, length) : new Vector3(length, 1f, 0.2f);

        int n = Mathf.Max(1, Mathf.CeilToInt(length / 1.9f));   // ~2 m fence pieces
        float seg = length / n;
        for (int i = 0; i < n; i++)
        {
            float along = -length / 2f + seg / 2f + seg * i;
            var piece = alongZ
                ? Spawn("fence-rope", rail, new Vector3(0, 0, along), new Vector3(0.25f, 0.9f, seg), 90f)
                : Spawn("fence-rope", rail, new Vector3(along, 0, 0), new Vector3(seg, 0.9f, 0.25f), 0f);
            if (piece != null) SetLayer(piece, 0);
        }
    }

    // ------------------------------------------------------------------ decoration

    /// Tree standing on a rock. Gets a trunk collider so you can't walk through it.
    static void Tree(string model, float x, float z, float baseY, float scale, float yaw)
    {
        var go = SpawnUniform(model, decorGroup, new Vector3(x, baseY, z), scale, yaw);
        if (go == null) return;

        float trunkR = (model == "tree" ? 0.2f : 0.16f) * scale;
        float trunkH = (model == "tree" ? 0.85f : 0.6f) * scale;
        var col = new GameObject(model + " trunk collider");
        col.transform.SetParent(decorGroup, false);
        col.transform.position = new Vector3(x, baseY + trunkH / 2f, z);
        col.layer = 0;   // blocks you, but you can't jump off a tree (not Ground)
        col.isStatic = true;
        var cap = col.AddComponent<CapsuleCollider>();
        cap.radius = trunkR;
        cap.height = Mathf.Max(trunkH, trunkR * 2f);
    }

    /// Small decoration with no collider (rocks, stones, grass, flags...). You can walk through it.
    static void Prop(string model, float x, float z, float baseY, float scale, float yaw)
    {
        SpawnUniform(model, decorGroup, new Vector3(x, baseY, z), scale, yaw);
    }

    /// Warm lamp light, used inside tunnels and caves so they are never dark.
    static void Lamp(float x, float z, float y)
    {
        var l = new GameObject("Lamp").AddComponent<Light>();
        l.transform.SetParent(decorGroup, false);
        l.transform.position = new Vector3(x, y, z);
        l.type = LightType.Point;
        l.color = new Color(1f, 0.76f, 0.48f);
        l.range = 10f;
        l.intensity = 2.4f;
        l.shadows = LightShadows.None;
    }

    /// Signpost with big text, readable by a player looking toward +z (yaw turns it).
    static void Sign(string text, float x, float z, float top, float yaw, Color color)
    {
        var sign = new GameObject("Sign - " + text.Replace("\n", " "));
        sign.transform.SetParent(gameplayGroup, false);
        sign.transform.SetPositionAndRotation(new Vector3(x, top, z), Quaternion.Euler(0, yaw + 180f, 0));   // +180: the board model's readable side faces its local +z
        Spawn("sign", sign.transform, Vector3.zero, new Vector3(2.2f, 2.6f, 0.4f), 0f);

        var label = new GameObject("Text");
        label.transform.SetParent(sign.transform, false);
        label.transform.localPosition = new Vector3(0, 1.9f, -0.35f);   // on the front of the board
        var tmp = label.AddComponent<TextMeshPro>();
        if (TMP_Settings.defaultFontAsset != null) tmp.font = TMP_Settings.defaultFontAsset;
        tmp.text = text;
        tmp.color = color;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 1f;
        tmp.fontSizeMax = 10f;
        tmp.rectTransform.sizeDelta = new Vector2(2f, 1.1f);
    }

    /// The dry canyon floor far below the routes (rock, boulders and a few pines) and the death plane.
    static void CanyonFloor(float minX, float maxX, float minZ, float maxZ)
    {
        const float pad = 40f;
        float x0 = minX - pad, x1 = maxX + pad, z0 = minZ - pad, z1 = maxZ + pad;
        float w = x1 - x0, d = z1 - z0;
        var center = new Vector3((x0 + x1) / 2f, FloorY, (z0 + z1) / 2f);
        var floor = new GameObject("Canyon Floor Rock").transform;
        floor.SetParent(floorGroup, false);
        floor.position = center;
        floor.gameObject.isStatic = true;
        RockTiles(floor, w, d, -1f, 1f, 12f, rockSideMat);

        string[] things = { "rocks", "stones", "rocks", "tree-pine-small", "plant" };
        for (int i = 0; i < 60; i++)
        {
            float px = Mathf.Lerp(x0 + 4f, x1 - 4f, (float)rng.NextDouble());
            float pz = Mathf.Lerp(z0 + 4f, z1 - 4f, (float)rng.NextDouble());
            string m = things[rng.Next(things.Length)];
            float s = m == "tree-pine-small" ? 5f + (float)rng.NextDouble() * 3f : 3f + (float)rng.NextDouble() * 5f;
            SpawnUniform(m, floorGroup, new Vector3(px, FloorY, pz), s, rng.Next(4) * 90f);
        }

        var plane = new GameObject("DeathPlane");
        plane.transform.SetParent(gameplayGroup, false);
        plane.transform.position = new Vector3(center.x, DeathY, center.z);
        var box = plane.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(w + 60f, 2f, d + 60f);
        plane.AddComponent<DeathPlane>();
    }

    // ------------------------------------------------------------------ gameplay objects

    // The team's Checkpoint prefab (flag turns green when you reach it). Its trigger is stretched to cover
    // the w x d platform, so you set the checkpoint wherever you land on it. Same as the Ice and Forest levels.
    // yaw = the way you face when you respawn here (point it at the next jump).
    static void CheckpointAt(float x, float z, float top, float w, float d, float yaw = 0f)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CheckpointPrefab);
        if (prefab == null) { Debug.LogError("Cliff builder: checkpoint prefab not found at " + CheckpointPrefab); return; }
        var cp = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        cp.transform.SetParent(gameplayGroup, true);
        cp.transform.SetPositionAndRotation(new Vector3(x, top, z), Quaternion.identity);   // respawn faces +z

        foreach (var box in cp.GetComponents<BoxCollider>())
        {
            if (!box.isTrigger) continue;
            box.center = new Vector3(0, 1.5f, 0);
            box.size = new Vector3(Mathf.Max(w - 1f, 1f), 3f, Mathf.Max(d - 1f, 1f));
        }
        PlaceRespawn(cp, yaw);
    }

    static void PlaceRespawn(GameObject checkpoint, float yaw)
    {
        var c = checkpoint.GetComponent<Checkpoint>();
        if (c == null || c.respawnPoint == null) return;
        Quaternion r = Quaternion.Euler(0, yaw, 0);
        c.respawnPoint.localPosition = r * new Vector3(-0.8f, 1.5f, 0f);   // just beside the pole, not on an edge
        c.respawnPoint.localRotation = r;
    }

    /// Invisible box that respawns you at your last checkpoint, like the death plane. Its top is at top.
    /// Put one just under a pit's floor level so falling into the pit counts as a miss straight away.
    static void KillZone(string name, float x, float z, float w, float d, float top, float h = 4f)
    {
        var go = new GameObject(name);
        go.transform.SetParent(gameplayGroup, false);
        go.transform.position = new Vector3(x, top - h / 2f, z);
        var box = go.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(w, h, d);
        go.AddComponent<DeathPlane>();
    }

    // Bed of Kenney spike traps on a surface at height `top`, covering w x d (no G: it's a hazard, not a route piece).
    // Touching it respawns you at the last checkpoint, exactly like falling (the team's DeathPlane script).
    // Use it to turn part of a platform into a no-landing zone, narrow a landing, or guard a hard/secret line.
    static void Spikes(string name, float x, float z, float w, float d, float top)
    {
        var bed = new GameObject(name).transform;
        bed.SetParent(decorGroup, false);
        bed.position = new Vector3(x, top, z);
        int nx = Mathf.Max(1, Mathf.RoundToInt(w)), nz = Mathf.Max(1, Mathf.RoundToInt(d));
        float sx = w / nx, sz = d / nz;
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < nz; j++)
            {
                var s = Spawn("trap-spikes", bed, new Vector3(-w / 2f + sx * (i + 0.5f), 0f, -d / 2f + sz * (j + 0.5f)),
                              new Vector3(sx, 0.5f, sz), 0f);
                if (s != null) SetLayer(s, 0);   // not Ground: you can't stand on spikes and jump
            }
        KillZone(name + " (kill)", x, z, Mathf.Max(w - 0.2f, 0.3f), Mathf.Max(d - 0.2f, 0.3f), top + 0.45f, 0.6f);
    }

    /// The abilities this level hands out (the player gets exactly these, whatever was unlocked elsewhere)
    static void Loadout(AbilityType[] abilities)
    {
        var go = new GameObject("Level Loadout");
        go.transform.SetParent(gameplayGroup, false);
        go.AddComponent<LevelLoadout>().abilities = abilities;
    }

    /// yaw = the way the player faces at the start (0 = +z, 90 = +x)
    static void PlayerStart(float x, float z, float top, float yaw = 0f)
    {
        var spawn = new GameObject("SpawnPoint");
        spawn.transform.SetParent(gameplayGroup, false);
        spawn.transform.position = new Vector3(x, top + 1.1f, z);

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefab);
        if (prefab == null) { Debug.LogError("Cliff builder: player prefab not found at " + PlayerPrefab); return; }
        var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        player.transform.SetParent(gameplayGroup, true);
        player.transform.SetPositionAndRotation(new Vector3(x, top + 1.1f, z), Quaternion.Euler(0, yaw, 0));
    }

    static void Shrine(string prefabPath, float x, float z, float top, float yaw)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null) { Debug.LogError("Cliff builder: shrine prefab not found at " + prefabPath); return; }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.SetParent(gameplayGroup, true);
        go.transform.rotation = Quaternion.Euler(0, yaw, 0);
        go.transform.position = new Vector3(x, top, z);
        SitOnGround(go, top);
    }

    /// All three ability shrines in a row (Sprint, Double Jump, Dash), centred on x, z, facing +z turned by yaw.
    static void Shrines(float x, float z, float top, float yaw)
    {
        Quaternion r = Quaternion.Euler(0, yaw, 0);
        Vector3 c = new Vector3(x, 0, z);
        Vector3 a = c + r * new Vector3(-2.5f, 0, 0), b = c + r * new Vector3(2.5f, 0, 0);
        Shrine(SprintShrinePrefab, a.x, a.z, top, yaw);
        Shrine(DoubleJumpShrinePrefab, c.x, c.z, top, yaw);
        Shrine(DashShrinePrefab, b.x, b.z, top, yaw);
    }

    /// Doorway made of rock posts with your Portal script inside it.
    static void PortalGate(float x, float z, float top, float yaw, string nextScene)
    {
        var gate = new GameObject("Portal Gate");
        gate.transform.SetParent(gameplayGroup, false);
        gate.transform.SetPositionAndRotation(new Vector3(x, top, z), Quaternion.Euler(0, yaw, 0));
        gate.isStatic = true;

        // frame: two rock posts and a lintel (with colliders, so you go through the middle)
        for (int side = -1; side <= 1; side += 2)
            GateBlock(gate.transform, new Vector3(side * 1.5f, 1.8f, 0), new Vector3(0.8f, 3.6f, 0.9f));
        GateBlock(gate.transform, new Vector3(0, 3.9f, 0), new Vector3(3.8f, 0.6f, 0.9f));

        // the portal itself: same setup as the one in LV-ParkourTest (trigger cube + Portal)
        var portal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        portal.name = "Portal";
        portal.transform.SetParent(gate.transform, false);
        portal.transform.localPosition = new Vector3(0, 1.8f, 0);
        portal.transform.localScale = new Vector3(2.2f, 3.6f, 0.25f);
        portal.GetComponent<BoxCollider>().isTrigger = true;
        if (portalMat != null) portal.GetComponent<MeshRenderer>().sharedMaterial = portalMat;
        var script = portal.AddComponent<Portal>();
        script.nextScene = nextScene;

        var light = new GameObject("Portal Light").AddComponent<Light>();
        light.transform.SetParent(gate.transform, false);
        light.transform.localPosition = new Vector3(0, 1.8f, -1f);
        light.type = LightType.Point;
        light.color = new Color(1f, 0.6f, 0.3f);
        light.range = 8f;
        light.intensity = 3f;
    }

    static void GateBlock(Transform gate, Vector3 localCenter, Vector3 size)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Gate Rock";
        go.transform.SetParent(gate, false);
        go.transform.localPosition = localCenter;
        go.transform.localScale = size;
        go.GetComponent<MeshRenderer>().sharedMaterial = rockSideMat;
        go.isStatic = true;
    }

    // ------------------------------------------------------------------ model helpers

    static GameObject Model(string name)
    {
        if (models.TryGetValue(name, out var m)) return m;
        m = AssetDatabase.LoadAssetAtPath<GameObject>(ModelFolder + name + ".fbx");
        if (m == null && !missing.Contains(name)) missing.Add(name);
        models[name] = m;
        return m;
    }

    /// Size of a model at scale 1, measured in the space of an untouched holder object.
    static Bounds ModelBounds(string name)
    {
        if (modelBounds.TryGetValue(name, out var b)) return b;
        var asset = Model(name);
        b = new Bounds(Vector3.zero, Vector3.one);
        if (asset != null)
        {
            var holder = new GameObject("tmp");
            PrefabUtility.InstantiatePrefab(asset, holder.transform);
            var rs = holder.GetComponentsInChildren<Renderer>();
            if (rs.Length > 0)
            {
                b = rs[0].bounds;
                for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            }
            Object.DestroyImmediate(holder);
        }
        modelBounds[name] = b;
        return b;
    }

    /// Wraps a model in a holder object. Only the holder is moved, rotated and scaled.
    static GameObject Holder(string name, Transform parent, out Bounds b)
    {
        b = default;
        var asset = Model(name);
        if (asset == null) return null;
        b = ModelBounds(name);
        var holder = new GameObject(name);
        holder.transform.SetParent(parent, false);
        PrefabUtility.InstantiatePrefab(asset, holder.transform);
        return holder;
    }

    /// Places a model so the bottom-middle of its bounds sits at localBottom (in parent space) and its
    /// bounds are exactly size (stretching the model to fit). yaw should be 0, 90, 180 or 270.
    static GameObject Spawn(string name, Transform parent, Vector3 localBottom, Vector3 size, float yaw)
    {
        var go = Holder(name, parent, out Bounds b);
        if (go == null) return null;

        bool sideways = Mathf.Abs(Mathf.Repeat(yaw, 180f) - 90f) < 1f;
        Vector3 scale = sideways
            ? new Vector3(size.z / b.size.x, size.y / b.size.y, size.x / b.size.z)
            : new Vector3(size.x / b.size.x, size.y / b.size.y, size.z / b.size.z);
        Quaternion rot = Quaternion.Euler(0, yaw, 0);
        go.transform.localScale = scale;
        go.transform.localRotation = rot;
        Vector3 offset = rot * Vector3.Scale(new Vector3(b.center.x, b.min.y, b.center.z), scale);
        go.transform.localPosition = localBottom - offset;

        SetLayer(go, groundLayer);
        SetStatic(go, true);
        return go;
    }

    /// Places a model at its natural proportions, scaled evenly, standing on worldBase.
    static GameObject SpawnUniform(string name, Transform parent, Vector3 worldBase, float scale, float yaw)
    {
        var go = Holder(name, parent, out Bounds b);
        if (go == null) return null;

        Quaternion rot = Quaternion.Euler(0, yaw, 0);
        go.transform.localScale = Vector3.one * scale;
        go.transform.rotation = rot;
        Vector3 offset = rot * (new Vector3(b.center.x, b.min.y, b.center.z) * scale);
        go.transform.position = worldBase - offset;
        SetStatic(go, true);
        return go;
    }

    static void SitOnGround(GameObject go, float top)
    {
        var rs = go.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        go.transform.position += new Vector3(0, top - b.min.y, 0);
    }

    static void SetLayer(GameObject go, int layer)
    {
        foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
    }

    static void SetStatic(GameObject go, bool on)
    {
        foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.isStatic = on;
    }

    // ------------------------------------------------------------------ assets / settings

    /// Sandstone texture made from Floor05: its light cracks become dark cracks on warm sand-coloured rock.
    /// Made once and saved as CliffRock.png; delete that file to make it again.
    static Texture2D MakeRockTexture()
    {
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(RockTexture);
        if (existing != null) return existing;

        var src = AssetDatabase.LoadAssetAtPath<Texture2D>(RockSource);
        if (src == null) { Debug.LogWarning("Cliff builder: rock texture not found at " + RockSource); return null; }

        // copy through the GPU, so the source doesn't need Read/Write turned on
        int size = Mathf.Min(1024, Mathf.Max(src.width, src.height));
        var rt = RenderTexture.GetTemporary(size, size, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(src, rt);
        var prev = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(size, size, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, size, size), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);

        Color sand = new Color(0.87f, 0.71f, 0.53f), crack = new Color(0.5f, 0.37f, 0.27f);
        Color[] px = tex.GetPixels();
        for (int i = 0; i < px.Length; i++)
        {
            float l = Mathf.Max(px[i].r, Mathf.Max(px[i].g, px[i].b));
            px[i] = Color.Lerp(sand, crack, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.08f, 0.7f, l)));
        }
        tex.SetPixels(px);
        tex.Apply();
        File.WriteAllBytes(RockTexture, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(RockTexture);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(RockTexture);
    }

    /// Loads a material (or makes a URP Lit one if it doesn't exist yet) and applies these settings to it.
    /// With glow, the texture also becomes the glow map.
    static Material MakeMaterial(string path, Color color, float smoothness, float glow, Texture2D tex)
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        bool isNew = m == null;
        if (isNew)
        {
            EnsureFolder(MaterialFolder);
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
        }
        // Always set (null clears a texture left on the material by an older build)
        m.SetTexture("_BaseMap", tex);
        m.SetTexture("_MainTex", tex);
        m.SetColor("_BaseColor", color);
        m.SetColor("_Color", color);
        m.SetFloat("_Smoothness", smoothness);
        m.SetFloat("_Glossiness", smoothness);
        if (glow > 0f)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * glow);
            m.SetTexture("_EmissionMap", tex);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        if (isNew) AssetDatabase.CreateAsset(m, path);
        else EditorUtility.SetDirty(m);
        return m;
    }

    static void AddToBuildSettings(List<string> paths)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach (var p in paths)
        {
            if (scenes.Exists(s => s.path == p)) continue;
            scenes.Add(new EditorBuildSettingsScene(p, true));
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string leaf = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, leaf);
    }
}
#endif
