using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    private TMP_Text timerText;
    private float timer;

    void Awake()
    {
        timerText = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        timer = 0f;
        timerText.text = "00:00";
    }

    void Update()
    {
        timer += Time.deltaTime;

        int totalSeconds = (int)timer;
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}