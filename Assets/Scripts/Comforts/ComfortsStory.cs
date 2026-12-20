using UnityEngine;
using UnityEngine.UI;

// Opening poem and key hint (fade out after the first press), ending poem and the end panel
// with Replay and Back to Contents (those buttons use your existing SceneLoader).
public class ComfortsStory : MonoBehaviour
{
    [Header("Opening (drag in)")]
    public CanvasGroup opening;
    public RectTransform keyAFace, keyDFace;
    public Image keyAFaceImage, keyDFaceImage;
    public RectTransform arrowLeft, arrowRight;
    public Image arrowLeftImage, arrowRightImage;

    [Header("Ending (drag in)")]
    public CanvasGroup endingPoem;
    public GameObject endPanel;
    public float endPanelDelay = 5.6f;

    [System.NonSerialized] public float intro = 1f;

    ComfortsChapter c;
    Vector2 faceA, faceD, arrowL, arrowR;

    public void Init(ComfortsChapter chapter)
    {
        c = chapter;
        faceA = keyAFace.anchoredPosition;
        faceD = keyDFace.anchoredPosition;
        arrowL = arrowLeft.anchoredPosition;
        arrowR = arrowRight.anchoredPosition;
        endingPoem.alpha = 0f;
        endPanel.SetActive(false);
    }

    public void Tick(float dt)
    {
        intro = c.physics.started ? Mathf.Max(0f, intro - dt * 0.9f) : 1f;
        opening.alpha = intro;
        if (intro > 0f)
        {
            float cycle = (c.view.clock % 2.4f) / 2.4f;
            float pressA = cycle < 0.4f ? ComfortsSpace.Smooth(cycle / 0.08f) * (1f - ComfortsSpace.Smooth((cycle - 0.32f) / 0.08f)) : 0f;
            float pressD = cycle >= 0.5f && cycle < 0.9f ? ComfortsSpace.Smooth((cycle - 0.5f) / 0.08f) * (1f - ComfortsSpace.Smooth((cycle - 0.82f) / 0.08f)) : 0f;
            int dir = c.input.Direction;
            Key(keyAFace, keyAFaceImage, faceA, arrowLeft, arrowLeftImage, arrowL, dir < 0 ? 1f : pressA, -1f);
            Key(keyDFace, keyDFaceImage, faceD, arrowRight, arrowRightImage, arrowR, dir > 0 ? 1f : pressD, 1f);
        }

        if (c.ending)
        {
            endingPoem.alpha = ComfortsSpace.Smooth((c.endTime - 4f) / 1.5f);
            if (c.endTime > endPanelDelay && !endPanel.activeSelf) endPanel.SetActive(true);
        }
    }

    static void Key(RectTransform face, Image faceImage, Vector2 faceHome, RectTransform arrow, Image arrowImage, Vector2 arrowHome, float down, float side)
    {
        face.anchoredPosition = faceHome + new Vector2(0f, -6f * down);
        faceImage.color = down > 0.5f ? ComfortsPalette.Acid : ComfortsPalette.Paper;
        arrow.anchoredPosition = arrowHome + new Vector2(side * 10f * down, 0f);
        arrowImage.color = ComfortsColors.Fade(ComfortsPalette.Paper, 0.55f + down * 0.45f);
    }
}
