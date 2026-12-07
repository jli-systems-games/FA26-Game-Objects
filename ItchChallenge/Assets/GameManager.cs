using UnityEngine;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float performanceDuration = 20f;
    public float inactivityThreshold = 2f;

    public AudienceReaction[] audience;

    public TMP_Text timerText;

    public bool isPlaying = false;

    private float timer;
    private float activeTime;
    private float lastNoteTime;
    private int notesPlayed;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartPerformance();
    }

    public void StartPerformance()
    {
        timer = performanceDuration;
        activeTime = 0f;
        notesPlayed = 0;
        lastNoteTime = -100f;
        isPlaying = true;

        foreach (AudienceReaction member in audience)
        {
            member.SetMood(0);
        }
    }

    void Update()
    {
        if (!isPlaying) return;

        float elapsed = Mathf.Min(Time.deltaTime, timer);

        if (Time.time - lastNoteTime < inactivityThreshold)
        {
            activeTime += elapsed;
        }

        timer -= elapsed;

        timerText.text = "00:" + Mathf.CeilToInt(timer).ToString("00");

        if (timer <= 0f)
        {
            isPlaying = false;
            StartCoroutine(EndPerformance());
        }
    }

    public void RegisterNote()
    {
        if (!isPlaying) return;

        notesPlayed++;
        lastNoteTime = Time.time;
    }

    IEnumerator EndPerformance()
    {
        yield return new WaitForSeconds(1.5f);

        float playingPercentage = activeTime / performanceDuration;

        for (int i = 0; i < audience.Length; i++)
        {
            if (notesPlayed == 0)
            {
                audience[i].SetMood(1);
            }
            else if (playingPercentage <= 0.25f)
            {
                audience[i].SetMood(0);
            }
            else if (playingPercentage < 0.75f)
            {
                audience[i].SetMood(i % 4 == 0 ? 1 : 2);
            }
            else
            {
                audience[i].SetMood(2);
            }
        }

        Debug.Log("Notes played: " + notesPlayed);
        Debug.Log("Playing percentage: " + playingPercentage * 100f);
    }
}