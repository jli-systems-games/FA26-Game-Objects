using UnityEngine;

// Moves the Player along the A-B path, adds the slow orbit while resting (an ellipse in A, a star in B),
// squashes the body on breaks and blends the circle shape into the triangle shape.
public class ComfortsPlayer : MonoBehaviour
{
    [Header("Body (drag in)")]
    public Transform body;
    public Transform spin;
    public SpriteRenderer rimCircle, rimTriangle;
    public SpriteRenderer fillCircle, fillTriangle;
    public SpriteRenderer coreCircle, coreTriangle;
    public SpriteRenderer pushFan;
    public TrailRenderer tail;

    [System.NonSerialized] public Vector2 px = new Vector2(480f, 270f);

    ComfortsChapter c;
    float orbit, phaseA, phaseB, lane, laneGoal, squash, squashV;

    public void Init(ComfortsChapter chapter)
    {
        c = chapter;
    }

    public void NewLane(int n)
    {
        laneGoal = (n % 2 == 1 ? -1f : 1f) * (40f + (n * 53) % 100);
    }

    public void Kick(float amount)
    {
        squashV += amount;
    }

    Vector2 BasePoint(float x)
    {
        float t = (x + 1f) / 2f;
        Vector2 p = Vector2.LerpUnclamped(ComfortsSpace.CenterA, ComfortsSpace.CenterB, t);
        p.y -= lane * Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);
        return p;
    }

    public void Tick(float dt)
    {
        ComfortsPhysics p = c.physics;
        ComfortsView v = c.view;
        int home = p.side;
        float ratio = p.AttachRatio();
        float near = home != 0 ? Mathf.Exp(-Mathf.Pow((p.x - home) / 0.5f, 2f)) : 0f;
        float size = (home < 0 ? Mathf.Lerp(28f, 62f, ratio) : Mathf.Lerp(30f, 84f, ratio)) * near;
        if (p.input != 0) size *= 0.55f;
        if (c.ending) size = 0f;
        orbit = ComfortsSpace.Follow(orbit, size, 2.6f, dt);
        lane = ComfortsSpace.Follow(lane, laneGoal, 1.6f, dt);
        phaseA += dt * 1.6f;
        phaseB += dt * 2.3f;

        // Comfort A: a breathing ellipse that slowly turns.
        float breathe = 1f + 0.3f * Mathf.Sin(v.clock * 0.45f), turn = v.clock * 0.11f;
        float ex = Mathf.Cos(phaseA) * 1.25f * breathe, ey = Mathf.Sin(phaseA) * 0.8f * breathe;
        Vector2 ellipse = new Vector2(ex * Mathf.Cos(turn) - ey * Mathf.Sin(turn), ex * Mathf.Sin(turn) + ey * Mathf.Cos(turn));

        // Comfort B: straight lines between the points of a five-pointed star.
        int[] order = { 0, 2, 4, 1, 3 };
        float s = phaseB % 5f, spinB = v.clock * 0.17f - Mathf.PI / 2f;
        int i = Mathf.FloorToInt(s);
        float f = s - i;
        float q0 = spinB + order[i % 5] / 5f * Mathf.PI * 2f, q1 = spinB + order[(i + 1) % 5] / 5f * Mathf.PI * 2f;
        Vector2 star = Vector2.Lerp(new Vector2(Mathf.Cos(q0), Mathf.Sin(q0)), new Vector2(Mathf.Cos(q1), Mathf.Sin(q1)), f) * 1.1f;

        float k = ComfortsSpace.Smooth(v.k * 1.6f - 0.3f);
        px = BasePoint(p.x) + orbit * Vector2.Lerp(ellipse, star, k);
        transform.position = ComfortsSpace.ToWorld(px);

        squashV += (-squash * 90f - squashV * 9f) * dt;
        squash += squashV * dt;

        DrawBody(k);
    }

    void DrawBody(float morphK)
    {
        ComfortsView v = c.view;
        float speed = Mathf.Clamp01(Mathf.Abs(c.physics.v) / 3.5f), t = v.tension, alpha = c.Shapes;
        float sx = 1f + squash * 0.09f + speed * 0.35f + t * 0.4f;
        float sy = Mathf.Max(0.5f, 1f - squash * 0.06f - speed * 0.22f - t * 0.18f);
        body.localScale = new Vector3(sx, sy, 1f);
        spin.localRotation = ComfortsSpace.Angle(phaseA * 0.35f);

        float tri = ComfortsSpace.Smooth(v.k * 1.5f - 0.25f);
        Color core = v.k < 0.5f
            ? ComfortsPalette.Mix(ComfortsPalette.APrimary, ComfortsPalette.Overlap, v.k * 2f)
            : ComfortsPalette.Mix(ComfortsPalette.Overlap, ComfortsPalette.BPrimary, v.k * 2f - 1f);
        core = ComfortsPalette.Mix(core, ComfortsPalette.Acid, t * 0.7f);
        Paint(rimCircle, rimTriangle, ComfortsPalette.Ink, tri, alpha);
        Paint(fillCircle, fillTriangle, ComfortsPalette.Paper, tri, alpha);
        Paint(coreCircle, coreTriangle, core, tri, alpha);

        float push = v.push;
        pushFan.flipX = push < 0f;
        pushFan.transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1f, Mathf.Abs(push));
        pushFan.color = ComfortsColors.Fade(ComfortsPalette.Acid, Mathf.Abs(push) > 0.04f ? Mathf.Abs(push) * alpha : 0f);

        if (tail != null)
        {
            Color tc = ComfortsPalette.Mix(ComfortsPalette.AHighlight, ComfortsPalette.BLine, v.k);
            tail.startColor = ComfortsColors.Fade(tc, alpha);
            tail.endColor = ComfortsColors.Fade(tc, 0f);
            tail.widthMultiplier = (2f + 6f * (0.5f + speed)) * ComfortsSpace.Unit;
        }
    }

    static void Paint(SpriteRenderer circle, SpriteRenderer triangle, Color col, float tri, float alpha)
    {
        circle.color = ComfortsColors.Fade(col, (1f - tri) * alpha);
        triangle.color = ComfortsColors.Fade(col, tri * alpha);
    }
}
