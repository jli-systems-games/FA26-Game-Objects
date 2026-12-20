using System.Collections.Generic;
using UnityEngine;

// Records where the body really went. Every 16 points become one LineRenderer (a copy of your
// TraceSegment prefab). During play old lines fade toward Trail Persistence; at the ending
// every line turns to ink (blue in A, purple between, red in B) and becomes the drawing.
public class ComfortsTraces : MonoBehaviour
{
    [Header("Prefabs (made by hand)")]
    public LineRenderer segmentPrefab;
    public SpriteRenderer markPrefab;
    public Sprite markCircle, markTriangle;

    [Header("Look")]
    [Range(0f, 1f)] public float trailPersistence = 0.5f;
    public int pointsPerSegment = 16;
    public int maxPoints = 12000;

    class Segment
    {
        public LineRenderer line;
        public List<Vector3> points = new List<Vector3>();
        public float k, speed, time;
    }

    readonly List<Segment> segments = new List<Segment>();
    readonly List<SpriteRenderer> marks = new List<SpriteRenderer>();
    readonly List<Vector2> all = new List<Vector2>();
    ComfortsChapter c;
    Segment current;
    Vector2 last;
    bool hasLast;

    public void Init(ComfortsChapter chapter)
    {
        c = chapter;
    }

    public void Tick(float dt)
    {
        Record();
        Paint();
    }

    void Record()
    {
        ComfortsPhysics p = c.physics;
        if (!p.started || c.ending || all.Count >= maxPoints) return;
        Vector2 px = c.player.px;
        if (hasLast && Vector2.Distance(px, last) < 3f) return;
        last = px;
        hasLast = true;
        all.Add(px);

        if (current == null || current.points.Count >= pointsPerSegment + 1)
        {
            Segment next = new Segment();
            next.line = Instantiate(segmentPrefab, transform);
            next.line.useWorldSpace = true;
            if (current != null) next.points.Add(current.points[current.points.Count - 1]);
            segments.Add(next);
            current = next;
        }
        current.points.Add(ComfortsSpace.ToWorld(px));
        current.k = c.view.k;
        current.speed = Mathf.Clamp01(Mathf.Abs(p.v) / 3f);
        current.time = p.playTime;
        current.line.positionCount = current.points.Count;
        current.line.SetPositions(current.points.ToArray());
    }

    public void Mark(int from)
    {
        SpriteRenderer m = Instantiate(markPrefab, ComfortsSpace.ToWorld(c.player.px), Quaternion.identity, transform);
        m.sprite = from < 0 ? markCircle : markTriangle;
        if (from < 0) m.transform.localScale = Vector3.one * (7f / 50f);
        marks.Add(m);
    }

    static Color PlayColor(float k)
    {
        return k < 0.5f ? ComfortsPalette.Mix(ComfortsPalette.ALine, ComfortsPalette.Acid, k * 2f) : ComfortsPalette.Mix(ComfortsPalette.Acid, ComfortsPalette.BSecondary, k * 2f - 1f);
    }

    static Color InkColor(float k)
    {
        return k < 0.5f ? ComfortsPalette.Mix(ComfortsPalette.APrimary, ComfortsPalette.Overlap, k * 2f) : ComfortsPalette.Mix(ComfortsPalette.Overlap, ComfortsPalette.BPrimary, k * 2f - 1f);
    }

    void Paint()
    {
        float ink = c.Ink, now = c.physics.playTime;
        float widthScale = Mathf.Lerp(1f, 1f / c.cameraRig.zoom, ink);
        foreach (Segment s in segments)
        {
            float recent = Mathf.Exp(-(now - s.time) / 5f);
            float played = Mathf.Lerp(Mathf.Lerp(0.08f, 0.8f, trailPersistence), 0.9f, recent);
            Color col = ComfortsColors.Fade(ComfortsPalette.Mix(PlayColor(s.k), InkColor(s.k), ink), Mathf.Lerp(played, 0.92f, ink));
            s.line.startColor = col;
            s.line.endColor = col;
            s.line.widthMultiplier = (1f + s.speed * 3f) * Mathf.Lerp(1f, 1.5f, ink) * widthScale * ComfortsSpace.Unit;
        }
        Color markColor = ComfortsColors.Fade(ComfortsPalette.Mix(ComfortsPalette.Acid, ComfortsPalette.Ink, ink), Mathf.Lerp(0.6f, 0.9f, ink));
        foreach (SpriteRenderer m in marks) m.color = markColor;
    }

    // The rectangle (in prototype pixels) that holds every recorded point, for the ending camera.
    public Rect Bounds()
    {
        if (all.Count == 0) return new Rect(0f, 0f, ComfortsSpace.W, ComfortsSpace.H);
        float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
        foreach (Vector2 p in all)
        {
            x0 = Mathf.Min(x0, p.x);
            y0 = Mathf.Min(y0, p.y);
            x1 = Mathf.Max(x1, p.x);
            y1 = Mathf.Max(y1, p.y);
        }
        return Rect.MinMaxRect(x0 - 14f, y0 - 14f, x1 + 14f, y1 + 14f);
    }
}
