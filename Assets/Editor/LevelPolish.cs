// Reese Sprenger
// 12/3/2026
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The finishing pass every level builder (Ice, Forest, Cliffs) runs just before it saves a scene.
/// It only adds looks and sound, never anything you can stand on, so it can't change how a level plays.
///
///   - Post-processing: a global Volume with a colour grade per world (tonemapping, bloom, colour, vignette)
///     and post-processing + anti-aliasing turned on for the player's camera.
///   - Weather that follows the player: snow (Ice), pollen, drifting leaves and fireflies (Forest), dust (Cliffs).
///   - A backdrop all round the level: snowy peaks, green hills under blue mountains, or desert mesas, standing on
///     a ground plane that reaches the horizon, with the fog pushed back so they fade into the distance.
///   - The gaps under the level filled with a dense sea of treetops, so you hardly see the ground below: a forest
///     canopy (Forest), snowy pines (Ice), or pines among sandstone spires and boulders (Cliffs). All of it stays
///     under the death plane.
///   - Small Kenney props (grass, flowers, mushrooms, rocks) scattered along the edges of the bigger platforms.
///     They have no colliders, so you walk through them.
///   - Music for each world (from the NotJam music pack in Assets/Audio, on the Music volume slider) and
///     Footsteps (snow / grass / stone / wood, from the Kenney Impact Sounds, on the Effects slider).
///
/// The looks are saved as assets in Assets/Settings/Polish (one Volume profile per world, plus a few materials).
/// They are only made when missing, so you can tweak them in the Inspector and rebuilding keeps your changes.
/// Delete one to get the default back.
/// </summary>
public static class LevelPolish
{
    public enum World { Ice, Forest, Cliffs }

    const string Folder = "Assets/Settings/Polish";
    const string ModelFolder = "Assets/Textures/Models/FBX format/";
    const string SoundFolder = "Assets/Audio/Kenney Impact Sounds/";
    const string MusicFolder = "Assets/Audio/NotJamMusicPack/Loopable/";

    // One music track per world (swap the file names to change them)
    const string IceMusic = "KleptoLindaMountainA_Loopable.wav";
    const string ForestMusic = "KleptoLindaMountainB_Loopable.wav";
    const string CliffsMusic = "DescendGameplay_Loopable.wav";

    static readonly Dictionary<string, GameObject> models = new Dictionary<string, GameObject>();
    static System.Random rng;

    /// <summary>Call at the end of building a level, before saving the scene.
    /// levelRoot = the level's root object, groundY = height of the floor far below the level.</summary>
    /// music = a track in the NotJam Loopable folder to use instead of the world's usual one (null = the world's).
    public static void Apply(World world, Transform levelRoot, float groundY, string music = null)
    {
        EnsureFolder(Folder);
        rng = new System.Random(levelRoot.name.GetHashCode());

        var polish = new GameObject("Polish (looks and sound)").transform;
        polish.SetParent(levelRoot, false);

        Bounds level = LevelBounds(levelRoot);
        PostProcessing(world, polish);
        Backdrop(world, polish, level, groundY);
        FillBelow(world, levelRoot, polish, level, groundY);
        Scatter(world, levelRoot, polish);
        Weather(world);
        Audio(world, polish, music);
        EventSounds(world);
    }

    // ------------------------------------------------------------------ post-processing

    static void PostProcessing(World world, Transform parent)
    {
        var volume = new GameObject("Post Processing").AddComponent<Volume>();
        volume.transform.SetParent(parent, false);
        volume.isGlobal = true;
        volume.priority = 10f;
        volume.sharedProfile = Profile(world);

        // turn post-processing and anti-aliasing on for the player's camera (an override on the prefab instance)
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var cam = player != null ? player.GetComponentInChildren<Camera>(true) : null;
        if (cam != null)
        {
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
            PrefabUtility.RecordPrefabInstancePropertyModifications(data);
        }
    }

    static VolumeProfile Profile(World world)
    {
        string path = Folder + "/" + world + "Look.asset";
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (profile != null) return profile;

        profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, path);

        // per world: exposure, contrast, saturation, white balance (cool -, warm +), bloom, vignette, colour tint
        float exposure = 0.1f, contrast = 12f, saturation = 12f, temperature = 0f, bloom = 0.55f, vignette = 0.25f;
        Color tint = Color.white;
        switch (world)
        {
            case World.Ice: exposure = 0.15f; contrast = 10f; saturation = 4f; temperature = -12f; bloom = 0.6f; tint = new Color(0.96f, 0.98f, 1f); break;
            case World.Forest: exposure = 0.1f; contrast = 14f; saturation = 18f; temperature = 5f; bloom = 0.5f; tint = new Color(1f, 1f, 0.96f); break;
            case World.Cliffs: exposure = 0.08f; contrast = 15f; saturation = 10f; temperature = 14f; bloom = 0.6f; vignette = 0.28f; tint = new Color(1f, 0.97f, 0.93f); break;
        }

        var tone = profile.Add<Tonemapping>(true);
        tone.mode.Override(TonemappingMode.Neutral);

        var b = profile.Add<Bloom>(true);
        b.intensity.Override(bloom);
        b.threshold.Override(0.95f);
        b.scatter.Override(0.65f);

        var color = profile.Add<ColorAdjustments>(true);
        color.postExposure.Override(exposure);
        color.contrast.Override(contrast);
        color.saturation.Override(saturation);
        color.colorFilter.Override(tint);

        var wb = profile.Add<WhiteBalance>(true);
        wb.temperature.Override(temperature);

        var v = profile.Add<Vignette>(true);
        v.intensity.Override(vignette);
        v.smoothness.Override(0.45f);

        foreach (var c in profile.components) AssetDatabase.AddObjectToAsset(c, profile);
        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
        return profile;
    }

    // ------------------------------------------------------------------ backdrop

    static void Backdrop(World world, Transform parent, Bounds level, float groundY)
    {
        var group = new GameObject("Backdrop").transform;
        group.SetParent(parent, false);
        group.gameObject.isStatic = true;

        Vector3 c = level.center;
        float r0 = Mathf.Max(level.extents.x, level.extents.z) + 110f;   // first ring, well past the level

        // ground all the way to the horizon (no collider; the death plane is far above it)
        Color groundColor = world == World.Ice ? new Color(0.86f, 0.9f, 0.96f)
                          : world == World.Forest ? new Color(0.25f, 0.38f, 0.22f)
                          : new Color(0.8f, 0.63f, 0.45f);
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Horizon Ground";
        Object.DestroyImmediate(ground.GetComponent<Collider>());
        ground.transform.SetParent(group, false);
        ground.transform.position = new Vector3(c.x, groundY - 0.6f, c.z);
        float span = (r0 + 320f) * 2f / 10f;   // a Plane is 10 m across
        ground.transform.localScale = new Vector3(span, 1f, span);
        ground.GetComponent<MeshRenderer>().sharedMaterial = Mat(world + "Ground", groundColor, 0.05f);
        ground.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        ground.isStatic = true;

        switch (world)
        {
            case World.Ice:
                Ring(group, c, groundY, r0, 24, 55f, 110f, (p, s) => Peak(p, s, 1.15f, Mat("IcePeaks", new Color(0.92f, 0.95f, 1f), 0.25f)));
                Ring(group, c, groundY, r0 + 110f, 20, 90f, 160f, (p, s) => Peak(p, s, 1.3f, Mat("IceFarPeaks", new Color(0.7f, 0.78f, 0.9f), 0.1f)));
                break;
            case World.Forest:
                Ring(group, c, groundY, r0, 26, 40f, 85f, (p, s) => Hill(p, s, Mat("ForestHills", new Color(0.24f, 0.42f, 0.24f), 0.05f)));
                Ring(group, c, groundY, r0 + 120f, 20, 90f, 150f, (p, s) => Peak(p, s, 1.2f, Mat("ForestFarPeaks", new Color(0.5f, 0.6f, 0.72f), 0.05f)));
                break;
            default:
                var rock = Mat("CliffsMesas", new Color(0.8f, 0.58f, 0.42f), 0.05f);
                Ring(group, c, groundY, r0, 22, 30f, 70f, (p, s) => Mesa(p, s, rock));
                Ring(group, c, groundY, r0 + 120f, 18, 80f, 140f, (p, s) => Peak(p, s, 0.9f, Mat("CliffsFarPeaks", new Color(0.72f, 0.56f, 0.5f), 0.05f)));
                break;
        }

        // push the fog back so the backdrop fades into it instead of vanishing
        RenderSettings.fogStartDistance = 60f;
        RenderSettings.fogEndDistance = r0 + 260f;
    }

    delegate GameObject Shape(Vector3 basePoint, float size);

    /// count shapes round a ring of radius r (with some spread), each between minSize and maxSize
    static void Ring(Transform parent, Vector3 c, float groundY, float r, int count, float minSize, float maxSize, Shape make)
    {
        for (int i = 0; i < count; i++)
        {
            float a = (i + (float)rng.NextDouble() * 0.6f) / count * Mathf.PI * 2f;
            float dist = r + (float)rng.NextDouble() * 70f;
            float size = Mathf.Lerp(minSize, maxSize, (float)rng.NextDouble());
            var go = make(new Vector3(c.x + Mathf.Cos(a) * dist, groundY, c.z + Mathf.Sin(a) * dist), size);
            go.transform.SetParent(parent, true);
        }
    }

    /// Low-poly mountain: a cube standing on one corner, mostly buried, so its top corner is the peak.
    static GameObject Peak(Vector3 basePoint, float size, float steep, Material mat)
    {
        var holder = new GameObject("Peak");
        holder.transform.position = basePoint;
        holder.transform.localScale = new Vector3(1f, steep, 1f);
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.DestroyImmediate(cube.GetComponent<Collider>());
        cube.transform.SetParent(holder.transform, false);
        cube.transform.localRotation = Quaternion.AngleAxis((float)rng.NextDouble() * 120f, Vector3.up)
                                     * Quaternion.FromToRotation(new Vector3(1f, 1f, 1f), Vector3.up);
        cube.transform.localScale = Vector3.one * size;
        cube.transform.localPosition = new Vector3(0, size * 0.15f, 0);   // peak ends up about 1 x size above the ground
        Finish(cube, mat);
        holder.isStatic = true;
        return holder;
    }

    /// Rounded green hill: a flattened sphere, half buried.
    static GameObject Hill(Vector3 basePoint, float size, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Hill";
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.position = basePoint;
        go.transform.localScale = new Vector3(size * 1.6f, size * 0.7f, size * 1.3f);
        go.transform.rotation = Quaternion.AngleAxis((float)rng.NextDouble() * 180f, Vector3.up);
        Finish(go, mat);
        return go;
    }

    /// Flat-topped desert mesa with a smaller cap on top.
    static GameObject Mesa(Vector3 basePoint, float size, Material mat)
    {
        var holder = new GameObject("Mesa");
        holder.transform.position = basePoint;
        holder.transform.rotation = Quaternion.AngleAxis((float)rng.NextDouble() * 90f, Vector3.up);
        float h = size * (0.6f + (float)rng.NextDouble() * 0.7f);
        Block(holder.transform, new Vector3(0, h / 2f, 0), new Vector3(size * 1.3f, h, size), mat);
        Block(holder.transform, new Vector3(size * 0.1f, h + size * 0.08f, 0), new Vector3(size * 0.8f, size * 0.16f, size * 0.7f), mat);
        holder.isStatic = true;
        return holder;
    }

    static void Block(Transform parent, Vector3 localCenter, Vector3 size, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localCenter;
        go.transform.localScale = size;
        Finish(go, mat);
    }

    static void Finish(GameObject go, Material mat)
    {
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = ShadowCastingMode.Off;   // too far away to need shadows
        go.isStatic = true;
    }

    // ------------------------------------------------------------------ filling the space under the level

    /// Fills the floor under the level (and a margin round it) so looking down shows a sea of treetops, like the main
    /// menu, instead of bare ground: a forest canopy (Forest), snowy pines (Ice), or pines among sandstone spires and
    /// boulders (Cliffs). Two layers: big trees (up to about 20 m) on a close grid, then smaller trees and rocks in the
    /// gaps between them. Everything stays at least 1.5 m under the death plane and 4 m under any platform within
    /// 10 m, so nothing looks like somewhere you could land, and it keeps clear of every cliff that reaches down this
    /// far and of anything already standing on the floor. No colliders: falling is still caught by the death plane.
    static void FillBelow(World world, Transform levelRoot, Transform parent, Bounds level, float groundY)
    {
        // The level's death plane is the big one under everything (spike beds and kill zones use DeathPlane too)
        DeathPlane death = null;
        float biggest = 0f;
        foreach (var dp in Object.FindObjectsByType<DeathPlane>(FindObjectsSortMode.None))
        {
            var box = dp.GetComponent<BoxCollider>();
            float area = box != null ? box.bounds.size.x * box.bounds.size.z : 0f;
            if (area > biggest) { biggest = area; death = dp; }
        }
        if (death == null) return;
        float maxTop = death.transform.position.y - 1.5f;   // nothing reaches higher than this
        if (maxTop - groundY < 3f) return;

        var fillRng = new System.Random(levelRoot.name.GetHashCode() ^ 0x5eed);   // own stream: the props keep theirs
        var group = new GameObject("Forest Below").transform;
        group.SetParent(parent, false);
        group.gameObject.isStatic = true;

        // Every solid thing in the level: keep out of the footprints of those that reach down into the fill,
        // and keep the fill well under the platforms near it
        var solids = new List<Bounds>();
        foreach (var c in levelRoot.GetComponentsInChildren<Collider>())
            if (!c.isTrigger && c.bounds.size.x < 400f) solids.Add(c.bounds);

        // x, z, radius of everything on the floor so far. Starts with what the builders already stood there (the
        // Forest's big floor trees, the canyon's boulders, Ice_3's columns), so the fill grows round them.
        var placedAt = new List<Vector3>();
        foreach (var r in levelRoot.GetComponentsInChildren<Renderer>())
        {
            if (r.transform.IsChildOf(parent) || r.GetComponentInParent<Collider>() != null) continue;   // polish, or a solid (above)
            Bounds b = r.bounds;
            if (b.min.y > groundY + 2f || b.max.y < groundY + 0.3f || b.size.x > 60f || b.size.z > 60f) continue;   // the floor itself is flat or huge
            placedAt.Add(new Vector3(b.center.x, b.center.z, Mathf.Max(b.extents.x, b.extents.z) * 0.8f));
        }

        const float margin = 60f;   // past the level's edge (the Forest and Cliffs floors are this much bigger)
        const float denseFor = 20f; // full density this far past the edge, then thinning out to nothing at `margin`
        float tallest = world == World.Cliffs ? 18f : 20f;   // the menu's canopy is 12-21 m
        var rock = AssetDatabase.LoadAssetAtPath<Material>("Assets/Textures/Materials/CliffRock.mat");
        int placed = 0;

        // pass 0: the canopy, big trees on a close grid. pass 1: smaller trees and rocks filling the gaps left in it.
        for (int pass = 0; pass < 2; pass++)
        {
            bool under = pass == 1;
            float spacing = (world == World.Forest ? 5.5f : world == World.Ice ? 6f : 6.2f) * (under ? 0.6f : 1f);
            float x0 = level.min.x - margin, x1 = level.max.x + margin, z0 = level.min.z - margin, z1 = level.max.z + margin;

            for (float x = x0; x <= x1; x += spacing)
                for (float z = z0; z <= z1; z += spacing)
                {
                    float px = x + ((float)fillRng.NextDouble() - 0.5f) * spacing;
                    float pz = z + ((float)fillRng.NextDouble() - 0.5f) * spacing;

                    // dense right up to the level's edge, then thinning out over the margin so the edge isn't a hard line
                    float outsideM = Mathf.Max(level.min.x - px, px - level.max.x, level.min.z - pz, pz - level.max.z, 0f);
                    float outside = Mathf.Clamp01((outsideM - denseFor) / (margin - denseFor));
                    if (fillRng.NextDouble() < outside * outside) continue;

                    // what to put here
                    double pick = fillRng.NextDouble();
                    string kind;
                    if (!under)
                        kind = world == World.Forest ? (pick < 0.55 ? "tree" : "tree-pine")
                             : world == World.Ice ? (pick < 0.65 ? "tree-pine-snow" : "tree-snow")
                             : pick < 0.15 && rock != null ? "spire" : pick < 0.4 ? "rocks" : "tree-pine";
                    else
                        kind = world == World.Forest ? (pick < 0.5 ? "tree-pine-small" : pick < 0.8 ? "tree" : "tree-pine")
                             : world == World.Ice ? (pick < 0.6 ? "tree-pine-snow-small" : "tree-pine-snow")
                             : pick < 0.55 ? "rocks" : "tree-pine-small";
                    float keepAway = kind == "spire" ? 6f : 2f;   // spires stay well clear of the route's pillars
                    float spireW = 4f + (float)fillRng.NextDouble() * 3f;

                    // how high it may reach: under the death plane, and 4 m under any platform within 10 m
                    float cap = maxTop;
                    bool clear = true;
                    foreach (var b in solids)
                    {
                        float dx = Mathf.Max(b.min.x - px, px - b.max.x, 0f), dz = Mathf.Max(b.min.z - pz, pz - b.max.z, 0f);
                        float dist = Mathf.Sqrt(dx * dx + dz * dz);
                        if (b.min.y < maxTop && dist < keepAway) { clear = false; break; }   // a cliff reaching down here
                        if (dist < 10f) cap = Mathf.Min(cap, b.max.y - 4f);
                    }
                    float room = cap - groundY;
                    if (!clear || room < 2.5f) continue;

                    // size: the canopy up to `tallest`, the layer under it about half that
                    float r01 = (float)fillRng.NextDouble();
                    float h = kind == "rocks" ? Mathf.Min(room, under ? 2f + r01 * 2.5f : 3f + r01 * 3.5f)
                            : kind == "spire" ? room * Mathf.Lerp(0.35f, 0.6f, r01)
                            : Mathf.Min(room, under ? tallest * 0.5f : tallest) * Mathf.Lerp(under ? 0.6f : 0.65f, 1f, r01);
                    float radius = kind == "spire" ? spireW * 0.66f : kind == "rocks" ? h * 0.8f : h * 0.28f;
                    if (outsideM + radius > margin) continue;   // would hang over the edge of the floor (it reaches `margin` past the level)

                    // crowns may overlap a little (that's what closes the canopy), but nothing stands inside another
                    float overlap = under ? 0.7f : 0.55f;
                    bool overlaps = false;
                    foreach (var o in placedAt)
                        if ((new Vector2(o.x - px, o.y - pz)).magnitude < (o.z + radius) * overlap) { overlaps = true; break; }
                    if (overlaps) continue;

                    var at = new Vector3(px, groundY, pz);
                    float yaw = (float)fillRng.NextDouble() * 360f;
                    if (kind == "spire") Spire(group, at, h, spireW, yaw, rock, fillRng);
                    else Tree(kind, group, at, h, yaw);
                    placedAt.Add(new Vector3(px, pz, radius));
                    placed++;
                }
        }
        Debug.Log("LevelPolish: " + placed + " trees / rocks under " + levelRoot.name);
    }

    // A Kenney tree scaled to `height` metres tall
    static void Tree(string model, Transform parent, Vector3 at, float height, float yaw)
    {
        var asset = Model(model);
        if (asset == null) return;
        float natural = 0f;
        foreach (var r in asset.GetComponentsInChildren<MeshFilter>()) natural = Mathf.Max(natural, r.sharedMesh.bounds.size.y);
        if (natural <= 0f) return;
        Prop(model, parent, at, height / natural, yaw);
    }

    // Sandstone spire for the canyon floor: three blocks, each narrower and turned a little from the one below,
    // so it tapers to a point instead of reading as a box
    static void Spire(Transform parent, Vector3 at, float height, float w, float yaw, Material mat, System.Random r)
    {
        var holder = new GameObject("Spire").transform;
        holder.SetParent(parent, false);
        holder.position = at;
        holder.rotation = Quaternion.Euler(0, yaw, 0);
        float[] widths = { 1f, 0.65f, 0.35f }, heights = { 0.5f, 0.32f, 0.18f };
        float y = 0f;
        for (int i = 0; i < 3; i++)
        {
            float h = height * heights[i];
            var seg = new GameObject("Segment").transform;
            seg.SetParent(holder, false);
            seg.localRotation = Quaternion.Euler(0, (float)r.NextDouble() * 40f - 20f, 0);
            Block(seg, new Vector3(0, y + h / 2f, 0), new Vector3(w * widths[i], h, w * widths[i] * 0.85f), mat);
            y += h * 0.92f;   // each one sinks a little into the one below
        }
        foreach (var t in holder.GetComponentsInChildren<Transform>()) t.gameObject.isStatic = true;
    }

    // ------------------------------------------------------------------ scattered props

    struct PropKind { public string model; public float min, max; public PropKind(string m, float a, float b) { model = m; min = a; max = b; } }

    static void Scatter(World world, Transform levelRoot, Transform parent)
    {
        PropKind[] kinds;
        float perArea; int maxEach;
        switch (world)
        {
            case World.Ice:
                kinds = new[] { new PropKind("rocks", 0.7f, 1.2f), new PropKind("stones", 0.6f, 1f) };
                perArea = 1f / 30f; maxEach = 3; break;
            case World.Forest:
                kinds = new[] { new PropKind("grass", 1f, 1.6f), new PropKind("grass", 1f, 1.6f), new PropKind("flowers", 0.9f, 1.3f),
                                new PropKind("flowers-tall", 0.8f, 1.1f), new PropKind("mushrooms", 0.8f, 1.2f), new PropKind("plant", 0.8f, 1.2f) };
                perArea = 1f / 10f; maxEach = 8; break;
            default:
                kinds = new[] { new PropKind("rocks", 0.6f, 1.1f), new PropKind("stones", 0.6f, 1f), new PropKind("plant", 0.7f, 1f),
                                new PropKind("grass", 0.8f, 1.2f) };
                perArea = 1f / 16f; maxEach = 5; break;
        }

        var group = new GameObject("Scattered Props").transform;
        group.SetParent(parent, false);
        group.gameObject.isStatic = true;

        // Ice sheets are separate thin objects laid on their platforms, so IsPlatform can't see them.
        // Keep props off them (a rock would poke through the ice and sit in the sliding lane).
        var iceAreas = new List<Bounds>();
        foreach (var ice in levelRoot.GetComponentsInChildren<IceSurface>())
            foreach (var r in ice.GetComponentsInChildren<Renderer>())
            {
                Bounds b = r.bounds;
                b.Expand(new Vector3(1.2f, 3f, 1.2f));
                iceAreas.Add(b);
            }

        foreach (var box in levelRoot.GetComponentsInChildren<BoxCollider>())
        {
            if (!IsPlatform(box)) continue;
            float w = box.size.x * box.transform.lossyScale.x, d = box.size.z * box.transform.lossyScale.z;
            int n = Mathf.Min(maxEach, Mathf.FloorToInt(w * d * perArea));
            Vector3 top = box.transform.position;
            for (int i = 0; i < n; i++)
            {
                // along the edges (a band 0.35 - 1.1 m in from the rim), so the middle stays clear
                float inset = 0.35f + (float)rng.NextDouble() * 0.75f;
                float t = (float)rng.NextDouble() - 0.5f;
                Vector3 local;
                switch (rng.Next(4))
                {
                    case 0: local = new Vector3(t * (w - 2f * inset), 0, d / 2f - inset); break;
                    case 1: local = new Vector3(t * (w - 2f * inset), 0, -d / 2f + inset); break;
                    case 2: local = new Vector3(w / 2f - inset, 0, t * (d - 2f * inset)); break;
                    default: local = new Vector3(-w / 2f + inset, 0, t * (d - 2f * inset)); break;
                }
                var k = kinds[rng.Next(kinds.Length)];
                float s = Mathf.Lerp(k.min, k.max, (float)rng.NextDouble());
                Vector3 at = top + box.transform.rotation * local;
                if (iceAreas.Exists(b => b.Contains(at))) continue;
                Prop(k.model, group, at, s, rng.Next(4) * 90f + (float)rng.NextDouble() * 20f);
            }
        }
    }

    /// A walkable piece made by the builders: a static, solid box on the Ground layer whose pivot is its top face,
    /// at least 3.5 m both ways, that isn't a bridge, a wall or part of a tunnel roof.
    static bool IsPlatform(BoxCollider box)
    {
        var go = box.gameObject;
        if (box.isTrigger || !go.isStatic || go.layer != LayerMask.NameToLayer("Ground")) return false;
        if (Mathf.Abs(box.center.y + box.size.y / 2f) > 0.01f) return false;           // pivot must be on the top face
        if (box.size.x < 3.5f || box.size.z < 3.5f) return false;
        if (go.transform.rotation != Quaternion.identity) return false;
        string n = go.name;
        foreach (string skip in new[] { "Bridge", "Plank", "Boardwalk", "Ramp", "Wall", "Roof", "Lintel", "Skin", "Cliff ", "Spine",
                                         "Door", "Trunk", "Stub", "Rim", "Root", "Snowbank" })
            if (n.Contains(skip)) return false;
        return go.GetComponent<IceSurface>() == null && go.GetComponent<DisappearingPlatform>() == null;
    }

    static void Prop(string model, Transform parent, Vector3 worldBase, float scale, float yaw)
    {
        var asset = Model(model);
        if (asset == null) return;
        var holder = new GameObject(model);
        holder.transform.SetParent(parent, false);
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(asset, holder.transform);

        // stand the model's bottom on worldBase
        var rs = inst.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        holder.transform.localScale = Vector3.one * scale;
        holder.transform.rotation = Quaternion.Euler(0, yaw, 0);
        Vector3 offset = holder.transform.rotation * (new Vector3(b.center.x, b.min.y, b.center.z) * scale);
        holder.transform.position = worldBase - offset;
        foreach (var t in holder.GetComponentsInChildren<Transform>(true)) t.gameObject.isStatic = true;
        foreach (var r in holder.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
    }

    static GameObject Model(string name)
    {
        if (models.TryGetValue(name, out var m) && m != null) return m;
        m = AssetDatabase.LoadAssetAtPath<GameObject>(ModelFolder + name + ".fbx");
        models[name] = m;
        return m;
    }

    // ------------------------------------------------------------------ weather (follows the player)

    static void Weather(World world)
    {
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        if (player == null) return;
        Transform p = player.transform;

        switch (world)
        {
            case World.Ice:
                Particles(p, "Snowfall", new Vector3(0, 12f, 4f), new Vector3(50f, 1f, 50f), 260f, 9f, 0.05f, 0.13f,
                          new Color(1f, 1f, 1f, 0.9f), new Vector3(0.5f, -1.3f, 0.5f), new Vector3(0.6f, 0.4f, 0.6f), 0.5f, false);
                break;
            case World.Forest:
                Particles(p, "Pollen", new Vector3(0, 3f, 4f), new Vector3(36f, 10f, 36f), 40f, 10f, 0.04f, 0.09f,
                          new Color(1f, 0.97f, 0.75f, 0.7f), Vector3.zero, new Vector3(0.2f, 0.15f, 0.2f), 0.35f, false);
                Particles(p, "Drifting Leaves", new Vector3(0, 10f, 4f), new Vector3(40f, 2f, 40f), 12f, 12f, 0.15f, 0.28f,
                          new Color(0.55f, 0.75f, 0.3f, 0.95f), new Vector3(0.4f, -0.8f, 0.2f), new Vector3(0.5f, 0.2f, 0.5f), 0.8f, false);
                Particles(p, "Fireflies", new Vector3(0, 2f, 4f), new Vector3(30f, 6f, 30f), 10f, 7f, 0.12f, 0.2f,
                          new Color(0.85f, 1f, 0.45f, 1f), Vector3.zero, new Vector3(0.3f, 0.2f, 0.3f), 0.6f, true);
                break;
            default:
                Particles(p, "Dust", new Vector3(0, 4f, 4f), new Vector3(40f, 12f, 40f), 60f, 10f, 0.04f, 0.1f,
                          new Color(1f, 0.88f, 0.7f, 0.5f), new Vector3(1f, 0f, 0.2f), new Vector3(0.4f, 0.15f, 0.3f), 0.4f, false);
                break;
        }
    }

    /// Particles in a box around the player. They live in world space, so they stay put as you run through them.
    static void Particles(Transform player, string name, Vector3 offset, Vector3 box, float rate, float life,
                         float minSize, float maxSize, Color color, Vector3 drift, Vector3 driftSpread, float noise, bool glow)
    {
        var go = new GameObject(name);
        go.transform.SetParent(player, false);
        go.transform.localPosition = offset;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.duration = 10f;
        main.startLifetime = life;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(minSize, maxSize);
        main.startColor = color;
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = Mathf.CeilToInt(rate * life * 1.2f);
        main.playOnAwake = true;

        var emission = ps.emission;
        emission.rateOverTime = rate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = box;

        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(drift.x - driftSpread.x, drift.x + driftSpread.x);
        vel.y = new ParticleSystem.MinMaxCurve(drift.y - driftSpread.y, drift.y + driftSpread.y);
        vel.z = new ParticleSystem.MinMaxCurve(drift.z - driftSpread.z, drift.z + driftSpread.z);

        var n = ps.noise;
        n.enabled = noise > 0f;
        n.strength = noise;
        n.frequency = 0.3f;

        // fade in and out
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                  new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(1f, 0.8f), new GradientAlphaKey(0f, 1f) });
        col.color = g;

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Billboard;
        r.sharedMaterial = ParticleMat(glow);
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
    }

    static Material ParticleMat(bool glow)
    {
        string path = Folder + (glow ? "/GlowParticle.mat" : "/SoftParticle.mat");
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;

        Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (sh == null) sh = Shader.Find("Particles/Standard Unlit");
        m = new Material(sh);
        var tex = AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd");
        if (tex != null) { m.SetTexture("_BaseMap", tex); m.SetTexture("_MainTex", tex); }

        // transparent: alpha blended, or additive for things that glow
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", glow ? 2f : 0f);
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", glow ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)RenderQueue.Transparent;
        Color c = glow ? new Color(2.2f, 2.2f, 1.6f, 1f) : Color.white;   // above 1 so bloom makes the fireflies glow
        m.SetColor("_BaseColor", c);
        m.SetColor("_Color", c);

        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    // ------------------------------------------------------------------ event sounds
    // Kenney packs in Assets/Audio (swap the file names to change them). Played through SoundFx.
    const string JingleFolder = "Assets/Audio/Kenney Music Jingles/";
    const string CheckpointSound = SoundFolder + "impactBell_heavy_000.ogg";
    const string ShrineSound = JingleFolder + "Steel jingles/jingles_STEEL00.ogg";
    const string PortalSound = JingleFolder + "Pizzicato jingles/jingles_PIZZI00.ogg";
    const string VictorySound = JingleFolder + "Sax jingles/jingles_SAX07.ogg";   // fanfare when the last level is won
    // then loops under the victory screen (with its credits). Not VictoryLap: that's already Cliffs_3's level music.
    const string VictoryMusic = "Assets/Audio/NotJamMusicPack/Standalone/KleptoLindaCredits.wav";

    /// Gives the level's checkpoints, crumbling / thin-ice platforms, shrines and portal their sound effects
    /// (and the portal its victory fanfare and music, which only the last level uses).
    static void EventSounds(World world)
    {
        string crack = SoundFolder + (world == World.Ice ? "impactGlass_light_002.ogg"
                                    : world == World.Forest ? "impactWood_light_002.ogg" : "impactMining_002.ogg");
        SetClips<Checkpoint>("reachedSound", CheckpointSound);
        SetClips<DisappearingPlatform>("crackSound", crack);
        SetClips<AbilityShrine>("unlockSound", ShrineSound);
        SetClips<Portal>("enterSound", PortalSound);
        SetClips<Portal>("victorySound", VictorySound);   // only used by the last level's portal
        SetClips<Portal>("victoryMusic", VictoryMusic);
    }

    static void SetClips<T>(string field, string path) where T : Component
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        if (clip == null) { Debug.LogWarning("Level polish: sound not found at " + path); return; }
        foreach (var c in Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            // Through SerializedObject so it is saved as an override on prefab instances (checkpoints, shrines)
            var so = new SerializedObject(c);
            var p = so.FindProperty(field);
            if (p == null) continue;
            p.objectReferenceValue = clip;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    // ------------------------------------------------------------------ music and footsteps

    static void Audio(World world, Transform parent, string music)
    {
        string track = music ?? (world == World.Ice ? IceMusic : world == World.Forest ? ForestMusic : CliffsMusic);
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(MusicFolder + track);
        if (clip != null)
        {
            var go = new GameObject("Music");
            go.transform.SetParent(parent, false);
            var src = go.AddComponent<AudioSource>();
            src.clip = clip;
            src.loop = true;
            src.playOnAwake = true;
            src.spatialBlend = 0f;
            src.volume = 0.35f;
        }
        else Debug.LogWarning("Level polish: music not found at " + MusicFolder + track);

        var steps = new GameObject("Footsteps").AddComponent<Footsteps>();
        steps.transform.SetParent(parent, false);
        steps.defaultSurface = world == World.Ice ? Footsteps.Surface.Snow
                             : world == World.Forest ? Footsteps.Surface.Grass : Footsteps.Surface.Stone;
        steps.snow = Clips("footstep_snow_");
        steps.grass = Clips("footstep_grass_");
        steps.stone = Clips("footstep_concrete_");
        steps.wood = Clips("footstep_wood_");
        steps.landing = Clips("impactSoft_medium_");
        steps.volume = 0.25f;   // quiet enough to sit under the music
    }

    static AudioClip[] Clips(string prefix)
    {
        var list = new List<AudioClip>();
        for (int i = 0; i < 10; i++)
        {
            var c = AssetDatabase.LoadAssetAtPath<AudioClip>(SoundFolder + prefix + i.ToString("000") + ".ogg");
            if (c != null) list.Add(c);
        }
        return list.ToArray();
    }

    // ------------------------------------------------------------------ helpers

    static Bounds LevelBounds(Transform levelRoot)
    {
        bool any = false;
        var b = new Bounds(levelRoot.position, Vector3.one);
        foreach (var box in levelRoot.GetComponentsInChildren<BoxCollider>())
        {
            if (box.isTrigger || box.bounds.size.x > 400f) continue;   // skip the death plane
            if (!any) { b = box.bounds; any = true; } else b.Encapsulate(box.bounds);
        }
        return b;
    }

    /// A plain URP Lit colour material, made once in Assets/Settings/Polish.
    static Material Mat(string name, Color color, float smoothness)
    {
        string path = Folder + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        m = new Material(sh);
        m.SetColor("_BaseColor", color);
        m.SetColor("_Color", color);
        m.SetFloat("_Smoothness", smoothness);
        m.SetFloat("_Glossiness", smoothness);
        AssetDatabase.CreateAsset(m, path);
        return m;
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
