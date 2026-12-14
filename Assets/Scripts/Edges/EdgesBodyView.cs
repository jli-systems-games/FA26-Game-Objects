using System.Collections.Generic;
using UnityEngine;

public class EdgesBodyView : MonoBehaviour
{
    public SpriteRenderer body;

    public Rect Area { get; private set; }

    EdgesBody sim;
    Mesh bodyMesh, ghostMesh, fiberMesh;
    MeshRenderer ghostRenderer;
    Vector3[] bodyVerts, ghostVerts;
    Color32[] bodyCols, ghostCols;
    Vector2[] uvs;
    Vector2 uvMin, uvMax;
    float[] jx, jy;
    readonly List<int> tris = new List<int>();
    readonly List<Vector3> fv = new List<Vector3>();
    readonly List<int> ft = new List<int>();
    readonly List<Color32> fc = new List<Color32>();
    readonly List<Vector2> fu = new List<Vector2>();

    public void Setup()
    {
        Bounds b = body.bounds;
        Vector2 tl = EdgesSpace.ToPx(new Vector3(b.min.x, b.max.y, 0f));
        Vector2 br = EdgesSpace.ToPx(new Vector3(b.max.x, b.min.y, 0f));
        Area = new Rect(tl.x, tl.y, br.x - tl.x, br.y - tl.y);

        Texture2D tex = body.sprite.texture;
        Rect tr = body.sprite.textureRect;
        uvMin = new Vector2(tr.xMin / tex.width, tr.yMin / tex.height);
        uvMax = new Vector2(tr.xMax / tex.width, tr.yMax / tex.height);

        Material mat = new Material(body.sharedMaterial);
        mat.mainTexture = tex;
        ghostMesh = MakeMesh("Body Echo", mat, body.sortingLayerID, body.sortingOrder - 1, out ghostRenderer);
        bodyMesh = MakeMesh("Body Mesh", mat, body.sortingLayerID, body.sortingOrder, out _);
        fiberMesh = MakeMesh("Body Fibers", mat, body.sortingLayerID, body.sortingOrder + 1, out _);
        body.enabled = false;
    }

    static Mesh MakeMesh(string name, Material mat, int layer, int order, out MeshRenderer rend)
    {
        GameObject go = new GameObject(name);
        MeshFilter f = go.AddComponent<MeshFilter>();
        rend = go.AddComponent<MeshRenderer>();
        rend.sharedMaterial = mat;
        rend.sortingLayerID = layer;
        rend.sortingOrder = order;
        Mesh mesh = new Mesh();
        mesh.MarkDynamic();
        f.mesh = mesh;
        return mesh;
    }

    public void Init(EdgesBody s)
    {
        sim = s;
        int n = s.x.Length, side = Mathf.RoundToInt(Mathf.Sqrt(n));
        bodyVerts = new Vector3[n];
        ghostVerts = new Vector3[n];
        bodyCols = new Color32[n];
        ghostCols = new Color32[n];
        jx = new float[n];
        jy = new float[n];
        uvs = new Vector2[n];
        for (int k = 0; k < n; k++)
        {
            float u = (k % side) / (float)(side - 1), v = 1f - (k / side) / (float)(side - 1);
            uvs[k] = new Vector2(Mathf.Lerp(uvMin.x, uvMax.x, u), Mathf.Lerp(uvMin.y, uvMax.y, v));
        }
        bodyMesh.Clear();
        ghostMesh.Clear();
        bodyMesh.vertices = bodyVerts;
        ghostMesh.vertices = ghostVerts;
        bodyMesh.uv = uvs;
        ghostMesh.uv = uvs;
    }

    public void Draw(float colorT, float deform, float stir, float vibration)
    {
        int n = sim.x.Length;
        float tm = Time.time * 1000f;
        for (int i = 0; i < n; i++)
        {
            jx[i] = Mathf.Sin(tm * 0.011f + sim.ph[i]) * vibration;
            jy[i] = Mathf.Cos(tm * 0.013f + sim.ph[i] * 1.3f) * vibration;
        }

        tris.Clear();
        for (int t = 0; t < sim.triCount; t++)
        {
            int b = t * 3;
            if (sim.lon[sim.tX[t]])
            {
                if (sim.lon[sim.tL[b]] && sim.lon[sim.tL[b + 1]] && sim.lon[sim.tL[b + 2]])
                {
                    tris.Add(sim.tP[b]); tris.Add(sim.tP[b + 2]); tris.Add(sim.tP[b + 1]);
                }
            }
            else if (sim.lon[sim.tAl[b]] && sim.lon[sim.tAl[b + 1]] && sim.lon[sim.tAl[b + 2]])
            {
                tris.Add(sim.tAlt[b]); tris.Add(sim.tAlt[b + 2]); tris.Add(sim.tAlt[b + 1]);
            }
        }

        Color32 bc = EdgesPalette.Get(EdgesPalette.Body, colorT);
        for (int i = 0; i < n; i++)
        {
            bodyVerts[i] = EdgesSpace.ToWorld(sim.x[i] + jx[i], sim.y[i] + jy[i]);
            bodyCols[i] = bc;
        }
        bodyMesh.vertices = bodyVerts;
        bodyMesh.colors32 = bodyCols;
        bodyMesh.SetTriangles(tris, 0);
        bodyMesh.RecalculateBounds();

        float mis = EdgesSpace.Smooth(Mathf.Clamp01((deform - 0.2f) / 0.6f));
        ghostRenderer.enabled = mis > 0.01f;
        if (ghostRenderer.enabled)
        {
            float ox = mis * 14f + stir * 50f, oy = -mis * 9f;
            Color32 gc = new Color32(227, 232, 95, (byte)(255f * (0.55f + 0.4f * mis)));
            for (int i = 0; i < n; i++)
            {
                ghostVerts[i] = EdgesSpace.ToWorld(sim.x[i] + jx[i] + ox, sim.y[i] + jy[i] + oy);
                ghostCols[i] = gc;
            }
            ghostMesh.vertices = ghostVerts;
            ghostMesh.colors32 = ghostCols;
            ghostMesh.SetTriangles(tris, 0);
            ghostMesh.RecalculateBounds();
        }

        DrawFibers();
    }

    void DrawFibers()
    {
        fv.Clear();
        ft.Clear();
        fc.Clear();
        fu.Clear();
        Color32 col = new Color32(48, 38, 52, 128);
        Vector2 mid = (uvMin + uvMax) * 0.5f;
        for (int k = 0; k < sim.linkCount; k++)
        {
            if (sim.lon[k]) continue;
            int a = sim.la[k], b = sim.lb[k];
            float ax = sim.x[a] + jx[a], ay = sim.y[a] + jy[a], bx = sim.x[b] + jx[b], by = sim.y[b] + jy[b];
            float dx = bx - ax, dy = by - ay, d = Mathf.Sqrt(dx * dx + dy * dy);
            if (d >= sim.lr[k] * 3.2f || d < 0.01f) continue;
            float nx = -dy / d * 0.6f, ny = dx / d * 0.6f;
            int v0 = fv.Count;
            fv.Add(EdgesSpace.ToWorld(ax + nx, ay + ny));
            fv.Add(EdgesSpace.ToWorld(bx + nx, by + ny));
            fv.Add(EdgesSpace.ToWorld(bx - nx, by - ny));
            fv.Add(EdgesSpace.ToWorld(ax - nx, ay - ny));
            for (int q = 0; q < 4; q++)
            {
                fc.Add(col);
                fu.Add(mid);
            }
            ft.Add(v0); ft.Add(v0 + 1); ft.Add(v0 + 2);
            ft.Add(v0); ft.Add(v0 + 2); ft.Add(v0 + 3);
        }
        fiberMesh.Clear();
        fiberMesh.SetVertices(fv);
        fiberMesh.SetColors(fc);
        fiberMesh.SetUVs(0, fu);
        fiberMesh.SetTriangles(ft, 0, true);
    }
}