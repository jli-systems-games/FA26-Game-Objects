using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

// map collision - traces what you see from the front and turns it into a 2d collider
// the floor piece also builds the invisible border (side walls + catch floor)
[ExecuteAlways]
public class SolidMapCollision : MonoBehaviour
{
    public Transform mapModel;   // empty = parent
    public bool disableModelColliders = true;
    [Range(0f, 2f)] public float rockGrip = 1f;

    [Header("Shape")]
    public float cellSize = 0.02f;
    public enum Fill { Auto, None, BaseOfTower, Floor }
    public Fill fillBelow = Fill.Auto;   // auto: "floor" = floor, "bottom" = base of tower
    public float baseFillUpTo = 0.9f;
    public float startWallHeight = 8f;
    public float overhangGap = 0.5f;     // gaps taller than this under stuff stay open (tree branches)
    public float minPieceArea = 0.0004f;

    [Header("Border (floor piece only)")]
    public bool makeBorder = true;
    public float borderMargin = 0.5f;
    public float borderAboveTop = 500f;
    public float borderThickness = 2f;
    public bool catchFloor = true;
    public float catchFloorOffset = 0f;

    [Header("Debug")]
    public bool showDebugOutline = false;   // green lines in the game view (editor only)
    public bool outlineInBuilds = false;
    public Color outlineColor = new Color(0f, 1f, 0.25f, 1f);
    public float outlineWidth = 0.04f;

    public PolygonCollider2D solid2D;
    [HideInInspector] public int builtVersion;
    [HideInInspector] public long builtHash;
    const int Version = 10;
    double nextCheck;

    Transform Model => mapModel ? mapModel : (transform.parent ? transform.parent : transform);

    Fill ResolvedFill()
    {
        if (fillBelow != Fill.Auto) return fillBelow;
        string n = (Model.name + " " + name).ToLowerInvariant();
        return n.Contains("floor") ? Fill.Floor : n.Contains("bottom") ? Fill.BaseOfTower : Fill.None;
    }

    void OnEnable()
    {
        if (transform != Model)
            foreach (var mr in GetComponentsInChildren<MeshRenderer>(true)) mr.enabled = false;
#if UNITY_EDITOR
        if (!Application.isPlaying && NeedsRebuild()) Rebuild();
#endif
    }

#if UNITY_EDITOR
    void Update()
    {
        if (Application.isPlaying) return;
        double t = UnityEditor.EditorApplication.timeSinceStartup;
        if (t < nextCheck) return;
        nextCheck = t + 1.0;
        if (NeedsRebuild()) Rebuild();   // map changed, retrace
    }
#endif

    void Awake()
    {
        if (!Application.isPlaying) return;
        if (disableModelColliders)
            foreach (var c in Model.GetComponentsInChildren<Collider>(true)) c.enabled = false;
#if UNITY_EDITOR
        if (NeedsRebuild()) Rebuild();
#endif
        if (!solid2D || solid2D.pathCount == 0) { Debug.LogError($"SolidMapCollision: {name} has no collision, open the scene in the editor and save", this); return; }
        solid2D.enabled = true;
        solid2D.sharedMaterial = new PhysicsMaterial2D("Rock") { friction = rockGrip, bounciness = 0f };
        if (showDebugOutline && (Application.isEditor || outlineInBuilds)) DrawOutline();
    }

    void Start()
    {
        if (Application.isPlaying && makeBorder && ResolvedFill() == Fill.Floor && solid2D) BuildBorder();
    }

    // ---------------- change detection

    IEnumerable<MeshFilter> VisibleMeshes()
    {
        foreach (var mr in Model.GetComponentsInChildren<MeshRenderer>(false))
        {
            if (!mr.enabled || mr.transform.IsChildOf(transform) && transform != Model) continue;
            // skip stuff that has its own collision script, and old collision meshes
            if (mr.GetComponentInParent<SolidMapCollision>() && mr.GetComponentInParent<SolidMapCollision>().transform != Model) continue;
            if (mr.name.ToLowerInvariant().Contains("collision")) continue;
            var mf = mr.GetComponent<MeshFilter>();
            if (mf && mf.sharedMesh) yield return mf;
        }
    }

    static long Mix(long h, long v) { unchecked { h ^= v; h *= 1099511628211L; return h; } }

    long Hash()
    {
        long h = 1469598103934665603L;
        h = Mix(h, Version); h = Mix(h, Mathf.RoundToInt(cellSize * 10000f)); h = Mix(h, (int)fillBelow);
        h = Mix(h, Mathf.RoundToInt(baseFillUpTo * 100f)); h = Mix(h, Mathf.RoundToInt(startWallHeight * 100f));
        h = Mix(h, Mathf.RoundToInt(minPieceArea * 1e6f)); h = Mix(h, Mathf.RoundToInt(overhangGap * 100f));
        foreach (var mf in VisibleMeshes())
        {
            h = Mix(h, mf.sharedMesh.GetInstanceID());
            var m = mf.transform.localToWorldMatrix;
            for (int i = 0; i < 12; i++) h = Mix(h, Mathf.RoundToInt(m[i] * 1000f));
        }
        return h;
    }

    bool NeedsRebuild() => !solid2D || solid2D.pathCount == 0 || builtVersion != Version || builtHash != Hash();

    // ---------------- tracing

    [ContextMenu("Rebuild 2D collision")]
    public void Rebuild()
    {
        // 1. all visible triangles flattened to x/y
        var tx = new List<float>(); var ty = new List<float>();
        float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
        string unreadable = "";
        foreach (var mf in VisibleMeshes())
        {
            var mesh = mf.sharedMesh;
            if (!mesh.isReadable && !Application.isEditor) continue;
            Vector3[] v; var idx = new List<int>();
            try
            {
                using (var arr = Mesh.AcquireReadOnlyMeshData(mesh))
                {
                    var md = arr[0];
                    var nv = new NativeArray<Vector3>(md.vertexCount, Allocator.Temp);
                    md.GetVertices(nv); v = nv.ToArray(); nv.Dispose();
                    for (int s = 0; s < md.subMeshCount; s++)
                    {
                        if (md.GetSubMesh(s).topology != MeshTopology.Triangles) continue;
                        var t = new NativeArray<int>(md.GetSubMesh(s).indexCount, Allocator.Temp);
                        md.GetIndices(t, s); idx.AddRange(t); t.Dispose();
                    }
                }
            }
            catch { unreadable += " " + mesh.name; continue; }
            var m = mf.transform.localToWorldMatrix;
            var wx = new float[v.Length]; var wy = new float[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                var p = m.MultiplyPoint3x4(v[i]); wx[i] = p.x; wy[i] = p.y;
                if (p.x < minX) minX = p.x; if (p.x > maxX) maxX = p.x; if (p.y < minY) minY = p.y; if (p.y > maxY) maxY = p.y;
            }
            for (int i = 0; i + 2 < idx.Count; i += 3)
                for (int k = 0; k < 3; k++) { tx.Add(wx[idx[i + k]]); ty.Add(wy[idx[i + k]]); }
        }
        if (unreadable.Length > 0) Debug.LogWarning($"SolidMapCollision: couldn't read{unreadable}, tick Read/Write on the model", this);
        if (tx.Count == 0) { Debug.LogError($"SolidMapCollision: no meshes under {Model.name}", this); return; }

        var fill = ResolvedFill();

        // 2. grid
        float cs = Mathf.Max(0.005f, cellSize);
        float top = maxY + (fill == Fill.Floor ? startWallHeight : 0f);
        while ((long)((maxX - minX) / cs + 5) * (long)((top - minY) / cs + 5) > 80_000_000L) cs *= 1.25f;
        const int M = 2;
        int W = (int)((maxX - minX) / cs) + 2 * M + 1, H = (int)((top - minY) / cs) + 2 * M + 1;
        float ox = minX - M * cs, oy = minY - M * cs;
        var g = new byte[W * H];

        // 3. fill in the triangles (edges too so thin poles stay solid)
        for (int i = 0; i < tx.Count; i += 3)
        {
            float ax = (tx[i] - ox) / cs, ay = (ty[i] - oy) / cs, bx = (tx[i + 1] - ox) / cs, by = (ty[i + 1] - oy) / cs, cx = (tx[i + 2] - ox) / cs, cy = (ty[i + 2] - oy) / cs;
            float area = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax);
            if (Mathf.Abs(area) < 1e-4f) continue;   // edge on = invisible
            Stamp(g, W, H, ax, ay, bx, by); Stamp(g, W, H, bx, by, cx, cy); Stamp(g, W, H, cx, cy, ax, ay);
            int x0 = Mathf.Max(0, (int)Mathf.Floor(Mathf.Min(ax, Mathf.Min(bx, cx)))), x1 = Mathf.Min(W - 1, (int)Mathf.Floor(Mathf.Max(ax, Mathf.Max(bx, cx))));
            int y0 = Mathf.Max(0, (int)Mathf.Floor(Mathf.Min(ay, Mathf.Min(by, cy)))), y1 = Mathf.Min(H - 1, (int)Mathf.Floor(Mathf.Max(ay, Mathf.Max(by, cy))));
            float sgn = Mathf.Sign(area);
            for (int y = y0; y <= y1; y++)
            {
                float py = y + 0.5f;
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f;
                    float e0 = ((bx - ax) * (py - ay) - (by - ay) * (px - ax)) * sgn;
                    float e1 = ((cx - bx) * (py - by) - (cy - by) * (px - bx)) * sgn;
                    float e2 = ((ax - cx) * (py - cy) - (ay - cy) * (px - cx)) * sgn;
                    if (e0 >= 0 && e1 >= 0 && e2 >= 0) g[y * W + x] = 1;
                }
            }
        }

        // 4. fills
        if (fill == Fill.Floor)
        {
            // fill up from the bottom, stop at a big gap
            int gapCells = Mathf.Max(1, (int)(overhangGap / cs));
            for (int x = 0; x < W; x++)
            {
                int y0 = -1;
                for (int y = M; y < H; y++) if (g[y * W + x] != 0) { y0 = y; break; }
                if (y0 < 0) continue;
                int ground = y0, gap = 0;
                for (int y = y0; y < H; y++)
                {
                    if (g[y * W + x] != 0) { ground = y; gap = 0; }
                    else if (++gap > gapCells) break;
                }
                for (int yy = M; yy < ground; yy++) g[yy * W + x] = 1;
            }
        }
        if (fill == Fill.BaseOfTower)
        {
            int limit = Mathf.Min(H - 1, M + (int)(baseFillUpTo / cs));
            for (int x = 0; x < W; x++)
                for (int y = limit; y >= 0; y--)
                    if (g[y * W + x] != 0) { for (int yy = M; yy < y; yy++) g[yy * W + x] = 1; break; }
        }
        if (fill == Fill.Floor && startWallHeight > 0f)
        {
            // wall at the start end of the floor
            float others = 0f; int n = 0;
            foreach (var o in FindObjectsByType<SolidMapCollision>(FindObjectsSortMode.None))
                if (o != this && o.solid2D) { others += o.solid2D.bounds.center.x; n++; }
            bool wallLeft = n == 0 || others / n > 0.5f * (minX + maxX);
            int wallW = Mathf.Max(1, (int)(0.4f / cs));
            int xs = wallLeft ? M : W - M - wallW;
            for (int x = xs; x < xs + wallW; x++) for (int y = M; y < H - M; y++) g[y * W + x] = 1;
        }

        // thicken by 1 cell so unity doesn't throw away thin bits
        {
            var g2 = (byte[])g.Clone();
            for (int y = 1; y < H - 1; y++)
                for (int x = 1; x < W - 1; x++)
                {
                    int i0 = y * W + x;
                    if (g[i0] != 0) continue;
                    if (g[i0 - 1] != 0 || g[i0 + 1] != 0 || g[i0 - W] != 0 || g[i0 + W] != 0 ||
                        g[i0 - W - 1] != 0 || g[i0 - W + 1] != 0 || g[i0 + W - 1] != 0 || g[i0 + W + 1] != 0) g2[i0] = 1;
                }
            g = g2;
        }

        // 5. outlines (outer ones only)
        var paths = new List<Vector2[]>();
        float minCells = minPieceArea / (cs * cs);
        foreach (var loop in Trace(g, W, H))
        {
            double a = 0; for (int i = 0; i < loop.Count; i++) { var p = loop[i]; var q = loop[(i + 1) % loop.Count]; a += (double)p.x * q.y - (double)q.x * p.y; }
            if (a * 0.5 <= minCells) continue;
            var simple = Tidy(SimplifyClosed(loop, 1.0f), 1.6f);
            if (simple.Count < 3) continue;
            var pts = new Vector2[simple.Count];
            for (int i = 0; i < pts.Length; i++) pts[i] = new Vector2(ox + simple[i].x * cs, oy + simple[i].y * cs);
            paths.Add(pts);
        }
        if (paths.Count == 0) { Debug.LogError($"SolidMapCollision: nothing solid found for {name}", this); return; }

        CleanUpOldShapes();
        if (!solid2D) solid2D = new GameObject(name + "_Solid2D").AddComponent<PolygonCollider2D>();
        var t2 = solid2D.transform;
        t2.SetParent(null); t2.position = new Vector3(0f, 0f, Model.position.z); t2.rotation = Quaternion.identity; t2.localScale = Vector3.one;
        solid2D.pathCount = paths.Count;
        for (int i = 0; i < paths.Count; i++) solid2D.SetPath(i, paths[i]);
        builtVersion = Version; builtHash = Hash();
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.EditorUtility.SetDirty(solid2D);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
        }
#endif
    }

    // delete leftover copies of the _Solid2D objects (they turn into invisible walls)
    void CleanUpOldShapes()
    {
        if (!gameObject.scene.IsValid()) return;
        var owners = new HashSet<string>(); var inUse = new HashSet<PolygonCollider2D>();
        foreach (var s in FindObjectsByType<SolidMapCollision>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        { owners.Add(s.name + "_Solid2D"); if (s != this && s.solid2D) inUse.Add(s.solid2D); }
        string mine = name + "_Solid2D";
        foreach (var go in gameObject.scene.GetRootGameObjects())
        {
            if (!go.name.EndsWith("_Solid2D")) continue;
            var pc = go.GetComponent<PolygonCollider2D>();
            if (!pc || inUse.Contains(pc)) continue;
            if (go.name == mine)
            {
                if (!solid2D) { solid2D = pc; continue; }
                if (pc == solid2D) continue;
            }
            else if (owners.Contains(go.name)) continue;
            if (Application.isPlaying) Destroy(go); else DestroyImmediate(go);
        }
    }

    static void Stamp(byte[] g, int W, int H, float ax, float ay, float bx, float by)
    {
        float len = Mathf.Max(Mathf.Abs(bx - ax), Mathf.Abs(by - ay));
        int steps = Mathf.Max(1, Mathf.CeilToInt(len * 2f));
        for (int s = 0; s <= steps; s++)
        {
            float t = s / (float)steps;
            int x = (int)Mathf.Floor(ax + (bx - ax) * t), y = (int)Mathf.Floor(ay + (by - ay) * t);
            if (x >= 0 && x < W && y >= 0 && y < H) g[y * W + x] = 1;
        }
    }

    // walk the edges between solid and empty cells into loops
    static List<List<Vector2Int>> Trace(byte[] g, int W, int H)
    {
        int VW = W + 1;
        var outA = new Dictionary<int, int>(); var outB = new Dictionary<int, int>();
        System.Func<int, int, bool> S = (x, y) => x >= 0 && y >= 0 && x < W && y < H && g[y * W + x] != 0;
        System.Action<int, int, int, int> Edge = (x0, y0, x1, y1) =>
        {
            int a = y0 * VW + x0, b = y1 * VW + x1;
            if (!outA.ContainsKey(a)) outA[a] = b; else outB[a] = b;
        };
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                if (g[y * W + x] == 0) continue;
                if (!S(x, y - 1)) Edge(x, y, x + 1, y);
                if (!S(x + 1, y)) Edge(x + 1, y, x + 1, y + 1);
                if (!S(x, y + 1)) Edge(x + 1, y + 1, x, y + 1);
                if (!S(x - 1, y)) Edge(x, y + 1, x, y);
            }
        var used = new HashSet<long>();
        var loops = new List<List<Vector2Int>>();
        foreach (var kv in outA)
        {
            int start = kv.Key;
            foreach (int first in new[] { kv.Value, outB.TryGetValue(start, out int fb) ? fb : -1 })
            {
                if (first < 0 || used.Contains(((long)start << 32) | (uint)first)) continue;
                var loop = new List<Vector2Int>();
                int prev = start, cur = first;
                used.Add(((long)start << 32) | (uint)first);
                loop.Add(new Vector2Int(start % VW, start / VW));
                int guard = 0;
                while (cur != start && guard++ < 50_000_000)
                {
                    loop.Add(new Vector2Int(cur % VW, cur / VW));
                    int dx = cur % VW - prev % VW, dy = cur / VW - prev / VW;
                    int best = -1; int bestTurn = int.MinValue;
                    for (int k = 0; k < 2; k++)
                    {
                        int nb;
                        if (k == 0) { if (!outA.TryGetValue(cur, out nb)) continue; }
                        else { if (!outB.TryGetValue(cur, out nb)) continue; }
                        if (used.Contains(((long)cur << 32) | (uint)nb)) continue;
                        int ex = nb % VW - cur % VW, ey = nb / VW - cur / VW;
                        int turn = dx * ey - dy * ex;
                        if (turn > bestTurn) { bestTurn = turn; best = nb; }
                    }
                    if (best < 0) break;
                    used.Add(((long)cur << 32) | (uint)best);
                    prev = cur; cur = best;
                }
                if (cur == start && loop.Count >= 4) loops.Add(loop);
            }
        }
        return loops;
    }

    static List<Vector2> SimplifyClosed(List<Vector2Int> loop, float tol)
    {
        int n = loop.Count;
        int far = 0; float fd = -1f;
        for (int i = 0; i < n; i++) { float d = (loop[i] - loop[0]).sqrMagnitude; if (d > fd) { fd = d; far = i; } }
        var a = new List<Vector2>(); for (int i = 0; i <= far; i++) a.Add(loop[i]);
        var b = new List<Vector2>(); for (int i = far; i <= n; i++) b.Add(loop[i % n]);
        var ra = Simplify(a, tol); var rb = Simplify(b, tol);
        ra.RemoveAt(ra.Count - 1); rb.RemoveAt(rb.Count - 1);
        ra.AddRange(rb);
        return ra;
    }

    static List<Vector2> Tidy(List<Vector2> pts, float minGap)
    {
        var r = new List<Vector2>();
        foreach (var p in pts) if (r.Count == 0 || (p - r[r.Count - 1]).magnitude >= minGap) r.Add(p);
        while (r.Count > 3 && (r[0] - r[r.Count - 1]).magnitude < minGap) r.RemoveAt(r.Count - 1);
        return r;
    }

    static List<Vector2> Simplify(List<Vector2> pts, float tol)
    {
        int n = pts.Count;
        if (n < 3) return new List<Vector2>(pts);
        var keep = new bool[n]; keep[0] = keep[n - 1] = true;
        var stack = new Stack<(int, int)>(); stack.Push((0, n - 1));
        while (stack.Count > 0)
        {
            var (s, e) = stack.Pop();
            if (e <= s + 1) continue;
            Vector2 A = pts[s], AB = pts[e] - A; float len = AB.magnitude;
            float maxD = -1f; int idx = -1;
            for (int i = s + 1; i < e; i++)
            {
                Vector2 AP = pts[i] - A;
                float d = len < 1e-6f ? AP.magnitude : Mathf.Abs(AB.x * AP.y - AB.y * AP.x) / len;
                if (d > maxD) { maxD = d; idx = i; }
            }
            if (maxD > tol) { keep[idx] = true; stack.Push((s, idx)); stack.Push((idx, e)); }
        }
        var r = new List<Vector2>();
        for (int i = 0; i < n; i++) if (keep[i]) r.Add(pts[i]);
        return r;
    }

    // ---------------- border

    void BuildBorder()
    {
        bool any = false; Bounds all = new Bounds();
        foreach (var s in FindObjectsByType<SolidMapCollision>(FindObjectsSortMode.None))
        {
            if (!s.solid2D) continue;
            if (!any) { all = s.solid2D.bounds; any = true; } else all.Encapsulate(s.solid2D.bounds);
        }
        if (!any) return;

        // catch floor goes at the lowest point of the floor's top
        float floorTop = all.min.y;
        float lowest = float.MaxValue; var fb = solid2D.bounds;
        for (float x = fb.min.x + 0.05f; x < fb.max.x; x += 0.1f)
            foreach (var h in Physics2D.RaycastAll(new Vector2(x, fb.max.y + 1f), Vector2.down, fb.size.y + 2f))
                if (h.collider == solid2D) { lowest = Mathf.Min(lowest, h.point.y); break; }
        if (lowest < float.MaxValue) floorTop = lowest;
        floorTop += catchFloorOffset;

        float left = all.min.x - borderMargin, right = all.max.x + borderMargin;
        float top = all.max.y + borderAboveTop, bottom = all.min.y - 5f;
        float z = solid2D.transform.position.z;
        var mat = new PhysicsMaterial2D("Border") { friction = rockGrip, bounciness = 0f };
        Box("Border_Left", new Vector2(left - borderThickness * 0.5f, (bottom + top) * 0.5f), new Vector2(borderThickness, top - bottom), z, mat);
        Box("Border_Right", new Vector2(right + borderThickness * 0.5f, (bottom + top) * 0.5f), new Vector2(borderThickness, top - bottom), z, mat);
        if (catchFloor) Box("Border_Floor", new Vector2((left + right) * 0.5f, (bottom + floorTop) * 0.5f), new Vector2(right - left + 2f * borderThickness, floorTop - bottom), z, mat);
    }

    static void Box(string n, Vector2 c, Vector2 size, float z, PhysicsMaterial2D mat)
    {
        var go = new GameObject(n);
        go.transform.position = new Vector3(c.x, c.y, z);
        var b = go.AddComponent<BoxCollider2D>(); b.size = size; b.sharedMaterial = mat;
    }

    // ---------------- debug lines

    void DrawOutline()
    {
        var cam = Camera.main;
        float z = Model.position.z;
        bool any = false; Bounds mb = default(Bounds);
        foreach (var r in Model.GetComponentsInChildren<Renderer>())
        { if (r is LineRenderer) continue; if (!any) { mb = r.bounds; any = true; } else mb.Encapsulate(r.bounds); }
        if (any && cam) z = cam.transform.position.z > mb.center.z ? mb.max.z + 0.05f : mb.min.z - 0.05f;
        var sh = Shader.Find("Sprites/Default");
        if (!sh) sh = Shader.Find("Universal Render Pipeline/Unlit");
        var mat = new Material(sh) { color = outlineColor };
        var root = new GameObject(name + "_OutlineDebug").transform;
        for (int i = 0; i < solid2D.pathCount; i++)
        {
            var path = solid2D.GetPath(i);
            var go = new GameObject("shape " + i); go.transform.SetParent(root, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true; lr.loop = true; lr.sharedMaterial = mat;
            lr.startColor = lr.endColor = outlineColor;
            lr.startWidth = lr.endWidth = outlineWidth;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; lr.receiveShadows = false;
            lr.positionCount = path.Length;
            Vector3 off = solid2D.transform.position;
            for (int j = 0; j < path.Length; j++) lr.SetPosition(j, new Vector3(path[j].x + off.x, path[j].y + off.y, z));
        }
    }
}
