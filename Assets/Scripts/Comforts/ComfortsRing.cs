using UnityEngine;

// The attachment ring around the body. Its opening always faces the other comfort,
// and it closes as attachment grows. Above the minimum attachment it turns acid green and thick.
public class ComfortsRing : MonoBehaviour
{
    [Header("Attachment Ring")]
    [Range(30f, 64f)] public float ringRadius = 46f;
    [Range(2f, 8f)] public float ringThickness = 4.5f;
    [Range(0f, 1f)] public float ringVisibility = 1f;

    [Header("Parts (drag in)")]
    public SpriteRenderer guide;
    public SpriteRenderer binding;
    public SpriteRenderer pulse;
    public LineRenderer arcInk, arcColor;
    public LineRenderer releaseInk, releaseColor;

    const int Points = 48;
    readonly Vector3[] buffer = new Vector3[Points];
    ComfortsChapter c;
    float ratio, pulseValue, form = 1f, releaseAge = 9f, releaseRatio;
    bool strong, releaseStrong;
    int releaseSide;
    Vector2 releaseAt;

    public void Init(ComfortsChapter chapter)
    {
        c = chapter;
        foreach (LineRenderer l in new[] { arcInk, arcColor, releaseInk, releaseColor })
        {
            l.positionCount = Points;
            l.useWorldSpace = true;
        }
    }

    static float Span(float r)
    {
        return Mathf.Lerp(0.07f, 0.97f, r);
    }

    public void Release(int from)
    {
        releaseAt = c.player.px;
        releaseRatio = ratio;
        releaseStrong = strong;
        releaseSide = from;
        releaseAge = 0f;
        ratio = c.physics.AttachRatio();
        strong = ratio >= c.progress.minimumAttachment;
        form = 0f;
    }

    public void Tick(float dt)
    {
        ComfortsPhysics p = c.physics;
        ratio = ComfortsSpace.Follow(ratio, p.side != 0 ? p.AttachRatio() : 0f, 10f, dt);
        float minimum = c.progress.minimumAttachment;
        if (p.started && p.side != 0 && !c.ending)
        {
            if (!strong && ratio >= minimum)
            {
                strong = true;
                pulseValue = 1f;
                if (c.sound != null) c.sound.Threshold();
            }
            else if (strong && ratio < minimum - 0.03f) strong = false;
        }
        pulseValue = Mathf.Max(0f, pulseValue - dt * 1.8f);
        form = ComfortsSpace.Follow(form, 1f, 5f, dt);
        releaseAge += dt;

        float alpha = c.Shapes * ringVisibility;
        DrawRelease(alpha);

        bool show = p.started && p.side != 0 && alpha > 0f;
        float t = c.view.tension, sx = 1f + t * 0.22f, sy = 1f - t * 0.08f;
        float rr = ringRadius * Mathf.Lerp(1.3f, 1f, form);
        transform.localScale = new Vector3(sx, sy, 1f);

        guide.flipX = p.side > 0;
        guide.transform.localScale = Vector3.one * (rr / 46f);
        guide.color = ComfortsColors.Fade(ComfortsPalette.Paper, show ? 0.55f * form * alpha : 0f);

        binding.transform.localScale = Vector3.one * ((rr - ringThickness - 4f) / 50f);
        binding.color = ComfortsColors.Fade(ComfortsPalette.Acid, show && ratio > 0.85f ? (ratio - 0.85f) / 0.15f * form * 0.9f * alpha : 0f);

        pulse.transform.localScale = Vector3.one * ((rr + (1f - pulseValue) * 20f) / 50f);
        pulse.color = ComfortsColors.Fade(ComfortsPalette.Acid, show ? pulseValue * 0.8f * alpha : 0f);

        if (show) DrawArc(arcInk, arcColor, c.player.px, p.side, Span(ratio), rr, ringThickness * (1f + pulseValue * 0.4f), strong, form * alpha, sx, sy);
        else
        {
            arcInk.enabled = false;
            arcColor.enabled = false;
        }
    }

    void DrawRelease(float alpha)
    {
        if (releaseAge >= 0.55f)
        {
            releaseInk.enabled = false;
            releaseColor.enabled = false;
            return;
        }
        float k = ComfortsSpace.EaseOut(releaseAge / 0.55f);
        DrawArc(releaseInk, releaseColor, releaseAt, releaseSide, Span(releaseRatio) * (1f - k), ringRadius + k * 24f, ringThickness, releaseStrong, (1f - k) * alpha, 1f, 1f);
    }

    // The closed part of the ring faces the comfort you are in, the gap faces the other one.
    void DrawArc(LineRenderer ink, LineRenderer line, Vector2 center, int side, float frac, float r, float w, bool isStrong, float alpha, float sx, float sy)
    {
        if (frac <= 0.002f || alpha <= 0f)
        {
            ink.enabled = false;
            line.enabled = false;
            return;
        }
        float mid = side < 0 ? Mathf.PI : 0f, a0 = mid - Mathf.PI * frac, a1 = mid + Mathf.PI * frac;
        for (int i = 0; i < Points; i++)
        {
            float a = Mathf.Lerp(a0, a1, i / (Points - 1f));
            buffer[i] = ComfortsSpace.ToWorld(center.x + Mathf.Cos(a) * r * sx, center.y + Mathf.Sin(a) * r * sy);
        }
        Color inkColor = ComfortsPalette.WithAlpha(ComfortsPalette.Ink, 217f * alpha);
        Color main = ComfortsColors.Fade(isStrong ? ComfortsPalette.Acid : ComfortsPalette.Paper, alpha);
        Set(ink, (w + 4f) * ComfortsSpace.Unit, inkColor);
        Set(line, (isStrong ? w : w * 0.6f) * ComfortsSpace.Unit, main);
    }

    void Set(LineRenderer l, float width, Color col)
    {
        l.enabled = true;
        l.SetPositions(buffer);
        l.widthMultiplier = width;
        l.startColor = col;
        l.endColor = col;
    }
}
