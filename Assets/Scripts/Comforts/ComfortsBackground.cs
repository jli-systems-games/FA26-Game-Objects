using UnityEngine;
using UnityEngine.Rendering;

// The two background fields: Comfort B fills the camera, Comfort A is a big panel whose edge (the seam)
// slides toward whichever side you lean to. Also fades in the paper for the ending
// and decides which comfort is drawn on top.
public class ComfortsBackground : MonoBehaviour
{
    [Header("Sprites (drag in)")]
    public SpriteRenderer sunburstEven, sunburstOdd;
    public Transform seamPanel;
    public SpriteRenderer panelMisreg, panelCurved, panelJagged;
    public SpriteRenderer paper;
    public SortingGroup groupA, groupB;

    ComfortsChapter c;
    Vector3 seamHome, misregHome;

    public void Init(ComfortsChapter chapter)
    {
        c = chapter;
        seamHome = seamPanel.localPosition;
        misregHome = panelMisreg.transform.localPosition;
    }

    public void Tick(float dt)
    {
        ComfortsView v = c.view;
        ComfortsColors col = c.colors;
        c.cam.backgroundColor = col.bBackground;

        float turnDeg = -v.turn * 0.06f * Mathf.Rad2Deg;
        sunburstEven.transform.localRotation = Quaternion.Euler(0f, 0f, turnDeg);
        sunburstOdd.transform.localRotation = Quaternion.Euler(0f, 0f, turnDeg - 360f / 14f);
        sunburstEven.color = col.bBurst[0];
        sunburstOdd.color = col.bBurst[1];

        seamPanel.localPosition = seamHome + new Vector3((v.seam - 480f) * ComfortsSpace.Unit, 0f, 0f);
        float jag = ComfortsSpace.Smooth((v.k - 0.4f) / 0.2f);
        panelCurved.color = ComfortsColors.Fade(col.aBackground, 1f - jag);
        panelJagged.color = ComfortsColors.Fade(col.aBackground, jag);
        panelMisreg.transform.localPosition = misregHome + new Vector3(col.c * 44f * ComfortsSpace.Unit, 0f, 0f);
        panelMisreg.color = ComfortsPalette.Mix(ComfortsPalette.Overlap, ComfortsPalette.Ink, 0.35f + 0.3f * (1f - col.c));

        paper.color = ComfortsColors.Fade(ComfortsPalette.Paper, c.Paper);

        // The comfort you lean toward is drawn on top, like in the prototype.
        bool bOnTop = v.k > 0.5f;
        groupA.sortingOrder = bOnTop ? 1 : 2;
        groupB.sortingOrder = bOnTop ? 2 : 1;
    }
}
