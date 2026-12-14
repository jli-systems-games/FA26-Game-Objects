using System.Collections.Generic;
using UnityEngine;

public class GardenEnding
{
    public float cx = 480f, cy = 270f, scale = 1f;
    public bool body;

    readonly List<List<Vector2>> parts = new List<List<Vector2>>();
    readonly List<List<Vector2>> echoes = new List<List<Vector2>>();
    readonly List<float> echoW = new List<float>();
    readonly List<bool> echoPink = new List<bool>();
    readonly List<Vector2> tmp = new List<Vector2>();

    static List<Vector2> CirclePoly(float x, float y, float r, int n)
    {
        List<Vector2> p = new List<Vector2>();
        for (int i = 0; i < n; i++)
        {
            float a = i / (float)n * Mathf.PI * 2f;
            p.Add(new Vector2(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r));
        }
        return p;
    }

    static List<Vector2> RoundRect(float x0, float y0, float x1, float y1, float r)
    {
        List<Vector2> p = new List<Vector2>();
        float[,] c = { { x1 - r, y0 + r, -90 }, { x1 - r, y1 - r, 0 }, { x0 + r, y1 - r, 90 }, { x0 + r, y0 + r, 180 } };
        for (int k = 0; k < 4; k++)
        {
            for (int i = 0; i <= 8; i++)
            {
                float a = (c[k, 2] + i / 8f * 90f) * Mathf.Deg2Rad;
                p.Add(new Vector2(c[k, 0] + Mathf.Cos(a) * r, c[k, 1] + Mathf.Sin(a) * r));
            }
        }
        return p;
    }

    void Limb(float x0, float y0, float x1, float y1, float w, float end)
    {
        float dx = x1 - x0, dy = y1 - y0, l = Mathf.Sqrt(dx * dx + dy * dy), nx = -dy / l * w / 2f, ny = dx / l * w / 2f;
        parts.Add(new List<Vector2> { new Vector2(x0 + nx, y0 + ny), new Vector2(x1 + nx, y1 + ny), new Vector2(x1 - nx, y1 - ny), new Vector2(x0 - nx, y0 - ny) });
        parts.Add(CirclePoly(x1, y1, end, 28));
        parts.Add(CirclePoly(x0, y0, w / 2f, 28));
    }

    public void BuildBody()
    {
        body = true;
        parts.Clear();
        parts.Add(CirclePoly(480f, -760f, 250f, 40));
        parts.Add(new List<Vector2> { new Vector2(395f, -560f), new Vector2(565f, -560f), new Vector2(565f, -370f), new Vector2(395f, -370f) });
        parts.Add(RoundRect(-70f, -420f, 1030f, 1010f, 320f));
        Limb(-20f, -250f, -560f, 860f, 230f, 140f);
        Limb(980f, -250f, 1520f, 860f, 230f, 140f);
        Limb(270f, 950f, 190f, 2050f, 290f, 170f);
        Limb(690f, 950f, 770f, 2050f, 290f, 170f);
        cx = 480f;
        cy = 600f;
        scale = 540f / 3300f;
    }

    public void BuildSurface()
    {
        body = false;
        cx = 480f;
        cy = 270f;
        scale = 0.3f;
    }

    static bool InPoly(List<Vector2> p, float x, float y)
    {
        bool c = false;
        for (int i = 0, j = p.Count - 1; i < p.Count; j = i++)
        {
            if ((p[i].y > y) != (p[j].y > y) && x < (p[j].x - p[i].x) * (y - p[i].y) / (p[j].y - p[i].y) + p[i].x) c = !c;
        }
        return c;
    }

    public bool InsideBody(float x, float y)
    {
        foreach (List<Vector2> p in parts) if (InPoly(p, x, y)) return true;
        return false;
    }

    public void AddEcho(System.Random r, float x, float y, float sc)
    {
        List<Vector2> p = new List<Vector2>();
        int n = 10 + (int)(r.NextDouble() * 14);
        float a = (float)r.NextDouble() * Mathf.PI * 2f;
        for (int i = 0; i < n; i++)
        {
            a += ((float)r.NextDouble() - 0.5f) * 0.7f;
            x += Mathf.Cos(a) * 14f * sc;
            y += Mathf.Sin(a) * 14f * sc;
            p.Add(new Vector2(x, y));
        }
        echoes.Add(p);
        echoW.Add((8f + (float)r.NextDouble() * 12f) * sc);
        echoPink.Add(r.NextDouble() < 0.55);
    }

    public void DrawBack(GardenDraw d, Color32 surround, Color32 bodyColor)
    {
        d.Rect(-8000f, -8000f, 9000f, 9000f, surround);
        if (!body) return;
        foreach (List<Vector2> p in parts) d.Fill(p, bodyColor);
    }

    public void DrawEchoes(GardenDraw d, GardenPalette pal)
    {
        for (int i = 0; i < echoes.Count; i++)
        {
            d.Polyline(echoes[i], echoW[i] * 1.5f, GardenPalette.Mix(pal.plum, pal.plum, 0f, 0.35f));
            d.Polyline(echoes[i], echoW[i] * 0.55f, echoPink[i] ? (Color32)pal.pink : (Color32)pal.paper, false, true);
        }
    }
}
