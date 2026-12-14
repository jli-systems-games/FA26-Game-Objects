using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class GardenDraw : MonoBehaviour
{
    public Material material;
    public int sortingOrder = 0;

    Mesh mesh;
    readonly List<Vector3> verts = new List<Vector3>();
    readonly List<Color32> cols = new List<Color32>();
    readonly List<int> tris = new List<int>();
    readonly Stack<float[]> stack = new Stack<float[]>();
    readonly List<Vector2> tmp = new List<Vector2>();
    float ma = 1f, mb = 0f, mc = 0f, md = 1f, tx = 0f, ty = 0f;

    public void Init()
    {
        GameObject go = new GameObject("Garden Mesh");
        MeshFilter f = go.AddComponent<MeshFilter>();
        MeshRenderer r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.sortingOrder = sortingOrder;
        mesh = new Mesh();
        mesh.indexFormat = IndexFormat.UInt32;
        mesh.MarkDynamic();
        f.mesh = mesh;
    }

    public void Begin()
    {
        verts.Clear();
        cols.Clear();
        tris.Clear();
        stack.Clear();
        ResetMatrix();
    }

    public void End()
    {
        mesh.Clear();
        mesh.SetVertices(verts);
        mesh.SetColors(cols);
        mesh.SetTriangles(tris, 0, true);
    }

    public void ResetMatrix()
    {
        ma = 1f; mb = 0f; mc = 0f; md = 1f; tx = 0f; ty = 0f;
    }

    public void Push()
    {
        stack.Push(new[] { ma, mb, mc, md, tx, ty });
    }

    public void Pop()
    {
        float[] m = stack.Pop();
        ma = m[0]; mb = m[1]; mc = m[2]; md = m[3]; tx = m[4]; ty = m[5];
    }

    public void Translate(float x, float y)
    {
        tx += ma * x + mc * y;
        ty += mb * x + md * y;
    }

    public void Rotate(float a)
    {
        float c = Mathf.Cos(a), s = Mathf.Sin(a);
        float na = ma * c + mc * s, nb = mb * c + md * s, nc = -ma * s + mc * c, nd = -mb * s + md * c;
        ma = na; mb = nb; mc = nc; md = nd;
    }

    public void Scale(float s)
    {
        ma *= s; mb *= s; mc *= s; md *= s;
    }

    int V(float x, float y, Color32 c)
    {
        verts.Add(EdgesSpace.ToWorld(ma * x + mc * y + tx, mb * x + md * y + ty));
        cols.Add(c);
        return verts.Count - 1;
    }

    public void FillFrom(float cx, float cy, List<Vector2> pts, Color32 c)
    {
        int n = pts.Count;
        if (n < 3 || c.a == 0) return;
        int o = V(cx, cy, c);
        for (int i = 0; i < n; i++) V(pts[i].x, pts[i].y, c);
        for (int i = 0; i < n; i++)
        {
            tris.Add(o);
            tris.Add(o + 1 + i);
            tris.Add(o + 1 + (i + 1) % n);
        }
    }

    public void Fill(List<Vector2> pts, Color32 c)
    {
        int n = pts.Count;
        if (n < 3) return;
        float cx = 0f, cy = 0f;
        for (int i = 0; i < n; i++) { cx += pts[i].x; cy += pts[i].y; }
        FillFrom(cx / n, cy / n, pts, c);
    }

    public void Circle(float x, float y, float r, Color32 c, int seg = 18)
    {
        tmp.Clear();
        for (int i = 0; i < seg; i++)
        {
            float a = i * Mathf.PI * 2f / seg;
            tmp.Add(new Vector2(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r));
        }
        FillFrom(x, y, tmp, c);
    }

    public void Rect(float x0, float y0, float x1, float y1, Color32 c)
    {
        tmp.Clear();
        tmp.Add(new Vector2(x0, y0));
        tmp.Add(new Vector2(x1, y0));
        tmp.Add(new Vector2(x1, y1));
        tmp.Add(new Vector2(x0, y1));
        FillFrom((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, tmp, c);
    }

    public void Line(float x0, float y0, float x1, float y1, float w, Color32 c)
    {
        float dx = x1 - x0, dy = y1 - y0, l = Mathf.Sqrt(dx * dx + dy * dy);
        if (l < 0.0001f || c.a == 0) return;
        float nx = -dy / l * w * 0.5f, ny = dx / l * w * 0.5f;
        int o = V(x0 + nx, y0 + ny, c);
        V(x1 + nx, y1 + ny, c);
        V(x1 - nx, y1 - ny, c);
        V(x0 - nx, y0 - ny, c);
        tris.Add(o); tris.Add(o + 1); tris.Add(o + 2);
        tris.Add(o); tris.Add(o + 2); tris.Add(o + 3);
    }

    public void Polyline(List<Vector2> pts, float w, Color32 c, bool closed = false, bool round = false)
    {
        int n = pts.Count;
        for (int i = 1; i < n; i++) Line(pts[i - 1].x, pts[i - 1].y, pts[i].x, pts[i].y, w, c);
        if (closed && n > 2) Line(pts[n - 1].x, pts[n - 1].y, pts[0].x, pts[0].y, w, c);
        if (round && w > 2.5f)
        {
            for (int i = 0; i < n; i++) Circle(pts[i].x, pts[i].y, w * 0.5f, c, 8);
        }
    }
}
