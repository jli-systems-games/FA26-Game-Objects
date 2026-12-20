using UnityEngine;

// Comfort B: energetic, rhythmic, expanding. Moves on the beat from ComfortsView.
public class ComfortsZoneB : MonoBehaviour
{
    [Header("Sprites (drag in)")]
    public Transform[] boltArms = new Transform[3];
    public SpriteRenderer[] bolts = new SpriteRenderer[3];
    public SpriteRenderer[] boltMisreg = new SpriteRenderer[3];
    public SpriteRenderer[] triangles = new SpriteRenderer[12];
    public SpriteRenderer starShadow, starMisreg, star;
    public SpriteRenderer hollowTriangle;
    public SpriteRenderer raysThick, raysThin;
    public SpriteRenderer core;

    // From the prototype.
    static readonly float[] boltAngle = { -2.350f, 2.450f, 0.800f };
    static readonly float[] boltLength = { 226.86f, 234.96f, 244.82f };
    static readonly float[] triAngle = { 0.083f, 0.535f, 1.074f, 1.572f, 2.190f, 2.670f, 3.284f, 3.783f, 4.250f, 4.899f, 5.334f, 5.835f };
    static readonly float[] triDistance = { 1.177f, 1.101f, 1.073f, 1.285f, 1.212f, 1.209f, 1.155f, 1.140f, 1.197f, 1.044f, 1.286f, 1.096f };
    static readonly float[] triSize = { 1.336f, 0.900f, 0.881f, 1.063f, 0.932f, 0.915f, 1.125f, 0.820f, 0.754f, 1.294f, 0.941f, 1.140f };

    ComfortsChapter c;
    Vector3 home;

    public void Init(ComfortsChapter chapter)
    {
        c = chapter;
        home = transform.position;
    }

    public void Tick(float dt)
    {
        ComfortsView v = c.view;
        ComfortsColors col = c.colors;
        float bloom = v.bloomB, alpha = c.Shapes, turn = v.turn;
        float R = Mathf.Lerp(78f, 136f, ComfortsSpace.Smooth(bloom)) * (1f + v.beat * 0.04f);
        float s = R / 100f, mis = 4f + col.c * 12f;
        transform.position = home + ComfortsSpace.Offset(v.pullB.x, v.pullB.y);

        // Bolts grow out one after another.
        for (int i = 0; i < 3; i++)
        {
            float grow = Mathf.Clamp01((bloom * 1.25f - i * 0.2f) / 0.35f);
            boltArms[i].localRotation = ComfortsSpace.Angle(boltAngle[i]);
            bolts[i].transform.localPosition = new Vector3(R * 0.5f * ComfortsSpace.Unit, 0f, 0f);
            bolts[i].transform.localScale = new Vector3(Mathf.Max(0.001f, grow * boltLength[i] / 250f), 1f, 1f);
            float shown = grow > 0.04f ? alpha : 0f;
            bolts[i].color = ComfortsColors.Fade(col.bBolt[i], shown);
            Transform m = boltMisreg[i].transform;
            m.position = bolts[i].transform.position + ComfortsSpace.Offset(mis, mis * 0.8f);
            m.rotation = bolts[i].transform.rotation;
            m.localScale = bolts[i].transform.localScale;
            boltMisreg[i].color = ComfortsColors.Fade(col.bContrast, shown);
        }

        // A ring of triangles that steps around on the beat and spreads out with the bloom.
        float spread = R * Mathf.Lerp(1.3f, 2.05f, bloom), ringTurn = turn * 0.13f;
        for (int i = 0; i < triangles.Length; i++)
        {
            float grow = ComfortsSpace.Overshoot((bloom * 1.3f - i / 12f * 0.9f) / 0.2f);
            if (i >= Mathf.RoundToInt(Mathf.Lerp(4f, 12f, bloom))) grow = 0f;
            float a = triAngle[i] + ringTurn, d = spread * triDistance[i];
            float size = (12f + 18f * triSize[i] * bloom) * grow;
            Transform tr = triangles[i].transform;
            tr.localPosition = ComfortsSpace.Offset(Mathf.Cos(a) * d, Mathf.Sin(a) * d * 0.86f);
            tr.localRotation = ComfortsSpace.Angle(a);
            tr.localScale = Vector3.one * Mathf.Max(0.001f, size / 24f);
            triangles[i].color = ComfortsColors.Fade(col.bTriangle[i % 4], grow > 0.03f ? alpha : 0f);
        }

        // Star with its shadow and misregistered copy, plus the hollow hand-drawn triangle.
        Quaternion starTurn = ComfortsSpace.Angle(turn * 0.1f);
        star.transform.localScale = Vector3.one * s;
        star.transform.localRotation = starTurn;
        star.color = ComfortsColors.Fade(col.bStar, alpha);
        starShadow.transform.localPosition = ComfortsSpace.Offset(6f, 6f);
        starShadow.transform.localScale = Vector3.one * s;
        starShadow.transform.localRotation = starTurn;
        starShadow.color = ComfortsColors.Fade(col.bInk, alpha);
        starMisreg.transform.localPosition = ComfortsSpace.Offset(mis, -mis * 0.7f);
        starMisreg.transform.localScale = Vector3.one * s * 0.92f;
        starMisreg.transform.localRotation = starTurn;
        starMisreg.color = ComfortsColors.Fade(col.bContrast, alpha);
        hollowTriangle.transform.localScale = Vector3.one * s;
        hollowTriangle.transform.localRotation = starTurn;
        hollowTriangle.color = ComfortsColors.Fade(col.bOutline, alpha);

        // Rays pulse on the beat; the thin set fills in as the bloom grows.
        float rayScale = s * Mathf.Lerp(0.75f, 1.15f, bloom) * (1f + v.beat * 0.06f);
        raysThick.transform.localScale = Vector3.one * rayScale;
        raysThin.transform.localScale = Vector3.one * rayScale;
        raysThick.color = ComfortsColors.Fade(col.bRay, alpha);
        raysThin.color = ComfortsColors.Fade(col.bRay, Mathf.Clamp01((Mathf.Lerp(8f, 28f, bloom) - 7f) / 21f) * alpha);

        core.transform.localScale = Vector3.one * (R * 0.3f / 24f);
        core.transform.localRotation = ComfortsSpace.Angle(-0.4f + turn * 0.1f);
        core.color = ComfortsColors.Fade(col.bInk, alpha);
    }
}
