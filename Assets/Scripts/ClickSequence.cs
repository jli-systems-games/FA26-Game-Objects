using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Based on my Week 5-6 ClickSequence script.
public class ClickSequence : MonoBehaviour
{
    [Header("Images shown in order (first one is visible at start)")]
    public GameObject[] stages;

    [Header("Keep earlier images visible")]
    public bool keepPreviousStages = false;

    [Header("Invisible button the player clicks")]
    public Button clickButton;

    [Header("What happens after the last image")]
    public float finishDelay = 1f;
    public UnityEvent onFinished;

    private int currentStage = 0;

    void Start()
    {
        for (int i = 0; i < stages.Length; i++)
        {
            stages[i].SetActive(i == 0);
        }
    }

    public void NextStage()
    {
        if (currentStage >= stages.Length - 1)
            return;

        if (!keepPreviousStages)
        {
            stages[currentStage].SetActive(false);
        }

        currentStage++;
        stages[currentStage].SetActive(true);

        if (currentStage == stages.Length - 1)
        {
            if (clickButton != null)
            {
                clickButton.interactable = false;
            }

            Invoke(nameof(Finish), finishDelay);
        }
    }

    void Finish()
    {
        onFinished.Invoke();
    }
}