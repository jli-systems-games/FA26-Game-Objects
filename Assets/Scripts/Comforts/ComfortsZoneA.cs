using UnityEngine;

// Comfort A: soft, slow, enveloping. Only scales, turns, nudges and recolors the sprites you placed.
public class ComfortsZoneA : MonoBehaviour
{
    [Header("Sprites (drag in)")]
    public Transform wraps;
    public SpriteRenderer[] wrap = new SpriteRenderer[4];
    public SpriteRenderer[] wrapShadow = new SpriteRenderer[4];
    public SpriteRenderer blobShadow, blob;
    public SpriteRenderer innerMisreg, inner;
    public SpriteRenderer[] contours = new SpriteRenderer[8];
    public SpriteRenderer spiralThick, spiralThin;

    // From the prototype, so the four wraps sit where they did there.
    static readonly float[] wrapAngle = { 0.428f, 1.741f, 3.605f, 5.105f };
    static readonly float[] wrapRadius = { 1.478f, 1.514f, 1.491f, 1.440f };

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
        float bloom = v.bloomA, t = v.clock, alpha = c.Shapes;
        bool resting = v.phase == "Resting" && c.physics.side < 0;
        float R = Mathf.Lerp(88f, 158f, ComfortsSpace.Smooth(bloom)) * (1f + 0.035f * (resting ? 1f : 0.4f) * Mathf.Sin(t * 0.9f));
        float s = R / 100f;

        transform.position = home + ComfortsSpace.Offset(v.pullA.x, v.pullA.y);
        Quaternion slow = ComfortsSpace.Angle(t * 0.05f);

        // Wraps: four crescents that circle the blob and close in as the bloom grows.
        wraps.localPosition = ComfortsSpace.Offset(v.pullA.x * 0.8f, v.pullA.y * 0.8f);
        float span = Mathf.Lerp(0.55f, 1.4f, bloom);
        for (int i = 0; i < 4; i++)
        {
            float r = R * wrapRadius[i] * Mathf.Lerp(1.12f, 0.92f, bloom);
            Transform w = wrap[i].transform;
            w.localRotation = ComfortsSpace.Angle(wrapAngle[i] + t * 0.05f + span / 2f);
            w.localScale = Vector3.one * (r / 140f);
            wrap[i].color = ComfortsColors.Fade(col.aWrap[i], alpha);
            Transform sh = wrapShadow[i].transform;
            sh.position = w.position + ComfortsSpace.Offset(5f, 5f);
            sh.rotation = w.rotation;
            sh.localScale = w.localScale;
            wrapShadow[i].color = ComfortsColors.Fade(col.aInk, alpha);
        }

        // Blob and its shadow.
        blob.transform.localScale = Vector3.one * s;
        blob.transform.localRotation = slow;
        blob.color = ComfortsColors.Fade(col.aBody, alpha);
        blobShadow.transform.localPosition = ComfortsSpace.Offset(6f, 6f);
        blobShadow.transform.localScale = Vector3.one * s;
        blobShadow.transform.localRotation = slow;
        blobShadow.color = ComfortsColors.Fade(col.aInk, alpha);

        // Inner shape with a misregistered copy that slides further near the threshold.
        float mis = 3f + col.c * 14f;
        Vector3 innerPos = ComfortsSpace.Offset(R * 0.12f, -R * 0.1f);
        inner.transform.localPosition = innerPos;
        inner.transform.localScale = Vector3.one * s * 0.6f;
        inner.color = ComfortsColors.Fade(col.aInner, alpha);
        innerMisreg.transform.localPosition = innerPos + ComfortsSpace.Offset(mis, mis * 0.6f);
        innerMisreg.transform.localScale = Vector3.one * s * 0.6f;
        innerMisreg.color = ComfortsColors.Fade(col.aAccent, alpha);

        // Contours: echoes of the blob outline, more of them and closer together as the bloom grows.
        float shown = Mathf.Lerp(2f, 8f, bloom), gap = Mathf.Lerp(0.2f, 0.12f, bloom);
        for (int i = 0; i < contours.Length; i++)
        {
            float radius = R * (0.3f + i * gap) + Mathf.Sin(t * 0.7f - i * 0.5f) * 2f;
            contours[i].transform.localScale = Vector3.one * (radius / 100f);
            contours[i].transform.localRotation = slow;
            bool bright = i % 3 == 2;
            Color line = bright ? col.aSpiral : col.aRing;
            contours[i].color = ComfortsColors.Fade(line, (bright ? 0.9f : 0.62f) * Mathf.Clamp01(shown - i) * alpha);
        }

        // Spiral stays on the fixed center.
        Quaternion spin = ComfortsSpace.Angle(t * 0.28f);
        spiralThick.transform.position = home;
        spiralThin.transform.position = home;
        spiralThick.transform.rotation = spin;
        spiralThin.transform.rotation = spin;
        spiralThick.transform.localScale = Vector3.one * s;
        spiralThin.transform.localScale = Vector3.one * s;
        spiralThick.color = ComfortsColors.Fade(col.aSpiral, alpha);
        spiralThin.color = ComfortsColors.Fade(col.aBody, alpha);
    }
}
