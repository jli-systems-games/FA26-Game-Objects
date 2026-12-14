using System.Collections.Generic;
using UnityEngine;

public class EdgesBody : MonoBehaviour
{
    const int N = 21;

    [System.NonSerialized] public float[] x, y, ph, lr;
    [System.NonSerialized] public int[] la, lb, tP, tL, tAlt, tAl, tX;
    [System.NonSerialized] public bool[] lon;
    [System.NonSerialized] public int linkCount, triCount;

    float[] px, py, rx, ry;
    int[] border;

    public void Build(Rect area)
    {
        System.Random r = new System.Random(11);
        int n = N * N;
        x = new float[n]; y = new float[n]; px = new float[n]; py = new float[n];
        rx = new float[n]; ry = new float[n]; ph = new float[n];
        float sx = area.width / (N - 1), sy = area.height / (N - 1);
        for (int j = 0; j < N; j++)
        {
            for (int i = 0; i < N; i++)
            {
                float vx = area.x + i * sx;
                float vy = area.y + j * sy;
                if (i == 0 || j == 0 || i == N - 1 || j == N - 1)
                {
                    vx += ((float)r.NextDouble() - 0.5f) * 3f;
                    vy += ((float)r.NextDouble() - 0.5f) * 3f;
                }
                int k = j * N + i;
                x[k] = px[k] = rx[k] = vx;
                y[k] = py[k] = ry[k] = vy;
                ph[k] = (float)r.NextDouble() * 6.28f;
            }
        }

        List<int> a = new List<int>(), b = new List<int>();
        Dictionary<long, int> map = new Dictionary<long, int>();
        void Add(int p, int q)
        {
            map[(long)p * 100000 + q] = a.Count;
            a.Add(p);
            b.Add(q);
        }
        int L(int p, int q)
        {
            return map[(long)p * 100000 + q];
        }
        for (int j = 0; j < N; j++)
        {
            for (int i = 0; i < N; i++)
            {
                int id = j * N + i;
                if (i < N - 1) Add(id, id + 1);
                if (j < N - 1) Add(id, id + N);
                if (i < N - 1 && j < N - 1) { Add(id, id + N + 1); Add(id + 1, id + N); }
            }
        }
        linkCount = a.Count;
        la = a.ToArray();
        lb = b.ToArray();
        lr = new float[linkCount];
        lon = new bool[linkCount];
        for (int k = 0; k < linkCount; k++)
        {
            float dx = x[lb[k]] - x[la[k]], dy = y[lb[k]] - y[la[k]];
            lr[k] = Mathf.Sqrt(dx * dx + dy * dy);
            lon[k] = true;
        }

        triCount = (N - 1) * (N - 1) * 2;
        tP = new int[triCount * 3]; tL = new int[triCount * 3]; tAlt = new int[triCount * 3]; tAl = new int[triCount * 3]; tX = new int[triCount];
        int t = 0;
        for (int j = 0; j < N - 1; j++)
        {
            for (int i = 0; i < N - 1; i++)
            {
                int pa = j * N + i, pb = pa + 1, pc = pa + N + 1, pd = pa + N;
                int ab = L(pa, pb), bc = L(pb, pc), dc = L(pd, pc), ad = L(pa, pd), ac = L(pa, pc), bd = L(pb, pd);
                SetTri(t++, pa, pb, pc, ab, bc, ac, pa, pb, pd, ab, bd, ad, ac);
                SetTri(t++, pa, pc, pd, ac, dc, ad, pb, pc, pd, bc, dc, bd, ac);
            }
        }

        List<int> bo = new List<int>();
        for (int i = 0; i < N; i++) bo.Add(i);
        for (int j = 1; j < N; j++) bo.Add(j * N + N - 1);
        for (int i = N - 2; i >= 0; i--) bo.Add((N - 1) * N + i);
        for (int j = N - 2; j > 0; j--) bo.Add(j * N);
        border = bo.ToArray();
    }

    void SetTri(int t, int p0, int p1, int p2, int l0, int l1, int l2, int a0, int a1, int a2, int m0, int m1, int m2, int cross)
    {
        tP[t * 3] = p0; tP[t * 3 + 1] = p1; tP[t * 3 + 2] = p2;
        tL[t * 3] = l0; tL[t * 3 + 1] = l1; tL[t * 3 + 2] = l2;
        tAlt[t * 3] = a0; tAlt[t * 3 + 1] = a1; tAlt[t * 3 + 2] = a2;
        tAl[t * 3] = m0; tAl[t * 3 + 1] = m1; tAl[t * 3 + 2] = m2;
        tX[t] = cross;
    }

    public bool Inside(float qx, float qy)
    {
        bool c = false;
        for (int i = 0, j = border.Length - 1; i < border.Length; j = i++)
        {
            float ax = rx[border[i]], ay = ry[border[i]], bx = rx[border[j]], by = ry[border[j]];
            if ((ay > qy) != (by > qy) && qx < (bx - ax) * (qy - ay) / (by - ay) + ax) c = !c;
        }
        return c;
    }

    public void Slit(Vector2 tip, float ang)
    {
        float c = Mathf.Cos(ang), s = Mathf.Sin(ang);
        for (int k = 0; k < linkCount; k++)
        {
            if (!lon[k]) continue;
            float mx = (x[la[k]] + x[lb[k]]) * 0.5f - tip.x, my = (y[la[k]] + y[lb[k]]) * 0.5f - tip.y;
            float u = mx * c + my * s, v = -mx * s + my * c;
            if (u > -6f && u < 36f && Mathf.Abs(v) < 7f) lon[k] = false;
        }
    }

    public void Stir(Vector2 tip, float ang, float dA)
    {
        if (Mathf.Abs(dA) < 0.00001f) return;
        float c = Mathf.Cos(ang), s = Mathf.Sin(ang);
        for (int i = 0; i < x.Length; i++)
        {
            float dx = x[i] - tip.x, dy = y[i] - tip.y, u = -(dx * c + dy * s), v = -dx * s + dy * c;
            float al = Mathf.Clamp(u, 0f, EdgesBlade.Length), dl2 = (u - al) * (u - al) + v * v;
            float w = Mathf.Exp(-dl2 / 6050f) + 0.12f * Mathf.Exp(-Mathf.Sqrt(dx * dx + dy * dy) / 160f);
            float a = dA * w, ca = Mathf.Cos(a), sa = Mathf.Sin(a);
            x[i] = tip.x + dx * ca - dy * sa;
            y[i] = tip.y + dx * sa + dy * ca;
        }
    }

    public int Step(EdgesBlade blade, float deform, float stir)
    {
        int mode = blade.Mode;
        Vector2 tip = blade.Tip;
        float ang = blade.Angle;
        float soft = EdgesSpace.Smooth(Mathf.Clamp01(deform / 0.35f)), frac = EdgesSpace.Smooth(Mathf.Clamp01((deform - 0.3f) / 0.5f));
        float kRest = Mathf.Lerp(0.07f, 0.014f, soft), kLink = Mathf.Lerp(0.95f, 0.5f, soft);
        float brk = mode == EdgesBlade.Contact ? 9f : mode == EdgesBlade.In ? Mathf.Lerp(2.3f, 1.38f, frac) : Mathf.Lerp(2.6f, 1.6f, frac);
        int n = x.Length;

        for (int i = 0; i < n; i++)
        {
            float vx = (x[i] - px[i]) * 0.84f, vy = (y[i] - py[i]) * 0.84f;
            px[i] = x[i];
            py[i] = y[i];
            x[i] += vx + (rx[i] - x[i]) * kRest;
            y[i] += vy + (ry[i] - y[i]) * kRest;
        }

        int broke = 0;
        for (int it = 0; it < 4; it++)
        {
            for (int k = 0; k < linkCount; k++)
            {
                if (!lon[k]) continue;
                int a = la[k], b = lb[k];
                float dx = x[b] - x[a], dy = y[b] - y[a], d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d < 0.001f) d = 0.001f;
                if (d > lr[k] * brk) { lon[k] = false; broke++; continue; }
                float q = 0.5f * kLink * (d - lr[k]) / d;
                x[a] += dx * q; y[a] += dy * q;
                x[b] -= dx * q; y[b] -= dy * q;
            }
            Push(mode, tip, ang);
        }

        if (mode == EdgesBlade.In)
        {
            float cl = 40f + frac * 170f, qx = tip.x - Mathf.Cos(ang) * cl, qy = tip.y - Mathf.Sin(ang) * cl;
            for (int k = 0; k < linkCount; k++)
            {
                if (lon[k] && Cross(x[la[k]], y[la[k]], x[lb[k]], y[lb[k]], tip.x, tip.y, qx, qy)) { lon[k] = false; broke++; }
            }
            float pl = 0.002f + deform * 0.01f + stir * 0.05f;
            for (int i = 0; i < n; i++)
            {
                rx[i] += (x[i] - rx[i]) * pl;
                ry[i] += (y[i] - ry[i]) * pl;
            }
        }

        for (int i = 0; i < n; i++)
        {
            x[i] = Mathf.Clamp(x[i], 4f, EdgesSpace.W - 4f);
            y[i] = Mathf.Clamp(y[i], 4f, EdgesSpace.H - 4f);
        }
        return broke;
    }

    void Push(int mode, Vector2 tip, float ang)
    {
        float c = Mathf.Cos(ang), s = Mathf.Sin(ang);
        if (mode == EdgesBlade.Contact)
        {
            for (int i = 0; i < x.Length; i++)
            {
                float dx = x[i] - tip.x, dy = y[i] - tip.y, ah = dx * c + dy * s, v = -dx * s + dy * c;
                if (ah < 5f && ah > -70f)
                {
                    float f = Mathf.Exp(-(v * v) / 1800f);
                    if (f > 0.02f)
                    {
                        float q = (5f - ah) * f * 0.5f;
                        x[i] += c * q;
                        y[i] += s * q;
                    }
                }
            }
        }
        else if (mode == EdgesBlade.In)
        {
            for (int i = 0; i < x.Length; i++)
            {
                float dx = x[i] - tip.x, dy = y[i] - tip.y, u = -(dx * c + dy * s), v = -dx * s + dy * c;
                if (u > -3f && u < EdgesBlade.Length)
                {
                    float hw = EdgesBlade.Half * Mathf.Max(0f, u) / EdgesBlade.Length + 2.5f;
                    if (Mathf.Abs(v) < hw)
                    {
                        float q = ((v >= 0f ? 1f : -1f) * hw - v) * 0.7f;
                        x[i] += -s * q;
                        y[i] += c * q;
                    }
                }
            }
        }
    }

    static float Orient(float ax, float ay, float bx, float by, float cx, float cy)
    {
        return (bx - ax) * (cy - ay) - (by - ay) * (cx - ax);
    }

    static bool Cross(float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy)
    {
        return Orient(ax, ay, bx, by, cx, cy) * Orient(ax, ay, bx, by, dx, dy) < 0f
            && Orient(cx, cy, dx, dy, ax, ay) * Orient(cx, cy, dx, dy, bx, by) < 0f;
    }
}
