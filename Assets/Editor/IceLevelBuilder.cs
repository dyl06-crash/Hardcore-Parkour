#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Builds the Icy Kingdom levels (Ice_1, Ice_2, Ice_3) out of the Kenney snow models.
// Menu: Tools > Hardcore Parkour > Build Ice Levels. Running it again rebuilds the scenes from scratch,
// so change the level designs in IceLevelLayouts.cs, not by hand in the scenes.
//
// How the levels are put together:
//   - Every platform is a snowy cliff ("mesa") that rises out of a frozen lake, so nothing floats in the air.
//   - Bridges and ramps join the platforms of the same route, so each route reads as one structure.
//   - Gaps between cliffs are crevasses. Falling into the lake hits the death plane and respawns you
//     at the last checkpoint.
//   - Each level forks into a SAFE route (long, small jumps), a MAIN route, and a FAST route
//     (short, big jumps). Signs at each fork say which way is which.
public static partial class IceLevelBuilder
{
    const string ModelFolder = "Assets/Textures/Models/FBX format/";
    const string SceneFolder = "Assets/Scenes/Ice";
    const string MaterialFolder = "Assets/Textures/Materials";
    const string PlayerPrefab = "Assets/Player/PlayerCharControl.prefab";
    const string SprintShrinePrefab = "Assets/Prefabs/Sprint Shrine.prefab";
    const string DoubleJumpShrinePrefab = "Assets/Prefabs/Double Jump Shrine.prefab";   // end of Ice_3: the ability for the Forest
    const string CheckpointPrefab = "Assets/Prefabs/Checkpoint.prefab";
    const string IceTexture = "Assets/Textures/Floor01.PNG";      // blue cracked ice: ice sheets, thin ice, the frozen lake
    const string PortalTexture = "Assets/Textures/Floor06.png";   // white cracks: the glowing portal panel

    // The death plane sits at DeathY. The frozen lake is just under it, and every cliff reaches down to the lake.
    const float DeathY = -6f;
    const float LakeTop = DeathY - 2f;

    // Kenney blocks have a rounded snow edge on every side, so blocks placed edge to edge leave a
    // groove at each seam. Overlapping neighbours tucks each inner edge under the next block's flat top.
    const float Overlap = 0.3f;    // how much neighbouring tiles overlap (metres)
    const float MaxTile = 3f;      // biggest tile on walking surfaces, keeps the rounded edge small
    const float BodyTile = 6f;     // biggest tile for cliff bodies (seen from further away, so fewer, bigger pieces)
    const float Tuck = 0.35f;      // how far lower layers reach up into the layer above (hides their snow cap)

    // Sign colours, so each route has its own colour everywhere it's labelled
    static readonly Color SafeColor = new Color(0.45f, 0.8f, 1f);    // blue = safe and slow
    static readonly Color MainColor = new Color(1f, 0.92f, 0.5f);    // yellow = in between
    static readonly Color FastColor = new Color(1f, 0.45f, 0.35f);   // red = risky and fast

    // Which route a piece belongs to. Each one gets its own folder in the Hierarchy.
    enum G { Shared, Easy, Main, Hard }

    static int groundLayer;
    static Transform root, sharedGroup, easyGroup, mainGroup, hardGroup, wallGroup, decorGroup, lakeGroup, gameplayGroup;
    static float minX, maxX, minZ, maxZ;   // area the level covers, used to size the lake
    static readonly Dictionary<string, GameObject> models = new Dictionary<string, GameObject>();
    static readonly Dictionary<string, Bounds> modelBounds = new Dictionary<string, Bounds>();
    static readonly List<string> missing = new List<string>();
    static Material iceMat, portalMat;
    static System.Random rng;
    static string music;   // music track for the level being built (null = the Ice world's track)
    static AbilityType[] loadout = { AbilityType.Sprint };   // what the levels being built hand out (LevelLoadout); null = none

    [MenuItem("Tools/Hardcore Parkour/Build Ice Levels")]
    public static void BuildAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!Prepare()) return;
        EnsureFolder(SceneFolder);

        loadout = new[] { AbilityType.Sprint };   // Ice world: Sprint (found at the end of the Practice level)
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

    // Checks the Ground layer, clears the model cache and makes the shared materials. False = can't build.
    static bool Prepare()
    {
        groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer != 8)
        {
            Debug.LogError("Ice builder: layer 8 must be named \"Ground\" (PlayerMovement's ground check uses it).");
            return false;
        }

        models.Clear(); modelBounds.Clear(); missing.Clear();
        iceMat = MakeMaterial(MaterialFolder + "/IceSurface.mat", new Color(0.92f, 0.97f, 1f), 0.85f, 0f, null);   // flat colour, no texture
        portalMat = MakeMaterial(MaterialFolder + "/IcePortal.mat", new Color(0.45f, 0.8f, 1f), 0.5f, 2.4f, null);   // solid glow
        return true;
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
        RenderSettings.fogStartDistance = 60f;
        RenderSettings.fogEndDistance = 260f;

        root = new GameObject(title).transform;
        sharedGroup = Group("Shared Path");
        easyGroup = Group("Safe Route (easy, slow)");
        mainGroup = Group("Main Route");
        hardGroup = Group("Fast Route (hard, quick)");
        wallGroup = Group("Snowbanks");
        decorGroup = Group("Decoration");
        lakeGroup = Group("Frozen Lake");
        gameplayGroup = Group("Gameplay");

        minX = minZ = float.MaxValue;
        maxX = maxZ = float.MinValue;
    }

    static string EndScene(string sceneName, string folder = SceneFolder)
    {
        FrozenLake();
        if (loadout != null) Loadout(loadout);   // null = no LevelLoadout (Practice): you play with what you've unlocked
        LevelPolish.Apply(LevelPolish.World.Ice, root, LakeTop, music);   // post-processing, snow, backdrop, props, music, footsteps
        string path = folder + "/" + sceneName + ".unity";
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
            case G.Main: return mainGroup;
            case G.Hard: return hardGroup;
            default: return sharedGroup;
        }
    }

    // Remembers how far the level reaches, so the lake can be made big enough
    static void Grow(float x, float z, float w, float d)
    {
        minX = Mathf.Min(minX, x - w / 2f); maxX = Mathf.Max(maxX, x + w / 2f);
        minZ = Mathf.Min(minZ, z - d / 2f); maxZ = Mathf.Max(maxZ, z + d / 2f);
    }

    // ------------------------------------------------------------------ walkable pieces
    // Every piece's pivot is the middle of its walking surface, so "top" is where your feet go.
    // x / z are the centre of the piece, w is its width (along x), d is its depth (along z).

    // Snowy cliff with a flat top, rising straight out of the frozen lake. The main building block.
    static void Mesa(string name, float x, float z, float w, float d, float top, G g)
    {
        var p = Piece(name, x, z, top, GroupFor(g));
        float h = top - LakeTop + 0.5f;                 // reaches just under the lake surface
        AddBox(p.gameObject, w, h, d);                  // solid all the way down: a short jump hits the cliff face
        Seamless(p, "block-snow-large", w, d, -1f, 1f, MaxTile, null);
        StraightBody(p, "block-snow-large-tall", w - 0.15f, d - 0.15f, -1f, h - 1f, 6f, BodyTile, null);
        Grow(x, z, w, d);
    }

    // Mesa covered in ice (slippery to stand on)
    static void IceMesa(string name, float x, float z, float w, float d, float top, G g)
    {
        Mesa(name, x, z, w, d, top, g);
        IcePatch(name + " Ice", x, z, w, d, top, g);
    }

    // A sheet of ice laid on top of a mesa. IceSurface makes the player slide while standing on it.
    static void IcePatch(string name, float x, float z, float w, float d, float top, G g)
    {
        const float rise = 0.05f;                      // ice sits 5 cm above the snow so the player's ground check hits it first
        var p = Piece(name, x, z, top + rise, GroupFor(g));
        AddBox(p.gameObject, w, 0.3f, d);
        IceTiles(p, w, d, -0.3f, 0.3f, MaxTile, true);
        p.gameObject.AddComponent<IceSurface>();
    }

    // Snowbank wall (a rail beside ice, or the sides of a gorge). Its top is the top of the wall.
    // Walls are NOT on the Ground layer: they block you, and you can stand on one, but you can't jump off it,
    // so wall tops can't be used as shortcuts. Still keep barriers 2 m+ above anything you can jump from.
    static void Wall(string name, float x, float z, float w, float d, float top)
    {
        var p = Piece(name, x, z, top, wallGroup);
        p.gameObject.layer = 0;
        float h = top - LakeTop + 0.5f;
        AddBox(p.gameObject, w, h, d);
        Seamless(p, "block-snow-large", w, d, -1f, 1f, MaxTile, null);
        StraightBody(p, "block-snow-large-tall", w - 0.15f, d - 0.15f, -1f, h - 1f, 6f, BodyTile, null);
        Grow(x, z, w, d);
    }

    // Thin snow ledge (0.5 m) stuck to the side of a cliff, used for climbing
    static void Ledge(string name, float x, float z, float w, float d, float top, G g)
    {
        var p = Piece(name, x, z, top, GroupFor(g));
        AddBox(p.gameObject, w, 0.5f, d);
        Seamless(p, "block-snow-low-large", w, d, -0.5f, 0.5f, MaxTile, null);
    }

    // Hexagon snow pillar rising from the lake. diam = width across its flat sides (corner to corner is 1.15 x diam).
    // Used for the fast routes' stepping stones.
    static void Pillar(string name, float x, float z, float diam, float top, G g)
    {
        var p = Piece(name, x, z, top, GroupFor(g));
        float h = top - LakeTop + 0.5f;
        Bounds b = ModelBounds("block-snow-hexagon");
        HexCollider(p, b, diam, h);                     // shaped like the hexagon you see
        float s = b.size.x > 0 ? diam / Mathf.Min(b.size.x, b.size.z) : 1f;
        Spawn("block-snow-hexagon", p, new Vector3(0, -1f, 0), new Vector3(b.size.x * s, 1f, b.size.z * s), 0f);

        // body: stacked hexagons, each one tucked into the one above so no snow rings show
        float body = h - 1f;
        int ny = Mathf.Max(1, Mathf.CeilToInt(body / 4f));
        float th = body / ny;
        for (int i = 0; i < ny; i++)
            Spawn("block-snow-hexagon", p, new Vector3(0, -1f - th * (i + 1), 0),
                  new Vector3(b.size.x * s * 0.9f, th + Tuck, b.size.z * s * 0.9f), 0f);
        Grow(x, z, diam, diam);
    }

    // Thin ice: cracks a moment after you touch it and comes back a few seconds later.
    // Put it across a crevasse as a bridge you have to sprint over, or set icicle = true to stand it
    // on a thin ice spike coming up from the lake (the spike is only for looks and has no collider).
    static void ThinIce(string name, float x, float z, float w, float d, float top, bool icicle, G g)
    {
        var p = Piece(name, x, z, top, GroupFor(g));
        p.gameObject.isStatic = false;
        AddBox(p.gameObject, w, 0.5f, d);
        var visual = new GameObject("Visual").transform;
        visual.SetParent(p, false);
        IceTiles(visual, w, d, -0.5f, 0.5f, MaxTile, false);
        var dp = p.gameObject.AddComponent<DisappearingPlatform>();
        dp.mode = DisappearingPlatform.Mode.OnTouch;
        dp.warnTime = 0.45f;
        dp.goneTime = 2.5f;
        dp.warnColor = new Color(0.55f, 0.75f, 1f);

        if (icicle)
        {
            // separate object, so it stays when the ice breaks
            var spike = new GameObject(name + " Spike").transform;
            spike.SetParent(GroupFor(g), false);
            spike.position = new Vector3(x, top - 0.6f, z);
            StraightBody(spike, "block-snow-narrow", 0.7f, 0.7f, 0f, top - 0.6f - LakeTop + 0.5f, 4f, MaxTile, null);
        }
        Grow(x, z, w, d);
    }

    // Thin ice that blinks in and out on a timer: visible for `visible` s, gone for `hidden` s. It runs on the level
    // clock, so it's at the same point at the same time on every run and the timing can be learned. offset shifts
    // its cycle (a row of them with rising offsets makes a wave). Shakes for 0.45 s before it goes.
    static void BlinkIce(string name, float x, float z, float w, float d, float top, float visible, float hidden, float offset, G g)
    {
        var p = Piece(name, x, z, top, GroupFor(g));
        p.gameObject.isStatic = false;
        AddBox(p.gameObject, w, 0.5f, d);
        var visual = new GameObject("Visual").transform;
        visual.SetParent(p, false);
        IceTiles(visual, w, d, -0.5f, 0.5f, MaxTile, false);
        var dp = p.gameObject.AddComponent<DisappearingPlatform>();
        dp.mode = DisappearingPlatform.Mode.Timed;
        dp.visibleTime = visible;
        dp.hiddenTime = hidden;
        dp.timeOffset = offset;
        dp.warnTime = 0.45f;
        dp.warnColor = new Color(0.55f, 0.75f, 1f);
        Grow(x, z, w, d);
    }

    // Flat walkway between two points, with rope railings and support posts down to the lake.
    // The two points must line up along x or along z. Used to join the platforms of the safe routes.
    static void Bridge(string name, float x1, float z1, float x2, float z2, float top, float width, G g)
    {
        bool alongZ = Mathf.Abs(x1 - x2) < 0.01f;
        float length = alongZ ? Mathf.Abs(z2 - z1) : Mathf.Abs(x2 - x1);
        float w = alongZ ? width : length;
        float d = alongZ ? length : width;
        var p = Piece(name, (x1 + x2) / 2f, (z1 + z2) / 2f, top, GroupFor(g));
        AddBox(p.gameObject, w, 0.6f, d);

        // The deck reaches 0.3 m into the platform at each end so there's no seam,
        // and sits 2 cm lower so the two snow surfaces don't flicker where they overlap.
        float vw = alongZ ? w : w + 0.6f;
        float vd = alongZ ? d + 0.6f : d;
        Seamless(p, "block-snow-low-large", vw, vd, -0.62f, 0.6f, MaxTile, null);

        // rope railings along both sides
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 offset = alongZ ? new Vector3(side * (width / 2f - 0.15f), 0, 0)
                                    : new Vector3(0, 0, side * (width / 2f - 0.15f));
            Railing(p, offset, length, alongZ);
        }

        // support posts every ~8 m
        int posts = Mathf.Max(1, Mathf.RoundToInt(length / 8f));
        for (int i = 0; i < posts; i++)
        {
            float t = (i + 0.5f) / posts;
            Post(GroupFor(g), Mathf.Lerp(x1, x2, t), Mathf.Lerp(z1, z2, t), top - 0.6f, 1f);
        }
        Grow((x1 + x2) / 2f, (z1 + z2) / 2f, w, d);
    }

    // Sloped walkway from point 1 to point 2 (lined up along x or z), going from height top1 to top2.
    // icy = slippery ice slide. walls = snowbanks along both sides so you can't slide off.
    static void Ramp(string name, float x1, float z1, float top1, float x2, float z2, float top2,
                     float width, bool icy, bool walls, G g)
    {
        Vector3 a = new Vector3(x1, top1, z1), b = new Vector3(x2, top2, z2);
        float slopeLength = Vector3.Distance(a, b);
        var p = Piece(name, (x1 + x2) / 2f, (z1 + z2) / 2f, (top1 + top2) / 2f, GroupFor(g));
        p.rotation = Quaternion.LookRotation(b - a);    // tilt it so its forward runs up (or down) the slope
        AddBox(p.gameObject, width, 0.6f, slopeLength);
        if (icy)
        {
            IceTiles(p, width, slopeLength + 0.6f, -0.62f, 0.6f, MaxTile, true);
            p.gameObject.AddComponent<IceSurface>();
        }
        else
            Seamless(p, "block-snow-low-large", width, slopeLength + 0.6f, -0.62f, 0.6f, MaxTile, null);

        if (walls)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                var wall = new GameObject(name + (side < 0 ? " Wall L" : " Wall R")).transform;
                wall.SetParent(p, false);
                wall.localPosition = new Vector3(side * (width / 2f + 0.5f), 1.2f, 0);
                wall.gameObject.layer = 0;   // blocks you, but you can't jump off it (not Ground)
                wall.gameObject.isStatic = true;
                AddBox(wall.gameObject, 1f, 1.8f, slopeLength);
                Seamless(wall, "block-snow-large", 1f, slopeLength + 0.6f, -1.8f, 1.8f, MaxTile, null);
            }
        }

        // support posts every ~8 m, standing straight up under the slope
        int posts = Mathf.Max(1, Mathf.RoundToInt(Vector2.Distance(new Vector2(x1, z1), new Vector2(x2, z2)) / 8f));
        for (int i = 0; i < posts; i++)
        {
            float t = (i + 0.5f) / posts;
            Vector3 at = Vector3.Lerp(a, b, t);
            Post(GroupFor(g), at.x, at.z, at.y - 0.6f, 1.2f);
        }
        Grow((x1 + x2) / 2f, (z1 + z2) / 2f, Mathf.Abs(x2 - x1) + width, Mathf.Abs(z2 - z1) + width);
    }

    // Rope fence along one side of a bridge. It has a collider so you can't walk off the side.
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

    // Snow column from topY down into the lake, holding up a bridge or ramp (looks only, no collider)
    static void Post(Transform parent, float x, float z, float topY, float width)
    {
        var post = new GameObject("Support").transform;
        post.SetParent(parent, false);
        post.position = new Vector3(x, topY, z);
        post.gameObject.isStatic = true;
        StraightBody(post, "block-snow-large-tall", width, width, 0f, topY - LakeTop + 0.5f, 4f, MaxTile, null);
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

    // Collider shaped like the hexagon model you see (a plain square box would stick out past its flat sides and
    // miss its corners): three boxes, each joining two opposite flat sides, turned 60 degrees apart.
    // flatToFlat = width across the flat sides; h = how far down it goes from the top.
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

    // ------------------------------------------------------------------ seamless tiling

    // Covers a w x d area with overlapping tiles so the surface reads as one piece.
    // bottom = local y of the tiles' bottom, height = tile height, maxTile = biggest tile allowed.
    // mat = optional material override (e.g. ice).
    static void Seamless(Transform p, string model, float w, float d, float bottom, float height, float maxTile, Material mat)
    {
        TileAxis(w, maxTile, out int nx, out float tw, out float px);
        TileAxis(d, maxTile, out int nz, out float td, out float pz);
        for (int ix = 0; ix < nx; ix++)
            for (int iz = 0; iz < nz; iz++)
            {
                float cx = -w / 2f + tw / 2f + px * ix;
                float cz = -d / 2f + td / 2f + pz * iz;
                var tile = Spawn(model, p, new Vector3(cx, bottom, cz), new Vector3(tw, height, td), 0f);
                if (tile != null && mat != null) SetMaterial(tile, mat);
            }
    }

    // Splits a length into equal tiles no bigger than maxTile that overlap by at least Overlap
    static void TileAxis(float length, float maxTile, out int n, out float size, out float pitch)
    {
        if (length <= maxTile) { n = 1; size = length; pitch = 0f; return; }
        size = maxTile;
        n = Mathf.CeilToInt((length - size) / (size - Overlap) - 0.001f) + 1;
        pitch = (length - size) / (n - 1);
    }

    // Straight body going `depth` metres down from local height y, built in layers no taller than
    // layerHeight, each tucked into the layer above so the seams don't show
    static void StraightBody(Transform p, string model, float w, float d, float y, float depth,
                             float layerHeight, float maxTile, Material mat)
    {
        if (depth <= 0.05f) return;
        int ny = Mathf.Max(1, Mathf.CeilToInt(depth / layerHeight));
        float th = depth / ny;
        for (int i = 0; i < ny; i++)
            Seamless(p, model, w, d, y - th * (i + 1), th + Tuck, maxTile, mat);
    }

    // Flat sheet of ice made of textured tiles (Floor01) that butt edge to edge. They don't overlap like the
    // Kenney tiles do, because overlapping textured faces flicker. Each tile shows the texture once, so the
    // cracks are about the same size everywhere. The tiles have no colliders: the piece's own box does that.
    static void IceTiles(Transform parent, float w, float d, float bottom, float height, float tile, bool isStatic)
    {
        int nx = Mathf.Max(1, Mathf.RoundToInt(w / tile));
        int nz = Mathf.Max(1, Mathf.RoundToInt(d / tile));
        float tw = w / nx, td = d / nz;
        for (int ix = 0; ix < nx; ix++)
            for (int iz = 0; iz < nz; iz++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = "Ice Tile";
                Object.DestroyImmediate(go.GetComponent<BoxCollider>());
                go.transform.SetParent(parent, false);
                go.transform.localPosition = new Vector3(-w / 2f + tw * (ix + 0.5f), bottom + height / 2f, -d / 2f + td * (iz + 0.5f));
                go.transform.localScale = new Vector3(tw, height, td);
                go.GetComponent<MeshRenderer>().sharedMaterial = iceMat;
                go.layer = groundLayer;
                go.isStatic = isStatic;
            }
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
        col.layer = 0;   // blocks you, but you can't jump off a tree (not Ground)
        col.isStatic = true;
        var cap = col.AddComponent<CapsuleCollider>();
        cap.radius = trunkR;
        cap.height = Mathf.Max(trunkH, trunkR * 2f);
    }

    // Small decoration with no collider (rocks, stones...)
    static void Prop(string model, float x, float z, float baseY, float scale, float yaw)
    {
        SpawnUniform(model, decorGroup, new Vector3(x, baseY, z), scale, yaw);
    }

    // Signpost with big coloured text, readable by a player looking toward +z (yaw turns it).
    // Used at every fork so players can see which route is which.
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
        tmp.enableAutoSizing = true;          // shrink the text to fit the board
        tmp.fontSizeMin = 1f;
        tmp.fontSizeMax = 10f;
        tmp.rectTransform.sizeDelta = new Vector2(2f, 1.1f);
    }

    // Frozen lake under the whole level, a ring of snowy trees around its shore, and the death plane
    static void FrozenLake()
    {
        const float pad = 45f;   // lake reaches this far past the outermost platform
        float x0 = minX - pad, x1 = maxX + pad, z0 = minZ - pad, z1 = maxZ + pad;
        float w = x1 - x0, d = z1 - z0;
        var center = new Vector3((x0 + x1) / 2f, LakeTop, (z0 + z1) / 2f);
        var lake = new GameObject("Lake Ice").transform;
        lake.SetParent(lakeGroup, false);
        lake.position = center;
        IceTiles(lake, w, d, -0.5f, 0.5f, 16f, true);

        // a ring of snowy shore with trees, well away from the routes
        string[] trees = { "tree-pine-snow", "tree-snow", "tree-pine-snow-small" };
        for (int i = 0; i < 70; i++)
        {
            float t = (float)rng.NextDouble();
            int side = rng.Next(4);
            float px = side < 2 ? Mathf.Lerp(x0, x1, t) : (side == 2 ? x0 + 6 : x1 - 6);
            float pz = side >= 2 ? Mathf.Lerp(z0, z1, t) : (side == 0 ? z0 + 6 : z1 - 6);
            px += (float)(rng.NextDouble() - 0.5) * 10f;
            pz += (float)(rng.NextDouble() - 0.5) * 10f;
            SpawnUniform(trees[rng.Next(trees.Length)], lakeGroup, new Vector3(px, LakeTop, pz),
                         4f + (float)rng.NextDouble() * 4f, rng.Next(4) * 90f);
        }

        // falling into a crevasse ends here: the team's DeathPlane respawns you at the last checkpoint
        var plane = new GameObject("DeathPlane");
        plane.transform.SetParent(gameplayGroup, false);
        plane.transform.position = new Vector3(center.x, DeathY, center.z);
        var box = plane.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(w + 60f, 2f, d + 60f);
        plane.AddComponent<DeathPlane>();
    }

    // ------------------------------------------------------------------ gameplay objects

    // yaw = the way the player faces at the start (0 = +z, 90 = +x)
    static void PlayerStart(float x, float z, float top, float yaw = 0f)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefab);
        if (prefab == null) { Debug.LogError("Ice builder: player prefab not found at " + PlayerPrefab); return; }
        var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        player.transform.SetParent(gameplayGroup, true);
        player.transform.SetPositionAndRotation(new Vector3(x, top + 1.1f, z), Quaternion.Euler(0, yaw, 0));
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

    // The team's Checkpoint prefab (flag turns green when you reach it). Its trigger is stretched to
    // cover the whole w x d platform, so every route that arrives there sets the checkpoint.
    // yaw = the way you face when you respawn here (point it at the next jump). The respawn spot is next to the
    // flag pole in the middle of the platform (the prefab's own spot is 1.5 m forward, right on a 3 m pillar's edge).
    static void CheckpointAt(float x, float z, float top, float w, float d, float yaw = 0f)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CheckpointPrefab);
        if (prefab == null) { Debug.LogError("Ice builder: checkpoint prefab not found at " + CheckpointPrefab); return; }
        var cp = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        cp.transform.SetParent(gameplayGroup, true);
        cp.transform.SetPositionAndRotation(new Vector3(x, top, z), Quaternion.identity);   // respawn faces +z (forward)

        foreach (var box in cp.GetComponents<BoxCollider>())
        {
            if (!box.isTrigger) continue;
            box.center = new Vector3(0, 1.5f, 0);
            box.size = new Vector3(w - 1f, 3f, d - 1f);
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

    // Invisible box that respawns you at your last checkpoint, like the death plane. Its top is at top.
    // Put one just under a pit or crevasse so falling in counts as a miss straight away.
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

    // The abilities this level hands out (the player gets exactly these, whatever was unlocked elsewhere)
    static void Loadout(AbilityType[] abilities)
    {
        var go = new GameObject("Level Loadout");
        go.transform.SetParent(gameplayGroup, false);
        go.AddComponent<LevelLoadout>().abilities = abilities;
    }

    // Empty marker where a Double Jump Shrine could go. Nothing is placed yet: the team still needs to
    // decide whether Double Jump is found here (design doc) or at the start of the Forest (current game).
    static void DoubleJumpSpot(float x, float z, float top)
    {
        var spot = new GameObject("Double Jump Shrine Spot (empty - team to decide)");
        spot.transform.SetParent(gameplayGroup, false);
        spot.transform.position = new Vector3(x, top, z);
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
                SetLayer(post, 0);   // not Ground: can't be used as a jump-off point
            }
        }
        var lintel = Spawn("block-snow-long", gate.transform, Vector3.zero, new Vector3(3.9f, 0.6f, 0.9f), 0f);
        if (lintel != null)
        {
            lintel.transform.localPosition += new Vector3(0, 3.6f, 0);
            FitBox(lintel, "block-snow-long");
            SetLayer(lintel, 0);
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

    // Loads a material (or makes a URP Lit one if it doesn't exist yet) and applies these settings to it.
    // texturePath = optional texture from the Assets folder; with glow it also becomes the glow map.
    static Material MakeMaterial(string path, Color color, float smoothness, float glow, string texturePath = null)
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

        Texture2D tex = null;
        if (texturePath != null)
        {
            tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (tex == null) Debug.LogWarning("Ice builder: texture not found at " + texturePath);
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
