// Fletcher Johnson
// 12/9/2026
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Shared by the Ice and Forest builders (which also build Practice), so platforms read as one connected piece:
//   - Cliff bodies and pillars are one solid piece each (no stacked tiles). Every Kenney block has a grass/snow band at the top and a
//     dark-to-light fade down its sides, so a stack of blocks showed a stripe at every layer and a line at every tile.
//     The solid pieces use the same dirt colours as the Kenney blocks, faded once from top to bottom.
//   - Platform tops are one Kenney block each instead of a grid of tiles. The block is "9-sliced" (KenneyBlock) so its
//     rounded edges keep their real size at any width. Tops that meet edge to edge at the same height are joined into
//     one piece, and bodies that touch meet with no gap, so neighbouring platforms read as one connected surface.
public static class EarthBody
{
    const string Folder = "Assets/Settings/Polish";
    const string KenneyModel = "Assets/Textures/Models/FBX format/block-grass-large.fbx";   // its material is copied

    // The two dirt colours of a Kenney block's side (sampled from colormap.png)
    static readonly Color Light = new Color32(0xEA, 0x91, 0x68, 0xFF);   // the bottom of a top tile, so the body starts where it ends
    static readonly Color Dark = new Color32(0xB6, 0x66, 0x46, 0xFF);    // the base of a cliff

    static Material material;
    static Mesh boxMesh, hexMesh;

    // ------------------------------------------------------------------ assets

    /// Loads (or makes) the dirt material and the box / hexagon meshes. Call once before building.
    public static void Prepare()
    {
        if (!AssetDatabase.IsValidFolder(Folder))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Settings")) AssetDatabase.CreateFolder("Assets", "Settings");
            AssetDatabase.CreateFolder("Assets/Settings", "Polish");
        }

        var gradient = Save(MakeGradient(), Folder + "/EarthGradient.asset");
        boxMesh = Save(MakeBox(), Folder + "/EarthBox.asset");
        hexMesh = Save(MakeHex(), Folder + "/EarthHex.asset");
        material = SaveMaterial(gradient, Folder + "/EarthBody.mat");
        tops.Clear(); bodies.Clear();
        foreach (var m in sources.Values) if (m != null) Object.DestroyImmediate(m);
        sources.Clear(); sourceMats.Clear();
    }

    // Writes obj to path, or copies it over the asset already there (keeps its GUID, so scenes stay linked)
    static T Save<T>(T obj, string path) where T : Object
    {
        var old = AssetDatabase.LoadAssetAtPath<T>(path);
        if (old == null)
        {
            AssetDatabase.CreateAsset(obj, path);
            return obj;
        }
        EditorUtility.CopySerialized(obj, old);
        EditorUtility.SetDirty(old);
        return old;
    }

    // Same shader and settings as the Kenney blocks, with the fade instead of their colour atlas
    static Material SaveMaterial(Texture2D gradient, string path)
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        bool isNew = m == null;
        if (isNew)
        {
            Material kenney = null;
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(KenneyModel);
            if (model != null) kenney = model.GetComponentInChildren<MeshRenderer>().sharedMaterial;
            m = kenney != null ? new Material(kenney) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
        }
        m.SetTexture("_BaseMap", gradient);
        m.SetTexture("_MainTex", gradient);
        m.SetColor("_BaseColor", Color.white);
        m.SetColor("_Color", Color.white);
        m.SetFloat("_Smoothness", 0f);
        if (isNew) AssetDatabase.CreateAsset(m, path);
        else EditorUtility.SetDirty(m);
        return m;
    }

    // Light at the top (v = 1) to dark at the bottom (v = 0)
    static Texture2D MakeGradient()
    {
        const int h = 64;
        var t = new Texture2D(4, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "EarthGradient" };
        for (int y = 0; y < h; y++)
        {
            Color c = Color.Lerp(Dark, Light, y / (h - 1f));
            for (int x = 0; x < 4; x++) t.SetPixel(x, y, c);
        }
        t.Apply();
        return t;
    }

    // ------------------------------------------------------------------ meshes (1 m tall, centred on the origin)

    // 1 x 1 x 1 box. Its sides fade from top to bottom; the top face is light and the bottom face dark.
    static Mesh MakeBox()
    {
        var mb = new MeshMaker();
        Vector3[] c =
        {
            new Vector3(-0.5f, -0.5f, -0.5f), new Vector3(0.5f, -0.5f, -0.5f), new Vector3(0.5f, -0.5f, 0.5f), new Vector3(-0.5f, -0.5f, 0.5f),
            new Vector3(-0.5f, 0.5f, -0.5f), new Vector3(0.5f, 0.5f, -0.5f), new Vector3(0.5f, 0.5f, 0.5f), new Vector3(-0.5f, 0.5f, 0.5f),
        };
        for (int i = 0; i < 4; i++)
            mb.Side(c[i], c[(i + 1) % 4], c[(i + 1) % 4 + 4], c[i + 4]);
        mb.Cap(new[] { c[4], c[5], c[6], c[7] }, Vector3.up, 1f);
        mb.Cap(new[] { c[0], c[1], c[2], c[3] }, Vector3.down, 0f);
        return mb.Build("EarthBox");
    }

    // Hexagon prism shaped like the Kenney hexagon blocks: 1 m across its flat sides (along x), corners along z
    static Mesh MakeHex()
    {
        var mb = new MeshMaker();
        float r = 1f / Mathf.Sqrt(3f);   // centre to corner
        var bottom = new Vector3[6];
        var top = new Vector3[6];
        for (int i = 0; i < 6; i++)
        {
            float a = (90f - 60f * i) * Mathf.Deg2Rad;
            bottom[i] = new Vector3(r * Mathf.Cos(a), -0.5f, r * Mathf.Sin(a));
            top[i] = bottom[i] + Vector3.up;
        }
        for (int i = 0; i < 6; i++)
            mb.Side(bottom[i], bottom[(i + 1) % 6], top[(i + 1) % 6], top[i]);
        mb.Cap(top, Vector3.up, 1f);
        mb.Cap(bottom, Vector3.down, 0f);
        return mb.Build("EarthHex");
    }

    // Flat-shaded mesh builder. Every face gets its own vertices and is turned to face outward.
    class MeshMaker
    {
        readonly List<Vector3> v = new List<Vector3>();
        readonly List<Vector3> n = new List<Vector3>();
        readonly List<Vector2> uv = new List<Vector2>();
        readonly List<int> tris = new List<int>();

        // Quad a-b (bottom edge) to d-c (top edge); v runs 0 at the bottom to 1 at the top
        public void Side(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Vector3 mid = (a + b) / 2f;
            Vector3 outward = new Vector3(mid.x, 0f, mid.z).normalized;
            int i = v.Count;
            v.AddRange(new[] { a, b, c, d });
            for (int k = 0; k < 4; k++) n.Add(outward);
            uv.AddRange(new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f) });
            Tri(i, i + 1, i + 2, outward);
            Tri(i, i + 2, i + 3, outward);
        }

        // Flat polygon (a fan from its first corner), all at one shade of the fade
        public void Cap(Vector3[] corners, Vector3 normal, float shade)
        {
            int i = v.Count;
            foreach (var c in corners)
            {
                v.Add(c);
                n.Add(normal);
                uv.Add(new Vector2(0.5f, shade));
            }
            for (int k = 1; k < corners.Length - 1; k++) Tri(i, i + k, i + k + 1, normal);
        }

        // Unity draws the side where Cross(b - a, c - a) points, so flip the triangle if it faces inward
        void Tri(int a, int b, int c, Vector3 outward)
        {
            if (Vector3.Dot(Vector3.Cross(v[b] - v[a], v[c] - v[a]), outward) < 0f) { int t = b; b = c; c = t; }
            tris.Add(a); tris.Add(b); tris.Add(c);
        }

        public Mesh Build(string name)
        {
            var m = new Mesh { name = name };
            m.SetVertices(v);
            m.SetNormals(n);
            m.SetUVs(0, uv);
            m.SetTriangles(tris, 0);
            m.RecalculateBounds();
            m.RecalculateTangents();
            return m;
        }
    }

    // ------------------------------------------------------------------ placing

    /// Solid dirt box. localCenter / size are in the parent's space. collider = give it a matching BoxCollider.
    public static GameObject Box(Transform parent, Vector3 localCenter, Vector3 size, int layer, bool collider)
    {
        var go = Make("Earth", boxMesh, material, parent, localCenter, size, layer);
        if (collider) go.AddComponent<BoxCollider>();   // the unit box, scaled with the object
        return go;
    }

    /// Solid dirt hexagon column, flatToFlat wide across its flat sides (corners along z, like the Kenney hexagons).
    public static GameObject Hex(Transform parent, Vector3 localCenter, float flatToFlat, float height, int layer)
    {
        return Make("Earth", hexMesh, material, parent, localCenter, new Vector3(flatToFlat, height, flatToFlat), layer);
    }

    static GameObject Make(string name, Mesh mesh, Material mat, Transform parent, Vector3 localCenter, Vector3 size, int layer)
    {
        var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localCenter;
        go.transform.localScale = size;
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        go.layer = layer;
        go.isStatic = true;   // never moves (the pieces that do move, like blinking ice, don't use EarthBody)
        return go;
    }

    // ------------------------------------------------------------------ Kenney blocks at any size

    /// Places a Kenney block (e.g. "block-grass-large") covering size.x by size.z, size.y tall, with its bottom
    /// centre at localBottom in parent's space. Unlike stretching the model, its rounded edges and grass lip keep
    /// their real size: the block is "9-sliced", so only its flat middle grows. A big platform top then looks like
    /// one big Kenney block (one piece, no seams) instead of a stretched one with huge, domed edges.
    public static GameObject KenneyBlock(string model, Transform parent, Vector3 localBottom, Vector3 size, int layer)
    {
        if (!Sliced(model, size, out Mesh mesh, out Material mat)) return null;
        var go = Make(model, mesh, mat, parent, localBottom, Vector3.one, layer);
        return go;
    }

    // Model meshes (in model space, bottom-centre at the origin) and materials, by model name
    static readonly Dictionary<string, Mesh> sources = new Dictionary<string, Mesh>();
    static readonly Dictionary<string, Material> sourceMats = new Dictionary<string, Material>();

    static bool Sliced(string model, Vector3 size, out Mesh mesh, out Material mat)
    {
        mesh = null; mat = null;
        // (cached working copies: they survive scene changes and are destroyed in Prepare)
        if (!sources.TryGetValue(model, out Mesh src) || src == null)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(ModelFolder + model + ".fbx");
            var mf = asset != null ? asset.GetComponentInChildren<MeshFilter>() : null;
            if (mf == null) { Debug.LogWarning("EarthBody: model not found: " + model); return false; }
            // bake the child's transform so the mesh is in the prefab's own space
            Matrix4x4 m = asset.transform.worldToLocalMatrix * mf.transform.localToWorldMatrix;
            src = Object.Instantiate(mf.sharedMesh);
            src.hideFlags = HideFlags.HideAndDontSave;   // a working copy only: never saved
            var v = src.vertices; var n = src.normals;
            for (int i = 0; i < v.Length; i++) { v[i] = m.MultiplyPoint3x4(v[i]); n[i] = m.MultiplyVector(n[i]).normalized; }
            src.vertices = v; src.normals = n;
            src.RecalculateBounds();
            sources[model] = src;
            sourceMats[model] = mf.GetComponent<MeshRenderer>().sharedMaterial;
        }
        mat = sourceMats[model];

        Bounds b = src.bounds;
        var verts = src.vertices;
        for (int i = 0; i < verts.Length; i++)
        {
            Vector3 p = verts[i];
            p.x = Slice(p.x - b.center.x, b.extents.x, size.x / 2f);
            p.z = Slice(p.z - b.center.z, b.extents.z, size.z / 2f);
            p.y = (p.y - b.min.y) * (size.y / b.size.y);
            verts[i] = p;
        }
        mesh = new Mesh { name = model + " " + size.x.ToString("0.##") + "x" + size.z.ToString("0.##") };
        mesh.vertices = verts;
        mesh.normals = src.normals;
        mesh.uv = src.uv;
        mesh.triangles = src.triangles;
        mesh.RecalculateBounds();
        return true;
    }

    // Moves one coordinate from a block whose half-width is `from` to one whose half-width is `to`:
    // within `edge` of either side it keeps its distance from that side (the rounded edge keeps its size),
    // and the flat middle stretches. Blocks narrower than the two edges together are just scaled.
    static float Slice(float x, float from, float to)
    {
        const float edge = 0.45f;
        if (to < edge * 1.2f || from <= edge) return x * (to / from);
        float a = Mathf.Abs(x);
        if (a >= from - edge) return Mathf.Sign(x) * (to - (from - a));
        return x * ((to - edge) / (from - edge));
    }

    // ------------------------------------------------------------------ platform tops and bodies

    const string ModelFolder = "Assets/Textures/Models/FBX format/";
    const float Touch = 0.05f;     // edges closer than this count as touching
    const float SameTop = 0.02f;   // tops closer than this count as the same height
    // A body's sides sit this far inside its top's footprint, and it reaches up to UnderLip below the top. The Kenney
    // top's grass/snow lip reaches the footprint edge and its side wall is 4 cm inside it, so the body covers that wall
    // (3 cm in front of it: no flicker, and no dark line where the top's bottom edge would show) and tucks under the lip.
    // A cliff then reads as one piece of earth with the snow or grass lip on top.
    const float Inset = 0.01f;
    public const float UnderLip = 0.25f;

    // A platform top waiting to be placed (world space). Tops are placed together at the end of the scene, so a
    // top that touches another one edge to edge at the same height can be joined into a single piece with it.
    class Top { public Transform parent; public string model; public float minX, maxX, minZ, maxZ, top; }
    static readonly List<Top> tops = new List<Top>();

    // A cliff body waiting to be placed (world space): a solid box from just inside its top down to `bottom`
    class Body { public Transform parent; public float minX, maxX, minZ, maxZ, top, bottom; }
    static readonly List<Body> bodies = new List<Body>();

    /// Forget the platforms of the last scene. Call at the start of every scene.
    public static void ResetTops() { tops.Clear(); bodies.Clear(); }

    /// Queues the top of a platform: model, 1 m thick, covering w x d (centre x / z) with its top face at `top`.
    /// It's placed by PlaceTops, under parent (a piece with no rotation or scale).
    public static void AddTop(Transform parent, string model, float x, float z, float w, float d, float top)
    {
        tops.Add(new Top { parent = parent, model = model, minX = x - w / 2f, maxX = x + w / 2f, minZ = z - d / 2f, maxZ = z + d / 2f, top = top });
    }

    /// Queues a solid earth body under a platform: footprint w x d (centre x / z), from bodyTop down to bottom
    /// (world heights). It's placed by PlaceTops: its sides sit just inside the top's lip, except where it touches
    /// another body, where it reaches the edge so the two meet with no slot between them.
    public static void AddBody(Transform parent, float x, float z, float w, float d, float bodyTop, float bottom)
    {
        bodies.Add(new Body { parent = parent, minX = x - w / 2f, maxX = x + w / 2f, minZ = z - d / 2f, maxZ = z + d / 2f, top = bodyTop, bottom = bottom });
    }

    /// Places every queued body and top. Each top is ONE Kenney block (KenneyBlock, so no seams). Tops of the same
    /// model that share a whole edge at the same height become a single block first, so neighbouring platforms read as
    /// one surface. Where two tops only share part of an edge, a joint block (2 x overlap wide) covers the seam.
    public static void PlaceTops(int layer, float overlap)
    {
        foreach (var b in bodies) PlaceBody(b, layer);

        int joined = 0;
        bool again = true;
        while (again)
        {
            again = false;
            for (int i = 0; i < tops.Count && !again; i++)
                for (int k = i + 1; k < tops.Count && !again; k++)
                {
                    Top a = tops[i], b = tops[k];
                    if (a.model != b.model || Mathf.Abs(a.top - b.top) > SameTop) continue;
                    bool sameZ = Mathf.Abs(a.minZ - b.minZ) < Touch && Mathf.Abs(a.maxZ - b.maxZ) < Touch;
                    bool sameX = Mathf.Abs(a.minX - b.minX) < Touch && Mathf.Abs(a.maxX - b.maxX) < Touch;
                    bool besideX = Mathf.Abs(a.maxX - b.minX) < Touch || Mathf.Abs(b.maxX - a.minX) < Touch;
                    bool besideZ = Mathf.Abs(a.maxZ - b.minZ) < Touch || Mathf.Abs(b.maxZ - a.minZ) < Touch;
                    if ((sameZ && besideX) || (sameX && besideZ))
                    {
                        a.minX = Mathf.Min(a.minX, b.minX); a.maxX = Mathf.Max(a.maxX, b.maxX);
                        a.minZ = Mathf.Min(a.minZ, b.minZ); a.maxZ = Mathf.Max(a.maxZ, b.maxZ);
                        tops.RemoveAt(k);
                        joined++;
                        again = true;
                    }
                }
        }

        foreach (var t in tops)
            PlaceTop(t, t.minX, t.maxX, t.minZ, t.maxZ, 0f, "Top", layer);

        // Joint blocks where two tops of the same kind only partly share an edge. 1 cm lower than the tops, so the
        // faces don't flicker where they overlap; its own rounded edges are hidden under both tops.
        int joints = 0;
        for (int i = 0; i < tops.Count; i++)
            for (int k = i + 1; k < tops.Count; k++)
            {
                Top a = tops[i], b = tops[k];
                if (a.model != b.model || Mathf.Abs(a.top - b.top) > SameTop) continue;
                float zLo = Mathf.Max(a.minZ, b.minZ), zHi = Mathf.Min(a.maxZ, b.maxZ);
                float xLo = Mathf.Max(a.minX, b.minX), xHi = Mathf.Min(a.maxX, b.maxX);
                float seamX = Mathf.Abs(a.maxX - b.minX) < Touch ? a.maxX : Mathf.Abs(b.maxX - a.minX) < Touch ? a.minX : float.NaN;
                float seamZ = Mathf.Abs(a.maxZ - b.minZ) < Touch ? a.maxZ : Mathf.Abs(b.maxZ - a.minZ) < Touch ? a.minZ : float.NaN;
                if (!float.IsNaN(seamX) && zHi - zLo >= 0.5f) { PlaceTop(a, seamX - overlap, seamX + overlap, zLo, zHi, -0.01f, "Joint", layer); joints++; }
                if (!float.IsNaN(seamZ) && xHi - xLo >= 0.5f) { PlaceTop(a, xLo, xHi, seamZ - overlap, seamZ + overlap, -0.01f, "Joint", layer); joints++; }
            }

        Debug.Log("Platform tops: " + tops.Count + " pieces, " + joined + " joined into a neighbour, " + joints + " joint pieces, "
                  + bodies.Count + " bodies.");
        tops.Clear();
        bodies.Clear();
    }

    static void PlaceTop(Top t, float minX, float maxX, float minZ, float maxZ, float drop, string name, int layer)
    {
        var world = new Vector3((minX + maxX) / 2f, t.top - 1f + drop, (minZ + maxZ) / 2f);
        var go = KenneyBlock(t.model, t.parent, t.parent.InverseTransformPoint(world), new Vector3(maxX - minX, 1f, maxZ - minZ), layer);
        if (go != null) go.name = name;
    }

    static void PlaceBody(Body b, int layer)
    {
        // Each side sits Inset inside the footprint, or right on it where another body touches that side
        float x0 = b.minX + (Touches(b, 0) ? 0f : Inset), x1 = b.maxX - (Touches(b, 1) ? 0f : Inset);
        float z0 = b.minZ + (Touches(b, 2) ? 0f : Inset), z1 = b.maxZ - (Touches(b, 3) ? 0f : Inset);
        var center = new Vector3((x0 + x1) / 2f, (b.top + b.bottom) / 2f, (z0 + z1) / 2f);
        Box(b.parent, b.parent.InverseTransformPoint(center), new Vector3(x1 - x0, b.top - b.bottom, z1 - z0), layer, false);
    }

    // side: 0 = -x, 1 = +x, 2 = -z, 3 = +z. True if another body touches that side along at least 0.5 m.
    static bool Touches(Body b, int side)
    {
        foreach (var o in bodies)
        {
            if (o == b) continue;
            float zShared = Mathf.Min(b.maxZ, o.maxZ) - Mathf.Max(b.minZ, o.minZ);
            float xShared = Mathf.Min(b.maxX, o.maxX) - Mathf.Max(b.minX, o.minX);
            float yShared = Mathf.Min(b.top, o.top) - Mathf.Max(b.bottom, o.bottom);
            if (yShared < 0.5f) continue;
            switch (side)
            {
                case 0: if (zShared >= 0.5f && Mathf.Abs(b.minX - o.maxX) < Touch) return true; break;
                case 1: if (zShared >= 0.5f && Mathf.Abs(b.maxX - o.minX) < Touch) return true; break;
                case 2: if (xShared >= 0.5f && Mathf.Abs(b.minZ - o.maxZ) < Touch) return true; break;
                default: if (xShared >= 0.5f && Mathf.Abs(b.maxZ - o.minZ) < Touch) return true; break;
            }
        }
        return false;
    }
}
#endif
