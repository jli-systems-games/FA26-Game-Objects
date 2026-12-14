using System.Collections.Generic;
using UnityEngine;

public class TrailPoint
{
    public float x, y, nx, ny, w, dep, t, irr, seed, wear;
    public bool keep;
}

public class Shard
{
    public float x, y, vx, vy, rot, vr, size, born;
    public int shape;
    public bool perm;
    public Color32 col;
}

public class GardenTrails
{
    public readonly List<List<TrailPoint>> strokes = new List<List<TrailPoint>>();
    public readonly List<TrailPoint> recent = new List<TrailPoint>();
    public readonly List<Shard> shards = new List<Shard>();
    public List<TrailPoint> current;
    public float trailLen;

    readonly List<float[]> residue = new List<float[]>();
    readonly List<Color32> residueCols = new List<Color32>();
    readonly List<Shard> residueShards = new List<Shard>();

    public void StartStroke()
    {
        current = new List<TrailPoint>();
        strokes.Add(current);
    }

    public void EndStroke()
    {
        current = null;
    }

    public Shard MakeShard(float x, float y, Color32 col, bool perm, float power, float now)
    {
        float a = Random.value * Mathf.PI * 2f, s = (30f + Random.value * 90f) * power;
        return new Shard { x = x, y = y, vx = Mathf.Cos(a) * s, vy = Mathf.Sin(a) * s, rot = Random.value * 6.28f, vr = (Random.value - 0.5f) * 6f, size = 2f + Random.value * 5f * power, shape = Random.Range(0, 3), col = col, perm = perm, born = now };
    }

    public void Step(float now, float dt, GardenPalette pal)
    {
        for (int i = strokes.Count - 1; i >= 0; i--)
        {
            List<TrailPoint> s = strokes[i];
            if (s != current && s.Count > 0 && now - s[s.Count - 1].t > 9.2f)
            {
                Bake(s, pal);
                strokes.RemoveAt(i);
            }
        }
        float f = Mathf.Exp(-dt * 5f);
        for (int i = shards.Count - 1; i >= 0; i--)
        {
            Shard s = shards[i];
            s.vx *= f; s.vy *= f; s.vr *= f;
            s.x += s.vx * dt; s.y += s.vy * dt; s.rot += s.vr * dt;
            if (now - s.born > 0.7f)
            {
                if (s.perm && residueShards.Count < 1500) residueShards.Add(s);
                shards.RemoveAt(i);
            }
        }
    }

    void Bake(List<TrailPoint> a, GardenPalette pal)
    {
        for (int i = 1; i < a.Count; i++)
        {
            TrailPoint p = a[i], o = a[i - 1];
            if (!(p.keep && o.keep)) continue;
            residue.Add(new[] { o.x, o.y, p.x, p.y, Mathf.Max(1f, p.w * 0.2f) });
            residueCols.Add(GardenPalette.Mix(p.irr > 0.8f ? pal.pink : pal.plum, pal.plum, 0.3f, 0.7f));
        }
        if (residue.Count > 9000)
        {
            residue.RemoveRange(0, 1000);
            residueCols.RemoveRange(0, 1000);
        }
    }

    public static void DrawShard(GardenDraw d, Shard s)
    {
        d.Push();
        d.Translate(s.x, s.y);
        d.Rotate(s.rot);
        if (s.shape == 0)
        {
            d.Line(-s.size, s.size * 0.6f, s.size, s.size * 0.6f, s.size * 0.1f, s.col);
            d.Circle(0f, 0f, s.size * 0.55f, s.col, 3);
        }
        else if (s.shape == 1) d.Circle(0f, 0f, s.size * 0.5f, s.col, 8);
        else d.Line(-s.size, 0f, s.size, 0f, 1.4f, s.col);
        d.Pop();
    }

    public void Draw(GardenDraw d, GardenPalette pal, float now, float p)
    {
        for (int i = 0; i < residue.Count; i++)
        {
            float[] r = residue[i];
            d.Line(r[0], r[1], r[2], r[3], r[4], residueCols[i]);
        }
        foreach (Shard s in residueShards) DrawShard(d, s);

        int stage = Mathf.Clamp(Mathf.RoundToInt(p * 2f), 0, 2);
        Color groove = stage == 0 ? pal.periwinkle : pal.plum;
        foreach (List<TrailPoint> a in strokes)
        {
            int n = a.Count;
            if (n < 2) continue;
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 1; i < n; i++)
                {
                    TrailPoint o = a[i - 1], q = a[i];
                    float age = now - q.t;
                    if (age < 5f && q.dep > 0.35f)
                    {
                        float o0 = side * (o.w * 1.05f + 5f + Mathf.Sin((i - 1) * 0.7f + o.seed) * 4f), o1 = side * (q.w * 1.05f + 5f + Mathf.Sin(i * 0.7f + q.seed) * 4f);
                        d.Line(o.x + o.nx * o0, o.y + o.ny * o0, q.x + q.nx * o1, q.y + q.ny * o1, 1f, GardenPalette.Mix(pal.plum, pal.plum, 0f, 0.5f * (1f - age / 5f)));
                    }
                    if (age < 4f && q.wear > 0.45f)
                    {
                        float o0 = side * (o.w * 1.7f + 9f + Mathf.Sin((i - 1) * 0.5f + o.seed * 2f) * 6f), o1 = side * (q.w * 1.7f + 9f + Mathf.Sin(i * 0.5f + q.seed * 2f) * 6f);
                        d.Line(o.x + o.nx * o0, o.y + o.ny * o0, q.x + q.nx * o1, q.y + q.ny * o1, 1f, GardenPalette.Mix(pal.plum, pal.plum, 0f, 0.35f * (1f - age / 4f)));
                    }
                }
            }
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 1; i < n; i++)
                {
                    TrailPoint o = a[i - 1], q = a[i];
                    float age = now - q.t;
                    if (age > 9f) continue;
                    float al = Mathf.Clamp01(q.dep * (age < 0.8f ? 1f : Mathf.Max(0.25f, 1f - (age - 0.8f) / 4f)));
                    float o0 = side * (o.w * 0.55f + 1.8f), o1 = side * (q.w * 0.55f + 1.8f);
                    d.Line(o.x + o.nx * o0, o.y + o.ny * o0, q.x + q.nx * o1, q.y + q.ny * o1, Mathf.Max(1.2f, q.dep * 2.4f), GardenPalette.Mix(groove, pal.plum, Mathf.Clamp01(q.wear), al));
                }
            }
            for (int i = 1; i < n; i++)
            {
                TrailPoint o = a[i - 1], q = a[i];
                float age = now - q.t, w;
                Color32 c;
                if (age < 0.8f) { c = pal.paper; w = q.w * (age < 0.15f ? 1f : 0.92f); }
                else if (age < 2.5f) { c = pal.paper; w = q.w * Mathf.Lerp(0.92f, 0.55f, (age - 0.8f) / 1.7f); }
                else if (age < 9f)
                {
                    float f = Mathf.Clamp01((age - 2.5f) / 5.5f);
                    if (q.irr > 0.45f)
                    {
                        c = f < 0.5f ? GardenPalette.Mix(pal.paper, pal.pink, f * 2f) : GardenPalette.Mix(pal.pink, q.irr > 0.8f ? pal.vermilion : pal.plum, (f - 0.5f) * 2f);
                        w = q.w * Mathf.Lerp(0.55f, 0.32f, f);
                    }
                    else { c = GardenPalette.Mix(pal.paper, pal.paper, 0f, 1f - f); w = q.w * 0.5f; }
                }
                else continue;
                d.Line(o.x, o.y, q.x, q.y, w, c);
                if (c.a == 255) d.Circle(q.x, q.y, w * 0.5f, c, 8);
            }
        }
        foreach (Shard s in shards) DrawShard(d, s);
    }
}
