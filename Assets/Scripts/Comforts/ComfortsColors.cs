using UnityEngine;

// Works out every changing color once per frame. The parts only read these fields.
// After each counted switch, one layer of each comfort takes a color from the other side (the residue).
public class ComfortsColors : MonoBehaviour
{
    [System.NonSerialized] public float a = 0.5f, b = 0.5f, c = 0.02f, heat, richA, richB;

    [System.NonSerialized] public Color aBackground, aInk, aBody, aInner, aRing, aSpiral, aAccent;
    [System.NonSerialized] public Color[] aWrap = new Color[4];
    [System.NonSerialized] public Color bBackground, bInk, bStar, bRay, bContrast, bOutline;
    [System.NonSerialized] public Color[] bBurst = new Color[2];
    [System.NonSerialized] public Color[] bTriangle = new Color[4];
    [System.NonSerialized] public Color[] bBolt = new Color[3];

    static readonly int[] stainOrder = { 2, 0, 4, 1, 3 };
    ComfortsChapter chapter;

    public void Init(ComfortsChapter ch)
    {
        chapter = ch;
        Build();
    }

    public void Tick(float dt)
    {
        ComfortsPhysics p = chapter.physics;
        float x = p.x, max = p.maxAttachment;
        a = ComfortsSpace.Follow(a, ComfortsSpace.Smooth(0.5f - x * 0.75f), 3f, dt);
        b = ComfortsSpace.Follow(b, ComfortsSpace.Smooth(0.5f + x * 0.75f), 3f, dt);
        float near = p.started && !chapter.ending ? Mathf.Exp(-Mathf.Pow((x - p.threshold) / 0.36f, 2f)) : 0.02f;
        c = ComfortsSpace.Follow(c, near, near > c ? 7f : 1.6f, dt);
        float speed = Mathf.Abs(p.v);
        heat = ComfortsSpace.Follow(heat, Mathf.Clamp01(speed / 3f), speed > 1f ? 9f : 2.5f, dt);
        richA = ComfortsSpace.Follow(richA, p.attachA / max, 2f, dt);
        richB = ComfortsSpace.Follow(richB, p.attachB / max, 2f, dt);
        Build();
    }

    bool Stained(int layer)
    {
        return chapter.physics != null && chapter.physics.switches > stainOrder[layer];
    }

    Color Tone(Color baseColor, Color foreign, int layer, Color background, float fade)
    {
        return ComfortsPalette.Mix(Stained(layer) ? foreign : baseColor, background, fade);
    }

    void Build()
    {
        float fadeA = 0.26f * (1f - a), fadeB = 0.26f * (1f - b);

        aBackground = ComfortsPalette.Mix(ComfortsPalette.Mix(ComfortsPalette.ABackground, ComfortsPalette.APrimary, 0.16f * richA * a), ComfortsPalette.Ink, 0.55f * c + 0.2f * b * (1f - a));
        bBackground = ComfortsPalette.Mix(ComfortsPalette.Mix(ComfortsPalette.BBackground, ComfortsPalette.BPrimary, 0.14f * richB * b), ComfortsPalette.Ink, 0.55f * c + 0.2f * a * (1f - b));
        aInk = ComfortsPalette.Mix(aBackground, ComfortsPalette.Night, 0.55f);
        bInk = ComfortsPalette.Mix(bBackground, ComfortsPalette.Night, 0.55f);

        Color[] wrapBase = { ComfortsPalette.AAccent, ComfortsPalette.ASecondary, ComfortsPalette.ALine, ComfortsPalette.AAccent };
        Color[] wrapForeign = { ComfortsPalette.BSecondary, ComfortsPalette.BAccent, ComfortsPalette.BLine, ComfortsPalette.BPrimary };
        for (int i = 0; i < 4; i++) aWrap[i] = Tone(wrapBase[i], wrapForeign[i], 0, aBackground, fadeA);
        aBody = Tone(ComfortsPalette.APrimary, ComfortsPalette.Overlap, 1, aBackground, fadeA);
        aInner = Tone(ComfortsPalette.Mix(ComfortsPalette.ASecondary, ComfortsPalette.Overlap, c * 0.6f), ComfortsPalette.BAccent, 2, aBackground, fadeA);
        aRing = Tone(ComfortsPalette.Mix(ComfortsPalette.ALine, ComfortsPalette.Paper, c * 0.8f), ComfortsPalette.BLine, 3, aBackground, fadeA * 0.8f);
        aSpiral = Tone(ComfortsPalette.Mix(ComfortsPalette.AHighlight, ComfortsPalette.Acid, c * 0.5f), ComfortsPalette.BSecondary, 4, aBackground, fadeA * 0.8f);
        aAccent = ComfortsPalette.Mix(ComfortsPalette.AAccent, aBackground, fadeA);

        bBurst[0] = ComfortsPalette.Mix(bBackground, ComfortsPalette.BPrimary, 0.2f);
        bBurst[1] = Stained(0) ? ComfortsPalette.Mix(bBackground, ComfortsPalette.APrimary, 0.3f) : ComfortsPalette.Mix(bBackground, ComfortsPalette.BAccent, 0.16f);
        bStar = Tone(ComfortsPalette.Mix(ComfortsPalette.BSecondary, ComfortsPalette.Acid, c * 0.5f), ComfortsPalette.ASecondary, 1, bBackground, fadeB);
        Color[] triBase = { ComfortsPalette.BPrimary, ComfortsPalette.BAccent, ComfortsPalette.BContrast, ComfortsPalette.BSecondary };
        Color[] triForeign = { ComfortsPalette.AAccent, ComfortsPalette.ASecondary, ComfortsPalette.ALine, ComfortsPalette.APrimary };
        for (int i = 0; i < 4; i++) bTriangle[i] = Tone(triBase[i], triForeign[i], 2, bBackground, fadeB);
        bRay = Tone(ComfortsPalette.Mix(ComfortsPalette.BLine, ComfortsPalette.Paper, c * 0.6f), ComfortsPalette.ALine, 3, bBackground, fadeB * 0.8f);
        Color[] boltBase = { ComfortsPalette.BSecondary, ComfortsPalette.BAccent, ComfortsPalette.BLine };
        Color[] boltForeign = { ComfortsPalette.AAccent, ComfortsPalette.ASecondary, ComfortsPalette.ALine };
        for (int i = 0; i < 3; i++) bBolt[i] = Tone(boltBase[i], boltForeign[i], 4, bBackground, fadeB);
        bContrast = ComfortsPalette.Mix(ComfortsPalette.BContrast, bBackground, fadeB * 0.6f);
        bOutline = ComfortsPalette.Mix(ComfortsPalette.Paper, bBackground, fadeB * 0.8f);
    }

    // A color with the ending fade applied.
    public static Color Fade(Color col, float alpha)
    {
        col.a *= alpha;
        return col;
    }
}
