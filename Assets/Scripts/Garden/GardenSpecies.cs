using System.Collections.Generic;
using UnityEngine;

public class Growth
{
    public int type;
    public float x, y, r, rot, ph, born, health = 1f, hit, dying = -1f;
    public Color32[] cols = new Color32[3];
    public float[] s = new float[6];
    public List<float[]> A = new List<float[]>();
    public List<float[]> B = new List<float[]>();
}

public static class GardenSpecies
{
    public const int Count = 10;
    const float TAU = Mathf.PI * 2f;
    static readonly List<Vector2> pts = new List<Vector2>();

    static float F(System.Random r)
    {
        return (float)r.NextDouble();
    }

    public static int Pick(System.Random r, float colorP)
    {
        float late = Mathf.Clamp01(colorP * 1.2f), sum = 0f;
        float[] w = new float[Count];
        for (int i = 0; i < Count; i++)
        {
            w[i] = i >= 4 && i != 5 && i != 6 && i != 7 ? 1f + late * 1.5f : 1.2f - late * 0.3f;
            sum += w[i];
        }
        float v = F(r) * sum;
        for (int i = 0; i < Count; i++)
        {
            v -= w[i];
            if (v <= 0f) return i;
        }
        return Count - 1;
    }

    public static void Generate(Growth g, System.Random r)
    {
        switch (g.type)
        {
            case 0:
                {
                    int n = 7 + (int)(F(r) * 4);
                    for (int i = 0; i < n; i++) g.A.Add(new[] { i / (float)n * TAU + F(r) * 0.4f, 0.2f + F(r) * 0.16f });
                    int m = 5 + (int)(F(r) * 6);
                    for (int i = 0; i < m; i++) g.B.Add(new[] { F(r) * TAU, 0.55f + F(r) * 0.5f, 0.05f + F(r) * 0.06f });
                    break;
                }
            case 1:
                Fork(g, r, 0f, 0.8f, -Mathf.PI / 2f + (F(r) - 0.5f) * 0.5f, 0.55f, F(r) < 0.5f ? 2 : 3);
                break;
            case 2:
                {
                    g.s[0] = 0.16f + F(r) * 0.1f;
                    int n = 2 + (int)(F(r) * 2);
                    for (int i = 0; i < n; i++) g.A.Add(new[] { 0.55f + F(r) * 0.4f, 0.16f + F(r) * 0.26f, F(r) * Mathf.PI, (F(r) - 0.5f) * 1.6f, F(r) * TAU, 0.05f + F(r) * 0.06f });
                    break;
                }
            case 3:
                {
                    int n = 3 + (int)(F(r) * 3);
                    for (int i = 0; i < n; i++) g.A.Add(new[] { (i - (n - 1) / 2f) * 0.16f, 0.06f + F(r) * 0.22f, 1f + F(r) * 2.5f, F(r) * TAU, 1.1f + F(r) * 0.6f, 0.03f + F(r) * 0.04f, (int)(F(r) * 3) });
                    break;
                }
            case 4:
                {
                    int n = 5 + (int)(F(r) * 3);
                    float a = 0f;
                    for (int i = 0; i < n; i++)
                    {
                        a += TAU / n * (0.6f + F(r) * 0.8f);
                        g.A.Add(new[] { a, i % 2 == 1 ? 0.3f + F(r) * 0.25f : 0.7f + F(r) * 0.35f });
                    }
                    g.s[0] = (F(r) - 0.5f) * 0.25f;
                    g.s[1] = (F(r) - 0.5f) * 0.25f;
                    g.s[2] = (int)(F(r) * n);
                    g.s[3] = (int)(F(r) * n);
                    break;
                }
            case 5:
                g.s[0] = 10 + (int)(F(r) * 8);
                g.s[1] = 0.12f + F(r) * 0.14f;
                g.s[2] = F(r) * TAU;
                break;
            case 6:
                {
                    g.s[0] = 0.42f + F(r) * 0.2f;
                    int n = 4 + (int)(F(r) * 4);
                    for (int i = 0; i < n; i++) g.A.Add(new[] { 0.6f + F(r) * 0.6f, F(r) * TAU });
                    break;
                }
            case 7:
                {
                    int m = 6 + (int)(F(r) * 7), tries = 0;
                    while (g.A.Count < m && tries++ < 200)
                    {
                        float rr = 0.07f + F(r) * 0.22f, a = F(r) * TAU, d = F(r) * 0.75f, x = Mathf.Cos(a) * d, y = Mathf.Sin(a) * d;
                        bool ok = true;
                        foreach (float[] c in g.A)
                        {
                            if (Mathf.Sqrt((c[0] - x) * (c[0] - x) + (c[1] - y) * (c[1] - y)) <= c[2] + rr * 0.6f) { ok = false; break; }
                        }
                        if (ok) g.A.Add(new[] { x, y, rr, (int)(F(r) * 3) });
                    }
                    break;
                }
            case 8:
                {
                    g.s[0] = 2f + F(r) * 1.5f;
                    g.s[1] = F(r) < 0.5f ? 1f : -1f;
                    g.s[2] = F(r) * TAU;
                    int n = 3 + (int)(F(r) * 4);
                    for (int i = 0; i < n; i++) g.A.Add(new[] { 0.2f + F(r) * 0.75f });
                    break;
                }
            default:
                {
                    for (int i = 0; i < 4; i++) g.A.Add(new[] { 3 + (int)(F(r) * 8), F(r) * 0.14f, F(r) * TAU });
                    g.s[0] = 7 + (int)(F(r) * 6);
                    g.s[1] = 0.16f + F(r) * 0.18f;
                    for (int i = 0; i < 3; i++) g.B.Add(new[] { 2 + (int)(F(r) * 5), F(r) * 0.2f, F(r) * TAU });
                    break;
                }
        }
    }

    static void Fork(Growth g, System.Random r, float x, float y, float a, float len, int d)
    {
        float bend = (F(r) - 0.5f) * 0.9f, ex = x + Mathf.Cos(a) * len, ey = y + Mathf.Sin(a) * len;
        g.A.Add(new[] { x, y, x + Mathf.Cos(a + bend) * len * 0.5f, y + Mathf.Sin(a + bend) * len * 0.5f, ex, ey, d + 1 });
        if (d > 0)
        {
            int n = F(r) < 0.35f ? 3 : 2;
            for (int i = 0; i < n; i++) Fork(g, r, ex, ey, a + (i - (n - 1) / 2f) * (0.55f + F(r) * 0.45f), len * (0.6f + F(r) * 0.22f), d - 1);
        }
        else g.B.Add(new[] { ex, ey, 0.07f + F(r) * 0.07f, 1 + (int)(F(r) * 2) });
    }

    static void Curve(float x0, float y0, float cx, float cy, float x1, float y1, int n)
    {
        for (int i = 0; i <= n; i++)
        {
            float t = i / (float)n, u = 1f - t;
            pts.Add(new Vector2(u * u * x0 + 2f * u * t * cx + t * t * x1, u * u * y0 + 2f * u * t * cy + t * t * y1));
        }
    }

    static void Polar(float r, List<float[]> h, float t, float spikeK, float spikeA)
    {
        pts.Clear();
        for (int i = 0; i < 80; i++)
        {
            float a = i / 80f * TAU, rr = 1f;
            foreach (float[] k in h) rr += k[1] * Mathf.Sin(k[0] * a + k[2] + t * 0.3f);
            if (spikeA > 0f) rr += spikeA * Mathf.Pow(Mathf.Abs(Mathf.Sin(spikeK * a / 2f + t * 0.2f)), 3f);
            rr *= r;
            pts.Add(new Vector2(Mathf.Cos(a) * rr, Mathf.Sin(a) * rr));
        }
    }

    public static void Draw(GardenDraw d, Growth g, float r, float t)
    {
        Color32 c0 = g.cols[0], c1 = g.cols[1], c2 = g.cols[2];
        Color32[] c = g.cols;
        switch (g.type)
        {
            case 0:
                {
                    float lw = Mathf.Max(1.2f, r * 0.05f);
                    foreach (float[] y in g.B)
                    {
                        float a = y[0] + Mathf.Sin(t * 0.7f + g.ph) * 0.07f, x2 = Mathf.Cos(a) * y[1] * r, y2 = Mathf.Sin(a) * y[1] * r;
                        d.Line(0f, 0f, x2, y2, lw, c1);
                        d.Circle(x2, y2, y[2] * r, c2, 10);
                    }
                    pts.Clear();
                    foreach (float[] k in g.A) pts.Add(new Vector2(Mathf.Cos(k[0]) * k[1] * r, Mathf.Sin(k[0]) * k[1] * r));
                    d.FillFrom(0f, 0f, pts, c0);
                    break;
                }
            case 1:
                {
                    d.Rotate(Mathf.Sin(t * 0.6f + g.ph) * 0.06f);
                    foreach (float[] s in g.A)
                    {
                        pts.Clear();
                        Curve(s[0] * r, s[1] * r, s[2] * r, s[3] * r, s[4] * r, s[5] * r, 8);
                        d.Polyline(pts, Mathf.Max(1f, s[6] * r * 0.035f), c0, false, true);
                    }
                    foreach (float[] e in g.B) d.Circle(e[0] * r, e[1] * r, e[2] * r, c[(int)e[3]], 12);
                    break;
                }
            case 2:
                {
                    float lw = Mathf.Max(1f, r * 0.035f);
                    foreach (float[] o in g.A)
                    {
                        pts.Clear();
                        float ct = Mathf.Cos(o[2]), st = Mathf.Sin(o[2]);
                        for (int i = 0; i < 40; i++)
                        {
                            float a = i / 40f * TAU, x = Mathf.Cos(a) * o[0] * r, y = Mathf.Sin(a) * o[1] * r;
                            pts.Add(new Vector2(x * ct - y * st, x * st + y * ct));
                        }
                        d.Polyline(pts, lw, c1, true);
                    }
                    d.Circle(0f, 0f, g.s[0] * r, c0);
                    foreach (float[] o in g.A)
                    {
                        float a = o[4] + t * o[3], x = Mathf.Cos(a) * o[0] * r, y = Mathf.Sin(a) * o[1] * r, ct = Mathf.Cos(o[2]), st = Mathf.Sin(o[2]);
                        d.Circle(x * ct - y * st, x * st + y * ct, o[5] * r, c2, 10);
                    }
                    break;
                }
            case 3:
                {
                    foreach (float[] l in g.A)
                    {
                        pts.Clear();
                        for (int i = 0; i <= 28; i++)
                        {
                            float s = i / 28f;
                            pts.Add(new Vector2((l[0] + l[1] * s * Mathf.Sin(l[2] * TAU * s + l[3] + t * 1.2f)) * r, (0.6f - s * l[4]) * r));
                        }
                        float w = Mathf.Max(1f, l[5] * r);
                        d.Polyline(pts, w, c[(int)l[6]], false, true);
                        Vector2 e = pts[pts.Count - 1];
                        d.Circle(e.x, e.y, Mathf.Max(1.5f, w * 1.5f), c[((int)l[6] + 1) % 3], 10);
                    }
                    break;
                }
            case 4:
                {
                    pts.Clear();
                    foreach (float[] k in g.A) pts.Add(new Vector2(Mathf.Cos(k[0]) * k[1] * r, Mathf.Sin(k[0]) * k[1] * r));
                    int n = pts.Count;
                    Vector2 la = pts[(int)g.s[2]], lb = pts[((int)g.s[3] + 2) % n];
                    d.FillFrom(0f, 0f, pts, c0);
                    float ox = g.s[0] * r, oy = g.s[1] * r;
                    for (int i = 0; i < n; i++) pts[i] = new Vector2(pts[i].x * 0.42f + ox, pts[i].y * 0.42f + oy);
                    d.FillFrom(ox, oy, pts, c1);
                    d.Line(la.x, la.y, lb.x, lb.y, Mathf.Max(1f, r * 0.03f), c2);
                    break;
                }
            case 5:
                {
                    float o = 1f - Mathf.Pow(Mathf.Max(0f, Mathf.Sin(t * 0.8f + g.s[2])), 40f) * 0.9f, lw = Mathf.Max(1f, r * 0.03f);
                    int n = (int)g.s[0];
                    for (int i = 0; i < n; i++)
                    {
                        float a = i / (float)n * TAU, cx = Mathf.Cos(a), sy = Mathf.Sin(a);
                        d.Line(cx * 0.95f * r, sy * 0.66f * r, cx * (0.95f + g.s[1]) * r, sy * (0.66f + g.s[1]) * r, lw, c1);
                    }
                    pts.Clear();
                    Curve(-0.85f * r, 0f, 0f, -0.6f * r * o, 0.85f * r, 0f, 14);
                    Curve(0.85f * r, 0f, 0f, 0.6f * r * o, -0.85f * r, 0f, 14);
                    d.FillFrom(0f, 0f, pts, c0);
                    float ir = Mathf.Min(0.32f * r, 0.29f * r * o);
                    d.Circle(0f, 0f, ir, c1);
                    pts.Clear();
                    for (int i = 0; i < 24; i++)
                    {
                        float a = i / 24f * TAU;
                        pts.Add(new Vector2(Mathf.Cos(a) * ir * 0.62f, Mathf.Sin(a) * ir * 0.62f));
                    }
                    d.Polyline(pts, lw, c2, true);
                    d.Circle(0f, 0f, ir * 0.31f, c2, 12);
                    break;
                }
            case 6:
                {
                    float dm = g.s[0] * r, lw = Mathf.Max(1f, r * 0.03f);
                    int n = g.A.Count;
                    for (int i = 0; i < n; i++)
                    {
                        float x0 = (i / (float)(n - 1) - 0.5f) * dm * 1.6f;
                        pts.Clear();
                        for (int s = 0; s <= 16; s++)
                        {
                            float q = s / 16f;
                            pts.Add(new Vector2(x0 + Mathf.Sin(q * 5f + t * 2f + g.A[i][1]) * 0.09f * r * q, q * g.A[i][0] * r));
                        }
                        d.Polyline(pts, lw, c2, false, true);
                    }
                    pts.Clear();
                    for (int i = 0; i <= 20; i++)
                    {
                        float a = Mathf.PI + i / 20f * Mathf.PI;
                        pts.Add(new Vector2(Mathf.Cos(a) * dm, Mathf.Sin(a) * dm));
                    }
                    for (int i = 1; i < 8; i++) pts.Add(new Vector2(dm - i / 8f * 2f * dm, Mathf.Sin(i * Mathf.PI + t) * 0.05f * r + 0.04f * r));
                    d.FillFrom(0f, -dm * 0.35f, pts, c0);
                    pts.Clear();
                    for (int i = 0; i <= 14; i++)
                    {
                        float a = Mathf.PI * 1.08f + i / 14f * Mathf.PI * 0.84f;
                        pts.Add(new Vector2(Mathf.Cos(a) * dm * 0.58f, Mathf.Sin(a) * dm * 0.58f));
                    }
                    d.Polyline(pts, lw, c1);
                    break;
                }
            case 7:
                {
                    float lw = Mathf.Max(1f, r * 0.03f);
                    for (int i = 0; i < g.A.Count; i++)
                    {
                        float[] k = g.A[i];
                        float rr = k[2] * r * (1f + 0.05f * Mathf.Sin(t * 2f + i));
                        if ((int)k[3] == 2)
                        {
                            pts.Clear();
                            for (int j = 0; j < 24; j++)
                            {
                                float a = j / 24f * TAU;
                                pts.Add(new Vector2(k[0] * r + Mathf.Cos(a) * rr, k[1] * r + Mathf.Sin(a) * rr));
                            }
                            d.Polyline(pts, lw, c2, true);
                            d.Circle(k[0] * r, k[1] * r, rr * 0.3f, c2, 10);
                        }
                        else d.Circle(k[0] * r, k[1] * r, rr, c[(int)k[3]]);
                    }
                    break;
                }
            case 8:
                {
                    float rot = t * 0.3f * g.s[1], turns = g.s[0], dir = g.s[1];
                    pts.Clear();
                    pts.Add(Vector2.zero);
                    for (int i = 0; i <= 10; i++)
                    {
                        float a = g.s[2] + rot + i / 10f * 0.9f;
                        pts.Add(new Vector2(Mathf.Cos(a) * 0.6f * r, Mathf.Sin(a) * 0.6f * r));
                    }
                    d.Fill(pts, c1);
                    pts.Clear();
                    for (int i = 0; i <= 90; i++)
                    {
                        float s = i / 90f, a = s * turns * TAU * dir + rot, rr = (0.06f + s * 0.8f) * r;
                        pts.Add(new Vector2(Mathf.Cos(a) * rr, Mathf.Sin(a) * rr));
                    }
                    d.Polyline(pts, Mathf.Max(1f, r * 0.045f), c0, false, true);
                    foreach (float[] k in g.A)
                    {
                        float a = k[0] * turns * TAU * dir + rot, rr = (0.06f + k[0] * 0.8f) * r;
                        d.Circle(Mathf.Cos(a) * rr, Mathf.Sin(a) * rr, 0.055f * r, c2, 10);
                    }
                    break;
                }
            default:
                {
                    Polar(r * 0.55f, g.A, t, g.s[0], g.s[1]);
                    d.FillFrom(0f, 0f, pts, c0);
                    Polar(r * 0.24f, g.B, t * 1.4f, 0f, 0f);
                    d.FillFrom(0f, 0f, pts, c1);
                    for (int i = 0; i < 3; i++)
                    {
                        float a = g.ph + i * 2.1f;
                        d.Circle(Mathf.Cos(a) * r * 0.4f, Mathf.Sin(a) * r * 0.4f, r * 0.05f, c2, 10);
                    }
                    break;
                }
        }
    }
}
