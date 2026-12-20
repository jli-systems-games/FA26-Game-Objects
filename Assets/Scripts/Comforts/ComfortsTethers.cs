using UnityEngine;

// Three tension lines from the current comfort to the body. They tighten while you pull,
// whip back toward the old comfort when you break through, then grow again from the new side.
public class ComfortsTethers : MonoBehaviour
{
    [Header("Lines and burst (drag in)")]
    public LineRenderer[] lines = new LineRenderer[3];
    public SpriteRenderer burst;

    const int Points = 21;
    readonly Vector3[] buffer = new Vector3[Points];
    ComfortsChapter c;
    float grow = 1f, snapAge = 9f, burstAge = 9f;
    Vector2 snapHome, snapBody, burstAt;

    public void Init(ComfortsChapter chapter)
    {
        c = chapter;
        foreach (LineRenderer l in lines)
        {
            l.positionCount = Points;
            l.useWorldSpace = true;
        }
    }

    public void Regrow()
    {
        grow = 0f;
    }

    public void Snap(int from)
    {
        snapHome = from < 0 ? ComfortsSpace.CenterA : ComfortsSpace.CenterB;
        snapBody = c.player.px;
        burstAt = c.player.px;
        snapAge = 0f;
        burstAge = 0f;
        grow = 0f;
    }

    public void Tick(float dt)
    {
        snapAge += dt;
        burstAge += dt;
        grow = ComfortsSpace.Follow(grow, 1f, 2.8f, dt);
        float alpha = c.Shapes;

        if (snapAge < 0.7f) DrawSnap(alpha);
        else DrawTethers(alpha);

        float b = burstAge / 0.9f;
        burst.transform.position = ComfortsSpace.ToWorld(burstAt);
        burst.transform.localScale = Vector3.one * ((18f + ComfortsSpace.EaseOut(b) * 150f) / 50f);
        burst.color = ComfortsColors.Fade(ComfortsPalette.Acid, b < 1f ? 0.85f * (1f - b) * alpha : 0f);
    }

    void DrawTethers(float alpha)
    {
        ComfortsPhysics p = c.physics;
        ComfortsView v = c.view;
        if (p.side == 0)
        {
            foreach (LineRenderer l in lines) l.enabled = false;
            return;
        }
        Vector2 home = p.side < 0 ? ComfortsSpace.CenterA : ComfortsSpace.CenterB;
        Vector2 d = (c.player.px - home) * grow;
        Vector2 n = new Vector2(-d.y, d.x).normalized;
        float t = v.tension, shake = t * t * 2.4f * Mathf.Sin(v.clock * 46f);
        Color calmColor = p.side < 0 ? ComfortsPalette.ALine : ComfortsPalette.BLine;
        Color lineColor = ComfortsColors.Fade(ComfortsPalette.Mix(calmColor, ComfortsPalette.Acid, ComfortsSpace.Smooth(t * 1.4f)), Mathf.Lerp(0.55f, 1f, t) * alpha);

        for (int i = 0; i < 3; i++)
        {
            float slack = Mathf.Lerp(18f, 3f, t) * (i - 1) + Mathf.Lerp(10f, 0f, t) + shake * (i % 2 == 1 ? 1f : -1f);
            for (int j = 0; j < Points; j++)
            {
                float s = j / (Points - 1f);
                float arc = Mathf.Sin(s * Mathf.PI) * slack;
                float zig = ComfortsSpace.TriangleWave(s * Mathf.PI * 6f) * slack * 0.8f * Mathf.Sin(s * Mathf.PI);
                buffer[j] = ComfortsSpace.ToWorld(home + d * s + n * Mathf.Lerp(arc, zig, v.k));
            }
            Apply(lines[i], Mathf.Lerp(i == 1 ? 3.2f : 1.8f, i == 1 ? 1.8f : 0.9f, t), lineColor);
        }
    }

    void DrawSnap(float alpha)
    {
        float p = ComfortsSpace.EaseOut(snapAge / 0.45f), fade = 1f - snapAge / 0.7f;
        Vector2 end = Vector2.Lerp(snapBody, snapHome, p), d = end - snapHome;
        Vector2 n = new Vector2(-d.y, d.x).normalized;
        Color col = ComfortsColors.Fade(ComfortsPalette.Acid, fade * alpha);
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < Points; j++)
            {
                float q = j / (Points - 1f);
                float w = Mathf.Sin(q * Mathf.PI * 2.5f + snapAge * 18f + i) * 26f * fade * q;
                buffer[j] = ComfortsSpace.ToWorld(snapHome + d * q + n * w);
            }
            Apply(lines[i], i == 1 ? 2f : 1f, col);
        }
    }

    void Apply(LineRenderer l, float widthPx, Color col)
    {
        l.enabled = true;
        l.SetPositions(buffer);
        l.widthMultiplier = widthPx * ComfortsSpace.Unit;
        l.startColor = col;
        l.endColor = col;
    }
}
