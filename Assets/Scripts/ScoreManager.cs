using UnityEngine;
using TMPro;
public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;

    public int score = 0;

    void Start()
    {
        UpdateScore();
    }

    public void AddScore()
    {
        score += 1;
        UpdateScore();
    }

    void UpdateScore()
    {
        scoreText.text = "Score: " + score;
    }
}
