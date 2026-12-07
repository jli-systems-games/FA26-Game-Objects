using UnityEngine;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float performanceDuration = 20f;
    public float inactivityThreshold = 2f;
    public float reactionDuration = 5f;

    public AudienceReaction[] audience;

    public TMP_Text timerText;
    public TMP_Text resultText;

    public GameObject startPanel;
    public GameObject resultPanel;

    public AudioClip cheeringSound;
    public AudioClip booingSound;
    public AudioClip wompWompSound;

    private AudioSource audioSource;

    public bool isPlaying = false;

    private float timer;
    private float activeTime;
    private float lastNoteTime;
    private int notesPlayed;

    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        startPanel.SetActive(true);
        resultPanel.SetActive(false);
        timerText.gameObject.SetActive(false);
    }

    public void StartPerformance()
    {
        audioSource.Stop();

        startPanel.SetActive(false);
        resultPanel.SetActive(false);
        timerText.gameObject.SetActive(true);

        timer = performanceDuration;
        activeTime = 0f;
        notesPlayed = 0;
        lastNoteTime = -100f;
        isPlaying = true;

        timerText.text = "00:" + Mathf.CeilToInt(timer).ToString("00");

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
        timerText.gameObject.SetActive(false);

        yield return new WaitForSeconds(1.5f);

        float playingPercentage = activeTime / performanceDuration;

        int reaction;

        if (notesPlayed == 0)
        {
            reaction = 0;
            resultText.text = "The audience enjoyed your absence";
            audioSource.PlayOneShot(cheeringSound);
        }
        else if (playingPercentage <= 0.25f)
        {
            reaction = 1;
            resultText.text = "Not quite what they were looking for";
            audioSource.PlayOneShot(wompWompSound);
        }
        else if (playingPercentage < 0.75f)
        {
            reaction = 2;
            resultText.text = "Tough crowd. Try again.";
            audioSource.PlayOneShot(cheeringSound, 0.3f);
            audioSource.PlayOneShot(booingSound, 0.8f);
        }
        else
        {
            reaction = 3;
            resultText.text = "You can't please everyone. Or anyone apparently";
            audioSource.PlayOneShot(booingSound);
        }

        for (int i = 0; i < audience.Length; i++)
        {
            if (reaction == 0)
                audience[i].SetMood(1);
            else if (reaction == 1)
                audience[i].SetMood(0);
            else if (reaction == 2)
                audience[i].SetMood(i % 4 == 0 ? 1 : 2);
            else
                audience[i].SetMood(2);
        }

        yield return new WaitForSeconds(reactionDuration);

        audioSource.Stop();
        resultPanel.SetActive(true);
    }
}