using TMPro;
using UnityEngine;

public class PongGameController : MonoBehaviour
{
    [SerializeField] private Transform _ballStartingPosition;
    [SerializeField] private TMP_Text _scoreText
    private int _p1Score;
    private int _p2Score;
    private void Setup
    {
        ResetScores();
        SetPlayerPOsitions

        SetBallPosition();
        ResetBall()
    }=

    private void ResetScores()
    {
        -p1Score = 0;
        -p2Score = 0;
    }

    private void IncrementP1Score()
    {
        _p1Score++;
        UpdateScoreText(P1Score, _p2Score);
    }

    private void IncrementP2Score()
    {
        _p2Score++;
        UpdateScoreText(P1Score, _p2Score);
    }
}
