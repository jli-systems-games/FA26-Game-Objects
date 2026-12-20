using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The progress thread at the bottom. Solid = confirmed, acid dashes = what one more pull would add,
// thin line = what is left. All parts are children of the Thread object, anchored to its left edge.
public class ComfortsThread : MonoBehaviour
{
    [Header("Progress Line")]
    [Range(30f, 50f)] public float widthPercent = 40f;
    [Range(2f, 8f)] public float thickness = 4.5f;
    public bool showPercentage = false;

    [Header("Parts (drag in)")]
    public CanvasGroup group;
    public RectTransform trackInk, remaining, potential, confirmed, flash;
    public RectTransform potentialTip, headBorder, head;
    public RectTransform diamond;
    public Image confirmedImage, flashImage, headBorderImage, headImage, diamondFill, diamondOutline;
    public TMP_Text percent;

    const float CanvasWidth = 1920f;
    ComfortsChapter c;
    RectTransform rect;
    float shown, from, to, anim = 1f, flashValue;

    public void Init(ComfortsChapter chapter)
    {
        c = chapter;
        rect = (RectTransform)transform;
    }

    public void Arrive(bool counted)
    {
        if (!counted || c.progress.lastGain <= 0f) return;
        from = shown;
        to = Mathf.Clamp01(c.progress.effort / c.progress.endingThreshold);
        anim = 0f;
        flashValue = 1f;
    }

    public void Tick(float dt)
    {
        anim = Mathf.Min(1f, anim + dt / 0.45f);
        shown = Mathf.Lerp(from, to, ComfortsSpace.EaseOut(anim));
        flashValue = Mathf.Max(0f, flashValue - dt / 0.8f);

        float endT = c.endTime;
        float opacity = c.physics.started ? 1f - c.story.intro : 0f;
        if (c.ending) opacity *= 1f - ComfortsSpace.Smooth((endT - 0.8f) / 1.1f);
        group.alpha = opacity;
        if (opacity <= 0f) return;

        ComfortsProgress pr = c.progress;
        float doneTarget = c.ending ? c.snapDone : pr.done;
        float done = anim < 1f ? shown : doneTarget;
        float pot = Mathf.Max(done, c.ending ? c.snapPotential : pr.potential);
        bool finished = c.ending && c.snapDone >= 1f;
        float bloom = finished ? Mathf.Sin(Mathf.PI * Mathf.Clamp01(endT / 0.8f)) : 0f;

        float L = CanvasWidth * widthPercent / 100f, th = thickness * 2f;
        rect.sizeDelta = new Vector2(L, rect.sizeDelta.y);

        Segment(trackInk, 0f, 1f, th + 10f, L);
        Segment(remaining, 0f, 1f, 3.2f, L);
        Segment(potential, done, pot, th * 0.8f, L);
        Segment(confirmed, 0f, done, th + bloom * 4f, L);
        Segment(flash, from, done, th + 4f, L);
        flashImage.color = ComfortsColors.Fade(ComfortsPalette.Acid, flashValue);
        confirmedImage.color = finished ? ComfortsPalette.Mix(ComfortsPalette.Paper, ComfortsPalette.Acid, bloom) : ComfortsPalette.Paper;

        bool tipVisible = pot - done > 0.015f && pot < 0.99f;
        potentialTip.gameObject.SetActive(tipVisible);
        potentialTip.anchoredPosition = new Vector2(pot * L, 0f);

        float headSize = th * 1.7f + flashValue * 12f;
        head.anchoredPosition = new Vector2(done * L, 0f);
        headBorder.anchoredPosition = head.anchoredPosition;
        head.sizeDelta = Vector2.one * headSize;
        headBorder.sizeDelta = Vector2.one * (headSize + 6.4f);
        headImage.color = done > 0f ? ComfortsPalette.Paper : ComfortsPalette.Ink;
        headBorderImage.color = done > 0f ? ComfortsPalette.Ink : ComfortsPalette.Paper;

        diamond.anchoredPosition = new Vector2(L + th + 12f, 0f);
        diamond.localScale = Vector3.one * (1f + bloom * 0.6f);
        diamondFill.color = finished ? ComfortsPalette.Acid : ComfortsPalette.WithAlpha(ComfortsPalette.Ink, 204f);
        diamondOutline.color = pot >= 1f ? ComfortsPalette.Acid : ComfortsPalette.Paper;

        percent.gameObject.SetActive(showPercentage);
        if (showPercentage) percent.text = Mathf.FloorToInt((c.ending ? c.snapDone : pr.done) * 100f) + "%";
    }

    // Places a bar from "start" to "end" (0 to 1 of the line) with the given height in canvas pixels.
    static void Segment(RectTransform bar, float start, float end, float height, float L)
    {
        bar.anchoredPosition = new Vector2(start * L, 0f);
        bar.sizeDelta = new Vector2(Mathf.Max(0f, (end - start) * L), height);
    }
}
