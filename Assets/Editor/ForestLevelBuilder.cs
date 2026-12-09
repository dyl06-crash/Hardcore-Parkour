// Fletcher Johnson
// 11/2/2026
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds the three Forest world levels (Forest_1, Forest_2, Forest_3) out of the Kenney platformer models.
/// Menu: Tools > Hardcore Parkour > Build Forest Levels
///
/// The layouts live in ForestLevelLayouts.cs. The Forest is played with Sprint + Double Jump (its LevelLoadout):
/// Sprint comes from the end of the Practice level, Double Jump from the end of Ice_3.
/// Running the menu again rebuilds the scenes from scratch (any hand edits to those scenes are replaced).
/// </summary>
public static partial class ForestLevelBuilder
{
    const string ModelFolder = "Assets/Textures/Models/FBX format/";
    const string SceneFolder = "Assets/Scenes/Forest";
    const string PlayerPrefab = "Assets/Player/PlayerCharControl.prefab";
    const string DashShrinePrefab = "Assets/Prefabs/Dash Shrine.prefab";
    const string PortalMaterialPath = "Assets/Textures/Materials/ForestPortal.mat";
    const string CheckpointPrefab = "Assets/Prefabs/Checkpoint.prefab";

    const float FloorY = -38f;      // decorative forest floor far below the route (deep enough for a 20 m canopy under the death plane)
    const float DeathY = -14f;      // falling below this sends you back to the start
    const float Tuck = 0.35f;       // how far an earth body reaches up into the grass top on it
    const float Overlap = 0.3f;     // a joint piece reaches this far onto each platform (only where tops partly meet)

    enum G { Shared, Easy, Hard, Secret }   // which route a piece belongs to (each gets its own folder in the Hierarchy)

    static int groundLayer;
    static Transform root, sharedGroup, easyGroup, hardGroup, secretGroup, decorGroup, floorGroup, gameplayGroup;
    static readonly Dictionary<string, GameObject> models = new Dictionary<string, GameObject>();
    static readonly Dictionary<string, Bounds> modelBounds = new Dictionary<string, Bounds>();
    static readonly List<string> missing = new List<string>();
    static Material portalMat;
    static readonly AbilityType[] loadout = { AbilityType.Sprint, AbilityType.DoubleJump };   // Forest world

    [MenuItem("Tools/Hardcore Parkour/Build Forest Levels")]
    public static void BuildAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer != 8)
        {
            Debug.LogError("Forest builder: layer 8 must be named \"Ground\" (PlayerMovement's ground check uses it).");
            return;
        }

        models.Clear(); modelBounds.Clear(); missing.Clear();
        EnsureFolder(SceneFolder);
        portalMat = MakePortalMaterial();
        EarthBody.Prepare();   // solid earth bodies + platform tops joined into one piece

        var built = new List<string>();
        built.Add(BuildForest1());
        built.Add(BuildForest2());
        built.Add(BuildForest3());
        AddToBuildSettings(built);

        if (missing.Count > 0)
            Debug.LogWarning("Forest builder: these models were not found and were skipped: " + string.Join(", ", missing));

        EditorSceneManager.OpenScene(built[0]);
        Debug.Log("Forest levels built: " + string.Join(", ", built) + " (added to the build scene list).");
    }

    // ------------------------------------------------------------------ scene setup

    static void BeginScene(string title, string skyPath, Color fog)
    {
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EarthBody.ResetTops();

        // the player prefab brings its own camera
        var cam = GameObject.Find("Main Camera");
        if (cam != null) Object.DestroyImmediate(cam);

        var sun = GameObject.Find("Directional Light");
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            var l = sun.GetComponent<Light>();
            l.color = new Color(1f, 0.95f, 0.84f);
            l.intensity = 1.15f;
            l.shadows = LightShadows.Soft;
        }

        var sky = AssetDatabase.LoadAssetAtPath<Material>("Assets/" + skyPath);
        if (sky != null) RenderSettings.skybox = sky;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.62f, 0.70f, 0.78f);
        RenderSettings.ambientEquatorColor = new Color(0.45f, 0.53f, 0.42f);
        RenderSettings.ambientGroundColor = new Color(0.24f, 0.22f, 0.17f);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = fog;
        RenderSettings.fogStartDistance = 45f;
        RenderSettings.fogEndDistance = 190f;

        root = new GameObject(title).transform;
        sharedGroup = Group("Spawn, Goal and Shared");
        easyGroup = Group("Easy Route");
        hardGroup = Group("Hard Route");
        secretGroup = Group("Secret Route");
        decorGroup = Group("Decoration");
        floorGroup = Group("Forest Floor");
        gameplayGroup = Group("Gameplay");
    }

    static string EndScene(string sceneName)
    {
        EarthBody.PlaceTops(groundLayer, Overlap);   // platform tops and earth bodies, joined where they touch
        Loadout(loadout);
        LevelPolish.Apply(LevelPolish.World.Forest, root, FloorY);   // post-processing, fireflies, backdrop, props, music, footsteps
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

    /// Floating grass island with a tapered dirt underside.
    static void Island(string name, float x, float z, float w, float d, float top, float h, G g)
    {
        var p = Piece(name, x, z, top, g);
        AddBox(p.gameObject, w, 1f, d);
        EarthBody.AddTop(p, "block-grass-overhang-large", x, z, w, d, top);   // one piece, placed at the end of the scene

        // tapered underside so it reads as a chunk of earth, not a slab: solid earth steps, each with a collider
        float y = -1f;
        float[] widths = { 0.8f, 0.55f, 0.3f };
        float rest = Mathf.Max(h - 1f, 0f);
        for (int i = 0; i < widths.Length && rest > 0.05f; i++)
        {
            float layer = Mathf.Min(rest, i == 0 ? 1.2f : 1f);
            float reach = i == 0 ? Tuck : 0f;   // the first step reaches up into the grass top
            EarthBody.Box(p, new Vector3(0, y - layer / 2f + reach / 2f, 0), new Vector3(w * widths[i], layer + reach, d * widths[i]), groundLayer, true);
            y -= layer;
            rest -= layer;
        }
    }

    /// Solid block of earth (cliffs, walls, pillars). Its body goes h metres down from the top.
    static Transform Column(string name, float x, float z, float w, float d, float top, float h, G g)
    {
        h = ToFloor(top, h);
        var p = Piece(name, x, z, top, g);
        AddBox(p.gameObject, w, h, d);
        EarthBody.AddTop(p, "block-grass-large", x, z, w, d, top);   // one piece, placed at the end of the scene

        // body: one solid piece of earth reaching up into the grass top (stacked Kenney blocks striped every layer),
        // also placed at the end of the scene so it meets the bodies beside it with no gap
        if (h - 1f > 0.05f) EarthBody.AddBody(p, x, z, w, d, top - EarthBody.UnderLip, top - h);
        return p;
    }

    /// Solid earth wall you can't jump off (it's not on the Ground layer): trunk walls, guard walls, anything that
    /// keeps routes apart. You can stand on top of it but not jump from there, so wall tops are never shortcuts.
    /// Still keep barriers 3.6 m+ above anything you can jump from (double jump reaches 3.2 m).
    static void Barrier(string name, float x, float z, float w, float d, float top, float h, G g)
    {
        Column(name, x, z, w, d, top, h, g).gameObject.layer = 0;
    }

    /// A body that goes down past the death plane is a trunk standing on the forest floor: it goes all the way down
    /// to it (so the layouts can say "down to the floor" without knowing how deep the floor is). Others stay as given.
    static float ToFloor(float top, float h)
    {
        return top - h < DeathY ? top - FloorY : h;
    }

    /// Wooden plank platform or bridge (0.3 m thick).
    static void Plank(string name, float x, float z, float w, float d, float top, G g)
    {
        var p = Piece(name, x, z, top, g);
        AddBox(p.gameObject, w, 0.3f, d);
        TileTop(p, "platform", w, d, 0.3f, 1.7f);
    }

    /// Hexagon stump column going h metres down. diam = width across its flat sides (corner to corner is 1.15 x diam).
    static void Hex(string name, float x, float z, float diam, float top, float h, G g)
    {
        h = ToFloor(top, h);
        var p = Piece(name, x, z, top, g);
        Bounds b = ModelBounds("block-grass-hexagon");
        HexCollider(p, b, diam, h);                     // shaped like the hexagon you see
        float s = b.size.x > 0 ? diam / Mathf.Min(b.size.x, b.size.z) : 1f;
        Spawn("block-grass-hexagon", p, new Vector3(0, -1f, 0), new Vector3(b.size.x * s, 1f, b.size.z * s), 0f);

        // body: one solid hexagon column of earth, reaching up into the grass top
        float body = h - 1f;
        if (body > 0.05f)
            EarthBody.Hex(p, new Vector3(0, -1f - body / 2f + Tuck / 2f, 0), diam * 0.92f, body + Tuck, groundLayer);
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

    /// Collider shaped like the hexagon model you see (a plain square box would stick out past its flat sides and
    /// miss its corners): three boxes, each joining two opposite flat sides, turned 60 degrees apart.
    static void HexCollider(Transform p, Bounds model, float flatToFlat, float h)
    {
        float side = flatToFlat / Mathf.Sqrt(3f);
        bool cornersAlongX = model.size.x >= model.size.z;   // the corners point along the model's longer side
        for (int i = 0; i < 3; i++)
        {
            var part = new GameObject("Hex Collider");
            part.transform.SetParent(p, false);
            part.transform.localRotation = Quaternion.Euler(0, 60f * i, 0);
            part.layer = groundLayer;
            part.isStatic = true;
            var box = part.AddComponent<BoxCollider>();
            box.center = new Vector3(0, -h / 2f, 0);
            box.size = cornersAlongX ? new Vector3(side, h, flatToFlat) : new Vector3(flatToFlat, h, side);
        }
    }

    /// One BoxCollider for the whole piece, hanging down from the pivot (the walking surface).
    static void AddBox(GameObject go, float w, float h, float d)
    {
        var box = go.AddComponent<BoxCollider>();
        box.center = new Vector3(0, -h / 2f, 0);
        box.size = new Vector3(w, h, d);
    }

    /// Collider that matches a placed model exactly (the holder's scale/rotation stretch it with the model).
    static void FitBox(GameObject holder, string model)
    {
        Bounds b = ModelBounds(model);
        var box = holder.AddComponent<BoxCollider>();
        box.center = b.center;
        box.size = b.size;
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

    // ------------------------------------------------------------------ decoration

    /// Tree standing on a platform. Gets a trunk collider so you can't walk through it.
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

    /// Small decoration with no collider (grass, flowers, mushrooms, signs...).
    static void Prop(string model, float x, float z, float baseY, float scale, float yaw)
    {
        SpawnUniform(model, decorGroup, new Vector3(x, baseY, z), scale, yaw);
    }

    /// Big tree growing from the forest floor far below the route (no collider).
    static void FloorTree(string model, float x, float z, float scale, float yaw)
    {
        SpawnUniform(model, floorGroup, new Vector3(x, FloorY, z), scale, yaw);
    }

    static void FloorProp(string model, float x, float z, float scale, float yaw)
    {
        SpawnUniform(model, floorGroup, new Vector3(x, FloorY, z), scale, yaw);
    }

    static void ForestFloor(float minX, float maxX, float minZ, float maxZ)
    {
        float w = maxX - minX, d = maxZ - minZ;
        var center = new Vector3((minX + maxX) / 2f, FloorY, (minZ + maxZ) / 2f);
        const float pad = 60f;    // the floor reaches as far as the trees under the level (LevelPolish.FillBelow)
        Spawn("block-grass-low-large", floorGroup, center - new Vector3(0, 1f, 0), new Vector3(w + 2f * pad, 1f, d + 2f * pad), 0f);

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
    // the w x d platform, so you set the checkpoint wherever you land on it. Same as the Ice levels.
    // yaw = the way you face when you respawn here (point it at the next jump).
    static void CheckpointAt(float x, float z, float top, float w, float d, float yaw = 0f)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CheckpointPrefab);
        if (prefab == null) { Debug.LogError("Forest builder: checkpoint prefab not found at " + CheckpointPrefab); return; }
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
        if (prefab == null) { Debug.LogError("Forest builder: player prefab not found at " + PlayerPrefab); return; }
        var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        player.transform.SetParent(gameplayGroup, true);
        player.transform.SetPositionAndRotation(new Vector3(x, top + 1.1f, z), Quaternion.Euler(0, yaw, 0));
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
        label.transform.localPosition = new Vector3(0, 1.9f, 0.23f);   // just in front of the board's readable face (local z +0.2)
        label.transform.localRotation = Quaternion.Euler(0, 180f, 0);   // TMP text is read looking along its own +z: turn it to face the player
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

    static void Shrine(string prefabPath, float x, float z, float top, float yaw)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null) { Debug.LogError("Forest builder: shrine prefab not found at " + prefabPath); return; }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.SetParent(gameplayGroup, true);
        go.transform.rotation = Quaternion.Euler(0, yaw, 0);
        go.transform.position = new Vector3(x, top, z);
        SitOnGround(go, top);
    }

    /// Doorway made of earth posts with your Portal script inside it.
    static void PortalGate(float x, float z, float top, float yaw, string nextScene)
    {
        var gate = new GameObject("Portal Gate");
        gate.transform.SetParent(gameplayGroup, false);
        gate.transform.SetPositionAndRotation(new Vector3(x, top, z), Quaternion.Euler(0, yaw, 0));

        // frame
        for (int side = -1; side <= 1; side += 2)
        {
            var post = Spawn("block-grass-narrow", gate.transform, Vector3.zero, new Vector3(0.7f, 3.6f, 0.7f), 0f);
            if (post != null)
            {
                post.transform.localPosition += new Vector3(side * 1.45f, 0, 0);
                FitBox(post, "block-grass-narrow");
                SetLayer(post, 0);   // not Ground: can't be used as a jump-off point
            }
        }
        var lintel = Spawn("block-grass-long", gate.transform, Vector3.zero, new Vector3(3.9f, 0.6f, 0.9f), 0f);
        if (lintel != null)
        {
            lintel.transform.localPosition += new Vector3(0, 3.6f, 0);
            FitBox(lintel, "block-grass-long");
            SetLayer(lintel, 0);
        }

        // the portal itself: a trigger cube with the Portal script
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
        light.color = new Color(0.45f, 1f, 0.75f);
        light.range = 8f;
        light.intensity = 3f;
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

    /// Wraps a model in a holder object. The model keeps whatever import rotation it came with;
    /// only the holder is moved, rotated and scaled.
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

    // The portal's glowing panel: a solid green glow.
    // Applied on every build, so an existing ForestPortal.mat picks up the texture too.
    static Material MakePortalMaterial()
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>(PortalMaterialPath);
        bool isNew = m == null;
        if (isNew)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
        }
        Color c = new Color(0.35f, 1f, 0.7f);
        // Solid glow: no texture (clears the one an older build put on the material)
        m.SetTexture("_BaseMap", null);
        m.SetTexture("_MainTex", null);
        m.SetTexture("_EmissionMap", null);
        m.SetColor("_BaseColor", c);
        m.SetColor("_Color", c);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", c * 2.2f);
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        if (isNew) AssetDatabase.CreateAsset(m, PortalMaterialPath);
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
