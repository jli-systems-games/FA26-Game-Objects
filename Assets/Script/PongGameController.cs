using TMPro;
using UnityEngine;

public class PongGameController : MonoBehaviour
{
    [SerializeField] private PongBall ball;
    [SerializeField] private Transform ballStartingPosition;
    [SerializeField] private TMP_Text scoreText;

    private int p1Score;
    private int p2Score;

    private void Start()
    {
        Setup();
    }

    private void Setup()
    {
        ResetScores();

        ball.ReachedP1Goal.AddListener(IncrementP2Score);
        ball.ReachedP2Goal.AddListener(IncrementP1Score);
        ball.SetBallStartingPosition(ballStartingPosition.position);

        ResetBall();
    }

    private void ResetBall()
    {
        ball.ResetBall();
    }

    private void ResetScores()
    {
        p1Score = 0;
        p2Score = 0;
        
        UpdateScoreText(p1Score, p2Score);
    }

    private void IncrementP1Score()
    {
        p1Score++;
        UpdateScoreText(p1Score, p2Score);
    }

    private void IncrementP2Score()
    {
        p2Score++;
        UpdateScoreText(p1Score, p2Score);
    }

    private void UpdateScoreText(int leftScore, int rightScore)
    {
        scoreText.text = $"{leftScore}   {rightScore}";
    }
}