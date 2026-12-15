using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text levelText;
    public TMP_Text resultText;
    public TMP_Text levelAnnouncementText;

    public ScoreManager scoreManager;

    public Button retryButton;
    public Button startLevelButton;

    public AudioSource audioSource;
    public AudioClip levelSound;
    public AudioClip timeUpSound;
    public AudioClip winSound;
    public AudioClip buttonSound;

    public int currentLevel = 1;
    public int targetScore = 15;

    public float timeLeft = 30f;

    public bool isPlaying = false;

    void Start()
    {
        resultText.text = "";

        retryButton.gameObject.SetActive(false);

        UpdateUI();

        StartCoroutine(LevelIntro());
    }

    void Update()
    {
        if (!isPlaying)
        {
            return;
        }

        // Check score
        if (scoreManager.score >= targetScore)
        {
            NextLevel();
            return;
        }

        // Countdown game timer
        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0)
        {
            timeLeft = 0;
            isPlaying = false;

            resultText.text = "Time's Up!";
            audioSource.PlayOneShot(timeUpSound);
            retryButton.gameObject.SetActive(true);
        }

        UpdateUI();
    }

    void NextLevel()
    {
        if (currentLevel < 3)
        {
            isPlaying = false;

            currentLevel++;

            scoreManager.ResetScore();

            timeLeft = 30f;

            UpdateUI();

            StartCoroutine(LevelIntro());

            Debug.Log("Next Level!");
        }
        else
        {
            isPlaying = false;

            resultText.text = "You Win!";
            audioSource.PlayOneShot(winSound);
            retryButton.gameObject.SetActive(false);

            Debug.Log("You Win!");
        }
    }

    // Show level information and wait for player
    IEnumerator LevelIntro()
    {
        isPlaying = false;

        Time.timeScale = 0f;

        levelAnnouncementText.gameObject.SetActive(true);

        levelAnnouncementText.text =
            "LEVEL " + currentLevel +
            "\nDIFFICULTY " + currentLevel;

        audioSource.PlayOneShot(levelSound);

        startLevelButton.gameObject.SetActive(true);

        yield return null;
    }

    // Called when player clicks START
    public void StartLevel()
    {
        if (isPlaying)
        {
            return;
        }
        audioSource.PlayOneShot(buttonSound);

        startLevelButton.gameObject.SetActive(false);

        StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        for (int i = 3; i > 0; i--)
        {
            levelAnnouncementText.text = i.ToString();

            yield return new WaitForSecondsRealtime(1f);
        }

        levelAnnouncementText.text = "GO!";

        yield return new WaitForSecondsRealtime(0.5f);

        levelAnnouncementText.text = "";

        levelAnnouncementText.gameObject.SetActive(false);

        Time.timeScale = 1f;

        isPlaying = true;
    }

    // Retry current level
    public void RetryLevel()
    {
        audioSource.PlayOneShot(buttonSound);

        StopAllCoroutines();

        Time.timeScale = 1f;

        scoreManager.ResetScore();

        timeLeft = 30f;

        resultText.text = "";

        retryButton.gameObject.SetActive(false);

        UpdateUI();

        StartCoroutine(LevelIntro());
    }

    void UpdateUI()
    {
        timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);

        levelText.text = "Level " + currentLevel;
    }
}
