using UnityEngine;
using TMPro;

public class EdgesStory : MonoBehaviour
{
    public TMP_Text introText;
    public TMP_Text endText;
    public GameObject endPanel;
    public float endIdleSeconds = 3f;
    public float endPanelDelay = 2f;

    public bool PanelShown { get; private set; }

    float introA, endA, idle, endTimer;
    bool ended;

    public void ResetStory()
    {
        introA = 1f;
        endA = 0f;
        idle = 0f;
        endTimer = 0f;
        ended = false;
        PanelShown = false;
        if (endPanel != null) endPanel.SetActive(false);
        if (introText != null) introText.alpha = 1f;
        if (endText != null) endText.alpha = 0f;
    }

    public void OnPress()
    {
        idle = 0f;
        ended = false;
    }

    public void OnMove()
    {
        idle = 0f;
    }

    public void Tick(bool started, bool canEnd, float dt)
    {
        if (started) introA = Mathf.Max(0f, introA - 0.02f * dt * 60f);
        if (introText != null) introText.alpha = introA;

        if (canEnd)
        {
            idle += dt;
            if (idle > endIdleSeconds) ended = true;
        }
        endA = Mathf.Lerp(endA, ended ? 1f : 0f, EdgesSpace.Rate(0.04f, dt));
        if (endText != null) endText.alpha = endA;

        if (ended && !PanelShown)
        {
            endTimer += dt;
            if (endTimer > endPanelDelay && endPanel != null)
            {
                endPanel.SetActive(true);
                PanelShown = true;
            }
        }
        else if (!ended) endTimer = 0f;
    }
}
