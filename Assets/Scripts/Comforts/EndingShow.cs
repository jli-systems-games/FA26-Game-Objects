using UnityEngine;

public class EndingShow : MonoBehaviour
{
    public EffortCounter effort;
    public PullInput input;
    public GameObject endPanel;
    public float delay = 2f;

    float timer;

    void Update()
    {
        if (!effort.ended) return;
        input.locked = true;
        timer += Time.deltaTime;
        if (timer >= delay) endPanel.SetActive(true);
    }
}