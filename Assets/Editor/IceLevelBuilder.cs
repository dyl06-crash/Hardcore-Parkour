#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Builds the Icy Kingdom levels (Ice_1, Ice_2, Ice_3) out of the Kenney snow models.
// Menu: Tools > Hardcore Parkour > Build Ice Levels. Running it again rebuilds the scenes from scratch.
// Layouts are in IceLevelLayouts.cs; every jump there was checked against PlayerMovement + Sprint.
public static partial class IceLevelBuilder
{
    const string ModelFolder = "Assets/Textures/Models/FBX format/";
    const string SceneFolder = "Assets/Scenes/Ice";
    const string MaterialFolder = "Assets/Textures/Materials";
    const string PlayerPrefab = "Assets/Player/PlayerCharControl.prefab";
    const string SprintShrinePrefab = "Assets/Prefabs/Sprint Shrine.prefab";

    // Kenney blocks have a rounded snow edge on every side, so blocks placed edge to edge leave a
    // groove at each seam. Overlapping neighbours tucks each inner edge under the next block's flat top.
    const float Overlap = 0.3f;    // how much neighbouring tiles overlap (metres)
    const float MaxTile = 3f;      // biggest tile size, keeps the rounded edge small
    const float Tuck = 0.35f;      // how far lower layers reach up into the layer above (hides their snow cap)

    enum G { Main, Easy, Medium, Hard, DeadEnd }

    static int groundLayer;
    static Transform root, mainGroup, easyGroup, hardGroup, deadGroup, wallGroup, decorGroup, lakeGroup, gameplayGroup;
    static readonly Dictionary<string, GameObject> models = new Dictionary<string, GameObject>();
    static readonly Dictionary<string, Bounds> modelBounds = new Dictionary<string, Bounds>();
    static readonly List<string> missing = new List<string>();
    static Material iceMat, portalMat;
    static System.Random rng;

    [MenuItem("Tools/Hardcore Parkour/Build Ice Levels")]
    public static void BuildAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer != 8)
        {
            Debug.LogError("Ice builder: layer 8 must be named \"Ground\" (PlayerMovement's ground check uses it).");
            return;
        }

        models.Clear(); modelBounds.Clear(); missing.Clear();
        EnsureFolder(SceneFolder);
        iceMat = MakeMaterial(MaterialFolder + "/IceSurface.mat", new Color(0.66f, 0.86f, 0.97f), 0.9f, 0f);
        portalMat = MakeMaterial(MaterialFolder + "/IcePortal.mat", new Color(0.45f, 0.8f, 1f), 0.5f, 2.4f);

        var built = new List<string>();
        rng = new System.Random(1); built.Add(BuildIce1());
        rng = new System.Random(2); built.Add(BuildIce2());
        rng = new System.Random(3); built.Add(BuildIce3());
        AddToBuildSettings(built);

        if (missing.Count > 0)
            Debug.LogWarning("Ice builder: these models were not found and were skipped: " + string.Join(", ", missing));

        EditorSceneManager.OpenScene(built[0]);
        Debug.Log("Ice levels built: " + string.Join(", ", built) + " (added to the build scene list).");
    }

    // ------------------------------------------------------------------ scene setup

    static void BeginScene(string title, string skyPath, Color fog)
    {
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var cam = GameObject.Find("Main Camera");          // the player prefab brings its own camera
        if (cam != null) Object.DestroyImmediate(cam);

        var sun = GameObject.Find("Directional Light");
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(42f, -30f, 0f);
            var l = sun.GetComponent<Light>();
            l.color = new Color(1f, 0.97f, 0.93f);
            l.intensity = 1.2f;
            l.shadows = LightShadows.Soft;
        }

        var sky = AssetDatabase.LoadAssetAtPath<Material>("Assets/" + skyPath);
        if (sky != null) RenderSettings.skybox = sky;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.66f, 0.74f, 0.86f);
        RenderSettings.ambientEquatorColor = new Color(0.55f, 0.62f, 0.72f);
        RenderSettings.ambientGroundColor = new Color(0.30f, 0.34f, 0.42f);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = fog;
        RenderSettings.fogStartDistance = 55f;
        RenderSettings.fogEndDistance = 230f;

        root = new GameObject(title).transform;
        mainGroup = Group("Main Route");
        easyGroup = Group("Easy Route");
        hardGroup = Group("Hard Route");
        deadGroup = Group("Dead Ends");
        wallGroup = Group("Snowbanks");
        decorGroup = Group("Decoration");
        lakeGroup = Group("Frozen Lake");
        gameplayGroup = Group("Gameplay");
    }

    static string EndScene(string sceneName)
    {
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
            case G.DeadEnd: return deadGroup;
            default: return mainGroup;
        }
    }

    // ------------------------------------------------------------------ walkable pieces
    // Every piece's pivot is the middle of its walking surface, so "top" is where your feet go.

    // Floating snow island: one seamless snowy top plus a tapered rocky underside
    static void Island(string name, float x, float z, float w, float d, float top, float h, G g)
    {
        var p = Piece(name, x, z, top, GroupFor(g));
        AddBox(p.gameObject, w, 1f, d);
        Seamless(p, "block-snow-large", w, d, -1f, 1f, null);
        TaperedUnderside(p, w, d, -1f, h - 1f);
    }

    // Straight-sided block (cliffs, the spire). Body goes h metres down from the top.
    static void Cliff(string name, float x, float z, float w, float d, float top, float h, G g)
    {
        var p = Piece(name, x, z, top, GroupFor(g));
        AddBox(p.gameObject, w, h, d);
        Seamless(p, "block-snow-large", w, d, -1f, 1f, null);
        StraightBody(p, w, d, -1f, h - 1f);
    }

    // Snowbank wall used as a rail beside ice. Its top is the top of the wall.
    static void Wall(string name, float x, float z, float w, float d, float top, float h)
    {
        var p = Piece(name, x, z, top, wallGroup);
        AddBox(p.gameObject, w, h, d);
        Seamless(p, "block-snow-large", w, d, -1f, 1f, null);
        StraightBody(p, w, d, -1f, h - 1f);
    }

    // Thin snow ledge (0.5 m), used for climbing steps
    static void Ledge(string name, float x, float z, float w, float d, float top, G g)
    {
        var p = Piece(name, x, z, top, GroupFor(g));
        AddBox(p.gameObject, w, 0.5f, d);
        Seamless(p, "block-snow-low-large", w, d, -0.5f, 0.5f, null);
    }

    // Slippery ice platform (IceSurface makes the player slide while on it)
    static void Ice(string name, float x, float z, float w, float d, float top, float h, G g)
    {
        var p = Piece(name, x, z, top, GroupFor(g));
        AddBox(p.gameObject, w, 1f, d);
        Seamless(p, "block-snow-low-large", w, d, -0.5f, 0.5f, iceMat);
        Seamless(p, "block-snow-large", w, d, -1.2f, 0.7f + 0.05f, null);   // snowy layer under the ice
        TaperedUnderside(p, w, d, -1.2f, h - 1.2f);
        p.gameObject.AddComponent<IceSurface>();
    }

    // Thin ice: cracks a moment after you land on it, comes back a few seconds later
    static void ThinIce(string name, float x, float z, float w, float d, float top, G g)
    {
        var p = Piece(name, x, z, top, GroupFor(g));
        p.gameObject.isStatic = false;
        AddBox(p.gameObject, w, 0.5f, d);
        var visual = Spawn("block-snow-low-large", p, new Vector3(0, -0.5f, 0), new Vector3(w, 0.5f, d), 0f);
        if (visual != null) { SetMaterial(visual, iceMat); SetStatic(visual, false); }
        var dp = p.gameObject.AddComponent<DisappearingPlatform>();
        dp.mode = DisappearingPlatform.Mode.OnTouch;
        dp.warnTime = 0.45f;
        dp.goneTime = 2.5f;
        dp.warnColor = new Color(0.55f, 0.75f, 1f);
    }

    // Hexagon snow pillar, diam wide, going h metres down
    static void Pillar(string name, float x, float z, float diam, float top, float h, G g)
    {
        var p = Piece(name, x, z, top, GroupFor(g));
        AddBox(p.gameObject, diam, h, diam);
        Bounds b = ModelBounds("block-snow-hexagon");
        float s = b.size.x > 0 ? diam / Mathf.Min(b.size.x, b.size.z) : 1f;
        Spawn("block-snow-hexagon", p, new Vector3(0, -1f, 0), new Vector3(b.size.x * s, 1f, b.size.z * s), 0f);

        // body: stacked hexagons, each one tucked into the one above so no snow rings show
        float body = h - 1f;
        int ny = Mathf.Max(1, Mathf.CeilToInt(body / 2.5f));
        float th = body / ny;
        for (int i = 0; i < ny; i++)
            Spawn("block-snow-hexagon", p, new Vector3(0, -1f - th * (i + 1), 0),
                  new Vector3(b.size.x * s * 0.9f, th + Tuck, b.size.z * s * 0.9f), 0f);
    }

    static Transform Piece(string name, float x, float z, float top, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(x, top, z);
        go.layer = groundLayer;
        go.isStatic = true;
        return go.transform;
    }

    // One BoxCollider for the whole piece, hanging down from the walking surface
    static void AddBox(GameObject go, float w, float h, float d)
    {
        var box = go.AddComponent<BoxCollider>();
        box.center = new Vector3(0, -h / 2f, 0);
        box.size = new Vector3(w, h, d);
    }

    // ------------------------------------------------------------------ seamless tiling

    // Covers a w x d area with overlapping tiles so the surface reads as one piece.
    // bottom = local y of the tiles' bottom, height = tile height. mat = optional material override.
    static void Seamless(Transform p, string model, float w, float d, float bottom, float height, Material mat)
    {
        TileAxis(w, out int nx, out float tw, out float px);
        TileAxis(d, out int nz, out float td, out float pz);
        for (int ix = 0; ix < nx; ix++)
            for (int iz = 0; iz < nz; iz++)
            {
                float cx = -w / 2f + tw / 2f + px * ix;
                float cz = -d / 2f + td / 2f + pz * iz;
                var tile = Spawn(model, p, new Vector3(cx, bottom, cz), new Vector3(tw, height, td), 0f);
                if (tile != null && mat != null) SetMaterial(tile, mat);
            }
    }

    // Splits a length into equal tiles no bigger than MaxTile that overlap by at least Overlap
    static void TileAxis(float length, out int n, out float size, out float pitch)
    {
        if (length <= MaxTile) { n = 1; size = length; pitch = 0f; return; }
        size = MaxTile;
        n = Mathf.CeilToInt((length - size) / (size - Overlap) - 0.001f) + 1;
        pitch = (length - size) / (n - 1);
    }

    // Rock layers that get narrower going down, each tucked into the layer above
    static void TaperedUnderside(Transform p, float w, float d, float y, float depth)
    {
        float[] widths = { 0.82f, 0.58f, 0.34f };
        for (int i = 0; i < widths.Length && depth > 0.05f; i++)
        {
            float layer = Mathf.Min(depth, i == 0 ? 1.4f : 1.1f);
            Seamless(p, "block-snow-large-tall", w * widths[i], d * widths[i], y - layer, layer + Tuck, null);
            y -= layer;
            depth -= layer;
        }
    }

    // Straight rock body, built in tall layers, each tucked into the layer above
    static void StraightBody(Transform p, float w, float d, float y, float depth)
    {
        if (depth <= 0.05f) return;
        int ny = Mathf.Max(1, Mathf.CeilToInt(depth / 4f));
        float th = depth / ny;
        for (int i = 0; i < ny; i++)
            Seamless(p, "block-snow-large-tall", w - 0.15f, d - 0.15f, y - th * (i + 1), th + Tuck, null);
    }

    // ------------------------------------------------------------------ decoration

    // Snowy tree standing on a platform, with a trunk collider so you can't walk through it
    static void Tree(string model, float x, float z, float baseY, float scale, float yaw)
    {
        var go = SpawnUniform(model, decorGroup, new Vector3(x, baseY, z), scale, yaw);
        if (go == null) return;
        float trunkR = (model.StartsWith("tree-pine") ? 0.16f : 0.2f) * scale;
        float trunkH = (model.StartsWith("tree-pine") ? 0.6f : 0.85f) * scale;
        var col = new GameObject(model + " trunk collider");
        col.transform.SetParent(decorGroup, false);
        col.transform.position = new Vector3(x, baseY + trunkH / 2f, z);
        col.layer = groundLayer;
        col.isStatic = true;
        var cap = col.AddComponent<CapsuleCollider>();
        cap.radius = trunkR;
        cap.height = Mathf.Max(trunkH, trunkR * 2f);
    }

    // Small decoration with no collider (rocks, signs...)
    static void Prop(string model, float x, float z, float baseY, float scale, float yaw)
    {
        SpawnUniform(model, decorGroup, new Vector3(x, baseY, z), scale, yaw);
    }

    // Frozen lake far below the route, snowy shores with trees, and the death plane
    static void FrozenLake(float minX, float maxX, float minZ, float maxZ, float deathY)
    {
        float w = maxX - minX, d = maxZ - minZ;
        float lakeY = deathY - 16f;
        var center = new Vector3((minX + maxX) / 2f, lakeY, (minZ + maxZ) / 2f);
        var lake = Spawn("block-snow-low-large", lakeGroup, center - new Vector3(0, 0.5f, 0), new Vector3(w, 0.5f, d), 0f);
        if (lake != null) SetMaterial(lake, iceMat);

        // a ring of snowy shore with trees
        string[] trees = { "tree-pine-snow", "tree-snow", "tree-pine-snow-small" };
        for (int i = 0; i < 70; i++)
        {
            float t = (float)rng.NextDouble();
            int side = rng.Next(4);
            float px = side < 2 ? Mathf.Lerp(minX, maxX, t) : (side == 2 ? minX + 6 : maxX - 6);
            float pz = side >= 2 ? Mathf.Lerp(minZ, maxZ, t) : (side == 0 ? minZ + 6 : maxZ - 6);
            px += (float)(rng.NextDouble() - 0.5) * 10f;
            pz += (float)(rng.NextDouble() - 0.5) * 10f;
            SpawnUniform(trees[rng.Next(trees.Length)], lakeGroup, new Vector3(px, lakeY, pz),
                         4f + (float)rng.NextDouble() * 4f, rng.Next(4) * 90f);
        }

        var plane = new GameObject("DeathPlane");
        plane.transform.SetParent(gameplayGroup, false);
        plane.transform.position = new Vector3(center.x, deathY, center.z);
        var box = plane.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(w + 60f, 2f, d + 60f);
        plane.AddComponent<DeathPlane>();
    }

    // ------------------------------------------------------------------ gameplay objects

    static void PlayerStart(float x, float z, float top)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefab);
        if (prefab == null) { Debug.LogError("Ice builder: player prefab not found at " + PlayerPrefab); return; }
        var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        player.transform.SetParent(gameplayGroup, true);
        player.transform.SetPositionAndRotation(new Vector3(x, top + 1.1f, z), Quaternion.identity);
    }

    static void Shrine(string prefabPath, float x, float z, float top, float yaw)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null) { Debug.LogError("Ice builder: shrine prefab not found at " + prefabPath); return; }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.SetParent(gameplayGroup, true);
        go.transform.rotation = Quaternion.Euler(0, yaw, 0);
        go.transform.position = new Vector3(x, top, z);
        SitOnGround(go, top);
    }

    // Flag + trigger zone using the team's Checkpoint script
    static void CheckpointAt(float x, float z, float top)
    {
        var cp = new GameObject("Checkpoint");
        cp.transform.SetParent(gameplayGroup, false);
        cp.transform.position = new Vector3(x, top + 1.5f, z);
        var box = cp.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(5f, 3f, 5f);
        cp.AddComponent<Checkpoint>();
        SpawnUniform("flag", decorGroup, new Vector3(x + 2f, top, z + 2f), 2f, 0f);
    }

    // Snow doorway with the team's Portal script inside it
    static void PortalGate(float x, float z, float top, float yaw, string nextScene)
    {
        var gate = new GameObject("Portal Gate");
        gate.transform.SetParent(gameplayGroup, false);
        gate.transform.SetPositionAndRotation(new Vector3(x, top, z), Quaternion.Euler(0, yaw, 0));

        for (int side = -1; side <= 1; side += 2)
        {
            var post = Spawn("block-snow-narrow", gate.transform, Vector3.zero, new Vector3(0.7f, 3.6f, 0.7f), 0f);
            if (post != null)
            {
                post.transform.localPosition += new Vector3(side * 1.45f, 0, 0);
                FitBox(post, "block-snow-narrow");
            }
        }
        var lintel = Spawn("block-snow-long", gate.transform, Vector3.zero, new Vector3(3.9f, 0.6f, 0.9f), 0f);
        if (lintel != null)
        {
            lintel.transform.localPosition += new Vector3(0, 3.6f, 0);
            FitBox(lintel, "block-snow-long");
        }

        var portal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        portal.name = "Portal";
        portal.transform.SetParent(gate.transform, false);
        portal.transform.localPosition = new Vector3(0, 1.8f, 0);
        portal.transform.localScale = new Vector3(2.2f, 3.6f, 0.25f);
        portal.GetComponent<BoxCollider>().isTrigger = true;
        if (portalMat != null) portal.GetComponent<MeshRenderer>().sharedMaterial = portalMat;
        portal.AddComponent<Portal>().nextScene = nextScene;

        var light = new GameObject("Portal Light").AddComponent<Light>();
        light.transform.SetParent(gate.transform, false);
        light.transform.localPosition = new Vector3(0, 1.8f, -1f);
        light.type = LightType.Point;
        light.color = new Color(0.5f, 0.8f, 1f);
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

    // Size of a model at scale 1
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

    // Wraps a model in a holder object that gets moved/scaled instead of the model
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

    // Places a model with its bottom-middle at localBottom, stretched to exactly size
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

    // Places a model at natural proportions, scaled evenly, standing on worldBase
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

    // Collider that matches a placed model exactly
    static void FitBox(GameObject holder, string model)
    {
        Bounds b = ModelBounds(model);
        var box = holder.AddComponent<BoxCollider>();
        box.center = b.center;
        box.size = b.size;
    }

    static void SitOnGround(GameObject go, float top)
    {
        var rs = go.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        go.transform.position += new Vector3(0, top - b.min.y, 0);
    }

    static void SetMaterial(GameObject go, Material mat)
    {
        foreach (var r in go.GetComponentsInChildren<Renderer>())
        {
            var mats = new Material[r.sharedMaterials.Length];
            for (int i = 0; i < mats.Length; i++) mats[i] = mat;
            r.sharedMaterials = mats;
        }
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

    // Loads a material, or makes a URP Lit one if it doesn't exist yet
    static Material MakeMaterial(string path, Color color, float smoothness, float glow)
    {
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        EnsureFolder(MaterialFolder);
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        var m = new Material(sh);
        m.SetColor("_BaseColor", color);
        m.SetColor("_Color", color);
        m.SetFloat("_Smoothness", smoothness);
        m.SetFloat("_Glossiness", smoothness);
        if (glow > 0f)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * glow);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        AssetDatabase.CreateAsset(m, path);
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
