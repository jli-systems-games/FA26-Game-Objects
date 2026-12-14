using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GardenChapter : MonoBehaviour
{
    public enum EndingStyle { Body, Surface }

    [Header("Scene")]
    public Camera cam;
    public TMP_Text introText;
    public TMP_Text hintText;
    public TMP_Text endText;
    public GameObject endPanel;

    [Header("Feel")]
    [Range(0.4f, 2.2f)] public float growthDensity = 1f;
    [Range(6f, 30f)] public float strokeWidth = 14f;
    [Range(0.3f, 2f)] public float pressure = 1f;
    [Range(1f, 12f)] public float regrowthDelay = 4f;
    [Range(0.2f, 2.5f)] public float skinRecovery = 1f;
    [Range(0.3f, 2.5f)] public float colorDrive = 1f;
    public int endAfterRemovals = 20;
    public int endWhenCrowded = 999;
    public EndingStyle endingStyle = EndingStyle.Body;
    public float zoomSeconds = 6f;
    public float endPanelDelay = 9f;

    const float TAU = Mathf.PI * 2f;

    GardenDraw draw;
    GardenPalette pal;
    GardenSound sound;
    readonly GardenField field = new GardenField();
    readonly GardenSurface surface = new GardenSurface();
    readonly GardenTrails trails = new GardenTrails();
    readonly GardenEnding endFx = new GardenEnding();
    readonly List<Growth> growths = new List<Growth>();
    readonly List<Vector3> queue = new List<Vector3>();

    float now, colorP, speed, introA, lastDrag = -99f, endT0, baseSize, reachT = -1f;
    int removed, live;
    bool drag, firstRub, inEnding, panelShown;
    Vector2 mouse;
    Vector3 basePos;

    void Start()
    {
        if (cam == null) cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        EdgesSpace.Init(cam);
        baseSize = cam.orthographicSize;
        basePos = cam.transform.position;

        draw = GetComponent<GardenDraw>();
        pal = GetComponent<GardenPalette>();
        sound = GetComponent<GardenSound>();
        draw.Init();
        sound.Init();
        surface.Build();

        int n = Mathf.RoundToInt(6f * growthDensity), tries = 0;
        while (growths.Count < n && tries++ < 300)
        {
            float x = 80f + Random.value * 800f, y = 70f + Random.value * 400f;
            bool ok = true;
            foreach (Growth g in growths) if (Vector2.Distance(new Vector2(g.x, g.y), new Vector2(x, y)) < 140f) ok = false;
            if (ok) growths.Add(MakeGrowth(x, y, 26f + Random.value * 18f, growths.Count * 0.25f));
        }

        if (endPanel != null) endPanel.SetActive(false);
        SetAlpha(introText, 0f);
        SetAlpha(hintText, 0f);
        SetAlpha(endText, 0f);
    }

    static void SetAlpha(TMP_Text t, float a)
    {
        if (t != null) t.alpha = a;
    }

    static float Back(float t)
    {
        const float c = 1.7f;
        return 1f + (c + 1f) * Mathf.Pow(t - 1f, 3f) + c * Mathf.Pow(t - 1f, 2f);
    }

    static float Ease(float t)
    {
        return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
    }

    Growth MakeGrowth(float x, float y, float r, float born)
    {
        System.Random R = new System.Random(Random.Range(0, int.MaxValue));
        Growth g = new Growth { x = x, y = y, r = r, born = born };
        g.type = GardenSpecies.Pick(R, colorP);
        g.rot = (float)R.NextDouble() * TAU;
        g.ph = (float)R.NextDouble() * TAU;
        int[] idx = { 0, 1, 2, 3, 4 };
        for (int i = idx.Length - 1; i > 0; i--)
        {
            int j = R.Next(i + 1);
            int t = idx[i]; idx[i] = idx[j]; idx[j] = t;
        }
        for (int k = 0; k < 3; k++) g.cols[k] = pal.Stage(GardenPalette.Grow, idx[k], colorP);
        GardenSpecies.Generate(g, R);
        return g;
    }

    void Update()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        now += dt;
        if (!inEnding) HandleInput();
        field.Relax(dt, skinRecovery);
        if (!drag) speed *= Mathf.Pow(0.85f, dt * 60f);
        trails.Step(now, dt, pal);

        int cap = inEnding ? 320 : 200;
        for (int i = queue.Count - 1; i >= 0; i--)
        {
            Vector3 e = queue[i];
            if (now < e.z) continue;
            queue.RemoveAt(i);
            if (growths.Count < cap)
            {
                growths.Add(MakeGrowth(e.x, e.y, (18f + Random.value * 20f) * (1f + colorP * 0.4f), now));
                sound.Grow();
            }
        }

        live = 0;
        for (int i = growths.Count - 1; i >= 0; i--)
        {
            Growth g = growths[i];
            g.hit = Mathf.Max(0f, g.hit - dt * 4f);
            if (g.dying >= 0f && now - g.dying > 0.35f) growths.RemoveAt(i);
            else if (g.dying < 0f) live++;
        }

        float acc = Mathf.Min(1f, trails.trailLen / 26000f) * 0.45f + Mathf.Min(1f, removed / 35f) * 0.35f + Mathf.Min(1f, live / 130f) * 0.2f;
        float inst = Mathf.Min(1f, speed / 55f) * 0.25f;
        colorP = Mathf.Lerp(colorP, Mathf.Clamp01((acc + inst) * colorDrive), 1f - Mathf.Exp(-dt * 1.5f));

        if (!inEnding && (removed >= endAfterRemovals || live >= endWhenCrowded))
        {
            if (reachT < 0f) reachT = now;
            if (now - reachT > 1f) StartEnding();
        }
        if (inEnding && growths.Count < 300 && Random.value < dt * 3f) queue.Add(new Vector3(20f + Random.value * 920f, 20f + Random.value * 500f, now));

        Render();
        UpdateCamera();
        UpdateText(dt);
        sound.UpdateLoops(drag, speed, pressure, field.MaxWear, live, colorP, inEnding);
    }

    void HandleInput()
    {
        if (Mouse.current == null) return;
        bool down = Mouse.current.leftButton.isPressed;
        Vector2 mp = EdgesSpace.MousePx();
        mp.x = Mathf.Clamp(mp.x, 0f, EdgesSpace.W);
        mp.y = Mathf.Clamp(mp.y, 0f, EdgesSpace.H);
        if (down && !drag)
        {
            drag = true;
            mouse = mp;
            trails.StartStroke();
            AddPoint(mp.x, mp.y, 0f);
            firstRub = true;
            lastDrag = now;
        }
        else if (down)
        {
            float d = Vector2.Distance(mp, mouse);
            speed = Mathf.Lerp(speed, d, 0.35f);
            if (d >= 4f)
            {
                AddPoint(mp.x, mp.y, d);
                mouse = mp;
            }
            lastDrag = now;
        }
        else if (drag)
        {
            drag = false;
            trails.EndStroke();
            lastDrag = now;
        }
    }

    void AddPoint(float x, float y, float d)
    {
        List<TrailPoint> a = trails.current;
        TrailPoint lp = a.Count > 0 ? a[a.Count - 1] : null;
        float nx = 0f, ny = -1f;
        if (lp != null)
        {
            float dx = x - lp.x, dy = y - lp.y, l = Mathf.Sqrt(dx * dx + dy * dy);
            if (l < 0.001f) l = 1f;
            nx = -dy / l;
            ny = dx / l;
            if (a.Count == 1) { lp.nx = nx; lp.ny = ny; }
        }
        float w0 = field.WearAt(x, y);
        float w = strokeWidth * (0.75f + Mathf.Min(1f, speed / 40f) * 0.6f) * (1f + w0 * 0.45f);
        float dep = Mathf.Clamp(pressure * (1.05f - Mathf.Min(1f, speed / 60f) * 0.5f) * (1f + w0 * 0.4f), 0.1f, 2.4f);
        TrailPoint p = new TrailPoint { x = x, y = y, nx = nx, ny = ny, w = w, dep = dep, t = now, irr = Mathf.Clamp01(Random.value * 0.7f + w0 * 0.5f), keep = Random.value < 0.22f + w0 * 0.35f, seed = Random.value * 100f, wear = w0 };
        a.Add(p);
        trails.recent.Add(p);
        if (trails.recent.Count > 500) trails.recent.RemoveAt(0);
        trails.trailLen += d;
        field.Press(x, y, nx, ny, dep);
        if (Random.value < 0.07f * dep)
        {
            float side = Random.value < 0.5f ? 1f : -1f;
            Color32 sc = Random.value < 0.5f ? (Color32)pal.paper : pal.Stage(GardenPalette.Groove, 0, colorP);
            trails.shards.Add(trails.MakeShard(x + nx * w * 0.9f * side, y + ny * w * 0.9f * side, sc, Random.value < 0.35f, 0.4f, now));
        }
        if (p.irr > 0.72f && Random.value < 0.05f * growthDensity) Schedule(p, regrowthDelay * (1f + Random.value));
        if (lp != null) Scratch(lp.x, lp.y, x, y, w, d);
    }

    void Schedule(TrailPoint p, float delay)
    {
        float side = Random.value < 0.5f ? 1f : -1f, off = p.w * 0.9f + 8f + Random.value * 24f;
        queue.Add(new Vector3(Mathf.Clamp(p.x + p.nx * side * off, 20f, EdgesSpace.W - 20f), Mathf.Clamp(p.y + p.ny * side * off, 20f, EdgesSpace.H - 20f), now + delay));
    }

    void Scratch(float x0, float y0, float x1, float y1, float w, float d)
    {
        float vx = x1 - x0, vy = y1 - y0, l2 = vx * vx + vy * vy;
        if (l2 < 0.0001f) l2 = 1f;
        for (int i = 0; i < growths.Count; i++)
        {
            Growth g = growths[i];
            if (g.dying >= 0f || now < g.born) continue;
            float s = Mathf.Clamp01(((g.x - x0) * vx + (g.y - y0) * vy) / l2), qx = x0 + vx * s - g.x, qy = y0 + vy * s - g.y;
            if (Mathf.Sqrt(qx * qx + qy * qy) < g.r * 0.75f + w * 0.5f)
            {
                g.health -= (d * 0.011f + 0.02f) * pressure;
                g.hit = 1f;
                if (g.health <= 0f) Kill(g);
            }
        }
    }

    void Kill(Growth g)
    {
        g.dying = now;
        removed++;
        int n = 7 + Random.Range(0, 5);
        for (int i = 0; i < n; i++) trails.shards.Add(trails.MakeShard(g.x, g.y, g.cols[i % 3], Random.value < 0.3f, 1f, now));
        sound.Vanish();
        int k = Mathf.RoundToInt(Mathf.Min(3f, 1f + removed * 0.03f) * growthDensity + Random.value * 0.5f);
        int from = Mathf.Max(0, trails.recent.Count - 140);
        for (int i = 0; i < k && trails.recent.Count > 0; i++) Schedule(trails.recent[Random.Range(from, trails.recent.Count)], regrowthDelay * (0.6f + Random.value * 0.8f));
    }

    void StartEnding()
    {
        inEnding = true;
        endT0 = now;
        drag = false;
        trails.EndStroke();
        System.Random R = new System.Random(42);
        if (endingStyle == EndingStyle.Body)
        {
            endFx.BuildBody();
            int n = Mathf.Min(90, 20 + removed * 2), added = 0, tries = 0;
            while (added < n && tries++ < 4000)
            {
                float x = -600f + (float)R.NextDouble() * 2200f, y = -1050f + (float)R.NextDouble() * 3300f;
                if (x > -10f && x < 970f && y > -10f && y < 550f) continue;
                if (!endFx.InsideBody(x, y)) continue;
                growths.Add(MakeGrowth(x, y, 40f + (float)R.NextDouble() * 80f, now + 0.8f + (float)R.NextDouble() * 5f));
                added++;
            }
            for (int i = 0; i < 26; i++)
            {
                float x = 0f, y = 0f;
                for (int t = 0; t < 200; t++)
                {
                    x = -500f + (float)R.NextDouble() * 2000f;
                    y = -900f + (float)R.NextDouble() * 2900f;
                    if (endFx.InsideBody(x, y)) break;
                }
                endFx.AddEcho(R, x, y, 1.1f);
            }
        }
        else
        {
            endFx.BuildSurface();
            surface.AddRing(R);
            for (int i = 0; i < 110; i++)
            {
                float a = (float)R.NextDouble() * TAU, d = 560f + Mathf.Pow((float)R.NextDouble(), 1.6f) * 1500f;
                growths.Add(MakeGrowth(480f + Mathf.Cos(a) * d, 270f + Mathf.Sin(a) * d * 0.6f, (26f + (float)R.NextDouble() * 44f) * (1.4f - d / 2200f), now + 0.5f + d / 2200f * 5f));
            }
            for (int i = 0; i < 46; i++)
            {
                float a = (float)R.NextDouble() * TAU, d = 520f + Mathf.Pow((float)R.NextDouble(), 1.4f) * 1400f;
                endFx.AddEcho(R, 480f + Mathf.Cos(a) * d, 270f + Mathf.Sin(a) * d * 0.6f, 1f + (float)R.NextDouble());
            }
        }
    }

    float EndK()
    {
        return inEnding ? Ease(Mathf.Clamp01((now - endT0) / zoomSeconds)) : 0f;
    }

    void Render()
    {
        draw.Begin();
        float k = EndK();
        Color32 bg = pal.Stage(GardenPalette.Bg, 0, colorP);
        if (inEnding)
        {
            if (endFx.body)
            {
                endFx.DrawBack(draw, pal.paper, bg);
                surface.Draw(draw, field, pal, now, colorP, 1f - k);
            }
            else
            {
                endFx.DrawBack(draw, bg, bg);
                surface.Draw(draw, field, pal, now, colorP, 1f);
                endFx.DrawEchoes(draw, pal);
            }
        }
        else surface.Draw(draw, field, pal, now, colorP, 1f);
        trails.Draw(draw, pal, now, colorP);
        foreach (Growth g in growths) DrawGrowth(g);
        if (inEnding && endFx.body) endFx.DrawEchoes(draw, pal);
        draw.End();
        cam.backgroundColor = inEnding && endFx.body ? (Color32)pal.paper : bg;
    }

    void DrawGrowth(Growth g)
    {
        if (now < g.born) return;
        float s = Back(Mathf.Clamp01((now - g.born) / 0.8f));
        if (g.dying >= 0f)
        {
            float dd = (now - g.dying) / 0.35f;
            s *= dd < 0.3f ? 1f + dd * 0.6f : Mathf.Max(0f, (1f - dd) * 1.2f);
        }
        if (s <= 0f) return;
        field.Sample(g.x, g.y);
        float sh = g.hit * 2.5f;
        draw.Push();
        draw.Translate(g.x + field.FX + (Random.value - 0.5f) * sh, g.y + field.FY + (Random.value - 0.5f) * sh);
        draw.Rotate(g.rot);
        draw.Scale(s);
        GardenSpecies.Draw(draw, g, g.r, now);
        draw.Pop();
    }

    void UpdateCamera()
    {
        if (!inEnding) return;
        float k = EndK(), s = Mathf.Lerp(1f, endFx.scale, k);
        Vector3 w = EdgesSpace.ToWorld(Mathf.Lerp(480f, endFx.cx, k), Mathf.Lerp(270f, endFx.cy, k));
        cam.orthographicSize = baseSize / s;
        cam.transform.position = new Vector3(w.x, w.y, basePos.z);
    }

    void UpdateText(float dt)
    {
        introA = firstRub ? Mathf.Max(0f, introA - dt * 0.8f) : Mathf.Min(1f, introA + dt * 0.7f);
        if (inEnding) introA = 0f;
        SetAlpha(introText, introA);
        SetAlpha(hintText, introA);
        if (!inEnding) return;
        float ta = Mathf.Clamp01((now - endT0 - 4.5f) / 2f);
        if (endText != null)
        {
            endText.color = endFx.body || colorP < 0.6f ? pal.plum : pal.paper;
            endText.alpha = ta;
        }
        if (!panelShown && now - endT0 > endPanelDelay && endPanel != null)
        {
            endPanel.SetActive(true);
            panelShown = true;
        }
    }
}