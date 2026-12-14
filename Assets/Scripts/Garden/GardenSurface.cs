using System.Collections.Generic;
using UnityEngine;

public class GardenSurface
{
    const float TAU = Mathf.PI * 2f;

    class Blob
    {
        public float x, y, r, sq;
        public int ci;
        public bool contour, ring;
        public float[,] h;
    }

    class Lens
    {
        public float x, y, len, ang, wid;
    }

    readonly List<Blob> blobs = new List<Blob>();
    readonly List<Lens> lenses = new List<Lens>();
    readonly List<Vector2> pts = new List<Vector2>();

    static float F(System.Random r)
    {
        return (float)r.NextDouble();
    }

    public void Build()
    {
        blobs.Clear();
        lenses.Clear();
        System.Random r = new System.Random(7);
        float[,] b = { { 180, 150, 118, 0, 1 }, { 790, 128, 92, 1, 0 }, { 655, 430, 132, 2, 1 }, { 115, 452, 78, 1, 0 }, { 468, 300, 52, 0, 0 } };
        for (int i = 0; i < b.GetLength(0); i++) blobs.Add(MakeBlob(r, b[i, 0], b[i, 1], b[i, 2], (int)b[i, 3], b[i, 4] > 0f, false));
        float[,] l = { { 300, 300, 260, 0.35f }, { 560, 210, 190, -0.5f }, { 820, 470, 150, 0.2f }, { 60, 260, 120, 1.3f } };
        for (int i = 0; i < l.GetLength(0); i++) lenses.Add(new Lens { x = l[i, 0], y = l[i, 1], len = l[i, 2], ang = l[i, 3], wid = 6f + F(r) * 8f });
    }

    Blob MakeBlob(System.Random r, float x, float y, float rad, int ci, bool contour, bool ring)
    {
        Blob b = new Blob { x = x, y = y, r = rad, ci = ci, contour = contour, ring = ring, sq = 0.62f + F(r) * 0.45f, h = new float[4, 3] };
        for (int k = 0; k < 4; k++)
        {
            int kk = k + 2;
            b.h[k, 0] = kk;
            b.h[k, 1] = (0.05f + F(r) * 0.14f) / (kk - 1) * 1.7f;
            b.h[k, 2] = F(r) * TAU;
        }
        return b;
    }

    public void AddRing(System.Random r)
    {
        for (int i = 0; i < 22; i++)
        {
            float a = F(r) * TAU, d = 650f + F(r) * 1100f;
            blobs.Add(MakeBlob(r, 480f + Mathf.Cos(a) * d, 270f + Mathf.Sin(a) * d * 0.62f, 90f + F(r) * 170f, i % 3, i % 3 == 0, true));
        }
    }

    void BlobPoints(Blob b, float sc, float t, GardenField f)
    {
        pts.Clear();
        for (int i = 0; i < 72; i++)
        {
            float a = i / 72f * TAU, rr = 1f;
            for (int k = 0; k < 4; k++) rr += b.h[k, 1] * Mathf.Sin(b.h[k, 0] * a + b.h[k, 2] + t * 0.05f);
            rr *= b.r * sc;
            float x = b.x + Mathf.Cos(a) * rr, y = b.y + Mathf.Sin(a) * rr * b.sq;
            f.Sample(x, y);
            pts.Add(new Vector2(x + f.FX, y + f.FY));
        }
    }

    public void Draw(GardenDraw d, GardenField f, GardenPalette pal, float t, float p, float alpha)
    {
        d.Rect(0f, 0f, EdgesSpace.W, EdgesSpace.H, pal.Stage(GardenPalette.Bg, 0, p, alpha));
        foreach (Blob b in blobs)
        {
            BlobPoints(b, 1f, t, f);
            d.FillFrom(b.x, b.y, pts, pal.Stage(GardenPalette.Blobs, b.ci, p, alpha));
        }
        Color32 line = pal.Stage(GardenPalette.Line, 0, p, alpha);
        foreach (Blob b in blobs)
        {
            if (!b.contour) continue;
            BlobPoints(b, 1.2f, t, f);
            d.Polyline(pts, b.ring ? 3f : 1.4f, line, true);
            if (b.ring) continue;
            BlobPoints(b, 0.58f, t, f);
            d.Polyline(pts, 1.4f, line, true);
        }
        foreach (Lens l in lenses)
        {
            float c = Mathf.Cos(l.ang), s = Mathf.Sin(l.ang), hx = c * l.len / 2f, hy = s * l.len / 2f;
            f.Sample(l.x, l.y);
            float x = l.x + f.FX, y = l.y + f.FY;
            pts.Clear();
            for (int i = 0; i <= 12; i++)
            {
                float u = i / 12f, w = 4f * u * (1f - u) * l.wid * 0.5f;
                pts.Add(new Vector2(x - hx + 2f * hx * u - s * w, y - hy + 2f * hy * u + c * w));
            }
            for (int i = 11; i > 0; i--)
            {
                float u = i / 12f, w = 4f * u * (1f - u) * l.wid * 0.5f;
                pts.Add(new Vector2(x - hx + 2f * hx * u + s * w, y - hy + 2f * hy * u - c * w));
            }
            d.FillFrom(x, y, pts, line);
        }
    }
}
